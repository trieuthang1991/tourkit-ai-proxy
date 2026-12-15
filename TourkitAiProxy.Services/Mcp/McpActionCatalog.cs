using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using TourkitAiProxy.Domain.Chat;
using TourkitAiProxy.Domain.Mcp;
using TourkitAiProxy.Domain.Models;
using TourkitAiProxy.Infrastructure.TourKit;
using TourkitAiProxy.Services.Bootstrap;
using TourkitAiProxy.Services.Chat;

namespace TourkitAiProxy.Services.Mcp;

/// <summary>
/// Hành động trợ lý (giao việc, tạo lịch hẹn, gửi/kiểm thư, đánh giá khách, chấm deal…) mở ra qua MCP,
/// sau cờ <c>Features:McpActions</c>. Danh mục lấy từ <see cref="ActionTools.Enabled"/> — đúng bộ TRAVAI
/// đang có, cờ con (vd <c>MeetingBrief</c>) tắt thì tool cũng biến mất ở đây.
///
/// <para><b>Chạy bằng chính <see cref="ActionExecutor"/> của TRAVAI</b> với phiên TourKit của người gọi: quyền
/// CRM (tạo việc, tạo nhắc hẹn), quyền xem khách/deal và hộp thư đều theo đúng người đó — không có đường
/// quyền riêng nào cho MCP.</para>
///
/// <para><b>Xác nhận.</b> TRAVAI có thẻ "Xác nhận"; MCP thì không. Thay vào đó: tool ghi/gửi khai
/// <c>readOnlyHint: false</c> để ChatGPT/Claude tự hỏi người dùng trước khi chạy, mô tả tool bắt mô hình
/// trình bày rồi chờ đồng ý (<see cref="McpActionSchemas.DescriptionFor"/>), và mã hành động ổn định
/// (<see cref="McpActionSchemas.ActionId"/>) chặn gửi trùng khi máy khách gọi lại.</para>
/// </summary>
public static class McpActionCatalog
{
    public static IReadOnlyList<McpServerTool> Create(IConfiguration cfg)
        => FeatureFlags.McpActions(cfg)
            ? ActionTools.Enabled(cfg).Select(a => (McpServerTool)new ChatActionTool(a)).ToList()
            : Array.Empty<McpServerTool>();

    /// <summary>Phần chạy thật mà <see cref="ExecuteAsync"/> cần — tách ra để test không chạm CRM/SMTP.</summary>
    internal sealed record Deps(
        Func<McpCaller, CancellationToken, Task<string>> GetJwt,
        Func<string, string, CancellationToken, Task<ResolveOutcome>> ResolveStaff,
        Func<ActionExecuteRequest, McpCaller, string, CancellationToken, Task<ActionResult>> Execute,
        Func<DateTime> UtcNow);

    internal static async Task<CallToolResult> ExecuteAsync(ActionTool tool, McpCaller? caller, JsonElement? args,
        Deps deps, ILogger log, CancellationToken ct)
    {
        if (caller == null) return Error(McpAuthenticator.MissingKey);

        var (prms, argError) = McpActionSchemas.Coerce(tool, args);
        if (argError != null) return Error(argError);

        try
        {
            var jwt = await deps.GetJwt(caller, ct);

            // Người phụ trách lịch hẹn: TRAVAI đổi tên → id ở pha đề xuất; executor chỉ đọc staffResolvedIds.
            // Không đổi ở đây thì tên người dùng nói bị bỏ qua trong im lặng và lịch giao cho người tạo.
            if (tool.Name.Equals("create_appointment", StringComparison.OrdinalIgnoreCase)
                && prms!.TryGetValue("staffName", out var sn) && sn is string staff && staff.Length > 0)
            {
                var r = await deps.ResolveStaff(jwt, staff, ct);
                if (r.Ambiguous is { Count: > 0 })
                    return Error($"Tên nhân viên \"{staff}\" khớp nhiều người: " +
                                 string.Join(", ", r.Ambiguous.Take(5).Select(c => c.Label)) + ". Hỏi người dùng chọn ai rồi gọi lại với họ tên đầy đủ.");
                if (r.Id is null) return Error($"Không tìm thấy nhân viên tên \"{staff}\".");
                prms["staffResolvedIds"] = r.Id.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            var callerKey = $"{caller.Kind}:{caller.TokenId}";
            var req = new ActionExecuteRequest(McpActionSchemas.ActionId(callerKey, tool.Name, prms!, deps.UtcNow()), tool.Name, prms!);
            var result = await deps.Execute(req, caller, jwt, ct);
            log.LogInformation("[mcp] action={Action} token={Kind}:{TokenId} xong", tool.Name, caller.Kind, caller.TokenId);
            return Format(result);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (FeatureDisabledException ex)
        {
            return Error(ex.Message);
        }
        catch (Exception ex)
        {
            var real = ex is CrmRetryFailedException { InnerException: { } inner } ? inner : ex;
            if (real is TourKitApiException api)
            {
                log.LogWarning("[mcp] action={Action} token={Kind}:{TokenId} CRM lỗi {Status}: {Msg}",
                    tool.Name, caller.Kind, caller.TokenId, api.Status, api.Message);
                return Error(api.Status == 401
                    ? "Phiên TourKit của kết nối này đã hết hạn — đăng nhập lại TourKit rồi kết nối lại."
                    : $"CRM trả lỗi khi thực hiện \"{tool.Title}\": {api.Message}");
            }
            log.LogError(real, "[mcp] action={Action} token={Kind}:{TokenId} lỗi bất ngờ", tool.Name, caller.Kind, caller.TokenId);
            return Error($"Không thực hiện được \"{tool.Title}\" do lỗi hệ thống — thử lại sau ít phút.");
        }
    }

    /// <summary>
    /// Lời báo của executor + dữ liệu kèm theo (thẻ đánh giá, điểm deal, danh sách thư). Danh sách thư chỉ giữ
    /// trường cần để trả lời (id, người gửi, tiêu đề, loại, tóm tắt) — thân thư đầy đủ vừa dài vừa lộ dữ liệu
    /// không cần thiết sang dịch vụ AI bên ngoài.
    /// </summary>
    internal static CallToolResult Format(ActionResult r)
    {
        JsonElement? data = null;
        if (r.Data?.Raw is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } raw)
            data = r.Data.Kind == "mail-list" ? CompactMails(raw) : raw;

        var text = r.Message;
        if (!string.IsNullOrWhiteSpace(r.Warning)) text += "\n\n⚠️ " + r.Warning;
        if (data is { } d) text += "\n\n" + JsonSerializer.Serialize(d, DataJson);
        text = McpResultFormatter.Cap(text);

        var result = new CallToolResult { Content = [new TextContentBlock { Text = text }] };
        result.StructuredContent = JsonSerializer.SerializeToElement(new { action = r.Action, message = r.Message, data });
        return result;
    }

    // Giữ nguyên dấu tiếng Việt trong phần dữ liệu (mặc định System.Text.Json thoát thành \uXXXX — mô hình đọc tốn token hơn).
    private static readonly JsonSerializerOptions DataJson = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    internal static JsonElement CompactMails(JsonElement raw)
    {
        if (raw.ValueKind != JsonValueKind.Array) return raw;
        string? S(JsonElement e, string k) => e.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
        var list = raw.EnumerateArray().Take(50).Select(m => new
        {
            id = S(m, "id"),
            from = m.TryGetProperty("from", out var f) && f.ValueKind == JsonValueKind.Object ? $"{S(f, "name")} <{S(f, "email")}>" : null,
            subject = S(m, "subject"),
            receivedAt = S(m, "receivedAt"),
            category = S(m, "category"),
            summary = S(m, "aiSummary"),
        });
        return JsonSerializer.SerializeToElement(list);
    }

    private static CallToolResult Error(string text) => new()
    {
        IsError = true,
        Content = [new TextContentBlock { Text = text }],
    };

    private sealed class ChatActionTool : McpServerTool
    {
        private readonly ActionTool _tool;
        private readonly Tool _protocol;

        public ChatActionTool(ActionTool tool)
        {
            _tool = tool;
            _protocol = new Tool
            {
                Name = tool.Name,
                Title = tool.Title,
                Description = McpActionSchemas.DescriptionFor(tool),
                InputSchema = McpActionSchemas.InputSchemaFor(tool),
                Annotations = new ToolAnnotations
                {
                    Title = tool.Title,
                    // Ghi/gửi ra ngoài → không phải chỉ đọc: máy khách tự hỏi người dùng trước khi chạy.
                    ReadOnlyHint = !tool.NeedsConfirm,
                    DestructiveHint = false,          // tạo mới / gửi đi, không xoá hay ghi đè gì
                    IdempotentHint = false,
                    OpenWorldHint = tool.Kind == ActionKind.Mail,   // thư đi ra ngoài công ty
                },
            };
        }

        public override Tool ProtocolTool => _protocol;

        public override IReadOnlyList<object> Metadata => [];

        public override ValueTask<CallToolResult> InvokeAsync(RequestContext<CallToolRequestParams> request, CancellationToken cancellationToken = default)
        {
            var sp = request.Services!;
            var caller = sp.GetService<IHttpContextAccessor>()?.HttpContext?.Items[McpAuthenticator.ItemKey] as McpCaller;
            var sessions = sp.GetRequiredService<TkSessionStore>();
            var exec = sp.GetRequiredService<ActionExecutor>();
            var resolver = sp.GetRequiredService<ActionResolver>();
            var log = sp.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(McpActionCatalog));
            JsonElement? args = request.Params?.Arguments is { Count: > 0 } a ? JsonSerializer.SerializeToElement(a) : null;

            var deps = new Deps(
                GetJwt: (c, ct) => sessions.GetValidJwtAsync(c.SessionId, ct),
                ResolveStaff: (jwt, name, ct) => resolver.ResolveStaffAsync(jwt, name, ct),
                Execute: (req, c, jwt, ct) => exec.ExecuteAsync(req, c.TenantId, jwt, c.Username, c.SessionId, ct),
                UtcNow: () => DateTime.UtcNow);
            return new ValueTask<CallToolResult>(ExecuteAsync(_tool, caller, args, deps, log, cancellationToken));
        }
    }
}
