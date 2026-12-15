using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ModelContextProtocol.Protocol;
using TourkitAiProxy.Domain.Chat;
using TourkitAiProxy.Domain.Mcp;
using TourkitAiProxy.Domain.Models;
using TourkitAiProxy.Infrastructure.TourKit;
using TourkitAiProxy.Services.Bootstrap;
using TourkitAiProxy.Services.Chat;
using TourkitAiProxy.Services.Mcp;
using Xunit;

namespace TourkitAiProxy.Tests.Mcp;

/// <summary>
/// Hành động trợ lý mở qua MCP (cờ <c>Features:McpActions</c>): danh mục theo cờ, schema đóng, ép tham số,
/// mã chống gửi trùng, đổi tên người phụ trách → id, và mọi lỗi thành kết quả <c>isError</c> tiếng Việt.
/// </summary>
public class McpActionCatalogTests
{
    private static readonly McpCaller Caller = new(7, "sid-bi-mat", "staging", "admin", McpCallerKind.OAuthGrant);

    private static IConfiguration Cfg(params (string K, string V)[] kv)
        => new ConfigurationBuilder().AddInMemoryCollection(kv.ToDictionary(x => x.K, x => (string?)x.V)).Build();

    private static ActionTool A(string name) => ActionTools.Find(name)!;

    private static JsonElement Args(string json) => JsonDocument.Parse(json).RootElement.Clone();

    private static string Text(CallToolResult r) => string.Concat(r.Content.OfType<TextContentBlock>().Select(b => b.Text));

    private static McpActionCatalog.Deps Deps(
        Func<ActionExecuteRequest, Task<ActionResult>>? exec = null,
        Func<string, Task<ResolveOutcome>>? staff = null,
        DateTime? now = null)
        => new(
            GetJwt: (_, _) => Task.FromResult("jwt"),
            ResolveStaff: (_, name, _) => staff?.Invoke(name) ?? Task.FromResult(new ResolveOutcome(null, null)),
            Execute: (req, _, _, _) => exec?.Invoke(req) ?? Task.FromResult(new ActionResult(req.Action, "ok")),
            UtcNow: () => now ?? new DateTime(2026, 12, 15, 9, 0, 0, DateTimeKind.Utc));

    private static Task<CallToolResult> Run(string tool, string? json, McpActionCatalog.Deps deps, McpCaller? caller = null)
        => McpActionCatalog.ExecuteAsync(A(tool), caller, json == null ? null : Args(json), deps, NullLogger.Instance, CancellationToken.None);

    // ─── Danh mục ───────────────────────────────────────────────────────────

    [Fact]
    public void Co_tat_thi_khong_mo_hanh_dong_nao()
    {
        Assert.Empty(McpActionCatalog.Create(Cfg()));
        Assert.Empty(McpActionCatalog.Create(Cfg(("Features:McpActions", "false"))));
    }

    [Fact]
    public void Co_bat_thi_mo_dung_bo_hanh_dong_TRAVAI_dang_mo()
    {
        var cfg = Cfg(("Features:McpActions", "true"));
        var tools = McpActionCatalog.Create(cfg);
        Assert.Equal(ActionTools.Enabled(cfg).Select(a => a.Name), tools.Select(t => t.ProtocolTool.Name));
        // prepare_meeting nằm sau cờ MeetingBrief — tắt bên TRAVAI thì MCP cũng không có.
        Assert.DoesNotContain(tools, t => t.ProtocolTool.Name == "prepare_meeting");

        var full = McpActionCatalog.Create(Cfg(("Features:McpActions", "true"), ("Features:MeetingBrief", "true")));
        Assert.Equal(ActionTools.All.Count, full.Count);
    }

    [Fact]
    public void Hanh_dong_ghi_hoac_gui_khong_khai_chi_doc_de_may_khach_hoi_xac_nhan()
    {
        var tools = McpActionCatalog.Create(Cfg(("Features:McpActions", "true"), ("Features:MeetingBrief", "true")));
        foreach (var t in tools)
        {
            var a = A(t.ProtocolTool.Name);
            Assert.Equal(!a.NeedsConfirm, t.ProtocolTool.Annotations!.ReadOnlyHint);
            Assert.False(t.ProtocolTool.Annotations.DestructiveHint);
            if (a.NeedsConfirm) Assert.Contains("BẮT BUỘC", t.ProtocolTool.Description);
            Assert.False(t.ProtocolTool.InputSchema.GetProperty("additionalProperties").GetBoolean());
        }
    }

    [Fact]
    public void Ten_hanh_dong_khong_trung_ten_tool_doc()
    {
        var doc = ChatTools.All.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(ActionTools.All, a => doc.Contains(a.Name));
    }

    [Fact]
    public void Moi_tham_so_hanh_dong_deu_co_kieu()
    {
        foreach (var a in ActionTools.All)
        foreach (var p in McpActionSchemas.ParamsOf(a))
            Assert.True(McpActionSchemas.ParamTypes.ContainsKey(p), $"{a.Name}.{p} chưa khai kiểu trong McpActionSchemas.ParamTypes");
    }

    [Fact]
    public void Tool_gui_thu_nhan_noi_dung_da_soan_dung_ten_executor_doc()
    {
        Assert.Equal(new[] { "mailId", "replyText" }, McpActionSchemas.ParamsOf(A("send_mail_reply")));
        Assert.Equal(new[] { "to", "subject", "text" }, McpActionSchemas.ParamsOf(A("compose_mail")));
        var req = McpActionSchemas.InputSchemaFor(A("compose_mail")).GetProperty("required").EnumerateArray().Select(x => x.GetString());
        Assert.Equal(new[] { "to", "subject", "text" }, req);
    }

    // ─── Ép tham số ─────────────────────────────────────────────────────────

    [Fact]
    public void Thieu_tham_so_bat_buoc_bao_loi_neu_ten()
    {
        var (p, err) = McpActionSchemas.Coerce(A("send_mail_reply"), Args("""{"mailId":"m1"}"""));
        Assert.Null(p);
        Assert.Contains("replyText", err);
    }

    [Fact]
    public void Tham_so_la_bi_tu_choi()
    {
        var (_, err) = McpActionSchemas.Coerce(A("review_customer"), Args("""{"customerName":"Lan","hack":1}"""));
        Assert.Contains("hack", err);
    }

    [Fact]
    public void So_gui_dang_chuoi_duoc_ep_va_chuoi_rong_bi_bo()
    {
        var (p, err) = McpActionSchemas.Coerce(A("create_appointment"),
            Args("""{"startTime":"2026-12-16T09:00","customerId":"15878","careDetail":"  ","reminderMinutes":30}"""));
        Assert.Null(err);
        Assert.Equal(15878, p!["customerId"]);
        Assert.Equal(30, p["reminderMinutes"]);
        Assert.False(p.ContainsKey("careDetail"));
        Assert.Equal(15878, ActionExecutor.Int(p, "customerId"));
        Assert.Equal("2026-12-16T09:00", ActionExecutor.Str(p, "startTime"));
    }

    [Fact]
    public void So_sai_kieu_bao_loi()
    {
        var (_, err) = McpActionSchemas.Coerce(A("score_deal"), Args("""{"dealId":"ba"}"""));
        Assert.Contains("dealId", err);
    }

    // ─── Mã chống gửi trùng ─────────────────────────────────────────────────

    [Fact]
    public void Ma_hanh_dong_on_dinh_trong_mot_phut_va_doi_khi_khac_phut_hoac_khac_tham_so()
    {
        var p1 = new Dictionary<string, object?> { ["to"] = "a@x.vn", ["text"] = "Chào" };
        var p2 = new Dictionary<string, object?> { ["text"] = "Chào", ["to"] = "a@x.vn" };
        var t = new DateTime(2026, 12, 15, 9, 0, 5, DateTimeKind.Utc);
        var id = McpActionSchemas.ActionId("OAuthGrant:7", "compose_mail", p1, t);
        Assert.Equal(id, McpActionSchemas.ActionId("OAuthGrant:7", "compose_mail", p2, t.AddSeconds(40)));
        Assert.NotEqual(id, McpActionSchemas.ActionId("OAuthGrant:7", "compose_mail", p1, t.AddMinutes(1)));
        Assert.NotEqual(id, McpActionSchemas.ActionId("ManualKey:7", "compose_mail", p1, t));
        Assert.NotEqual(id, McpActionSchemas.ActionId("OAuthGrant:7", "compose_mail",
            new Dictionary<string, object?> { ["to"] = "b@x.vn", ["text"] = "Chào" }, t));
    }

    [Fact]
    public async Task Goi_lai_cung_tham_so_trong_phut_dung_cung_ma()
    {
        var ids = new List<string>();
        var deps = Deps(exec: req => { ids.Add(req.ActionId); return Task.FromResult(new ActionResult(req.Action, "ok")); });
        await Run("compose_mail", """{"to":"a@x.vn","subject":"S","text":"T"}""", deps, Caller);
        await Run("compose_mail", """{"to":"a@x.vn","subject":"S","text":"T"}""", deps, Caller);
        Assert.Equal(2, ids.Count);
        Assert.Equal(ids[0], ids[1]);
    }

    // ─── Thực thi ───────────────────────────────────────────────────────────

    [Fact]
    public async Task Khong_co_nguoi_goi_thi_tu_choi()
    {
        var called = false;
        var r = await Run("check_mail", null, Deps(exec: req => { called = true; return Task.FromResult(new ActionResult(req.Action, "ok")); }));
        Assert.True(r.IsError);
        Assert.False(called);
    }

    [Fact]
    public async Task Ten_nguoi_phu_trach_lich_hen_doi_thanh_id_truoc_khi_chay()
    {
        ActionExecuteRequest? got = null;
        var r = await Run("create_appointment", """{"startTime":"2026-12-16T09:00","customerName":"Lan","staffName":"Hùng"}""",
            Deps(exec: req => { got = req; return Task.FromResult(new ActionResult(req.Action, "✅ Đã đưa vào hàng đợi")); },
                 staff: _ => Task.FromResult(new ResolveOutcome(42, "Nguyễn Văn Hùng"))), Caller);
        Assert.NotEqual(true, r.IsError);
        Assert.Equal("42", ActionExecutor.Str(got!.Params, "staffResolvedIds"));
        Assert.Equal("create_appointment", got.Action);
        Assert.StartsWith("mcp-", got.ActionId);
    }

    [Fact]
    public async Task Ten_nguoi_phu_trach_mo_ho_thi_khong_chay_va_liet_ke_lua_chon()
    {
        var called = false;
        var r = await Run("create_appointment", """{"startTime":"2026-12-16T09:00","customerName":"Lan","staffName":"Hùng"}""",
            Deps(exec: req => { called = true; return Task.FromResult(new ActionResult(req.Action, "ok")); },
                 staff: _ => Task.FromResult(new ResolveOutcome(null, null,
                     new List<ActionChoice> { new("1", "Nguyễn Văn Hùng"), new("2", "Trần Hùng") }))), Caller);
        Assert.True(r.IsError);
        Assert.False(called);
        Assert.Contains("Trần Hùng", Text(r));
    }

    [Fact]
    public async Task Tinh_nang_tat_thanh_loi_doc_duoc()
    {
        var r = await Run("review_customer", """{"customerName":"Lan"}""",
            Deps(exec: _ => throw new FeatureDisabledException("Tính năng 'Đánh giá khách hàng' hiện chưa mở.")), Caller);
        Assert.True(r.IsError);
        Assert.Contains("chưa mở", Text(r));
    }

    [Fact]
    public async Task Loi_CRM_va_loi_bat_ngo_khong_lo_chi_tiet()
    {
        var r1 = await Run("score_deal", """{"dealQuery":"Lan"}""",
            Deps(exec: _ => throw new TourKitApiException("Unauthorized", 401)), Caller);
        Assert.True(r1.IsError);
        Assert.Contains("đăng nhập lại", Text(r1));

        var r2 = await Run("score_deal", """{"dealQuery":"Lan"}""",
            Deps(exec: _ => throw new InvalidOperationException("sid-bi-mat jwt=abc")), Caller);
        Assert.True(r2.IsError);
        Assert.DoesNotContain("sid-bi-mat", Text(r2));
        Assert.DoesNotContain("jwt", Text(r2));
    }

    [Fact]
    public void Danh_sach_thu_chi_giu_truong_can_thiet_khong_kem_than_thu()
    {
        var mails = new[]
        {
            new MailItem("m1", new MailContact("Lan", "lan@x.vn"), "Hỏi tour Nhật", "THÂN THƯ BÍ MẬT", "2026-12-15T02:00:00Z",
                false, "hoi_dat_tour", "moi", "Khách hỏi giá tour Nhật", null),
        };
        var data = new ChatData("mail-list", "Mail mới", JsonSerializer.SerializeToElement(mails), new List<ChatStat>(), null);
        var r = McpActionCatalog.Format(new ActionResult("check_mail", "Có 1 mail mới", data));
        var text = Text(r);
        Assert.Contains("m1", text);
        Assert.Contains("lan@x.vn", text);
        Assert.Contains("Hỏi tour Nhật", text);
        Assert.DoesNotContain("THÂN THƯ BÍ MẬT", text);
        Assert.DoesNotContain("THÂN THƯ BÍ MẬT", r.StructuredContent!.Value.GetRawText());
    }

    [Fact]
    public void Chi_dan_may_chu_chi_noi_ve_hanh_dong_khi_bat()
    {
        var t = new DateTime(2026, 12, 15, 2, 0, 0, DateTimeKind.Utc);
        Assert.DoesNotContain("assign_task", McpServerInstructions.Build(t));
        var on = McpServerInstructions.Build(t, actionsOn: true);
        Assert.Contains("assign_task", on);
        Assert.Contains("đồng ý", on);
    }
}
