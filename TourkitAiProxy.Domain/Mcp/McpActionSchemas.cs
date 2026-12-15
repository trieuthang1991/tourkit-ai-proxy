using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using TourkitAiProxy.Domain.Chat;

namespace TourkitAiProxy.Domain.Mcp;

/// <summary>
/// Schema đầu vào + ép tham số cho các HÀNH ĐỘNG trợ lý (<see cref="ActionTool"/>) khi mở ra qua MCP —
/// song song <see cref="McpToolSchemas"/> (tool đọc).
///
/// <para><b>Khác trợ lý TRAVAI ở hai tool gửi thư.</b> Trong TRAVAI, <c>send_mail_reply</c>/<c>compose_mail</c>
/// có pha đề xuất: máy chủ tự soạn nội dung rồi người dùng bấm "Xác nhận". Qua MCP không có pha đó — chính
/// ChatGPT/Claude soạn thư cùng người dùng, nên tool nhận thẳng NỘI DUNG ĐÃ DUYỆT (<c>replyText</c>,
/// <c>text</c>) đúng như <c>ActionExecutor</c> đang đọc. Khai <c>instruction</c>/<c>brief</c> như bên trợ lý
/// thì executor không đọc tới và thư đi với nội dung rỗng.</para>
///
/// <para><b>Bảng kiểu là danh sách đóng</b>, giống tool đọc: thêm tham số vào <c>ActionTools</c> mà quên khai
/// ở đây thì test <c>Moi_tham_so_hanh_dong_deu_co_kieu</c> đỏ.</para>
/// </summary>
public static class McpActionSchemas
{
    /// <summary>Tham số MCP riêng cho tool gửi thư (xem ghi chú lớp). Tool khác dùng nguyên <see cref="ActionTool.Params"/>.</summary>
    private static readonly Dictionary<string, string[]> ParamOverride = new(StringComparer.OrdinalIgnoreCase)
    {
        ["send_mail_reply"] = new[] { "mailId", "replyText" },
        ["compose_mail"] = new[] { "to", "subject", "text" },
    };

    /// <summary>Tham số bắt buộc — chỉ những thứ thiếu là chắc chắn hỏng. Còn lại executor có mặc định.</summary>
    private static readonly Dictionary<string, string[]> RequiredOf = new(StringComparer.OrdinalIgnoreCase)
    {
        ["send_mail_reply"] = new[] { "mailId", "replyText" },
        ["compose_mail"] = new[] { "to", "subject", "text" },
        ["create_appointment"] = new[] { "startTime" },
    };

    public static readonly IReadOnlyDictionary<string, McpParamSpec> ParamTypes =
        new Dictionary<string, McpParamSpec>(StringComparer.OrdinalIgnoreCase)
        {
            // ── Số ──
            ["limit"] = new(McpParamType.Integer, "Số thư tối đa lấy về để kiểm (mặc định 100, tối đa 500)"),
            ["customerId"] = new(McpParamType.Integer, "Mã nội bộ của khách (số nguyên). Chỉ biết tên/SĐT/mã KH thì gửi customerName"),
            ["dealId"] = new(McpParamType.Integer, "Mã nội bộ của cơ hội bán hàng (số nguyên). Không biết thì gửi dealQuery"),
            ["bookingTicketId"] = new(McpParamType.Integer, "Mã cơ hội bán hàng để gắn kèm (nếu có)"),
            ["reminderMinutes"] = new(McpParamType.Integer, "Nhắc trước bao nhiêu phút (0 = không nhắc)"),
            ["typeSchedule"] = new(McpParamType.Integer, "Loại lịch: 0=Lịch hẹn (mặc định), 1=Lịch tour, 2=Nhắc thanh toán, 4=Hạn thanh toán"),
            // ── Có/không ──
            ["forceFresh"] = new(McpParamType.Boolean, "true = chấm lại từ đầu, bỏ qua bản đánh giá đã lưu"),
            // ── Chuỗi ──
            ["mailId"] = new(McpParamType.Text, "Mã thư cần trả lời — lấy từ trường 'id' trong kết quả check_mail"),
            ["replyText"] = new(McpParamType.Text, "Nội dung trả lời ĐẦY ĐỦ, đúng bản người dùng đã đọc và đồng ý gửi"),
            ["to"] = new(McpParamType.Text, "Địa chỉ email người nhận"),
            ["subject"] = new(McpParamType.Text, "Tiêu đề thư"),
            ["text"] = new(McpParamType.Text, "Nội dung thư ĐẦY ĐỦ, đúng bản người dùng đã đọc và đồng ý gửi"),
            ["customerName"] = new(McpParamType.Text, "Định danh khách đúng như người dùng nói: TÊN, SỐ ĐIỆN THOẠI hoặc MÃ KH — máy chủ tự tìm ra khách"),
            ["dealQuery"] = new(McpParamType.Text, "Cụm nhận diện cơ hội: tên khách, tiêu đề cơ hội hoặc mã đơn"),
            ["workflowName"] = new(McpParamType.Text, "Tên quy trình công việc (chỉ khi người dùng nêu)"),
            ["name"] = new(McpParamType.Text, "Tiêu đề ngắn của việc"),
            ["content"] = new(McpParamType.Text, "Nội dung chi tiết của việc"),
            ["staffNames"] = new(McpParamType.Text, "Tên nhân viên được giao, nhiều người thì cách nhau dấu phẩy"),
            ["prioritized"] = new(McpParamType.Text, "Mức ưu tiên: cao | tb | thap (mặc định tb)"),
            ["startDate"] = new(McpParamType.Text, "Bắt đầu, dạng yyyy-MM-ddTHH:mm theo giờ Việt Nam. Không nêu thì bỏ trống"),
            ["dueDate"] = new(McpParamType.Text, "Hạn hoàn thành, dạng yyyy-MM-ddTHH:mm theo giờ Việt Nam — giữ đúng giờ người dùng nói"),
            ["careTitle"] = new(McpParamType.Text, "Tiêu đề lịch hẹn, vd 'Tư vấn tour Nhật'"),
            ["careDetail"] = new(McpParamType.Text, "Ghi chú chi tiết cho lịch hẹn"),
            ["staffName"] = new(McpParamType.Text, "Tên nhân viên phụ trách lịch hẹn (bỏ trống = người tạo)"),
            ["startTime"] = new(McpParamType.Text, "Giờ bắt đầu, dạng yyyy-MM-ddTHH:mm theo giờ Việt Nam — giữ đúng giờ người dùng nói"),
            ["endTime"] = new(McpParamType.Text, "Giờ kết thúc, dạng yyyy-MM-ddTHH:mm giờ Việt Nam (bỏ trống = bắt đầu + 1 tiếng)"),
        };

    public static IReadOnlyList<string> ParamsOf(ActionTool tool)
        => ParamOverride.TryGetValue(tool.Name, out var p) ? p : tool.Params;

    public static IReadOnlyList<string> Required(ActionTool tool)
        => RequiredOf.TryGetValue(tool.Name, out var r) ? r : Array.Empty<string>();

    private static McpParamSpec SpecOf(string name)
        => ParamTypes.TryGetValue(name, out var s) ? s : new McpParamSpec(McpParamType.Text, name);

    /// <summary>
    /// Mô tả gửi cho mô hình. Hai tool gửi thư viết lại (xem ghi chú lớp). Tool có ghi/gửi ra ngoài
    /// (<see cref="ActionTool.NeedsConfirm"/>) thêm luật "tóm tắt và chờ người dùng đồng ý" — bên TRAVAI việc
    /// đó do thẻ xác nhận làm, ở đây không có thẻ nào nên phải nói thẳng với mô hình.
    /// </summary>
    public static string DescriptionFor(ActionTool tool)
    {
        var d = tool.Name.ToLowerInvariant() switch
        {
            "send_mail_reply" =>
                "GỬI thư trả lời cho một email khách gửi tới hộp thư của người dùng (gửi từ hộp thư Gmail của chính họ). " +
                "mailId lấy từ kết quả check_mail. Tự soạn replyText cùng người dùng; replyText là nội dung gửi đi nguyên văn.",
            "compose_mail" =>
                "GỬI một email MỚI từ hộp thư Gmail của người dùng tới người nhận bất kỳ. " +
                "Tự soạn subject + text cùng người dùng; text là nội dung gửi đi nguyên văn.",
            _ => tool.Description,
        };
        if (tool.NeedsConfirm)
            d += " BẮT BUỘC: trước khi gọi, trình bày cho người dùng đầy đủ những gì sẽ làm (người nhận/khách, thời gian, nội dung) " +
                 "và chỉ gọi khi họ đã đồng ý rõ ràng.";
        return d;
    }

    public static JsonElement InputSchemaFor(ActionTool tool)
    {
        var props = new JsonObject();
        foreach (var name in ParamsOf(tool))
        {
            var spec = SpecOf(name);
            var p = new JsonObject { ["description"] = spec.Description };
            p["type"] = spec.Type switch
            {
                McpParamType.Integer => "integer",
                McpParamType.Boolean => "boolean",
                _ => "string",
            };
            props[name] = p;
        }
        var schema = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = props,
            ["additionalProperties"] = false,
        };
        var req = Required(tool);
        if (req.Count > 0) schema["required"] = new JsonArray(req.Select(r => (JsonNode)r).ToArray());
        return JsonSerializer.SerializeToElement(schema);
    }

    /// <summary>
    /// Ép tham số máy khách gửi thành <c>Params</c> của <c>ActionExecuteRequest</c>. Trả <c>(Params, null)</c> khi
    /// được, <c>(null, câu lỗi)</c> khi không — câu lỗi nêu tên tham số để mô hình tự sửa và gọi lại.
    /// Giá trị trả ra là chuỗi / số / bool thô: <c>ActionExecutor.Str/Int</c> đọc được cả hai dạng.
    /// </summary>
    public static (Dictionary<string, object?>? Params, string? Error) Coerce(ActionTool tool, JsonElement? args)
    {
        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var allowed = ParamsOf(tool);
        if (args is { } a && a.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            if (a.ValueKind != JsonValueKind.Object)
                return (null, "Tham số phải là một đối tượng JSON dạng {\"tên\": giá trị}.");

            foreach (var p in a.EnumerateObject())
            {
                var name = allowed.FirstOrDefault(x => x.Equals(p.Name, StringComparison.OrdinalIgnoreCase));
                if (name == null)
                    return (null, $"Tool {tool.Name} không có tham số '{p.Name}'. Tham số hợp lệ: {string.Join(", ", allowed)}.");

                var v = p.Value;
                if (v.ValueKind == JsonValueKind.Null) continue;
                if (v.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(v.GetString())) continue;
                if (v.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                    return (null, $"Tham số '{name}' phải là một giá trị đơn, không phải danh sách hay đối tượng.");

                switch (SpecOf(name).Type)
                {
                    case McpParamType.Integer:
                    {
                        long n;
                        if (v.ValueKind == JsonValueKind.Number && v.TryGetInt64(out n)) { }
                        else if (v.ValueKind == JsonValueKind.String
                                 && long.TryParse(v.GetString()!.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) { }
                        else return (null, $"Tham số '{name}' phải là số nguyên, nhận được {v.GetRawText()}.");
                        if (n is < int.MinValue or > int.MaxValue)
                            return (null, $"Tham số '{name}' quá lớn.");
                        result[name] = (int)n;
                        break;
                    }
                    case McpParamType.Boolean:
                    {
                        bool b;
                        if (v.ValueKind is JsonValueKind.True or JsonValueKind.False) b = v.GetBoolean();
                        else if (v.ValueKind == JsonValueKind.String && bool.TryParse(v.GetString()!.Trim(), out var sb)) b = sb;
                        else return (null, $"Tham số '{name}' phải là true hoặc false, nhận được {v.GetRawText()}.");
                        result[name] = b ? "true" : "false";   // executor đọc bool qua chuỗi
                        break;
                    }
                    default:
                        result[name] = v.ValueKind switch
                        {
                            JsonValueKind.String => v.GetString()!.Trim(),
                            JsonValueKind.True => "true",
                            JsonValueKind.False => "false",
                            _ => v.GetRawText(),
                        };
                        break;
                }
            }
        }

        var missing = Required(tool).Where(r => !result.ContainsKey(r)).ToList();
        if (missing.Count > 0)
            return (null, $"Thiếu tham số bắt buộc: {string.Join(", ", missing)}.");
        return (result, null);
    }

    /// <summary>
    /// Mã hành động ỔN ĐỊNH trong một phút cho cùng (người gọi, hành động, tham số). Máy khách MCP gửi lại
    /// lời gọi khi mạng chập — <c>ActionExecutor</c> nhớ kết quả theo mã này, nên lần gửi lại trả kết quả cũ
    /// thay vì gửi thư / tạo việc lần hai. Sang phút khác thì là yêu cầu mới (người dùng chủ ý làm lại).
    /// </summary>
    public static string ActionId(string callerKey, string action, IReadOnlyDictionary<string, object?> prms, DateTime utcNow)
    {
        var sb = new StringBuilder();
        sb.Append(callerKey).Append('|').Append(action.ToLowerInvariant()).Append('|')
          .Append(utcNow.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture));
        foreach (var kv in prms.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
            sb.Append('|').Append(kv.Key.ToLowerInvariant()).Append('=').Append(Convert.ToString(kv.Value, CultureInfo.InvariantCulture));
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        return "mcp-" + Convert.ToHexString(hash, 0, 12).ToLowerInvariant();
    }
}
