// Endpoints/ChatInboxEndpoints.cs
using System.Text.Json;
using System.Text.Json.Nodes;
using TourkitAiProxy.Infrastructure.Cache;
using TourkitAiProxy.Infrastructure.Chat.Channels;
using TourkitAiProxy.Infrastructure.Chat.Inbox;
using TourkitAiProxy.Infrastructure.Crm;
using TourkitAiProxy.Services.Storage;
using TourkitAiProxy.Infrastructure.TourKit;
using TourkitAiProxy.Domain.Chat;
using TourkitAiProxy.Services.Chat.Channels;
using TourkitAiProxy.Services.Chat.Inbox;
using TourkitAiProxy.Services.TourKit;

namespace TourkitAiProxy.Endpoints;

/// <summary>
/// Hộp thư chat đa kênh.
///
/// <para>Hai nhóm đường dẫn KHÁC HẲN nhau về xác thực, cố ý tách rõ:</para>
/// <list type="bullet">
/// <item><b>Webhook</b> (<c>/api/v1/chat/webhook/…</c>) — <b>công khai</b>, vì kênh gọi tới chứ
/// không phải người dùng. Bảo vệ bằng CHỮ KÝ.</item>
/// <item><b>Hộp thư</b> (<c>/api/v1/chat/…</c>) — cần <c>X-Session-Id</c> như mọi trang trong app.</item>
/// </list>
/// </summary>
public static class ChatInboxEndpoints
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Mỗi lượt bấm "chia lại" xử lý tối đa bấy nhiêu hội thoại.
    ///
    /// <para>Có trần vì lượt chạy này gọi CSDL một lần cho MỖI hội thoại (cố ý — để dùng lại đúng
    /// câu lệnh nguyên tử của vòng quay thay vì chép luật chia ra một bản thứ hai). Một công ty
    /// vừa nối kênh có thể có hàng nghìn hội thoại cũ; không có trần thì một cú bấm giữ request
    /// hàng phút rồi hết giờ chờ giữa chừng, mà phần đã chia thì không hoàn tác được.</para>
    ///
    /// <para>Còn dư thì màn hình nói rõ và người dùng bấm tiếp — chậm hơn nhưng luôn kết thúc,
    /// và mỗi lượt đều thấy được kết quả.</para>
    /// </summary>
    private const int TranChiaLai = 200;

    /// <summary>
    /// Các tiền tố đường dẫn CHỈ thuộc hộp thư chat — <b>bản kiểm kê bề mặt API của cụm này</b>.
    ///
    /// <para>⚠️ <b>Từ 26/08/2026 danh sách này KHÔNG còn dùng để chặn.</b> Cờ <c>Features:Chat</c> nay
    /// chỉ ẩn mục menu, đường dẫn luôn được map (xem <c>EndpointRegistration.MapHopThuChat</c>).</para>
    ///
    /// <para><b>Vẫn giữ và vẫn có test canh cho đủ</b> vì hai lý do: nó là chỗ duy nhất liệt kê đủ
    /// bề mặt API của hộp thư chat, và nếu sau này làm cờ THEO TỪNG CÔNG TY thì cần đúng danh sách
    /// này. Thêm nhóm endpoint mới thì thêm một dòng ở đây.</para>
    ///
    /// <para><b>Vì sao không gộp thành tiền tố <c>/api/v1/chat</c> trần:</b> <c>POST /api/v1/chat</c>
    /// và <c>/api/v1/chat/stream</c> là <b>Trợ lý số liệu</b> — tính năng KHÁC. Gộp là kể nhầm nó
    /// vào cụm chat, và bất cứ ai dùng lại danh sách này để chặn sẽ giết một tính năng đang chạy.</para>
    /// </summary>
    public static readonly string[] OwnedPaths =
    {
        "/api/v1/chat/conversations",
        "/api/v1/chat/channels",
        "/api/v1/chat/messages",
        "/api/v1/chat/avatars",
        "/api/v1/chat/bot-settings",
        "/api/v1/chat/quick-replies",
        "/api/v1/chat/assign-settings",
        // Người trực tự tắt/bật lượt nhận việc của chính mình. Đường RIÊNG chứ không nằm dưới
        // /assign-settings: kia là cấu hình của quản trị cho cả công ty, đây là công tắc cá nhân
        // và ai trong đội trực cũng bấm được.
        "/api/v1/chat/away",
        // Danh mục nhãn của công ty. KHÁC /conversations/{id}/tags — đường kia gắn/gỡ nhãn cho
        // MỘT khách, đường này quản lý bộ nhãn dùng chung.
        "/api/v1/chat/tags",
        "/api/v1/chat/events",
        "/api/v1/chat/oauth",
        "/api/v1/chat/webhook",
        // Trang tra tiến độ xoá dữ liệu — CÔNG KHAI, khách hàng cuối mở, không đăng nhập.
        "/api/v1/chat/data-deletion",
        "/api/v1/chat/media",
    };

    public static IEndpointRouteBuilder MapChatInboxEndpoints(this IEndpointRouteBuilder routes)
    {
        MapWebhook(routes);
        MapInbox(routes);
        return routes;
    }

    // ── Webhook ─────────────────────────────────────────────────────────────

    /// Tên kênh trên đường dẫn → enum. Một nguồn cho cả ba kênh, thêm kênh chỉ thêm 1 dòng.
    private static readonly Dictionary<string, ChatChannel> ChannelByPath = new(StringComparer.OrdinalIgnoreCase)
    {
        ["zalo"] = ChatChannel.Zalo,
        ["messenger"] = ChatChannel.Messenger,
        ["telegram"] = ChatChannel.Telegram,
        ["instagram"] = ChatChannel.Instagram,
        ["whatsapp"] = ChatChannel.WhatsApp,
        ["tiktok"] = ChatChannel.TikTok,
        ["pancake"] = ChatChannel.Pancake,
    };

    private static void MapWebhook(IEndpointRouteBuilder routes)
    {
        // Tenant nằm trên ĐƯỜNG DẪN vì webhook không có phiên đăng nhập: mỗi công ty khai một URL
        // riêng ở trang quản trị của kênh. Không nhận tenant từ thân request — thân do người ngoài
        // gửi, tin vào đó là ai cũng ghi được tin vào hộp thư công ty khác.
        //
        // MỘT đường dẫn cho MỌI kênh. Viết riêng từng kênh thì phần chung (đọc thân thô, kiểm chữ
        // ký, trả 200 ngay, xử lý nền) bị chép ba lần và sớm muộn lệch nhau.
        // MỘT hàm xử lý cho mọi kênh, có hay không có mã tài khoản trên URL.
        //
        // Telegram BẮT BUỘC dạng .../{tenantId}/{accountId} vì thân tin không nói bot nào (xem
        // TelegramChatAdapter). Zalo/Messenger dùng dạng .../{tenantId} — nhiều OA/Trang chung một
        // đường, adapter tự soát ra tài khoản từ app_id/pageId trong thân tin.
        async Task<IResult> XuLy(string kenh, string tenantId, string? accountId, HttpContext ctx,
            ChatInboundService svc, ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin,
            ILoggerFactory lf, CancellationToken ct)
        {
            var log = lf.CreateLogger("chat.webhook");
            if (!ChannelByPath.TryGetValue(kenh, out var loaiKenh)) return Results.NotFound();
            var adapter = svc.Adapter(loaiKenh);
            if (adapter is null) return Results.NotFound();

            // Đọc THÂN THÔ: chữ ký ký trên đúng chuỗi này, parse rồi dựng lại là chữ ký hỏng.
            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var taiKhoan = await adapter.VerifyAsync(tenantId, accountId, raw, ctx.Request.Headers, ct);
            if (taiKhoan is null)
            {
                log.LogWarning("[chat/webhook] chữ ký sai hoặc chưa khai tài khoản, kênh={K} tenant={T}",
                    kenh, tenantId);
                return Results.Unauthorized();
            }

            // Vẫn bóc MỘT lần ở đây, nhưng CHỈ để lấy id sự kiện làm khoá chống trùng — chống trùng
            // phải xảy ra lúc GHI, không thì kênh gửi lại sẽ tạo hai dòng và bot trả lời hai lần.
            var sk = adapter.Parse(raw);
            if (sk.Count == 0) return Results.Ok();
            var maSuKien = sk[0].ExternalMsgId;

            // Chỉ GHI thân thô rồi trả 200. XỬ LÝ là việc của ChatInboundWorker: đã trả 200 thì kênh
            // không gửi lại nữa, nên việc còn dở KHÔNG được nằm trong bộ nhớ — recycle/deploy/crash
            // lúc đó là mất hẳn tin của khách mà không dấu vết.
            var id = await repo.EnqueueInboundAsync(tenantId, loaiKenh, taiKhoan, maSuKien, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            if (id is null)
                log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, kênh={K} tenant={T} sk={S}",
                    kenh, tenantId, maSuKien);

            return Results.Ok();
        }

        // Đường DÙNG CHUNG cho Zalo: KHÔNG mang tên công ty. Khai một lần trong ứng dụng Zalo của
        // TourKit, mọi khách hàng dùng chung — khách không phải chạm vào cổng developer.
        //
        // Không mang tenant thì lấy đâu ra? Từ id OA trong thân tin, tra ngược ra công ty đã nối
        // OA đó. Vẫn kiểm chữ ký sau khi tra: id OA không phải bí mật, tra được không có nghĩa là
        // tin thật.
        //
        // ⚠️ LUÔN TRẢ 200, kể cả khi từ chối. Zalo nói thẳng: "Webhook của bạn chỉ được thiết lập
        // khi trả về http code 200 OK" — họ gọi thử URL lúc lưu bằng một gói tin RỖNG, không chữ
        // ký, không id OA. Trả 401 ở đó là không bao giờ lưu được URL, tức là cả tính năng chết.
        //
        // Trả 200 KHÔNG nới lỏng gì: từ chối vẫn là KHÔNG GHI GÌ vào hộp thư. Thực ra còn kín hơn
        // một chút — 401/200 khác nhau là một cái máy đoán, cho người ngoài dò xem id OA nào đã có
        // trong hệ thống.
        //
        // Cái giá: hỏng thì hỏng IM LẶNG. Chữ ký sai vì khai nhầm khoá cũng trả 200 y như tin rác,
        // và Zalo coi như đã giao xong. Nên mọi lượt từ chối đều ghi log mức WARNING kèm lý do —
        // đó là chỗ DUY NHẤT nhìn ra "tin có tới mà không vào hộp thư".
        routes.MapPost("/api/v1/chat/webhook/zalo", async (HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.Zalo) is not Services.Chat.Channels.ZaloChatAdapter zalo)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await zalo.ResolveSharedWebhookAsync(raw, ctx.Request.Headers, ct);
            if (ai is null)
            {
                // Gói rỗng = Zalo đang gọi thử lúc lưu URL. Có id OA mà vẫn trượt = khai nhầm khoá
                // hoặc OA chưa ai nối — phân biệt hai ca này trong log, không thì đọc log không
                // biết đang gặp cái nào.
                var oa = Services.Chat.Channels.ZaloChatAdapter.OaIdOfEvent(raw);
                if (oa is null)
                    log.LogInformation("[chat/webhook] zalo: gói không có id OA (nhiều khả năng là "
                        + "lượt gọi thử lúc lưu URL) — trả 200, không ghi gì");
                else
                    log.LogWarning("[chat/webhook] zalo: TỪ CHỐI tin của OA {Oa} — chữ ký sai hoặc "
                        + "chưa công ty nào nối OA này. Tin KHÔNG vào hộp thư.", oa);
                return Results.Ok();
            }

            var sk = zalo.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.Zalo,
                ai.Value.AccountId, sk[0].ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            if (id is null)
                log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, zalo tenant={T} sk={S}",
                    ai.Value.TenantId, sk[0].ExternalMsgId);
            return Results.Ok();
        });

        // Zalo có thể gọi thử bằng GET thay vì POST tuỳ lúc. Không có đường GET thì máy chủ trả 405
        // và lượt kiểm cũng trượt — thêm một dòng còn hơn ngồi đoán vì sao không lưu được.
        routes.MapGet("/api/v1/chat/webhook/zalo", () => Results.Ok());

        // ── Pancake: MỘT đường cho mọi trang, đoạn bí mật nằm trên URL ────────────
        //
        // Pancake KHÔNG ký nội dung (đã tra đặc tả webhook của họ: không chữ ký, không khoá, không
        // header xác thực nào). Nên chặn bằng hai lớp: đoạn bí mật trên đường dẫn + đối chiếu
        // page_id trong gói tin với trang đã khai. Thiếu lớp nào cũng mở cửa cho người ngoài bơm
        // tin giả vào hộp thư của khách.
        //
        // ⚠️ Phải trả 200 THẬT NHANH: Pancake tự ngắt webhook khi trong 30 phút tỉ lệ lỗi vượt 80%
        // hoặc có từ 300 lượt hỏng, và ngắt rồi thì phải vào Pancake bật lại TAY. Vì vậy ở đây chỉ
        // ghi hàng đợi rồi trả về — mọi việc nặng để worker làm.
        routes.MapPost("/api/v1/chat/webhook/pancake/{secret}", async (string secret, HttpContext ctx,
            ChatInboundService svc, ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin,
            ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.Pancake) is not Services.Chat.Channels.PancakeChatAdapter pc)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await pc.ResolveSharedWebhookAsync(raw, secret, ct);
            if (ai is null)
            {
                // Tách ba ca trong log, vì cách chữa khác hẳn nhau: Pancake gọi thử lúc lưu URL /
                // trang chưa ai nối / đoạn bí mật sai. Gộp một dòng thì đọc log không biết đang
                // gặp cái nào.
                var page = Services.Chat.Channels.PancakeChatAdapter.PageIdOfEvent(raw);
                if (page is null)
                    log.LogInformation("[chat/webhook] pancake: gói không có page_id (nhiều khả năng "
                        + "là lượt gọi thử lúc lưu URL) — trả 200, không ghi gì");
                else
                    log.LogWarning("[chat/webhook] pancake: TỪ CHỐI tin của trang {Page} — đoạn bí mật "
                        + "sai hoặc chưa công ty nào nối trang này. Tin KHÔNG vào hộp thư.", page);
                return Results.Ok();
            }

            var sk = pc.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.Pancake,
                ai.Value.AccountId, sk[0].ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            else
                log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, pancake tenant={T} sk={S}",
                    ai.Value.TenantId, sk[0].ExternalMsgId);
            return Results.Ok();
        });

        // Pancake kiểm địa chỉ bằng một lượt gọi lúc lưu URL — có lúc là GET. Thiếu đường này thì
        // máy chủ trả 405 và họ báo "URL không hợp lệ" dù phần nhận tin đã đúng.
        routes.MapGet("/api/v1/chat/webhook/pancake/{secret}", (string secret) => Results.Ok());

        // Đường DÙNG CHUNG cho Messenger — cùng lý do với Zalo: ứng dụng Facebook là của TourKit,
        // khai một lần, mọi khách hàng dùng chung nên URL không mang tên công ty được.
        //
        // Thực ra Meta BẮT BUỘC như vậy: webhook đăng ký theo ỨNG DỤNG, một địa chỉ duy nhất cho
        // mọi Trang. Tra ngược ra công ty bằng id Trang ở entry[].id, rồi vẫn kiểm chữ ký.
        //
        // ⚠️ Cũng LUÔN TRẢ 200 như Zalo, và vì lý do nặng hơn: Meta tự động NGỪNG gửi webhook cho
        // ứng dụng nào trả lỗi liên tục. Trả 401 cho tin rác là tự tay tắt kênh của mọi khách hàng.
        // ── Meta Data Deletion Callback ─────────────────────────────────────
        //
        // Meta gọi đường này khi một người GỠ ứng dụng khỏi tài khoản Facebook của họ và yêu cầu
        // xoá dữ liệu. Bắt buộc phải có trước khi ứng dụng lên Live diện Tech Provider — thiếu là
        // một trong những lý do bị trả hồ sơ hay gặp nhất.
        //
        // ⚠️ Đường này CÔNG KHAI, ai cũng POST vào được. Thứ DUY NHẤT chứng minh yêu cầu đến từ
        // Meta là chữ ký trong signed_request. Bỏ qua bước kiểm đó là dựng sẵn một cửa cho người
        // ngoài xoá dữ liệu khách hàng của mọi công ty.
        //
        // Meta đòi trả về đúng hình dạng { url, confirmation_code } — sai là họ báo lỗi cấu hình
        // mà không nói vì sao.
        routes.MapPost("/api/v1/chat/webhook/meta/data-deletion",
            async (HttpContext ctx, ChatRepository repo, IConfiguration cfg,
                   ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (!repo.Configured) return NotConfigured();

            var form = await ctx.Request.ReadFormAsync(ct);
            var goi = MetaSignedRequest.Parse(form["signed_request"], cfg["Chat:Messenger:AppSecret"]);
            if (goi is null)
            {
                log.LogWarning("[chat/xoa-du-lieu] signed_request không hợp lệ — từ chối");
                return Results.BadRequest(new { error = "signed_request không hợp lệ" });
            }

            // Xoá cho CẢ Messenger lẫn Instagram: hai kênh dùng chung một ứng dụng Meta, và mã
            // người dùng Meta gửi sang không nói rõ của kênh nào. Xoá thiếu một kênh là lời hứa
            // "đã xoá" thành lời nói dối.
            var tong = new ChatRepository.KetQuaXoa(0, 0);
            foreach (var kenh in new[] { ChatChannel.Messenger, ChatChannel.Instagram })
            {
                var kq = await repo.DeleteContactDataAsync(kenh, goi.UserId, ct);
                tong = new(tong.SoHoiThoai + kq.SoHoiThoai, tong.SoTin + kq.SoTin);
            }

            var ma = MetaSignedRequest.NewConfirmationCode();
            await repo.RecordDeletionAsync(ma, ChatChannel.Messenger, goi.UserId, tong, ct);
            log.LogInformation("[chat/xoa-du-lieu] xong {Ma}: {H} hội thoại, {T} tin",
                ma, tong.SoHoiThoai, tong.SoTin);

            var goc = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
            return Results.Json(new
            {
                url = $"{goc}/api/v1/chat/data-deletion/{ma}",
                confirmation_code = ma,
            }, Web);
        });

        // Trang tra tiến độ — CÔNG KHAI, không đăng nhập: người tra là khách hàng cuối, họ không
        // có tài khoản trong hệ. Trả HTML chứ không JSON vì Meta mở nó trong trình duyệt.
        routes.MapGet("/api/v1/chat/data-deletion/{code}",
            async (string code, ChatRepository repo, CancellationToken ct) =>
        {
            if (!repo.Configured) return NotConfigured();
            var yc = await repo.GetDeletionAsync(code, ct);

            var than = yc is null
                ? "<h2>Không tìm thấy yêu cầu</h2><p>Mã tra cứu không đúng hoặc đã quá hạn lưu.</p>"
                : yc.DoneUtc is null
                    ? "<h2>Đang xử lý</h2><p>Yêu cầu đã nhận, đang chờ xoá.</p>"
                    : $"<h2 style=\"color:#16A34A\">Đã xoá xong</h2>"
                      + $"<p>Hoàn tất lúc {yc.DoneUtc:yyyy-MM-dd HH:mm} UTC.</p>"
                      + $"<p>Đã xoá {yc.SoHoiThoai} hội thoại và {yc.SoTin} tin nhắn, cùng tên, "
                      + "ảnh đại diện, nhãn và ghi chú liên quan.</p>";

            return Results.Content($"""
                <!doctype html><html lang="vi"><head><meta charset="utf-8">
                <meta name="viewport" content="width=device-width,initial-scale=1">
                <title>Tra cứu yêu cầu xoá dữ liệu</title></head>
                <body style="font-family:system-ui,sans-serif;max-width:640px;margin:0 auto;padding:40px 20px;line-height:1.7">
                {than}
                <p style="color:#64748B;font-size:14px">Mã tra cứu: <code>{System.Net.WebUtility.HtmlEncode(code)}</code></p>
                <p style="color:#64748B;font-size:14px">Cần hỗ trợ thêm: <a href="mailto:hotro@tourkit.vn">hotro@tourkit.vn</a></p>
                </body></html>
                """, "text/html; charset=utf-8");
        });

        routes.MapPost("/api/v1/chat/webhook/messenger", async (HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.Messenger) is not Services.Chat.Channels.MessengerChatAdapter fb)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await fb.ResolveSharedWebhookAsync(raw, ctx.Request.Headers, ct);
            if (ai is null)
            {
                var trang = Services.Chat.Channels.MessengerChatAdapter.PageIdOfEvent(raw);
                if (trang is null)
                    log.LogInformation("[chat/webhook] messenger: gói không có id Trang — trả 200, không ghi gì");
                else
                    log.LogWarning("[chat/webhook] messenger: TỪ CHỐI tin của Trang {P} — chữ ký sai "
                        + "hoặc chưa công ty nào nối Trang này. Tin KHÔNG vào hộp thư.", trang);
                return Results.Ok();
            }

            var sk = fb.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.Messenger,
                ai.Value.AccountId, sk[0].ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            if (id is null)
                log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, messenger tenant={T} sk={S}",
                    ai.Value.TenantId, sk[0].ExternalMsgId);
            return Results.Ok();
        });

        // Meta xác minh địa chỉ bằng một lượt GET kèm hub.challenge. Ở đường dùng chung không có
        // tên công ty nên chỉ đối chiếu được với verify token CẤP NỀN TẢNG.
        routes.MapGet("/api/v1/chat/webhook/messenger", async (HttpContext ctx,
            Services.Chat.Channels.MessengerChatAdapter adapter, CancellationToken ct) =>
        {
            var q = ctx.Request.Query;
            var challenge = await adapter.VerifySubscriptionAsync("", q["hub.mode"], q["hub.verify_token"],
                q["hub.challenge"], ct);
            // Trả chuỗi THÔ, không bọc JSON — Meta so khớp nguyên văn.
            // KHÔNG dùng Results.Forbid(): ứng dụng không đăng ký dịch vụ xác thực nào nên nó ném
            // InvalidOperationException, và Meta nhận về 500 thay vì 403 — báo lỗi sai chỗ, mất công
            // đi tìm ở đầu Meta trong khi lỗi nằm ở đây.
            return challenge is null ? Results.StatusCode(403) : Results.Text(challenge);
        });

        // ── Instagram: đường DÙNG CHUNG ──────────────────────────────────────
        //
        // Instagram đi qua CHÍNH ứng dụng Meta của Messenger, nhưng Meta khai địa chỉ webhook
        // RIÊNG cho từng "đối tượng" (page · instagram) — nên phải có đường riêng ở đây, dù cùng
        // một ứng dụng. Gộp vào đường của Messenger là Instagram không có chỗ để gửi tới.
        //
        // ⚠️ LUÔN TRẢ 200, cùng lý do với Messenger và nặng hơn: ứng dụng dùng chung, trả lỗi
        // liên tục là Meta tự ngừng gửi cho MỌI khách hàng cùng lúc. Từ chối = không ghi gì, và
        // mỗi lượt từ chối ghi log WARNING — đó là chỗ duy nhất nhìn ra "tin có tới mà không vào
        // hộp thư".
        routes.MapPost("/api/v1/chat/webhook/instagram", async (HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf,
            CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.Instagram) is not Services.Chat.Channels.InstagramChatAdapter ig)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await ig.ResolveSharedWebhookAsync(raw, ctx.Request.Headers, ct);
            if (ai is null)
            {
                log.LogWarning("[chat/webhook] instagram: TỪ CHỐI tin của tài khoản {Ig} — chữ ký sai "
                    + "hoặc chưa công ty nào nối. Tin KHÔNG vào hộp thư.",
                    Services.Chat.Channels.InstagramChatAdapter.AccountIdOfEvent(raw));
                return Results.Ok();
            }

            var sk = ig.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.Instagram,
                ai.Value.AccountId, sk[0].ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            else log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, instagram tenant={T} sk={S}",
                ai.Value.TenantId, sk[0].ExternalMsgId);
            return Results.Ok();
        });

        // Meta xác minh địa chỉ bằng một lượt GET kèm hub.challenge — dùng lại verify token cấp
        // nền tảng của Messenger, vì Instagram nằm trong CHÍNH ứng dụng đó.
        routes.MapGet("/api/v1/chat/webhook/instagram", async (HttpContext ctx,
            Services.Chat.Channels.MessengerChatAdapter adapter, CancellationToken ct) =>
        {
            var q = ctx.Request.Query;
            var challenge = await adapter.VerifySubscriptionAsync("", q["hub.mode"], q["hub.verify_token"],
                q["hub.challenge"], ct);
            return challenge is null ? Results.StatusCode(403) : Results.Text(challenge);
        });

        // ── WhatsApp: đường DÙNG CHUNG ───────────────────────────────────────
        //
        // Cùng lý do với Messenger/Instagram: webhook đăng ký theo ỨNG DỤNG. Định tuyến bằng
        // phone_number_id trong thân tin. LUÔN trả 200 kể cả khi từ chối.
        routes.MapPost("/api/v1/chat/webhook/whatsapp", async (HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf,
            CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.WhatsApp) is not Services.Chat.Channels.WhatsAppChatAdapter wa)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await wa.ResolveSharedWebhookAsync(raw, ctx.Request.Headers, ct);
            if (ai is null)
            {
                var soId = Services.Chat.Channels.WhatsAppChatAdapter.PhoneNumberIdOfEvent(raw);
                log.LogWarning("[chat/webhook] whatsapp: TỪ CHỐI tin của số {So} — chữ ký sai hoặc "
                    + "chưa công ty nào nối. Tin KHÔNG vào hộp thư.", soId);
                return Results.Ok();
            }

            var sk = wa.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.WhatsApp,
                ai.Value.AccountId, sk[0].ExternalMsgId ?? sk[0].Watermark?.ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            else log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, whatsapp tenant={T}",
                ai.Value.TenantId);
            return Results.Ok();
        });

        // Meta xác minh địa chỉ bằng hub.challenge — dùng chung verify token cấp nền tảng.
        routes.MapGet("/api/v1/chat/webhook/whatsapp", async (HttpContext ctx,
            Services.Chat.Channels.MessengerChatAdapter adapter, CancellationToken ct) =>
        {
            var q = ctx.Request.Query;
            var challenge = await adapter.VerifySubscriptionAsync("", q["hub.mode"], q["hub.verify_token"],
                q["hub.challenge"], ct);
            return challenge is null ? Results.StatusCode(403) : Results.Text(challenge);
        });

        // ── TikTok: đường DÙNG CHUNG ─────────────────────────────────────────
        //
        // Định tuyến bằng user_openid trong thân tin. ⚠️ Chữ ký TikTok CÓ HẠN 5 GIÂY, nên đường
        // này phải nhẹ: đọc thân, tra công ty, kiểm chữ ký, ghi hàng đợi, trả 200.
        routes.MapPost("/api/v1/chat/webhook/tiktok", async (HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf,
            CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.webhook");
            if (svc.Adapter(ChatChannel.TikTok) is not Services.Chat.Channels.TikTokChatAdapter tt)
                return Results.NotFound();

            ctx.Request.EnableBuffering();
            using var reader = new StreamReader(ctx.Request.Body, leaveOpen: true);
            var raw = await reader.ReadToEndAsync(ct);
            ctx.Request.Body.Position = 0;

            var ai = await tt.ResolveSharedWebhookAsync(raw, ctx.Request.Headers, ct);
            if (ai is null)
            {
                var openId = Services.Chat.Channels.TikTokChatAdapter.OpenIdOfEvent(raw);
                log.LogWarning("[chat/webhook] tiktok: TỪ CHỐI tin của {Ig} — chữ ký sai, quá hạn 5 giây, "
                    + "hoặc chưa công ty nào nối. Tin KHÔNG vào hộp thư.", openId);
                return Results.Ok();
            }

            var sk = tt.Parse(raw);
            if (sk.Count == 0) return Results.Ok();

            var id = await repo.EnqueueInboundAsync(ai.Value.TenantId, ChatChannel.TikTok,
                ai.Value.AccountId, sk[0].ExternalMsgId, raw, ct);
            if (id is not null) tin.Signal(Services.Chat.Inbox.ChatLane.In);
            else log.LogInformation("[chat/webhook] bỏ qua bản gửi lại, tiktok tenant={T}",
                ai.Value.TenantId);
            return Results.Ok();
        });

        // Đường CŨ, mang tên công ty: giữ nguyên cho các OA đã khai theo ứng dụng riêng. Bỏ đi là
        // webhook đang chạy của họ chết ngay lúc deploy.
        routes.MapPost("/api/v1/chat/webhook/{channel}/{tenantId}", (
            string channel, string tenantId, HttpContext ctx, ChatInboundService svc, ChatRepository repo,
            Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf, CancellationToken ct)
            => XuLy(channel, tenantId, null, ctx, svc, repo, tin, lf, ct));

        routes.MapPost("/api/v1/chat/webhook/{channel}/{tenantId}/{accountId}", (
            string channel, string tenantId, string accountId, HttpContext ctx, ChatInboundService svc,
            ChatRepository repo, Services.Chat.Inbox.ChatWorkSignal tin, ILoggerFactory lf, CancellationToken ct)
            => XuLy(channel, tenantId, accountId, ctx, svc, repo, tin, lf, ct));

        // Meta xác minh địa chỉ webhook bằng một lượt GET riêng trước khi bắt đầu gửi tin. Thiếu
        // đường này thì không đăng ký được webhook Messenger, dù phần nhận tin đã đúng hết.
        routes.MapGet("/api/v1/chat/webhook/messenger/{tenantId}", async (
            string tenantId, HttpContext ctx, MessengerChatAdapter adapter, CancellationToken ct) =>
        {
            var q = ctx.Request.Query;
            var challenge = await adapter.VerifySubscriptionAsync(tenantId,
                q["hub.mode"], q["hub.verify_token"], q["hub.challenge"], ct);
            // Trả chuỗi THÔ, không bọc JSON — Meta so khớp nguyên văn.
            // KHÔNG dùng Results.Forbid(): ứng dụng không đăng ký dịch vụ xác thực nào nên nó ném
            // InvalidOperationException, và Meta nhận về 500 thay vì 403 — báo lỗi sai chỗ, mất công
            // đi tìm ở đầu Meta trong khi lỗi nằm ở đây.
            return challenge is null ? Results.StatusCode(403) : Results.Text(challenge);
        });
    }

    // ── Hộp thư ─────────────────────────────────────────────────────────────

    private static void MapInbox(IEndpointRouteBuilder routes)
    {
        // Gác CẢ NHÓM: đủ MỘT trong hai quyền chat của CRM là vào được. Gắn ở nhóm chứ không
        // rải vào từng handler — nhóm này đã hơn ba mươi đường, thêm đường mới mà quên kiểm là
        // thủng, và cái thủng đó KHÔNG có triệu chứng: nó chạy đúng, chỉ là chạy cho người không
        // được phép. Cùng lý lẽ đã áp cho cụm Visa và Khách hàng.
        //
        // ⚠️ Webhook nằm trong nhóm này (/api/v1/chat/webhook/…) và KHÔNG có phiên đăng nhập —
        // bộ lọc cố ý cho request không phiên đi qua để handler tự trả lời, nên kênh vẫn gọi vào
        // được như cũ. Đừng "sửa cho chặt hơn" bằng cách chặn luôn request không phiên.
        var g = routes.MapGroup("/api/v1/chat")
                      .AddEndpointFilter(new RequirePermissionFilter(
                          "xem hộp thư chat",
                          TkPermissionCodes.ChatXemTatCa, TkPermissionCodes.ChatXem));

        // ── Cấu hình phân công ───────────────────────────────────────────────
        // ĐỌC thì ai cũng được: giao diện cần biết chế độ và đội trực để dựng ô chọn người phụ
        // trách, mà giấu hai thứ đó đi không bảo vệ gì cả. GHI mới cần quyền Cấu hình hệ thống.
        g.MapGet("/assign-settings", async (HttpContext ctx, TkSessionStore sessions,
            ChatAssignRepository assign, TourKitApiClient api, RedisStore redis,
            ChatAgentPermissions agents, ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.assign-settings");
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!assign.Configured) return NotConfigured();

            var ch = await assign.LayCauHinhAsync(a.TenantId, ct);
            // Hoisted: cần mã của chính người xem TRƯỚC để tính "tôi có đang tạm nghỉ không".
            var maToi = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            var dangNghi = ch?.PausedIds ?? Array.Empty<int>();

            // Danh sách nhân viên ERP (đệm Redis 2 tiếng) — dùng chung với chat nội bộ, xem ChatStaffDirectory.
            var (nhanVien, soDongErpTra) = await ChatStaffDirectory.ListAsync(sessions, api, redis,
                a.TenantId, a.SessionId, log, ct);

            // CHỈ người có quyền chat mới hiện trong ô chọn người phụ trách và ô chọn đội trực
            // (12/10/2026). Lọc SAU khi đọc đệm 2 tiếng: đệm giữ danh sách người bán thô, còn quyền
            // có nhịp riêng 10 phút — gộp hai thứ vào một đệm là rút quyền xong 2 tiếng sau mới ăn.
            // Không biết ai có quyền (null) thì giữ nguyên danh sách như trước.
            var chatAgentIds = await ChatAgentsAsync(agents, sessions, a.TenantId, a.SessionId, ct);
            // Danh sách ĐẦY ĐỦ, giữ lại trước khi lọc: hộp thư còn dùng nó để TRA TÊN (người đang
            // phụ trách từ trước, nhật ký) và để chọn NGƯỜI BÁN khi tạo cơ hội — hai việc không dính
            // gì tới quyền chat. Lọc chung một ô là người cũ hiện "#mã", ô người bán mất người.
            var allStaff = nhanVien;
            // Người trong đội trực mà đã bị rút quyền chat — kèm TÊN (lấy từ danh sách CHƯA lọc),
            // vì ô staffs sau lọc không còn họ và thẻ trên màn cấu hình sẽ chỉ hiện "#mã".
            var membersNoPermission = new List<object>();
            if (chatAgentIds is not null)
            {
                var currentMembers = ch?.MemberIds ?? Array.Empty<int>();
                membersNoPermission = currentMembers.Where(x => !chatAgentIds.Contains(x))
                    .Select(x => nhanVien.FirstOrDefault(nv => StaffId(nv) == x) ?? new { id = x, name = "#" + x })
                    .ToList();
                nhanVien = nhanVien.Where(x => StaffId(x) is { } id && chatAgentIds.Contains(id)).ToList();
            }

            // Chưa cấu hình → mặc định "thủ công, không kẹp quyền" = đúng hành vi hôm nay.
            return Results.Json(new
            {
                mode              = ch?.Mode ?? CheDoPhanCong.ThuCong,
                scopeOwnOnly      = ch?.ScopeOwnOnly ?? false,
                autoAssignOnReply = ch?.AutoAssignOnReply ?? false,
                memberIds         = ch?.MemberIds ?? Array.Empty<int>(),
                // Một nguồn duy nhất cho câu hỏi "ai là quản trị chat" — nay là quyền
                // CHAT_XEM_ALL của CRM, xem SessionAuth.IsQuanTriChatAsync.
                isAdmin           = await SessionAuth.IsQuanTriChatAsync(a.SessionId, sessions, ct),
                // MÃ CỦA CHÍNH NGƯỜI ĐANG XEM. Giao diện cần nó để phân biệt "Bạn đang phụ trách"
                // với "Chị Duyên đang phụ trách" — hai câu khác hẳn nhau về việc phải làm tiếp,
                // mà nếu không có mã này thì màn hình chỉ nói được một câu chung chung cho cả hai.
                //
                // Bản trước nút ghi "Đã nhận chăm sóc" cho MỌI hội thoại đã có người, kể cả khi
                // người đó không phải mình — đọc thành "mình đã nhận" trong khi việc là của người
                // khác. Đây là dữ kiện còn thiếu để nói đúng.
                //
                // Có thể null: phiên cũ chưa lấp mã, hoặc ERP không tra được. Giao diện phải chịu
                // được null (lùi về cách xưng hô trung tính), đừng coi là lỗi.
                meId              = maToi,
                // Bao nhiêu dòng ERP thực sự trả về. Giao diện cần nó để nói ĐÚNG lý do khi ô
                // chọn người trống — xem chú thích chỗ khai biến.
                soDongErpTra      = soDongErpTra,
                // Ai trong đội trực đang tạm nghỉ nhận việc — màn cấu hình dùng để làm mờ thẻ.
                pausedIds         = dangNghi,
                // Và riêng CHÍNH TÔI có đang nghỉ không: công tắc trên hộp thư đọc đúng ô này,
                // không phải tự dò trong mảng trên — dò ở giao diện là một chỗ nữa để sai.
                tamNghi           = maToi is not null && dangNghi.Contains(maToi.Value),
                // Người trực chỉ tự tắt lượt được khi mình NẰM TRONG đội trực; ngoài đội thì
                // vốn đã không có lượt nào, bày công tắc ra chỉ gây hiểu nhầm là đang có.
                trongDoiTruc      = maToi is not null
                                    && (ch?.MemberIds ?? Array.Empty<int>()).Contains(maToi.Value),
                // Ô chọn người phụ trách + ô đội trực: CHỈ người có quyền chat.
                staffs            = nhanVien,
                // Tra tên + chọn người bán: mọi người bán, không lọc.
                allStaffs         = allStaff,
                // Người trong đội trực mà đã bị rút quyền chat: vòng xoay bỏ qua họ, màn cấu hình
                // cần biết để nói ra thay vì để quản trị tưởng họ vẫn đang nhận việc.
                membersNoChatPermission = membersNoPermission
            }, Web);
        });

        g.MapPut("/assign-settings", async (AssignSettingsReq body, HttpContext ctx,
            TkSessionStore sessions, ChatAssignRepository assign, ChatAgentPermissions agents,
            CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!assign.Configured) return NotConfigured();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (body.Mode is not (CheDoPhanCong.ThuCong or CheDoPhanCong.XoayVong))
                return Results.BadRequest(new { error = "Chế độ không hợp lệ" });

            var doiTruc = (body.MemberIds ?? Array.Empty<int>()).Where(x => x > 0).Distinct().ToArray();

            // Chỉ thêm MỚI người có quyền chat vào đội trực. Người ĐÃ ở trong đội từ trước mà nay mất
            // quyền thì cho lưu lại nguyên — chặn họ là bắt quản trị gỡ người ra mới lưu được bất kỳ
            // thay đổi nào khác; vòng xoay vốn đã bỏ qua họ, và cấp lại quyền là có lượt ngay.
            var chatAgentIds = await ChatAgentsAsync(agents, sessions, a.TenantId, a.SessionId, ct);
            if (chatAgentIds is not null)
            {
                var savedMembers = (await assign.LayCauHinhAsync(a.TenantId, ct))?.MemberIds ?? Array.Empty<int>();
                var lackingPermission = doiTruc.Where(x => !chatAgentIds.Contains(x) && !savedMembers.Contains(x)).ToArray();
                if (lackingPermission.Length > 0)
                    return Results.Json(new
                    {
                        error = lackingPermission.Length == 1
                            ? "Người vừa chọn không có quyền chat — cấp quyền chat cho họ trong phân quyền CRM trước rồi mới thêm vào đội trực."
                            : $"{lackingPermission.Length} người vừa chọn không có quyền chat — cấp quyền chat cho họ trong phân quyền CRM trước rồi mới thêm vào đội trực.",
                        userIds = lackingPermission
                    }, statusCode: StatusCodes.Status400BadRequest);
            }

            // Bật xoay vòng mà đội trực rỗng thì MỌI hội thoại rơi về hàng chờ, trông y hệt chế
            // độ thủ công — không ai đoán được nguyên nhân. Chặn ngay tại chỗ lưu.
            if (body.Mode == CheDoPhanCong.XoayVong && doiTruc.Length == 0)
                return Results.BadRequest(new
                { error = "Chưa chọn ai vào đội trực chat — bật xoay vòng lúc này sẽ không gán được cho ai." });

            await assign.LuuCauHinhAsync(a.TenantId, body.Mode, body.ScopeOwnOnly,
                body.AutoAssignOnReply, doiTruc, ct);
            return Results.Json(new { ok = true, count = doiTruc.Length }, Web);
        });

        // ── Người trực TỰ tắt/bật lượt nhận việc của chính mình ──────────────
        //
        // Không phải cấu hình của quản trị: người đi họp, đi ăn, hết ca thì tự tắt, xong tự bật
        // lại. Quản trị đặt hộ thì luôn trễ so với thực tế, mà trễ ở đây nghĩa là khách rơi vào
        // người không có mặt và nằm đó.
        //
        // ⚠️ Tham số đi bằng CHUỖI TRUY VẤN, KHÔNG bằng thân request. Tham số thân của minimal
        // API gắn AcceptsMetadata("application/json") vào route, và request thiếu Content-Type
        // bị loại khỏi danh sách ứng viên rồi rơi xuống trang SPA — nút bấm nhận 404 kèm HTML,
        // không có gì xảy ra và không lỗi nào hiện ra. Đã trả giá đúng kiểu đó ở nút "Nhận
        // chăm sóc" (08/09/2026); đừng đổi lại thành tham số thân.
        g.MapPost("/away", async (bool paused, HttpContext ctx, TkSessionStore sessions,
            ChatAssignRepository assign, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!assign.Configured) return NotConfigured();

            var ma = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            if (ma is null) return ThieuMaNhanVien();

            var kq = await assign.DatTamNghiAsync(a.TenantId, ma.Value, paused, ct);
            return kq switch
            {
                ChatAssignRepository.KetQuaTamNghi.Xong
                    => Results.Json(new { ok = true, tamNghi = paused }, Web),
                ChatAssignRepository.KetQuaTamNghi.KhongTrongDoiTruc
                    => Results.Json(new { error = "Bạn không nằm trong đội trực chat nên không có lượt nào để tạm dừng." },
                        statusCode: StatusCodes.Status400BadRequest),
                // Câu này phải nói ra HẬU QUẢ chứ không chỉ nói "không được": người đang định
                // nghỉ cần biết vì sao mình bị chặn, và biết rằng chờ đồng nghiệp bật lại là đủ.
                _ => Results.Json(new { error = "Bạn là người cuối cùng còn nhận việc trong đội trực — tạm dừng nữa thì khách nhắn tới sẽ không ai nhận. Nhờ một đồng nghiệp bật lại rồi thử lại." },
                        statusCode: StatusCodes.Status400BadRequest),
            };
        });

        // ── Chia lại những hội thoại CHƯA CÓ NGƯỜI ───────────────────────────
        //
        // Vòng quay tự động chỉ chạy lúc khách NHẮN TỚI. Hội thoại nào khách nhắn xong rồi im thì
        // nằm lại mãi không ai phụ trách — và vì luật xem là "xem tất cả HOẶC việc của tôi", nó
        // trở nên VÔ HÌNH với mọi nhân viên thường. Khách ngồi chờ, cả đội không biết có khách.
        //
        // <b>Vì sao là một cái NÚT chứ không phải tác vụ chạy nền.</b> Chia hàng loạt là việc
        // không hoàn tác được (mỗi hội thoại một dòng nhật ký), và đúng lý lẽ đó đã khiến luồng
        // nhận tin CỐ Ý bỏ qua tin lịch sử. Làm âm thầm sau lưng thì quản trị không biết lúc nào
        // nó chạy, chạy bao nhiêu, hay vì sao hôm nay cả kho hội thoại cũ đổ lên đội trực. Một
        // nút bấm có chủ đích, báo lại con số ngay, rẻ hơn và nhìn thấy được.
        g.MapPost("/assign-settings/rebalance", async (HttpContext ctx, TkSessionStore sessions,
            ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            ChatAgentPermissions agents, ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.rebalance");
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!assign.Configured) return NotConfigured();
            // Cùng cửa quyền với chỗ LƯU cấu hình: đây là thao tác trên cấu hình chia việc của cả
            // công ty, không phải thao tác trên một hội thoại.
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();

            var ch = await assign.LayCauHinhAsync(a.TenantId, ct);
            // Hai câu lỗi RIÊNG cho hai nguyên nhân riêng: một cái bảo đi đổi chế độ, một cái bảo
            // đi thêm người. Gộp làm một là chỉ sai đường đúng một nửa số lần.
            if (ch?.Mode != CheDoPhanCong.XoayVong)
                return Results.BadRequest(new
                { error = "Chỉ chia lại được ở chế độ xoay vòng. Đang ở chế độ thủ công thì người phụ trách do bạn tự chọn." });
            if (ch.MemberIds.Length == 0)
                return Results.BadRequest(new
                { error = "Đội trực chat đang trống — thêm người vào đội trực trước rồi mới chia lại được." });

            var ds = await assign.HoiThoaiChuaCoNguoiAsync(a.TenantId, TranChiaLai + 1, ct);
            // Lấy dư MỘT dòng để biết còn nữa hay không mà không phải đếm thêm một lượt.
            var conNua = ds.Count > TranChiaLai;
            var maNguoiThaoTac = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            // Hỏi MỘT lần cho cả lượt chia, không hỏi trong vòng lặp.
            var chatAgentIds = await ChatAgentsAsync(agents, sessions, a.TenantId, a.SessionId, ct);

            var daChia = 0;
            foreach (var id in ds.Take(TranChiaLai))
            {
                ct.ThrowIfCancellationRequested();
                // DÙNG LẠI đúng câu lệnh của vòng quay tự động — không chép luật chia sang đây.
                // Chép ra là hai bản, và hai bản thì con trỏ vòng quay sẽ lệch nhau lúc nào không
                // ai biết. Hàm tự bỏ qua nếu hội thoại vừa được ai đó nhận trong lúc mình chạy.
                var choAi = await assign.GanXoayVongAsync(a.TenantId, id, ct, chatAgentIds);
                if (choAi is null) continue;
                daChia++;

                // Người thao tác là QUẢN TRỊ đang bấm nút, KHÔNG phải null. null nghĩa là hệ
                // thống tự làm — mà đây là việc có người ra lệnh, và khi tra lại thì "ai bấm"
                // chính là câu hỏi đầu tiên.
                await repo.AppendAuditAsync(a.TenantId, id, maNguoiThaoTac, "chia-lai",
                    new JsonObject { ["cho"] = choAi }.ToJsonString(), ct);
                bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = choAi });
            }

            log.LogInformation("[chat/rebalance] tenant={T} người={U} chia lại {N} hội thoại{Con}",
                a.TenantId, a.Username, daChia, conNua ? " (còn nữa)" : "");
            return Results.Json(new { ok = true, daChia, conNua }, Web);
        });

        // ── Đẩy sự kiện: thay cho hỏi-lại-4-giây ────────────────────────────
        //
        // Dùng SSE chứ không SignalR — dự án đã có sẵn SSE ở CẢ HAI đầu (AiEndpoints, DealEndpoints;
        // window.tourkitUtil.readSSE ở frontend) và frontend KHÔNG có bundler, nên thêm SignalR là
        // thêm một thẻ script CDN VÀ một import bundle-entry — hai danh sách đó đã lệch nhau một
        // lần rồi. Nhu cầu thật cũng chỉ một chiều: server báo "có tin mới", nhân viên gõ thì POST.
        //
        // ⚠️ EventSource KHÔNG gửi được header tuỳ ý, nên phiên đi qua ?sessionId=. SessionAuth.Read
        // đọc X-Session-Id rồi mới tới Query["sessionId"] nên chỗ này không cần sửa lớp xác thực.
        g.MapGet("/events", async (HttpContext ctx, TkSessionStore sessions, ChatAssignRepository assign,
            ChatEventBus bus, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;

            ctx.Response.Headers["Content-Type"] = "text/event-stream";
            ctx.Response.Headers["Cache-Control"] = "no-cache, no-transform";
            ctx.Response.Headers["X-Accel-Buffering"] = "no";   // nginx: đừng gom lại rồi mới đẩy
            ctx.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpResponseBodyFeature>()
                ?.DisableBuffering();
            await ctx.Response.StartAsync(ct);

            async Task GhiAsync(string dong)
            {
                await ctx.Response.WriteAsync(dong, ct);
                await ctx.Response.Body.FlushAsync(ct);
            }

            // Đọc sự kiện và nhịp giữ sống trên CÙNG MỘT luồng, đua nhau bằng WhenAny.
            //
            // Vì sao không tách nhịp ra một tác vụ nền chạy song song cho gọn: hai bên cùng ghi
            // là hỏng khung SSE giữa chừng, mà chống lại thì phải thêm khoá. Một luồng ghi thì
            // không có gì để chống. (Tác vụ nền trong file endpoint này còn bị một chốt chặn từ
            // chối — xem ChatInboundEventTests.Webhook_khong_con_fire_and_forget.)
            //
            // Nhịp 25 giây: hộp thư im hàng giờ là bình thường, mà proxy thường cắt kết nối rảnh
            // sau 60 giây — không có nhịp thì cứ mỗi phút EventSource lại nối lại một lần. Dòng
            // bắt đầu bằng dấu hai chấm là chú thích của giao thức SSE, trình duyệt bỏ qua.
            await using var nguon = bus.SubscribeAsync(a.TenantId, xem, ct).GetAsyncEnumerator(ct);
            using var dongHo = new PeriodicTimer(TimeSpan.FromSeconds(25));
            var toi = nguon.MoveNextAsync().AsTask();
            var nhip = dongHo.WaitForNextTickAsync(ct).AsTask();
            try
            {
                while (true)
                {
                    if (await Task.WhenAny(toi, nhip) == nhip)
                    {
                        if (!await nhip) break;
                        await GhiAsync(": nhip\n\n");
                        nhip = dongHo.WaitForNextTickAsync(ct).AsTask();
                    }
                    else
                    {
                        if (!await toi) break;
                        await GhiAsync($"data: {JsonSerializer.Serialize(nguon.Current, Web)}\n\n");
                        toi = nguon.MoveNextAsync().AsTask();
                    }
                }
            }
            catch (OperationCanceledException) { }   // tab đóng — chuyện thường, không phải lỗi
            return Results.Empty;
        });

        g.MapGet("/conversations", async (HttpContext ctx, TkSessionStore sessions, ChatRepository repo,
            ChatAssignRepository assign, ChannelCredentialStore cred,
            short? status, string? search, short? channel, bool? unread, bool? followed, bool? mine,
            // accountId: lọc tới MỘT tài khoản trong kênh (một Trang Pancake, một OA Zalo…). Chỉ có
            // nghĩa khi đã chọn kênh; không chọn kênh mà truyền mã tài khoản thì vẫn chạy đúng vì
            // mã tài khoản là duy nhất trong phạm vi công ty.
            string? accountId,
            // source: lọc theo NGUỒN — nơi khách thật sự nhắn từ đó ("facebook", "zalo"…), KHÁC
            // với "channel" là đường tin đi vào. Hai thứ chỉ trùng nhau ở kênh nối thẳng; qua
            // cổng gom Pancake thì mọi nguồn chung một kênh, nên lọc theo kênh là vô dụng.
            string? source,
            string? tag, string? cursor, IConfiguration cfg, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();

            // Không có quyền xem toàn công ty → chỉ thấy phần của mình + phần chưa ai nhận.
            // Kẹp ở SQL, không lọc phía client. (Luật cũ CANH RIÊNG — song song với luật xem mới
            // ở tham số `xem`; chưa cấu hình phân công thì `xem.XemTatCa` luôn true nên vế mới
            // không thu hẹp gì thêm.)
            //
            // Quyết định bằng MÃ, không bằng tên (đặc tả mục 4b) — kể cả luật cũ này, nên lấy mã
            // từ phiên qua EnsureCrmUserIdAsync, không đọc thẳng a.Username. Gọi độc lập với
            // `xem.CrmUserId`: cái đó chỉ có giá trị khi ScopeOwnOnly bật, còn luật cũ ở đây phải
            // chạy bất kể chế độ phân công có cấu hình hay không.
            var xemHet = await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct);
            // Tra MỘT lần rồi dùng cho cả hai việc. Trước đây lượt tra bị bỏ qua ở nhánh
            // `xemHet && mine != true` cho đỡ tốn; nay dấu đã đọc và cờ theo dõi cũng khoá theo
            // MÃ (đặc tả 4b) nên quản trị viên cũng cần mã của chính mình, không riêng nhân viên.
            var maNguoiXem = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            int? maToi = xemHet && mine != true ? null : maNguoiXem;

            // ⚠️ KHÔNG ĐƯỢC để `null` lọt xuống SQL khi maToi tra không ra — @chiCuaToi IS NULL
            // nghĩa là "không lọc gì cả" (mở toàn công ty), đúng cho nhánh xemHet nhưng SAI cho
            // nhân viên thường mất mã. EnsureCrmUserIdAsync trả null ở BA đường: không có phiên,
            // JWT thiếu claim, và ngoại lệ bị nuốt — trước bản sửa phân công theo mã, giá trị này
            // là TÊN ĐĂNG NHẬP nên không bao giờ null; nay nó có thể null, và null ở đây từng mở
            // toang cho nhân viên thường thấy hết hội thoại công ty. Không có mã thì ĐÓNG bằng
            // một mã không người thật nào khớp được (mã CRM luôn > 0), không được MỞ bằng null.
            const int KHONG_XAC_DINH_DUOC_MA = -1;
            var chiCuaToi = xemHet ? (int?)null : (maToi ?? KHONG_XAC_DINH_DUOC_MA);
            // Bộ lọc "Của tôi" lọt theo cùng đường: mine == true mà không tra ra mã thì phải
            // trả rỗng, không được coi như "không lọc" (giaoCho == null cũng mở toang y hệt).
            var giaoChoLoc = mine == true ? (maToi ?? KHONG_XAC_DINH_DUOC_MA) : (int?)null;

            // Nhãn lọc: các slug cách nhau bằng dấu phẩy, tối đa 10. Giao diện chỉ gửi slug lấy từ
            // danh mục nên không chuẩn hoá lại ở đây; cắt trần để một URL bậy không kéo theo mảng
            // vài nghìn phần tử xuống SQL. Chuỗi rỗng/khoảng trắng → null, tức KHÔNG lọc — mảng
            // rỗng thì = ANY(...) không khớp gì và danh sách trắng trơn không lý do.
            var nhanLoc = string.IsNullOrWhiteSpace(tag) ? null
                : tag.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                     .Take(10).ToArray();

            // Tên Trang + nguồn thật của MỌI tài khoản công ty đã khai: MỘT lượt đọc cho cả trang
            // danh sách, dùng lại ở bốn chỗ bên dưới (nở bộ lọc nguồn, đếm theo nguồn, dựng dòng,
            // dải tab). Rỗng là chuyện bình thường (chưa khai kênh nào) chứ không phải lỗi.
            // Đừng đưa nó vào vòng lặp dựng dòng — đó là N+1 trên đúng đường nóng nhất của hộp thư.
            var moTaTk = await cred.MoTaTaiKhoanAsync(a.TenantId, ct);

            // Nguồn → (tập kênh, tập Trang) để SQL kẹp được. Nguồn lạ nở ra hai tập rỗng, tức
            // danh sách TRỐNG — đúng hơn là lờ bộ lọc đi rồi đổ ra cả hộp thư dưới một cái tab
            // mà người dùng tưởng đang lọc.
            var nguonLoc = ChatSourceMap.No(source, moTaTk);

            // Mã hỏng → Decode() trả null → coi như trang đầu. Không ném: con trỏ nằm trên URL,
            // người dùng sửa tay được và mã cũ từ bản trước còn trong lịch sử trình duyệt.
            const int soDong = 60;
            var items = await repo.ListConversationsAsync(a.TenantId, xem, status, chiCuaToi, search,
                kenh: channel, giaoCho: giaoChoLoc, chiChuaDoc: unread == true,
                chiTheoDoi: followed == true,
                sau: ChatCursor.Decode(cursor), limit: soDong, nguoiDung: maNguoiXem,
                nhan: nhanLoc, taiKhoan: accountId, nguon: nguonLoc, ct: ct);
            // Truyền kênh đang lọc: chip trạng thái phải nói về ĐÚNG danh sách đang hiện bên dưới.
            // Gọi bằng THAM SỐ CÓ TÊN: chiCuaToi và nguoiDung đều là int? nằm cạnh nhau, đảo nhầm
            // thì vẫn biên dịch được và bộ đếm sai âm thầm — không có gì bắt được.
            // Nhãn truyền vào ĐÂY NỮA — cùng lý do với kênh. Xem ChatTagFilterGuardTests.
            // Bộ lọc nguồn truyền vào ĐÂY NỮA — cùng lý do với kênh và nhãn: chip trạng thái
            // đứng ngay trên danh sách và phải nói về ĐÚNG danh sách đang hiện.
            var dem = await repo.CountAsync(a.TenantId, chiCuaToi: chiCuaToi, xem: xem,
                nguoiDung: maNguoiXem, kenh: channel, nhan: nhanLoc, nguon: nguonLoc, ct: ct);
            return Results.Json(new
            {
                items = items.Select(x => Shape(x, a.SessionId, moTaTk)),
                counts = new
                {
                    moi = dem.TheoTrangThai.GetValueOrDefault((short)0),
                    dangXuLy = dem.TheoTrangThai.GetValueOrDefault((short)1),
                    daDong = dem.TheoTrangThai.GetValueOrDefault((short)2),
                    chuaDoc = dem.Unread,
                    tong = dem.Tong,
                },
                // Dải tab bên trái: NGUỒN nào có bao nhiêu hội thoại ("facebook" → 12). Nguồn chứ
                // không phải kênh — qua cổng gom Pancake thì mọi hội thoại chung một kênh, dải tab
                // dựng theo kênh gộp Facebook với Zalo vào một chỗ và người trực mất hẳn thứ họ cần
                // biết nhất. Máy chủ quy đổi sẵn: giao diện chỉ việc vẽ, không giữ bảng quy đổi
                // thứ hai để rồi lệch.
                sourceCounts = ChatSourceMap.Dem(dem.TheoKenh, dem.TheoTaiKhoan, moTaTk),
                // Nguồn công ty ĐÃ KHAI nhưng chưa có hội thoại nào — tab vẫn phải mọc, không thì
                // nối Trang xong mở hộp thư thấy y như cũ, tưởng nối hỏng. Đã trừ kênh bản cài đặt
                // này không mời nối (xem ChatChannelVisibility).
                //
                // Trả ở ĐÂY chứ không ở /channels vì đường kia đòi quyền cấu hình hệ thống, mà nhân
                // viên trực bình thường không có; đường này thì mỗi lần mở hộp thư đều gọi, nên
                // không tốn thêm lượt đi-về nào.
                //
                // Hội thoại CŨ của kênh tắt vẫn đếm bình thường ở sourceCounts và vẫn trả lời được:
                // thôi không mời nối nữa là một chuyện, chôn tin nhắn thật của khách là chuyện khác.
                sources = ChatSourceMap.DaKhai(moTaTk, Services.Chat.ChatChannelVisibility.Hidden(cfg)),
                // Số hội thoại theo TỪNG tài khoản ("{kênh}:{mã}") + tên gợi nhớ, để giao diện dựng
                // dải trang mà không phải gọi thêm một lượt sang /channels (đường đó đòi quyền cấu
                // hình hệ thống — nhân viên trực bình thường không có).
                accountCounts = dem.TheoTaiKhoan,
                // Dùng LẠI bản đồ đã đọc ở trên. Trước đây chỗ này đọc CSDL lần thứ hai (tên Trang)
                // rồi lần thứ ba (nền tảng) trong cùng một request — đọc lại y hệt những dòng vừa
                // đọc xong, bốn giây một lượt.
                accountLabels = moTaTk.ToDictionary(x => x.Key.Kenh + ":" + x.Key.AccountId, x => x.Value.Ten),
                // Nguồn của từng Trang, cùng khoá "{kênh}:{mã}" — để hàng chip Trang biết Trang nào
                // thuộc tab đang chọn, và vẽ đúng phù hiệu Facebook/Zalo thay cho chữ P chung chung.
                accountSources = ChatSourceMap.TheoTaiKhoan(moTaTk, dem.TheoTaiKhoan.Keys),
                // Kẹp CẢ HAI luật: quyền CH_HT_XEM cũ (xemHet) VÀ luật phân công mới (xem.XemTatCa).
                // Chỉ báo "toàn công ty" khi cả hai cùng cho phép — thiếu vế nào cũng là giao diện nói
                // dối, vì dữ liệu trả về đã bị vế còn lại kẹp hẹp hơn rồi.
                xemToanCongTy = xem.XemTatCa && xemHet,
                // Ít hơn số dòng xin = hết dữ liệu → null để giao diện biết dừng.
                // Luôn trả mã thì giao diện cuộn mãi không hết.
                nextCursor = items.Count < soDong ? null
                           : ChatCursor.Encode(new(items[^1].LastActivityAt, items[^1].Id)),
            }, Web);
        });

        g.MapGet("/conversations/{id:long}", async (long id, HttpContext ctx, TkSessionStore sessions,
            ChatRepository repo, ChatAssignRepository assign, ChannelCredentialStore cred,
            TourKitCustomerSource khach, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var goc = $"{ctx.Request.Scheme}://{ctx.Request.Host}";

            // Cờ "tôi có theo dõi" khoá theo MÃ (đặc tả 4b). Tra mã hụt thì cờ về false — nút
            // Theo dõi hiện sai còn hơn không mở được hội thoại.
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct,
                nguoiDung: await sessions.EnsureCrmUserIdAsync(a.SessionId, ct));
            if (v is null) return Results.NotFound();   // id của tenant khác cũng rơi vào đây

            var tin = await repo.ListMessagesAsync(a.TenantId, id, 120, ct);
            // Cảm xúc lấy MỘT lượt cho cả hội thoại rồi gộp trong bộ nhớ — hỏi theo từng tin là 120
            // lượt truy vấn cho một lần mở hội thoại.
            var camXuc = (await repo.ReactionsByConversationAsync(a.TenantId, id, ct))
                .GroupBy(x => x.ExternalMsgId)
                .ToDictionary(g => g.Key, g => g.ToList());
            var lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);

            // QUÉT BÙ số điện thoại và tên khách trên những tin ĐÃ CÓ SẴN.
            //
            // Đường bắt chính nằm ở ChatInboundService, và nó chỉ chạy khi có tin MỚI tới. Nghĩa
            // là mọi hội thoại có sẵn trước hôm bật tính năng — và mọi hội thoại trên máy đang
            // tắt worker — không bao giờ được quét: khách đã để lại số từ tuần trước mà hồ sơ vẫn
            // trống, và không có gì nói cho người trực biết vì sao.
            //
            // Chạy TẠI ĐÂY, lúc mở hội thoại, và CHỈ khi còn thiếu: hội thoại đã có đủ số lẫn tên
            // thì không tốn gì. Không cần một lượt chạy nền quét lại toàn bộ CSDL.
            if (lienHe is not null
                && (string.IsNullOrWhiteSpace(lienHe.Phone) || string.IsNullOrWhiteSpace(lienHe.StatedName)))
            {
                // Chỉ đọc tin của KHÁCH: số trong tin mình gửi đi là số của công ty, không phải
                // của khách — gắn nhầm vào hồ sơ là sai người.
                var cuaKhach = tin.Where(m => m.Direction == (short)ChatDirection.In);
                string? so = null, tenKhai = null;
                foreach (var m in cuaKhach)
                {
                    so ??= ChatRules.FindPhone(m.Body);
                    tenKhai ??= ChatRules.FindStatedName(m.Body);
                    if (so is not null && tenKhai is not null) break;
                }
                if (so is not null || tenKhai is not null)
                {
                    // Hàm lưu tự bỏ qua ô đã có giá trị, nên không đè lên số kênh cung cấp.
                    await repo.SaveDetectedContactInfoAsync(a.TenantId, v.Channel, v.ContactExternalId,
                        so, tenKhai, ct);
                    lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);
                }
            }

            // LẤP TÊN KHÁCH CRM cho hội thoại nối TRƯỚC ngày có tính năng lưu tên (12/09/2026).
            //
            // Những hội thoại đó chỉ có mã, nên màn hình hiện "Đã nối với khách #43980" — một con
            // số không nói gì với người trực. CRM cho tìm theo tên/số/mã nhưng KHÔNG có đường lấy
            // khách theo mã, nên cách duy nhất là tìm theo SỐ ĐIỆN THOẠI rồi khớp đúng mã.
            //
            // CHỈ chạy khi: đã nối, chưa có tên, và có số để tìm. Lấp xong lưu lại nên mỗi hội
            // thoại tốn đúng một lượt gọi CRM, lần mở sau không tốn gì.
            if (lienHe is { CrmCustomerId: > 0 } lh2
                && string.IsNullOrWhiteSpace(lh2.CrmCustomerName)
                && !string.IsNullOrWhiteSpace(lh2.Phone))
            {
                try
                {
                    var kq = await khach.ListAsync(a.SessionId, new(Search: lh2.Phone!.Trim()), 1, 10, ct);
                    // Khớp ĐÚNG MÃ, không lấy dòng đầu: tìm theo số có thể ra nhiều khách (số công
                    // ty, số người nhà), và gán nhầm tên cho một mã là nói dối người đọc.
                    if (kq.Items.FirstOrDefault(k => k.Id == lh2.CrmCustomerId.Value.ToString()) is { } dung)
                    {
                        await repo.LinkCrmAsync(a.TenantId, v.Channel, v.ContactExternalId,
                            lh2.CrmCustomerId, ct, tenKhach: dung.Name, maKhach: dung.Code);
                        lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);
                    }
                }
                catch { /* CRM hỏng thì thôi, màn hình lùi về hiện mã — không chặn mở hội thoại */ }
            }

            // ChatSender.Agent: hai đường này đều là NGƯỜI THẬT đang mở hộp thư và gõ. Messenger
            // với Instagram cho nhân viên nhắn tới 7 ngày (nhãn HUMAN_AGENT) trong khi bot chỉ có
            // 24 giờ — bỏ tham số này là ô soạn khoá sớm 6 ngày dù nền tảng vẫn cho gửi.
            var cuaSo = ChatRules.ComputeSendWindow((ChatChannel)v.Channel, v.ContactRepliedAt,
                DateTime.UtcNow, ChatSender.Agent);
            return Results.Json(new
            {
                conversation = Shape(v, a.SessionId, await cred.MoTaTaiKhoanAsync(a.TenantId, ct)),
                // Hồ sơ khách cho panel bên phải. Chỉ những gì kênh thật sự cho biết — chưa nối CRM
                // nên crmCustomerId còn trống, giao diện nói thẳng điều đó thay vì bịa một thẻ khách.
                contact = lienHe is null ? null : new
                {
                    lienHe.DisplayName, lienHe.Phone, lienHe.Email,
                    // Tên khách TỰ KHAI trong đoạn chat — tách khỏi DisplayName (tên kênh cho).
                    // Giao diện hiện riêng hai dòng: người trực cần biết cái nào khách tự nói.
                    lienHe.StatedName,
                    // Hồ sơ khách CRM lúc nối — để màn hình hiện TÊN chứ không phải một con số.
                    lienHe.CrmCustomerName, lienHe.CrmCustomerCode,
                    AvatarUrl = ContactAvatarUrl(lienHe.AvatarUrl, a.SessionId),
                    lienHe.CrmCustomerId, lienHe.CreatedUtc,
                },
                messages = tin.Select(m => new
                {
                    m.Id, m.Direction, m.SenderKind, m.SenderUsername, m.SenderAvatarUrl, m.Kind,
                    m.Body, m.State, m.ErrorMessage, m.CreatedUtc,
                    // Tin đã xoá khỏi hộp thư. Vẫn gửi ra để giao diện hiện "đã bị xoá" thay
                    // cho nội dung — biến mất hẳn thì người trực tưởng mình nhớ nhầm.
                    deleted = m.DeletedUtc is not null,
                    // Mốc CÓ THẨM QUYỀN cho đồng hồ đếm ngược nút Thu hồi. Xem ChatMessage.SendAfterUtc.
                    sendAfterUtc = m.SendAfterUtc,
                    // Nút ĐÃ GỬI kèm tin. Đọc lại qua ChatRules chứ không đổ thẳng chuỗi JSON
                    // trong CSDL ra: dòng cũ có thể sai hình dạng, và đường dẫn phải lọc lại
                    // http(s) — nút do người dùng tự đặt nên là dữ liệu không tin được.
                    buttons = ChatRules.ReadButtons(m.Buttons)
                        .Select(b => new { chu = b.Label, url = b.Url }),
                    // Đính kèm đã CHUẨN HOÁ về cùng một hình dạng cho cả ba kênh — xem
                    // ChatAttachment. Giao diện không cần biết Zalo/Messenger/Telegram gói tệp
                    // khác nhau thế nào.
                    // Cảm xúc khách thả lên chính tin này. Gộp theo biểu tượng: ba người cùng thả
                    // tim thì giao diện hiện "❤️ 3", không phải ba cái tim rời.
                    reactions = m.ExternalMsgId is { Length: > 0 } maTin && camXuc.TryGetValue(maTin, out var ds)
                        ? ds.GroupBy(x => x.Emoji ?? x.ReactionName ?? "?")
                            .Select(g => new { emoji = g.Key, count = g.Count() })
                        : null,
                    files = ChatAttachment.Read((ChatChannel)v.Channel, (ChatKind)m.Kind, m.Attachment,
                        m.Direction).Select(f => new
                    {
                        f.Name, f.Size, f.Lat, f.Lon,
                        // Telegram chỉ cho file_id (khoá bot token) — phải đi qua máy chủ để giấu
                        // token; Zalo/Messenger/ảnh mình tự gửi thì đã có URL công khai thẳng.
                        url = f.Url ?? (f.FileId is null ? null
                            : $"{goc}/api/v1/chat/messages/{m.Id}/file?fid={Uri.EscapeDataString(f.FileId)}"
                              + $"&sessionId={Uri.EscapeDataString(a.SessionId)}"),
                    }),
                }),
                // Giao diện KHOÁ ô soạn dựa vào đây — để bấm gửi rồi mới báo hỏng là muộn.
                sendWindow = new
                {
                    open = cuaSo.Open,
                    reason = cuaSo.Reason,
                    hoursLeft = cuaSo.Open && cuaSo.Left != TimeSpan.MaxValue
                        ? Math.Round(cuaSo.Left.TotalHours, 1) : (double?)null,
                    // Đang ở cửa "người thật trả lời muộn": vẫn gửi được, nhưng TRỢ LÝ thì không.
                    // Giao diện cần nói ra, không thì nhân viên tưởng bot vẫn đang trực hộ.
                    lateHumanReply = cuaSo.Tag == MetaSendTag.HumanAgent,
                },
            }, Web);
        });

        // ── Mẫu tin đã duyệt: đường DUY NHẤT nhắn khi cửa sổ trả lời tự do đã đóng ──
        //
        // Hết 24 giờ (Meta) hoặc 48 giờ (Zalo) là hộp thư câm hẳn: không gửi được xác nhận đặt
        // tour, không nhắc ngày khởi hành, không báo đổi giờ bay — đúng những việc cần nhất, và
        // đều rơi vào lúc khách đã im lâu.
        g.MapGet("/conversations/{id:long}/templates", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;

            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            var kenh = (ChatChannel)v.Channel;
            var boNoi = adapters.FirstOrDefault(x => x.Channel == kenh);
            if (boNoi is not Services.Chat.Channels.IApprovedTemplateSender mauGui)
                return Results.Json(new
                {
                    supported = false,
                    // Nói rõ vì sao, đừng chỉ trả danh sách rỗng: Telegram/TikTok không cần mẫu
                    // (không có cửa sổ), còn Instagram thì Meta không cấp mẫu nào cả — ba lý do
                    // khác hẳn nhau mà cùng ra một danh sách rỗng.
                    reason = kenh is ChatChannel.Telegram or ChatChannel.TikTok
                                     or ChatChannel.Webchat
                        ? $"{ChatRules.ChannelName(kenh)} không giới hạn thời gian trả lời nên không cần tin mẫu."
                        : $"{ChatRules.ChannelName(kenh)} không có tin mẫu.",
                    items = Array.Empty<object>(),
                }, Web);

            var khach = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);
            if (mauGui.WhyBlocked(khach) is { } chan)
                return Results.Json(new
                {
                    supported = true, blocked = true, reason = chan.Reason,
                    items = Array.Empty<object>(),
                }, Web);

            var ds = await mauGui.ListTemplatesAsync(a.TenantId, v.AccountId, ct);
            return Results.Json(new
            {
                supported = true,
                blocked = false,
                items = ds.Select(m => new
                {
                    id = m.Id, name = m.Name, language = m.Language, category = m.Category,
                    status = m.Status, ready = m.SendReady, preview = m.Preview,
                    slots = m.Slots.Select(x => new { key = x.Key, label = x.Label, sample = x.Sample }),
                }),
            }, Web);
        });

        // Gửi một mẫu. KHÔNG đi qua hàng đợi gửi như tin thường: hàng đợi kiểm cửa sổ gửi trước
        // khi gọi API, mà cả điểm của tin mẫu là gửi được KHI cửa sổ đã đóng — qua hàng đợi thì
        // mọi tin mẫu đều bị chính chốt chặn đó loại bỏ.
        g.MapPost("/conversations/{id:long}/send-template", async (long id, SendTemplateReq body,
            HttpContext ctx, TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            ChatEventBus bus,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (string.IsNullOrWhiteSpace(body.TemplateId))
                return Results.BadRequest(new { error = "Chưa chọn mẫu tin" });

            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            var kenh = (ChatChannel)v.Channel;
            var boNoi = adapters.FirstOrDefault(x => x.Channel == kenh);
            if (boNoi is not Services.Chat.Channels.IApprovedTemplateSender mauGui)
                return Results.BadRequest(new { error = $"{ChatRules.ChannelName(kenh)} không có tin mẫu." });

            var khach = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);
            if (mauGui.WhyBlocked(khach) is { } chan)
                return Results.BadRequest(new { error = chan.Reason });

            // Đọc lại mẫu từ nền tảng thay vì tin danh sách client gửi lên: client có thể đang
            // cầm bản cũ (mẫu vừa bị gỡ duyệt), và ô điền phải khớp đúng mẫu THẬT thì tham số
            // mới không lệch chỗ.
            var mau = (await mauGui.ListTemplatesAsync(a.TenantId, v.AccountId, ct))
                .FirstOrDefault(x => x.Id == body.TemplateId);
            if (mau is null)
                return Results.BadRequest(new { error = "Mẫu này không còn trong danh sách của kênh." });
            if (!mau.SendReady)
                return Results.BadRequest(new
                    { error = $"Mẫu \"{mau.Name}\" đang ở trạng thái {mau.Status}, chưa gửi được." });

            var giaTri = body.Values ?? new Dictionary<string, string>();
            var thieu = mau.Slots.Where(x => string.IsNullOrWhiteSpace(giaTri.GetValueOrDefault(x.Key)))
                                 .Select(x => x.Label).ToList();
            if (thieu.Count > 0)
                return Results.BadRequest(new { error = "Chưa điền: " + string.Join(", ", thieu) });

            var kq = await mauGui.SendTemplateAsync(a.TenantId, v.AccountId, v.ContactExternalId,
                khach, mau, giaTri, ct);

            // Ghi vào hội thoại DÙ GỬI HỎNG, kèm lý do. Không ghi thì nhân viên bấm gửi, thấy một
            // câu lỗi thoáng qua rồi mất — và không còn dấu vết nào là đã từng thử.
            var noiDung = MoTaMauDaGui(mau, giaTri);
            var msgId = await repo.AppendMessageAsync(a.TenantId, id, kenh, ChatDirection.Out,
                ChatSender.Agent, a.Username, ChatKind.Text, noiDung, null, kq.ExternalMsgId,
                kq.Ok ? ChatState.Sent : ChatState.Failed, ct);

            if (msgId is not null)
            {
                if (!kq.Ok)
                    await repo.SetMessageStateAsync(a.TenantId, msgId.Value, ChatState.Failed, kq.Error, ct);
                await repo.TouchConversationAsync(a.TenantId, id, ChatRules.Summarize(noiDung), false, ct);
                bus.Publish(new(a.TenantId, id, "tin-moi", msgId.Value) { AssignedUserId = v.AssignedUserId });
            }

            return kq.Ok
                ? Results.Json(new { ok = true, messageId = msgId }, Web)
                : Results.BadRequest(new { error = kq.Error });
        });

        g.MapPost("/conversations/{id:long}/send", async (long id, SendReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            Services.Chat.Inbox.ChatWorkSignal tin, IConfiguration cfg,
            ChatBotSettingsRepository botCfg, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();

            // Có đính kèm thì chữ là CHÚ THÍCH, được phép rỗng. Không đính kèm thì bắt buộc có chữ
            // — một tin trống trơn không đính kèm gì là gửi nhầm phím Enter.
            var coDinhKem = !string.IsNullOrWhiteSpace(body.AttachmentUrl);
            if (!coDinhKem && string.IsNullOrWhiteSpace(body.Text))
                return Results.BadRequest(new { error = "Chưa nhập nội dung" });

            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            // ChatSender.Agent: hai đường này đều là NGƯỜI THẬT đang mở hộp thư và gõ. Messenger
            // với Instagram cho nhân viên nhắn tới 7 ngày (nhãn HUMAN_AGENT) trong khi bot chỉ có
            // 24 giờ — bỏ tham số này là ô soạn khoá sớm 6 ngày dù nền tảng vẫn cho gửi.
            var cuaSo = ChatRules.ComputeSendWindow((ChatChannel)v.Channel, v.ContactRepliedAt,
                DateTime.UtcNow, ChatSender.Agent);
            if (!cuaSo.Open) return Results.BadRequest(new { error = cuaSo.Reason });

            var loai = coDinhKem ? (body.AttachmentKind == "anh" ? ChatKind.Image : ChatKind.File) : ChatKind.Text;
            // Đính kèm ghi theo hình dạng CHUẨN {ten,kich,url} — ChatAttachment.Doc đọc thẳng
            // không cần bóc theo kênh, vì đây là tin MÌNH GỬI (chieu=1), không phải tin kênh gửi tới.
            var attJson = coDinhKem
                ? new JsonObject { ["ten"] = body.AttachmentName, ["kich"] = body.AttachmentSize,
                                   ["url"] = body.AttachmentUrl }.ToJsonString()
                : null;
            var chu = string.IsNullOrWhiteSpace(body.Text) ? null : body.Text.Trim();

            // Nút: cắt cho vừa kênh NGAY Ở ĐÂY để báo lại cho người gửi trong cùng lượt bấm.
            // Worker cũng cắt lần nữa (nó là chốt chặn cuối trước khi gọi API), nhưng lúc đó
            // nhân viên đã rời màn hình rồi — cảnh báo tới chỗ không ai đọc.
            string? nutJson = null;
            string? nutCanhBao = null;
            if (body.Buttons is { Count: > 0 } dsNut)
            {
                var (vua, canhBao) = ChatRules.FitButtons((ChatChannel)v.Channel, dsNut);
                nutCanhBao = canhBao;
                if (vua.Count > 0)
                    nutJson = new JsonArray(vua.Select(x => (JsonNode)new JsonObject
                    {
                        ["chu"] = x.Label,
                        ["url"] = x.Url,
                    }).ToArray()).ToJsonString();
            }

            var msgId = await repo.AppendMessageAsync(a.TenantId, id, (ChatChannel)v.Channel,
                ChatDirection.Out, ChatSender.Agent, a.Username, loai, chu,
                attJson, null, ChatState.Pending, ct, buttonsJson: nutJson);
            if (msgId is null) return Results.Problem("Không ghi được tin");

            var tomTat = coDinhKem ? (loai == ChatKind.Image ? "Đã gửi 1 ảnh" : "Đã gửi 1 tệp") : chu!;
            await repo.TouchConversationAsync(a.TenantId, id, ChatRules.Summarize(tomTat), false, ct);
            // Người thật vừa trả lời → bot câm một lúc, nếu không nó nói đè lên nhân viên.
            //
            // Lấy số phút từ CẤU HÌNH CÔNG TY, không phải hằng số. Trước 11/09/2026 chỗ này dùng
            // ChatRules.DefaultBotMute (30 phút cứng) trong khi đường tiếng vọng — nhân viên trả
            // lời từ app của kênh — lại dùng đúng cài đặt. Công ty nào chỉnh xuống 5 phút sẽ thấy
            // nó không có tác dụng ở chính đường họ dùng nhiều nhất, và không có gì báo cho họ biết.
            await repo.PauseBotAsync(a.TenantId, id, (await botCfg.GetAsync(a.TenantId, ct)).MuteMinutes, ct);
            // Người thật gõ thì giữ lại vài giây cho kịp bấm Thu hồi. Đây là toàn bộ cơ chế thu
            // hồi: Meta không cho doanh nghiệp thu hồi tin đã gửi, nên cách duy nhất để nút đó
            // nói thật là đừng gửi vội. Đặt 0 trong cấu hình là tắt hẳn, gửi ngay như trước.
            // Có hoãn thì worker tỉnh dậy, thấy chưa tới giờ, ngủ lại — nhịp 5 giây sẵn có mới là
            // thứ nhặt tin lên, nên tin thật sự đi trong khoảng hoãn…hoãn+5 giây. Vẫn đánh thức
            // để trường hợp hoãn = 0 (quản trị tắt tính năng) chạy nhanh y như trước.
            var hoan = ChatRules.HoanGuiGiay(ChatSender.Agent,
                cfg.GetValue("Chat:UndoSendSeconds", 5));
            await repo.EnqueueOutboxAsync(a.TenantId, id, msgId.Value, ct, hoan);
            // Đánh thức worker gửi NGAY — thiếu dòng này thì tin chờ hết nhịp 5 giây.
            tin.Signal(Services.Chat.Inbox.ChatLane.Out);

            // "Ai trả lời trước thì thành người phụ trách". Dùng lại đường nhận việc nguyên tử
            // nên hai người cùng gõ vẫn chỉ một người thành chủ.
            //
            // ⚠️ Trên thực tế chỉ admin chạm được nhánh này: theo luật xem, hội thoại chưa gán
            // không hiện với nhân viên thường nên họ không mở ra để trả lời được.
            // `v` là hội thoại đã đọc ở đầu handler.
            //
            // Chạy TRƯỚC khi phát "tin-moi" bên dưới — đây chính là luật Task 4 dựng ra để cấm
            // ("phát giá trị SAU khi đổi, không phải giá trị đọc lúc đầu handler"). Phát trước
            // rồi mới đổi thì sự kiện mang AssignedUserId CŨ, không client nào biết ai vừa nhận
            // cho tới lần tải lại trang.
            var maSauCung = v.AssignedUserId;
            var ch = assign.Configured ? await assign.LayCauHinhAsync(a.TenantId, ct) : null;
            if (ch?.AutoAssignOnReply == true && v.AssignedUserId is null)
            {
                // Không có mã người (phiên hỏng, chưa đăng nhập TourKit đúng cách) → bỏ qua trong
                // im lặng: đây là hiệu ứng phụ TUỲ CHỌN của việc gửi tin, không phải điều kiện để
                // gửi được — thiếu mã thì đơn giản là không ai tự nhận, tin vẫn gửi bình thường.
                var maNguoi = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
                if (maNguoi is not null && await repo.ClaimConversationAsync(a.TenantId, id, maNguoi.Value, ct) > 0)
                {
                    await GhiNhatKyAsync(ctx, repo, sessions, a, id, "tu-nhan-khi-tra-loi", null, ct);
                    maSauCung = maNguoi;
                }
            }
            bus.Publish(new(a.TenantId, id, "tin-moi", msgId.Value) { AssignedUserId = maSauCung });

            // Trả kèm cảnh báo cắt nút: nhân viên soạn năm nút mà kênh chỉ nhận ba thì phải
            // biết ngay, chứ không phải phát hiện lúc khách hỏi lại.
            return Results.Json(new { ok = true, messageId = msgId, buttonWarning = nutCanhBao }, Web);
        });

        // ── Gửi ảnh/tệp: tải lên kho (R2/S3/local theo Storage:Provider) rồi trả URL để FE gọi
        // /send với AttachmentUrl. Tách hai bước (tải lên → gửi) để nhân viên xem trước ảnh trước
        // khi bấm gửi thật, giống mọi app chat khác.
        g.MapPost("/conversations/{id:long}/upload", async (long id, HttpRequest req, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            IChatFileStorage kho, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (!kho.Configured)
                return Results.Json(new { error = $"Chưa cấu hình Storage:{kho.Provider} — xem appsettings.example.json" },
                    statusCode: 503);
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();
            if (!req.HasFormContentType) return Results.BadRequest(new { error = "Thiếu tệp" });

            var form = await req.ReadFormAsync(ct);
            var tep = form.Files.GetFile("file");
            if (tep is null || tep.Length == 0) return Results.BadRequest(new { error = "Thiếu tệp" });
            // 15MB — đủ cho ảnh chụp điện thoại + PDF vài trang. Chặn ở đây, không để tràn tới
            // R2/S3 rồi mới báo lỗi vừa tốn băng thông vừa chậm.
            if (tep.Length > 15 * 1024 * 1024)
                return Results.BadRequest(new { error = "Tệp quá 15MB" });

            var laAnh = (tep.ContentType ?? "").StartsWith("image/", StringComparison.OrdinalIgnoreCase);
            var duoi = UploadExtensionPolicy.SafeExtension(tep.FileName, tep.ContentType, UploadExtensionPolicy.ChatExtensions);
            if (duoi is null)
                return Results.BadRequest(new { error = "Loại tệp không được phép gửi" });
            var key = $"chat/{a.TenantId}/{id}/{Guid.NewGuid():N}{duoi}";

            await using var s = tep.OpenReadStream();
            var url = await kho.UploadAsync(key, s, tep.ContentType ?? "application/octet-stream", ct);
            if (url.StartsWith('/')) url = $"{ctx.Request.Scheme}://{ctx.Request.Host}{url}";

            return Results.Json(new
            {
                url, name = tep.FileName, size = tep.Length, kind = laAnh ? "anh" : "tep",
            }, Web);
        });

        // Proxy tệp Telegram: bot token KHÔNG được lọt ra trình duyệt, nên trình duyệt gọi vào
        // đây, máy chủ tự đổi file_id → đường tải thật rồi chuyển tiếp byte.
        g.MapGet("/messages/{msgId:long}/file", async (long msgId, string fid, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            IHttpClientFactory httpFac, IConfiguration cfg, CancellationToken ct) =>
        {
            // ⚠️ Đọc NguoiXem, KHÔNG chỉ đọc phiên. Bản trước dùng SessionAuth.Read rồi chỉ kẹp
            // theo công ty, nên đây là CỬA HẬU của luật xem: nhân viên bị chuyển giao hội thoại
            // vẫn tải lại được ảnh/tệp khách đã gửi nếu còn giữ mã tin. Đóng cửa trước mà để ngỏ
            // cửa sau thì luật xem chỉ là hình thức.
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            // Tin phải thuộc công ty này VÀ người đang xem phải được xem hội thoại chứa nó.
            var hoiThoai = await repo.GetConversationByMessageAsync(a.TenantId, msgId, xem, ct);
            if (hoiThoai is null) return Results.NotFound();

            // ⚠️ Mỗi kênh giấu tệp một kiểu khác nhau, KHÔNG áp một luật:
            //   Telegram — cho mã tệp, đường tải mang bot token trong chính đường dẫn
            //   WhatsApp — cho mã tệp, đường tải đòi KHOÁ XÁC THỰC (gọi trần là 401)
            //   Zalo/Messenger/Instagram — cho URL công khai, không đi qua đây bao giờ
            if ((ChatChannel)hoiThoai.Channel == ChatChannel.WhatsApp)
            {
                var wa = adapters.OfType<Services.Chat.Channels.WhatsAppChatAdapter>().FirstOrDefault();
                if (wa is null || hoiThoai.AccountId is null) return Results.NotFound();
                var tep = await wa.DownloadFileAsync(a.TenantId, hoiThoai.AccountId, fid, ct);
                return tep is null ? Results.NotFound()
                    : Results.File(tep.Value.Bytes, tep.Value.Kieu ?? "application/octet-stream");
            }

            // ⚠️ file_id của Telegram gắn với TỪNG bot: đổi bằng token của bot khác thì họ trả lỗi.
            // Trước 27/08 chỗ này lấy Telegram:BotToken — bot DÙNG CHUNG của bản tin sáng, không
            // phải bot công ty vừa nối. Hậu quả: mọi tệp khách gửi qua Telegram đều hiện "chưa tải
            // được", mà không có lỗi nào để lần ra.
            var token = await TelegramTokenAsync(cred, cfg, a.TenantId, hoiThoai.AccountId, ct);
            if (token is null) return Results.NotFound();

            return await TelegramFileAsync(httpFac, token, fid, ct);
        });

        // Proxy ảnh đại diện Telegram. Cùng lý do với proxy tệp: đường tải thật chứa bot token,
        // nên trình duyệt gọi vào đây chứ không gọi thẳng Telegram.
        //
        // Mã tệp KHÔNG phải bí mật, nhưng vẫn kẹp theo phiên và theo tài khoản của chính công ty:
        // để trần thì ai có đường dẫn cũng biến máy chủ mình thành cửa tải tệp cho bot người khác.
        g.MapGet("/avatars/{accountId}/{fid}", async (string accountId, string fid, HttpContext ctx,
            TkSessionStore sessions, ChannelCredentialStore cred, IHttpClientFactory httpFac,
            IConfiguration cfg, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();

            var token = await TelegramTokenAsync(cred, cfg, a.TenantId, accountId, ct);
            if (token is null) return Results.NotFound();

            return await TelegramFileAsync(httpFac, token, fid, ct);
        });

        // CHUYỂN VIỆC cho người khác. "Nhận việc cho chính mình" đi đường RIÊNG
        // (POST .../assign/me bên dưới) — đọc chú thích ở đó để biết vì sao phải tách.
        //
        // Thân BẮT BUỘC (AssignReq, KHÔNG nullable): route này không còn ý nghĩa nào khi thiếu
        // thân, nên để nó "tuỳ chọn" chỉ tạo ra một trạng thái im lặng không ai xử.
        g.MapPost("/conversations/{id:long}/assign", async (long id, AssignReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            ChatAgentPermissions agents, ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.assign");
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            // Thân mang MÃ người, không mang tên đăng nhập: gõ sai một ký tự tên là hội thoại gán
            // vào hư không — không ai thấy nó nữa (luật xem so theo mã), và không có lỗi nào hiện ra.
            var ma = body.UserId;
            // 0 là giá trị mặc định của int, nên thân {} hoặc {"userId":null} rơi về 0 mà KHÔNG
            // lỗi gì — rồi gán hội thoại cho "người số 0", một người không tồn tại. Chặn tại cửa.
            if (ma <= 0)
                return Results.Json(new { error = "Thiếu mã người nhận việc" },
                    statusCode: StatusCodes.Status400BadRequest);

            // Chỉ giao cho người CÓ QUYỀN CHAT — áp cho CẢ quản trị (chốt 12/10/2026). Giao cho người
            // không có quyền là giao vào chỗ không ai thấy: họ không mở được hộp thư. Ô chọn người
            // đã lọc sẵn; chặn ở đây cho request gửi thẳng hoặc danh sách trên máy đã cũ.
            // Không biết ai có quyền (ERP chưa trả lời được) thì cho qua như trước.
            var chatAgentIds = await ChatAgentsAsync(agents, sessions, a.TenantId, a.SessionId, ct);
            if (chatAgentIds is not null && !chatAgentIds.Contains(ma))
                return Results.Json(new { error = "Người này không có quyền chat nên không giao việc được — cấp quyền chat cho họ trong phân quyền CRM trước." },
                    statusCode: StatusCodes.Status400BadRequest);

            // ĐỘI TRỰC chỉ ràng buộc người KHÔNG PHẢI quản trị — đúng như đặc tả mục 9 phát biểu
            // ("không admin không gán được việc cho người ngoài đội trực"), và mục 7.1 đã nói
            // đường giao việc ở CHẾ ĐỘ THỦ CÔNG chính là "admin giao xuống".
            //
            // Áp luật này cho cả admin thì chế độ thủ công — chế độ MẶC ĐỊNH, nơi đội trực
            // thường để trống vì đội trực vốn sinh ra cho xoay vòng — hoàn toàn không giao việc
            // được: admin bấm giao, nhận 400 "chưa cấu hình đội trực", trong khi thứ họ muốn
            // chẳng liên quan gì tới xoay vòng. Đo trên staging 08/09/2026: đúng y như vậy.
            //
            // Đội trực là danh sách do chính admin đặt ra và sửa được bất cứ lúc nào; chặn họ
            // bằng luật của chính họ là phiền phức không đổi lấy an toàn nào.
            // ⚠️ VÀ CHỈ RÀNG BUỘC Ở CHẾ ĐỘ XOAY VÒNG (chốt 08/09/2026, chủ dự án).
            //
            // Đội trực là VÒNG QUAY CHIA VIỆC — nó tồn tại để trả lời câu "tới lượt ai". Ở chế
            // độ THỦ CÔNG không có lượt nào cả: người có quyền thì giao cho người mình muốn.
            // Đem một danh sách sinh ra cho xoay vòng đi chặn việc giao tay là mượn luật của
            // việc này áp cho việc khác.
            //
            // Đây cũng là điều kiện để MÀN HÌNH CẤU HÌNH giấu hẳn khối đội trực ở chế độ thủ
            // công. Nếu chỉ giấu giao diện mà giữ luật này thì nhân viên thường bị chặn bởi một
            // danh sách họ không thấy, không sửa được, và quản trị cũng không còn chỗ nào để mở
            // ra xem — hỏng nặng hơn hẳn so với trước khi giấu.
            var chAssign = await assign.LayCauHinhAsync(a.TenantId, ct);
            if (!await SessionAuth.IsQuanTriChatAsync(a.SessionId, sessions, ct)
                && chAssign?.Mode == CheDoPhanCong.XoayVong)
            {
                if (chAssign.MemberIds.Length == 0)
                    // Câu lỗi khác hẳn "không có trong đội trực": ở đây KHÔNG có ai trong đội
                    // trực để so, nói "người này sai" là đổ lỗi nhầm chỗ. Và nhân viên thường
                    // KHÔNG vào được màn hình cấu hình, nên câu chỉ đường phải là "nhờ quản trị".
                    return Results.Json(new { error = "Đội trực chat chưa được cấu hình — nhờ quản trị thêm người vào Cấu hình phân công trước khi giao việc." },
                        statusCode: StatusCodes.Status400BadRequest);
                if (!chAssign.MemberIds.Contains(ma))
                    return Results.Json(new { error = "Người này không có trong đội trực chat" },
                        statusCode: StatusCodes.Status400BadRequest);
            }

            await repo.AssignAsync(a.TenantId, id, userId: ma, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "chuyen-viec",
                new JsonObject { ["cho"] = ma }.ToJsonString(), ct);
            // Phát giá trị SAU khi đổi, không phải giá trị đọc lúc đầu handler — phát nhầm giá trị
            // cũ thì người vừa được giao không nhận sự kiện.
            var saoKhiGiao = await repo.GetConversationAsync(a.TenantId, id, NguoiXem.HeThong, ct);
            if (saoKhiGiao is null)
                log.LogWarning("[chat/assign] đọc lại hội thoại {H} sau khi CHUYỂN VIỆC ra null " +
                    "— sự kiện phát đi mang AssignedUserId=null", id);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = saoKhiGiao?.AssignedUserId });
            return Results.Json(new { ok = true, assignedUserId = ma }, Web);
        });

        // NHẬN VIỆC CHO CHÍNH MÌNH — đường riêng, KHÔNG tham số thân.
        //
        // ⚠️ Vì sao KHÔNG gộp vào POST /assign bằng "thân rỗng thì là nhận việc". Đã thử, và đã
        // hỏng suốt: tham số thân của minimal API — kể cả khai kiểu có dấu hỏi (`AssignReq?`) —
        // vẫn gắn AcceptsMetadata("application/json") vào route, và AcceptsMatcherPolicy LOẠI
        // route khỏi danh sách ứng viên khi request không mang header Content-Type. Request
        // không tới được handler; nó rơi xuống MapFallback (trang SPA), nên nút "Nhận chăm sóc"
        // nhận về 404 kèm một trang HTML — bấm nút KHÔNG có gì xảy ra, không lỗi nào hiện ra.
        // Đo trên staging 08/09/2026: thiếu Content-Type → 404; có Content-Type + thân rỗng → 200.
        //
        // Sửa bằng cách bắt client nhớ đặt header là đặt cược vào trí nhớ người viết giao
        // diện. Route KHÔNG CÓ THAM SỐ THÂN thì không có AcceptsMetadata, nên không có gì để
        // loại — cùng lối DELETE .../assign (nhả việc) đã đi từ trước.
        //
        // Không chốt canh văn bản nguồn nào thấy được lỗi đó: nó là hành vi của KHUNG, không
        // phải của mã ta viết. Đây là ca biện minh cho bộ kiểm thử chạy request thật.
        // ── Ghi nhận chăm sóc → hàng đợi hành động CRM ──────────────────────────
        //
        // THẢ DÒNG, không gọi CRM. Chủ dự án chốt 11/09/2026: mọi thứ ghi sang hệ ngoài để lại,
        // lưu trên hệ chat trước để xem và chuẩn hoá. Hàng đợi dbo.CrmActionQueue đã có sẵn và
        // chính proxy sở hữu schema; worker app-side đã biết xử lý loại việc create-appointment.
        //
        // Route KHÔNG có thân — xem chú thích ở đường suggest bên dưới.
        g.MapPost("/conversations/{id:long}/care-log", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, CrmActionQueueRepository hangDoi,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v)
                return Results.NotFound();

            var lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);

            // KHÔNG đòi phải nối khách CRM trước (chủ dự án chốt 12/09/2026). Nối được thì gửi
            // kèm mã khách; chưa nối thì gửi những gì bắt được — tên, số điện thoại, email — và
            // phía dịch vụ tự lo phần khớp hoặc tạo mới.
            //
            // Bản trước từ chối thẳng khi chưa nối. Nó ĐÚNG về mặt hợp đồng CRM nhưng SAI về
            // nghiệp vụ: hầu hết hội thoại không bao giờ được nối tay, nên tính năng gần như
            // không bao giờ dùng được — chính vì thế chủ dự án không thấy nút ở đâu cả.
            var maKhach = lienHe?.CrmCustomerId ?? 0;

            var tin = await repo.ListMessagesAsync(a.TenantId, id, 80, ct);
            // Ưu tiên tên khách TỰ KHAI trong đoạn chat: kênh thường chỉ cho biệt danh, còn tên
            // khách tự gõ mới là tên đi vào hồ sơ.
            var ten = lienHe?.StatedName ?? lienHe?.DisplayName ?? v.DisplayName ?? v.ContactExternalId;

            // Gói tin theo ĐÚNG hợp đồng docs/crm-action-contract/README.md §3 — worker gửi thẳng
            // làm thân request, không dựng lại. Sai một tên khoá ở đây là worker ném lúc bóc.
            var goiTin = JsonSerializer.Serialize(new
            {
                // 0 = chưa nối. Phía dịch vụ nhìn số điện thoại và tên để tự khớp hoặc tạo mới.
                customerId = maKhach,
                careTitle = "Chat: " + ten,
                careDetail = ChatRules.SummarizeForCareLog(tin),
                careStartTime = (string?)null,
                careEndTime = (string?)null,
                status = 1,
                appointmentReminder = 0,
                bookingTicketId = (long?)null,
                customerName = ten,
                customerPhone = lienHe.Phone,
            }, Web);

            var maViec = await hangDoi.EnqueueAsync(new CrmActionInput(
                a.TenantId, a.Username, CrmActionKind.CreateAppointment, goiTin,
                Action: CrmActionOrigin.CustomerCare, ReferId: id.ToString()), ct);

            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "cham-soc",
                new JsonObject { ["maViec"] = maViec }.ToJsonString(), ct);

            return Results.Json(new { id = maViec, trangThai = "dang-cho" }, Web);
        });

        // ── Cơ hội bán hàng (= BookingTicket) → hàng đợi ────────────────────────
        //
        // BẢN NHÁP Cơ hội — để hộp thoại bày ra cho người dùng xem và sửa TRƯỚC khi gửi.
        //
        // Vì sao cần một đường riêng chứ không để giao diện tự dựng: phần nội dung phiếu là tóm
        // tắt đoạn chat, do luật thuần ChatRules.SummarizeForTicket sinh ra ở máy chủ. Chép luật
        // đó sang .jsx là có hai bản, và bản người dùng xem sẽ khác bản thật sự được gửi đi.
        g.MapGet("/conversations/{id:long}/booking-ticket/draft", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v)
                return Results.NotFound();

            var lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);
            var tin = await repo.ListMessagesAsync(a.TenantId, id, 60, ct);
            var ten = lienHe?.StatedName ?? lienHe?.DisplayName ?? v.DisplayName ?? v.ContactExternalId;
            var duongDan = $"{ctx.Request.Scheme}://{ctx.Request.Host}/chat-inbox?hoi-thoai={id}";

            return Results.Json(new
            {
                tenPhieu = "Chat: " + ten,
                // Hai ô BẮT BUỘC. Chỉ hai ô này mình điền hộ được; phần còn lại người trực tự
                // nhập vì hộp thư không có cách nào biết (chủ dự án 12/09/2026).
                tenKH = ten,
                soDienThoaiKH = lienHe?.Phone,
                emailKH = lienHe?.Email,
                diaChiKH = (string?)null,
                noiDungPhieu = ChatRules.SummarizeForTicket(tin, 20, duongDan),

                // Số lượng và giá mặc định 0 (chủ dự án chốt 12/09/2026). Tôi từng để trống
                // với lập luận "điền 0 thì người ta bấm gửi luôn và phiếu mang giá sai" — nhưng
                // ô trống cũng gửi được y như vậy, chỉ khác là người nhập phải gõ thêm ba số 0
                // cho mọi phiếu chưa chốt giá. Đổi một phiền phức chắc chắn lấy một rủi ro mơ hồ.
                soLuong = 1, gia = 0m,
                quantityChild = 0, giaChild = 0m,
                quantityBaby = 0, giaBaby = 0m,

                // Mặc định là NGƯỜI ĐANG PHỤ TRÁCH hội thoại — người hiểu câu chuyện nhất. Sửa
                // được ở hộp thoại.
                nguoiPhuTrachs = v.AssignedUserId,

                // Hai thứ dưới CHỈ ĐỂ ĐỌC.
                nguonPhieu = "chat-" + ChatRules.ChannelSlug((ChatChannel)v.Channel),
                idKhachHang = lienHe?.CrmCustomerId ?? 0,
                tenKhachCrm = lienHe?.CrmCustomerName,
            }, Web);
        });

        // Hợp đồng gói tin ở docs/crm-action-contract/README.md §3b. KHÔNG có cờ tính năng riêng:
        // xem chú thích trong FeatureFlags — đây là một việc của hộp thư chat, không phải tính
        // năng tách rời để ra mắt riêng. Ai được làm thì do quyền CH_TAO_MOI của CRM quyết.
        //
        // Route NÀY có thân (tiêu đề phiếu người trực tự đặt) nên giao diện PHẢI gửi
        // Content-Type: application/json. Thân là record không nullable, như AssignReq.
        g.MapPost("/conversations/{id:long}/booking-ticket", async (long id, CreateTicketReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, CrmActionQueueRepository hangDoi,
            IConfiguration cfg, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v)
                return Results.NotFound();

            // Kiểm quyền TRƯỚC khi thả dòng. CRM không kiểm ở CreateAsync (web cũ gác ở tầng màn
            // hình) nên đây là chốt duy nhất — và worker không kiểm thay được, nó chạy bằng quyền
            // riêng và không biết ai đã bấm nút.
            if (!await SessionAuth.CanCreateTicketAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenCreateTicket();

            var lienHe = await repo.GetContactAsync(a.TenantId, v.Channel, v.ContactExternalId, ct);

            // KHÔNG đòi nối khách CRM trước — xem chú thích cùng nội dung ở đường care-log.
            // Nối rồi thì gửi kèm mã; chưa nối thì gửi tên + số điện thoại bắt được trong đoạn
            // chat, phía dịch vụ tự khớp hoặc tạo khách mới.
            var maKhach = lienHe?.CrmCustomerId ?? 0;
            var ten = lienHe?.StatedName ?? lienHe?.DisplayName ?? v.DisplayName ?? v.ContactExternalId;

            // TÊN và SỐ ĐIỆN THOẠI là bắt buộc (chủ dự án 12/09/2026). Kiểm ở đây chứ không chỉ
            // ở giao diện: hộp thoại là một lối vào, không phải lối duy nhất.
            var tenGui = Gon(body.TenKH) ?? ten;
            var soGui = Gon(body.SoDienThoaiKH) ?? lienHe?.Phone;
            if (string.IsNullOrWhiteSpace(tenGui) || string.IsNullOrWhiteSpace(soGui))
                return Results.Json(new
                {
                    error = "Cơ hội cần đủ tên khách và số điện thoại. Bổ sung rồi gửi lại.",
                }, Web, statusCode: StatusCodes.Status400BadRequest);

            var tieuDe = string.IsNullOrWhiteSpace(body.TenPhieu) ? "Chat: " + ten : body.TenPhieu!.Trim();
            var tin = await repo.ListMessagesAsync(a.TenantId, id, 60, ct);
            var duongDan = $"{ctx.Request.Scheme}://{ctx.Request.Host}/chat-inbox?hoi-thoai={id}";

            // NGUỒN PHIẾU: gửi một ĐỊNH DANH TỰ MÔ TẢ, worker bên app tự chuẩn hoá về mã số của
            // CRM (chủ dự án chốt 12/09/2026: "cứ bắn gì định danh thì bắn").
            //
            // Trước đó chỗ này đọc một mã SỐ từ cấu hình, mặc định 1 — một con số tôi tự chọn mà
            // không ai biết nghĩa, và nếu CRM đang dùng 1 cho việc khác thì mọi Cơ hội từ chat bị
            // gắn sai nguồn trong im lặng.
            //
            // Kèm tên KÊNH chứ không chỉ "chat": báo cáo cần trả lời được "Cơ hội đến từ Zalo hay
            // từ Facebook", mà đó là câu hỏi kinh doanh thật, hỏi sau thì không truy lại được.
            var nguonPhieu = "chat-" + ChatRules.ChannelSlug((ChatChannel)v.Channel);

            var goiTin = JsonSerializer.Serialize(new
            {
                // 0 = chưa nối khách. Kèm tên và số để phía dịch vụ tự khớp hoặc tạo mới —
                // đó là lý do hai trường dưới không bao giờ được bỏ trống khi mình có dữ liệu.
                idKhachHang = maKhach,
                // Ưu tiên thứ NGƯỜI DÙNG đã sửa trong hộp thoại; bỏ trống thì lùi về dữ liệu
                // mình tự bắt được. Họ nhìn thấy bản nháp trước khi gửi nên sửa của họ có thẩm
                // quyền hơn suy đoán của máy.
                tenKH = Gon(body.TenKH) ?? ten,
                soDienThoaiKH = Gon(body.SoDienThoaiKH) ?? lienHe?.Phone,
                emailKH = Gon(body.EmailKH) ?? lienHe?.Email,
                diaChiKH = Gon(body.DiaChiKH),
                tenPhieu = tieuDe,
                noiDungPhieu = Gon(body.NoiDungPhieu) ?? ChatRules.SummarizeForTicket(tin, 20, duongDan),
                nguonPhieu,

                // Số lượng và giá do người trực nhập. Không có thì gửi số tối thiểu hợp lệ chứ
                // không gửi null: SoLuong bên CRM là int không nullable.
                soLuong = body.SoLuong is > 0 ? body.SoLuong.Value : 1,
                gia = body.Gia,
                quantityChild = body.QuantityChild is > 0 ? body.QuantityChild.Value : 0,
                giaChild = body.GiaChild,
                quantityBaby = body.QuantityBaby is > 0 ? body.QuantityBaby.Value : 0,
                giaBaby = body.GiaBaby,

                // ⚠️ CHUỖI CSV, không phải mảng — CreateBookingTicketRequest.NguoiPhuTrachs khai
                // là string. Bản trước gửi mảng int, và worker sẽ ném lúc bóc. Mặc định là người
                // đang phụ trách hội thoại; rỗng thì để CRM tự xử.
                nguoiPhuTrachs = Gon(body.NguoiPhuTrachs)
                                 ?? (v.AssignedUserId is { } nv ? nv.ToString() : null),
            }, Web);

            var maViec = await hangDoi.EnqueueAsync(new CrmActionInput(
                a.TenantId, a.Username, CrmActionKind.CreateBookingTicket, goiTin,
                Action: CrmActionOrigin.SalesOpportunity, ReferId: id.ToString()), ct);

            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "tao-co-hoi",
                new JsonObject { ["maViec"] = maViec, ["tenPhieu"] = tieuDe }.ToJsonString(), ct);

            return Results.Json(new { id = maViec, trangThai = "dang-cho" }, Web);
        });

        // Các lượt chăm sóc đã ghi TỪ hội thoại này, kèm trạng thái đồng bộ. Người trực bấm nút
        // xong phải thấy việc của mình đang ở đâu, không thì họ bấm lại lần nữa.
        g.MapGet("/conversations/{id:long}/care-log", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, CrmActionQueueRepository hangDoi,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null)
                return Results.NotFound();

            var ds = await hangDoi.ListByReferAsync(a.TenantId, id.ToString(), ct: ct);
            return Results.Json(new
            {
                items = ds.Select(x => new
                {
                    x.Id, x.Action, x.Status, x.CreatedUtc, x.ProcessedUtc, x.ErrorMessage,
                }),
            }, Web);
        });

        // Bản nháp trả lời cho NHÂN VIÊN. Cùng bộ sinh với bot (ChatReplyComposer) nên cùng khung
        // cấm bịa giá/lịch/số chỗ, cùng lời dặn công ty, cùng model, cùng cách đếm hạn mức.
        //
        // KHÔNG có tham số thân — kể cả một record nullable cũng gắn AcceptsMetadata vào route,
        // và request thiếu Content-Type bị loại ở tầng ĐỊNH TUYẾN rồi rơi xuống trang SPA: 404 kèm
        // HTML, bấm nút không có gì xảy ra và không lỗi nào hiện. Đã trả giá một lần ngày
        // 08/09/2026 với nút "Nhận chăm sóc".
        // `tone` đi bằng CHUỖI TRUY VẤN, không phải thân. Tham số thân của minimal API gắn
        // AcceptsMetadata("application/json") vào route, và request thiếu Content-Type bị loại
        // ngay ở tầng định tuyến rồi rơi xuống trang SPA — nút bấm nhận 404 kèm HTML, không có gì
        // xảy ra và không lỗi nào hiện ra. Đã trả giá đúng kiểu đó ở nút "Nhận chăm sóc"
        // (08/09/2026). Tham số chuỗi truy vấn KHÔNG gắn metadata đó nên an toàn.
        g.MapPost("/conversations/{id:long}/suggest", async (long id, string? tone, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo,
            Services.Chat.Inbox.ChatReplyComposer soan, ChatBotSettingsRepository botCfg,
            RedisStore redis, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v)
                return Results.NotFound();

            var cfg = await botCfg.GetAsync(a.TenantId, ct);
            // Truyền phiên của CHÍNH nhân viên đang bấm: bản nháp tra dữ liệu tour theo đúng quyền
            // người đó trên ERP, không phải quyền của một tài khoản dùng chung.
            var ra = await soan.SuggestAsync(a.TenantId, v, cfg, ct, tone, a.SessionId);

            // Giữ lại bản nháp để người soạn quay lại còn thấy — xem chú thích KhoaNhapAi.
            if (ra.Text is { Length: > 0 })
            {
                var khoa = await KhoaNhapAiAsync(a, id, sessions, ct);
                if (khoa is not null)
                    redis.Set(khoa, JsonSerializer.Serialize(
                        new NhapAiLuu(ra.Text, DateTime.UtcNow, v.LastActivityAt), Web),
                        NhapAiSong);
            }

            // Mỗi lý do một câu riêng. Gộp hết thành "không gợi ý được" là bắt người trực đoán
            // xem nên chờ, nên tạm dừng bot, hay nên báo quản trị nạp thêm lượt.
            var loiNhan = ra.Outcome switch
            {
                Services.Chat.Inbox.Suggestion.NothingNewFromCustomer =>
                    "Khách chưa nhắn gì mới — chưa có câu nào để trả lời.",
                Services.Chat.Inbox.Suggestion.BotIsHandlingIt =>
                    "Trợ lý đang trả lời câu này. Muốn tự trả lời thì bấm Tạm dừng trợ lý trước.",
                Services.Chat.Inbox.Suggestion.AiFailed =>
                    "Chưa soạn được lúc này — có thể công ty đã hết lượt AI. Thử lại sau ít phút.",
                _ => null,
            };

            // 200 cho MỌI ca, kèm lý do. Ba ca kia không phải lỗi của người bấm và cũng không
            // phải lỗi hệ thống — trả 4xx thì lớp authedFetch chung coi là hỏng, mà 401 ở đó còn
            // kéo theo đăng xuất toàn cục.
            return Results.Json(new { ket = ra.Outcome.ToString(), chu = ra.Text, loiNhan }, Web);
        });

        // Bản nháp ĐÃ SOẠN của chính người đang xem, nếu còn. Không có thì trả `chu = null` chứ
        // KHÔNG trả 404: "chưa soạn nháp nào" là trạng thái bình thường nhất của mọi hội thoại,
        // mà 404 đi qua lớp authedFetch chung sẽ thành một lượt báo hỏng không đáng có.
        g.MapGet("/conversations/{id:long}/suggest", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, RedisStore redis, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v)
                return Results.NotFound();

            var khoa = await KhoaNhapAiAsync(a, id, sessions, ct);
            var json = khoa is null ? null : redis.Get(khoa);
            if (json is null) return Results.Json(new { chu = (string?)null }, Web);

            NhapAiLuu? luu = null;
            try { luu = JsonSerializer.Deserialize<NhapAiLuu>(json, Web); } catch { /* đệm hỏng = chưa có */ }
            if (luu is null || string.IsNullOrWhiteSpace(luu.Chu))
                return Results.Json(new { chu = (string?)null }, Web);

            // Hội thoại đã nhúc nhích kể từ lúc soạn — khách nhắn thêm, hoặc đồng nghiệp đã trả
            // lời. Vẫn TRẢ bản nháp (người soạn có thể vẫn dùng được phần lớn), nhưng nói thẳng
            // là nó cũ. Im lặng thì nhân viên gửi một câu trả lời cho tin nhắn đã bị thay thế.
            return Results.Json(new
            {
                chu = luu.Chu,
                luc = luu.Luc,
                cu = v.LastActivityAt > luu.MocHoiThoai,
            }, Web);
        });

        // Bỏ nháp. Idempotent — bấm hai lần vẫn 200, không có gì để hỏng.
        g.MapDelete("/conversations/{id:long}/suggest", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, RedisStore redis, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            var khoa = await KhoaNhapAiAsync(a, id, sessions, ct);
            if (khoa is not null) redis.Delete(khoa);
            return Results.Json(new { ok = true }, Web);
        });

        g.MapPost("/conversations/{id:long}/assign/me", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.assign");
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            // Mã lấy từ PHIÊN, không lấy từ request: để client tự khai thì ai cũng "nhận việc"
            // hộ người khác được.
            var maToi = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            // Không có mã người thì KHÔNG nhận được — ClaimConversationAsync đòi một người
            // cụ thể để gán, "nhận việc mà không biết ai nhận" là vô nghĩa.
            if (maToi is null) return ThieuMaNhanVien();
            var soDong = await repo.ClaimConversationAsync(a.TenantId, id, maToi.Value, ct);
            if (soDong == 0)
            {
                // 200 im lặng là kiểu hỏng tệ nhất: giao diện người thua vẫn hiện "của tôi",
                // rồi hai người cùng trả lời một khách. Trả MÃ, không trả tên — giao diện tra
                // tên từ danh sách nhân viên nó vốn đã nạp (đặc tả mục 4b).
                var dangGiu = await repo.AssigneeOfAsync(a.TenantId, id, ct);
                return Results.Json(new { error = "Người khác đang xử lý hội thoại này", assignedTo = dangGiu },
                    statusCode: StatusCodes.Status409Conflict);
            }
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "nhan-viec", null, ct);
            // Phát giá trị SAU khi đổi — đọc lại bằng NguoiXem.HeThong (không lọc theo quyền
            // xem) vì người vừa nhận việc có thể không còn thấy hội thoại này bằng phạm vi cũ.
            var saoKhiNhan = await repo.GetConversationAsync(a.TenantId, id, NguoiXem.HeThong, ct);
            // null ở đây nghĩa là đọc lại HỤT (mất kết nối CSDL, hoặc dòng biến mất giữa hai
            // lượt) — ?. bên dưới lặng lẽ biến thành AssignedUserId=null nếu không log, và sự
            // kiện đó coi như "chưa ai phụ trách" thay vì báo lỗi. Ghi cảnh báo để không chết câm.
            if (saoKhiNhan is null)
                log.LogWarning("[chat/assign] đọc lại hội thoại {H} sau khi NHẬN VIỆC ra null " +
                    "— sự kiện phát đi mang AssignedUserId=null", id);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = saoKhiNhan?.AssignedUserId });
            // assignedTo là MÃ (int?), giống hệt kiểu ở nhánh 409 bên trên (dangGiu) — trước
            // đây nhánh này trả TÊN ĐĂNG NHẬP (chuỗi) trong khi nhánh 409 trả MÃ (số), hai
            // hình dạng khác nhau cho cùng một trường ở hai nhánh của CÙNG MỘT route.
            return Results.Json(new { ok = true, assignedTo = maToi, assignedUserId = maToi }, Web);
        });

        // Nhả việc — trả hội thoại về hàng chờ chung. Tách khỏi POST vì "không thân = nhận việc"
        // và "nhả việc" là hai ý khác hẳn nhau: nhét cả hai vào một route JSON body (khoá userId
        // vắng mặt so với khoá mang giá trị null) từng buộc phải đọc thân thô để phân biệt, mà
        // đọc thân thô lại kéo theo rủi ro phụ thuộc header Content-Type của client. DELETE
        // không cần thân — hết mơ hồ tại gốc. Cùng lối với /follow (POST theo dõi, DELETE bỏ).
        g.MapDelete("/conversations/{id:long}/assign", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            ILoggerFactory lf, CancellationToken ct) =>
        {
            var log = lf.CreateLogger("chat.assign");
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            await repo.AssignAsync(a.TenantId, id, userId: null, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "nha-viec", null, ct);
            // Phát giá trị SAU khi đổi, không phải giá trị đọc lúc đầu handler — phát nhầm giá trị
            // cũ thì người vừa bị gỡ vẫn nhận sự kiện "vẫn của tôi".
            var saoKhiGiao = await repo.GetConversationAsync(a.TenantId, id, NguoiXem.HeThong, ct);
            if (saoKhiGiao is null)
                log.LogWarning("[chat/assign] đọc lại hội thoại {H} sau khi NHẢ VIỆC ra null " +
                    "— sự kiện phát đi mang AssignedUserId=null", id);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = saoKhiGiao?.AssignedUserId });
            return Results.Json(new { ok = true, assignedUserId = (int?)null }, Web);
        });

        g.MapPatch("/conversations/{id:long}/status", async (long id, StatusReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (!Enum.IsDefined(typeof(ChatStatus), body.Status))
                return Results.BadRequest(new { error = "Trạng thái không hợp lệ" });
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            await repo.SetStatusAsync(a.TenantId, id, (ChatStatus)body.Status, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "doi-trang-thai",
                new JsonObject { ["trangThai"] = body.Status }.ToJsonString(), ct);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = v.AssignedUserId });
            return Results.Json(new { ok = true }, Web);
        });

        // ── Nhãn và ghi chú của khách ───────────────────────────────────────
        //
        // Gắn theo KHÁCH chứ không theo hội thoại: khách nhắn lại sau ba tháng vẫn còn nhãn cũ,
        // còn gắn theo hội thoại thì mỗi lần mở hội thoại mới là mất hết — đúng lúc cần nhất.
        // ── Danh mục nhãn của công ty ────────────────────────────────────────
        // ĐỌC thì ai cũng được: thanh nhãn trên khung chat cần danh mục để vẽ, giấu đi thì người
        // trực không gắn được nhãn nào. GHI cũng để ai cũng được — nhãn là công cụ làm việc hằng
        // ngày của người trực, bắt xin quản trị mỗi lần nghĩ ra một nhãn mới thì họ quay lại gõ
        // tự do và danh mục thành vô dụng. XOÁ mới cần cân nhắc (gỡ nhãn khỏi mọi khách).
        g.MapGet("/tags", async (HttpContext ctx, TkSessionStore sessions, ChatRepository repo,
            CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();
            return Results.Json(new { items = await repo.ListTagCatalogAsync(a.TenantId, ct) }, Web);
        });

        g.MapPost("/tags", async (TagCatalogReq body, HttpContext ctx, TkSessionStore sessions,
            ChatRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();

            var ten = (body?.Name ?? "").Trim();
            // Chuẩn hoá DÙNG CHUNG với đường gắn nhãn cho khách — cùng một hàm, nếu không thì
            // nhãn tạo từ danh mục và nhãn gõ tay ở khung chat sinh ra hai slug khác nhau cho
            // cùng một chữ, và chúng không bao giờ gặp nhau.
            var slug = ChatRules.NormalizeSlug(ten);
            if (slug.Length == 0) return Results.BadRequest(new { error = "Tên nhãn không hợp lệ" });

            return Results.Json(await repo.UpsertTagAsync(a.TenantId, slug, ten, ct), Web);
        });

        g.MapDelete("/tags/{id:long}", async (long id, HttpContext ctx, TkSessionStore sessions,
            ChatRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();

            var goBo = await repo.DeleteTagAsync(a.TenantId, id, ct);
            // null = không có nhãn đó TRONG CÔNG TY NÀY. Trả 404 chứ không im lặng báo ok: nhãn
            // của công ty khác cũng rơi vào đây, và "ok" cho một lệnh không làm gì là nói dối.
            if (goBo is null) return Results.NotFound();
            return Results.Json(new { ok = true, removedFrom = goBo.Value }, Web);
        });

        g.MapGet("/conversations/{id:long}/tags", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();
            return Results.Json(new
            {
                items = await repo.ListTagsAsync(a.TenantId, v.Channel, v.ContactExternalId, ct),
            }, Web);
        });

        // Hỏi LẠI nhà cung cấp tên + ảnh của khách, ngay lúc bấm.
        //
        // Đường tự động chỉ chạy khi có tin MỚI đến (xem ChatInboundService), nên những hội thoại
        // đã có từ trước sẽ không bao giờ có tên — cứ phải ngồi chờ khách nhắn lại. Với Zalo thì
        // đó là TẤT CẢ hội thoại cũ, vì kênh này mới được cài hàm hỏi hồ sơ ngày 02/10/2026.
        //
        // Trả về đúng những gì nhà cung cấp nói, kể cả khi không lấy được — người trực cần phân
        // biệt "kênh không cho hỏi" với "khách không có tên", hai việc khác hẳn nhau.
        g.MapPost("/conversations/{id:long}/refresh-profile", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, IEnumerable<IChatChannelAdapter> boNoi,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            var kenh = (ChatChannel)v.Channel;
            var bo = boNoi.FirstOrDefault(x => x.Channel == kenh);
            if (bo is null) return Results.Json(new { ok = false, error = "Kênh này chưa có bộ nối" }, Web);

            var hoSo = await bo.ContactProfileAsync(a.TenantId, v.AccountId, v.ContactExternalId, ct);
            if (hoSo is null)
                return Results.Json(new
                {
                    ok = false,
                    error = "Nhà cung cấp không trả về hồ sơ. Xem nhật ký máy chủ để biết lý do.",
                }, Web);

            // Lưu URL thô; worker soi ảnh sẽ tự kéo về kho mình sau (xem AvatarToMirror) — không
            // nhân bản logic soi ảnh ở đây.
            await repo.UpsertContactAsync(a.TenantId, kenh, v.ContactExternalId,
                hoSo.Name, hoSo.AvatarUrl, dongMocHoSo: true, ct: ct);
            return Results.Json(new { ok = true, name = hoSo.Name, avatarUrl = hoSo.AvatarUrl }, Web);
        });

        g.MapPost("/conversations/{id:long}/tags", async (long id, TagReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            // Chuẩn hoá DÙNG CHUNG với lệnh gọi mẫu trả lời nhanh — cùng vấn đề, cùng lời giải.
            // Ghi thô thì "Khách VIP" và "khach vip" thành hai nhãn khác nhau.
            var goc = (body?.Tag ?? "").Trim();
            var nhan = ChatRules.NormalizeSlug(goc);
            if (nhan.Length == 0) return Results.BadRequest(new { error = "Nhãn không hợp lệ" });

            await repo.AddTagAsync(a.TenantId, v.Channel, v.ContactExternalId, nhan, ct);
            // Nhãn gõ tay ở khung chat cũng VÀO DANH MỤC. Không làm bước này thì danh mục chỉ
            // biết những nhãn tạo từ màn quản lý, còn nhãn người trực nghĩ ra trong lúc làm việc
            // thì nằm ngoài — và lần sau không ai bấm chọn lại được, phải gõ đúng y như cũ.
            // Giữ chữ NGUYÊN BẢN có dấu làm tên hiện; slug vẫn là danh tính.
            await repo.UpsertTagAsync(a.TenantId, nhan, goc, ct);
            return Results.Json(new { ok = true, tag = nhan }, Web);
        });

        g.MapDelete("/conversations/{id:long}/tags/{tag}", async (long id, string tag, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            // Chuẩn hoá cả lúc XOÁ: nhãn nằm trên đường dẫn nên trình duyệt/người dùng có thể gửi
            // bản có dấu, mà trong CSDL chỉ có bản đã chuẩn hoá — không chuẩn hoá là xoá trượt.
            var xoa = await repo.RemoveTagAsync(a.TenantId, v.Channel, v.ContactExternalId,
                ChatRules.NormalizeSlug(tag), ct);
            return Results.Json(new { ok = true, removed = xoa }, Web);
        });

        g.MapGet("/conversations/{id:long}/notes", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();
            return Results.Json(new
            {
                items = await repo.ListNotesAsync(a.TenantId, v.Channel, v.ContactExternalId, 50, ct),
            }, Web);
        });

        g.MapPost("/conversations/{id:long}/notes", async (long id, NoteReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (string.IsNullOrWhiteSpace(body?.Body))
                return Results.BadRequest(new { error = "Chưa nhập nội dung ghi chú" });
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            var maGhiChu = await repo.AddNoteAsync(a.TenantId, v.Channel, v.ContactExternalId,
                a.Username, body.Body.Trim(), ct);
            return Results.Json(new { ok = true, id = maGhiChu }, Web);
        });

        g.MapDelete("/conversations/{id:long}/notes/{noteId:long}", async (long id, long noteId,
            HttpContext ctx, TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();
            return Results.Json(new { ok = true, removed = await repo.RemoveNoteAsync(a.TenantId, noteId, ct) }, Web);
        });

        // ── Nối khách chat với khách CRM ────────────────────────────────────
        //
        // Nối TAY, KHÔNG đoán tự động: ghép theo tên sai thường xuyên (trùng tên là chuyện bình
        // thường ở khách du lịch), còn ghép theo số điện thoại thì Zalo/Messenger không cho biết
        // số trừ khi khách tự nhắn. Nối tay đúng 100% và làm được ngay; tự động để sau khi đã có
        // dữ liệu thật xem tỉ lệ trùng thế nào.
        /// <param name="auto">Lượt TỰ ĐỘNG (giao diện tự tra theo số bắt được trong đoạn chat) hay
        ///   lượt người dùng TỰ GÕ TÌM. Chỉ lượt tự động mới được đệm — xem chú thích dưới.</param>
        g.MapGet("/conversations/{id:long}/crm-search", async (long id, string? q, bool? auto,
            HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            TourKitCustomerSource khach, RedisStore redis, ILoggerFactory lf, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();
            if (string.IsNullOrWhiteSpace(q)) return Results.Json(new { items = Array.Empty<object>() }, Web);

            // ── Đệm, CHỈ cho lượt tự động ───────────────────────────────────────────────────
            //
            // Đo ngày 14/09/2026: đường này mất ~1.500ms (5 lượt liên tiếp cùng một số: 1994 · 947
            // · 1712 · 911 · 1560), chậm gấp ~26 lần đường chậm nhì của cả cụm chat. Nguyên nhân ở
            // phía ERP: /api/ai/customers chạy ~8–9 truy vấn (tìm + bảng loại + bảng nguồn + bảng
            // người tạo + gộp tổng đơn hàng + ngày chăm sóc gần nhất + người phụ trách) cho thứ mà
            // chat chỉ cần bốn trường id/tên/mã/số. Chữa tận gốc là một đường tra nhẹ bên
            // toutkit-app; đệm ở đây là cách chữa tạm.
            //
            // <b>CHỈ lượt TỰ ĐỘNG.</b> Lượt đó người dùng không yêu cầu và không biết là đang chờ.
            // Lượt tự gõ tìm thì KHÔNG đệm: đó là thao tác chủ động, người ta chấp nhận chờ, mà
            // đệm còn gây hại — sửa khách trên CRM rồi tìm lại vẫn ra bản cũ.
            //
            // <b>Khoá PHẢI kẹp mã nhân viên.</b> Lượt tra chạy bằng phiên của chính nhân viên để
            // CRM chặn theo quyền họ (xem chú thích ngay dưới), nên hai người hỏi cùng một số có
            // thể nhận hai kết quả khác nhau. Khoá theo {công ty}:{số} là người xem được cả kho
            // khách hâm nóng đệm rồi người chỉ được xem khách của mình đọc trúng kết quả đó — rò
            // rỉ dữ liệu khách hàng, không phải chuyện hiệu năng.
            //
            // <b>15 phút, không phải 24 giờ.</b> Đây là gợi ý để NỐI khách, mà khách mới được tạo
            // trên CRM ngay trong giờ làm việc; nhân viên vừa tạo khách xong quay lại nối mà không
            // thấy thì tưởng hệ thống hỏng.
            string? khoa = null;
            if (auto == true)
            {
                var maNguoi = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
                // Không tra ra mã thì BỎ QUA việc đệm, không lùi về khoá theo phiên: mã phiên xoay
                // vòng nên mỗi lần đăng nhập lại đẻ một khoá mồ côi sống tới hết hạn mới chết.
                if (maNguoi is not null)
                    khoa = $"chat:crm-tim:{a.TenantId}:{maNguoi}:{q.Trim().ToLowerInvariant()}";
            }
            if (khoa is not null && redis.Get(khoa) is { } daCo)
                return Results.Text(daCo, "application/json; charset=utf-8");

            // Tìm bằng PHIÊN CỦA CHÍNH NHÂN VIÊN, không phải tài khoản dịch vụ — để CRM tự chặn
            // theo quyền của họ. Dùng tài khoản dịch vụ là nhân viên chỉ được xem khách của mình
            // vẫn tra ra cả kho khách của công ty.
            // Đường TRA NHANH, không phải /api/ai/customers. Xem TourKitCustomerSource.LookupAsync:
            // đường kia chạy ~8–9 truy vấn để tính doanh thu, số tour, ngày chăm sóc, người phụ
            // trách — toàn thứ màn hình này không hiện. Đường nhẹ trả đúng bốn trường, một truy vấn.
            //
            // ⚠️ CÓ ĐƯỜNG LÙI, và nó bắt buộc: đường nhẹ nằm ở toutkit-app, deploy theo nhịp RIÊNG
            // của kho đó. Proxy lên trước mà ERP chưa lên là mọi lượt tra hỏng và gợi ý nối khách
            // chết câm. Bỏ đường lùi này SAU KHI ERP đã lên và đã kiểm.
            //
            // Bắt MỌI TourKitApiException chứ không lọc theo mã 404, vì mã không tin được: khi ERP
            // trả 404 kèm thân HTML (đúng ca "route chưa tồn tại"), TourKitApiClient dựng ngoại lệ
            // với Status = 502 CỨNG và nhét mã thật vào câu chữ. Lọc `ex.Status == 404` nên không
            // bao giờ khớp — đã trả giá đúng thế lúc 16:36 ngày 14/09/2026, mọi lượt tra trả 500.
            //
            // Ghi WARN mỗi lần lùi: lùi êm mà im lặng thì đường nhẹ hỏng sau khi deploy cũng không
            // ai biết, chỉ thấy "vẫn chậm như cũ".
            List<TourKitCustomerSource.CustomerLite> kq;
            try
            {
                kq = await khach.LookupAsync(a.SessionId, q.Trim(), 10, ct);
            }
            catch (TourKitApiException ex)
            {
                lf.CreateLogger("chat.crm-search").LogWarning(
                    "Đường tra nhanh /api/ai/customers/lookup hỏng ({Loi}) — lùi về /api/ai/customers. "
                    + "Nếu ERP đã deploy đường nhẹ thì đây là lỗi cần xem, không phải chuyện thường.",
                    ex.Message);
                var cu = await khach.ListAsync(a.SessionId, new(Search: q.Trim()), 1, 10, ct);
                kq = cu.Items.Select(k => new TourKitCustomerSource.CustomerLite(
                        int.TryParse(k.Id, out var m) ? m : 0, k.Name, k.Phone, k.Code)).ToList();
            }
            var ra = new
            {
                items = kq.Select(k => new { id = k.Id, name = k.Name, phone = k.Phone, code = k.Code }),
                total = kq.Count,
            };
            if (khoa is not null)
                redis.Set(khoa, JsonSerializer.Serialize(ra, Web), CrmTimSong);
            return Results.Json(ra, Web);
        });

        // Thân BẮT BUỘC dù "gỡ nối" không có mã khách: gỡ nối gửi {} (khoá customerId vắng mặt
        // ⇒ CustomerId = null), KHÔNG gửi request rỗng. Khai `LinkCrmReq?` cho có vẻ khoan dung
        // là bẫy — tham số thân tuỳ chọn vẫn đòi header Content-Type ở tầng ĐỊNH TUYẾN, nên
        // client nào bỏ thân thật sẽ nhận 404 trang SPA chứ không phải "gỡ nối". Đúng lỗi đã
        // xảy ra với nút "Nhận chăm sóc" (xem chú thích ở POST .../assign/me).
        g.MapPost("/conversations/{id:long}/link-crm", async (long id, LinkCrmReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();

            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is null) return Results.NotFound();

            // Không có customerId = GỠ nối. Gỡ phải làm được: nối nhầm là bot đọc lịch sử mua của
            // người khác rồi nói với khách này, và không có đường lùi thì chỉ còn cách sửa tay CSDL.
            var ma = body.CustomerId;
            var soDong = await repo.LinkCrmAsync(a.TenantId, v.Channel, v.ContactExternalId, ma, ct,
                tenKhach: body.CustomerName?.Trim(), maKhach: body.CustomerCode?.Trim());
            if (soDong == 0) return Results.NotFound();

            await GhiNhatKyAsync(ctx, repo, sessions, a, id, ma is null ? "go-noi-crm" : "noi-crm",
                ma is null ? null : new JsonObject { ["khachCrm"] = ma }.ToJsonString(), ct);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = v.AssignedUserId });
            return Results.Json(new { ok = true, crmCustomerId = ma }, Web);
        });

        // Nhật ký của một hội thoại. Nằm dưới tiền tố /conversations nên đã được OwnedPaths phủ.
        g.MapGet("/conversations/{id:long}/audit", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            // Hội thoại của tenant khác cũng rơi vào đây — không rò rỉ việc id đó có tồn tại hay không.
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            var ds = await repo.ListAuditAsync(a.TenantId, id, 50, ct);
            return Results.Json(new
            {
                items = ds.Select(x => new
                {
                    // userId thay cho tên đăng nhập (đặc tả mục 4b) — null nghĩa là HỆ THỐNG, không
                    // phải "không rõ ai". Giao diện tra tên từ danh sách nhân viên nó vốn đã nạp.
                    x.Id, x.UserId, x.CreatedUtc,
                    // Tên trường JSON giữ nguyên hanhDong/chiTiet vì giao diện đã đọc theo tên đó;
                    // thuộc tính C# thì tiếng Anh theo lối ChatModels.cs. Bí danh nằm ở đây, một
                    // chỗ duy nhất.
                    hanhDong = x.Action,
                    // Trả JSON thô: giao diện tự diễn giải theo hành động, backend không phải biết
                    // cách hiển thị.
                    chiTiet = x.Detail,
                }),
            }, Web);
        });

        g.MapPost("/conversations/{id:long}/read", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            ChatInboundService svc, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();

            // Tra mã TRƯỚC cửa chung. Trả lỗi ở đây KHÔNG lộ gì: nó xảy ra trước khi biết id có
            // tồn tại hay không, nên mọi id đều nhận cùng một câu trả lời — không dựng được oracle
            // mà luật 404-không-403 đang bịt.
            //
            // Không có mã thì BÁO LỖI, đừng bỏ qua trong im lặng: không còn chỗ nào ghi mốc đã đọc
            // nữa (cột user_id là NOT NULL, và cột dùng chung ngày trước đã bị cấm ghi), nên bỏ qua
            // là huy hiệu "chưa đọc" không bao giờ tắt trong khi máy chủ vẫn trả ok — người dùng
            // bấm mãi không hiểu vì sao. Ba đường /unread, /follow, bỏ /follow đã chọn đúng lối này.
            //
            // Giá phải trả: lần đó khách không nhận được dấu "đã xem". Đổi lại là một lỗi nhìn thấy
            // được thay cho một trạng thái hỏng âm thầm.
            var maNguoiXem = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            if (maNguoiXem is null) return ThieuMaNhanVien();

            // Cửa chung TRƯỚC lượt ghi: MarkReadAsync trước đây chạy trước dòng này nên người
            // không được xem vẫn ghi được mốc "đã đọc" cho hội thoại lạ.
            var v = await repo.GetConversationAsync(a.TenantId, id, xem, ct);
            if (v is not null)
            {
                // Theo TỪNG NGƯỜI: đánh dấu chung thì A mở hội thoại là B mất dấu chưa đọc.
                await repo.MarkReadAsync(a.TenantId, id, maNguoiXem.Value, ct);

                // Báo sang kênh khách đã được mở. Chỉ ở ĐÂY, nơi có NGƯỜI THẬT bấm vào — bot đọc
                // mà cũng báo đã xem là nói dối khách.
                if (svc.Adapter((ChatChannel)v.Channel) is { } boNoi)
                    await boNoi.MarkSeenAsync(a.TenantId, v.AccountId, v.ContactExternalId, ct);
            }

            // LUÔN ok=true dù không tồn tại/không được xem — trả khác đi là oracle dò hội thoại
            // người khác (xem quy tắc 404-không-403).
            return Results.Json(new { ok = true }, Web);
        });

        // Đánh dấu CHƯA đọc — trả lại hội thoại cho chính mình hoặc cho người khác nhặt.
        //
        // ⚠️ KHÔNG gọi MarkSeenAsync như đường /read: không nền tảng nào cho "bỏ đã xem". Báo
        // sang kênh một lần nữa còn tệ hơn — khách nhận thêm một tín hiệu đã xem cho tin cũ.
        g.MapPost("/conversations/{id:long}/unread", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            // Không tra ra mã thì KHÔNG đánh dấu được: cột user_id là NOT NULL, và đây là thao
            // tác người dùng CHỦ ĐỘNG bấm — trả ok=false ở đây là nói dối rằng đã làm xong.
            // Cùng câu lỗi với nhánh nhận việc: người dùng cần biết phải đăng nhập lại.
            var maNguoiXem = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            if (maNguoiXem is null) return ThieuMaNhanVien();

            var duoc = await repo.MarkUnreadAsync(a.TenantId, id, maNguoiXem.Value, ct);
            if (duoc)
                await GhiNhatKyAsync(ctx, repo, sessions, a, id, "danh-dau-chua-doc", null, ct);

            // ok=false nghĩa là hội thoại chưa có tin nào của khách — giao diện nói rõ thay vì im.
            return Results.Json(new { ok = duoc }, Web);
        });

        // THU HỒI — rút tin khỏi hàng đợi trước khi nó rời máy chủ. Đây là thu hồi THẬT, vì
        // tin chưa hề được gửi. Hết cửa sổ hoãn thì KHÔNG có đường nào khác trên Meta: họ
        // không cấp API thu hồi cho phía doanh nghiệp. Trả 409 để giao diện nói thật thay vì
        // báo thành công rồi để nhân viên tưởng đã rút lại được và không đi xin lỗi khách.
        g.MapPost("/conversations/{id:long}/messages/{msgId:long}/recall", async (long id,
            long msgId, HttpContext ctx, TkSessionStore sessions, ChatRepository repo,
            ChatAssignRepository assign, ChatInboundService svc, ChatEventBus bus, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            if (await repo.CancelOutboxAsync(a.TenantId, id, msgId, ct))
            {
                await GhiNhatKyAsync(ctx, repo, sessions, a, id, "thu-hoi-tin",
                    new JsonObject { ["tin"] = msgId }.ToJsonString(), ct);
                bus.Publish(new(a.TenantId, id, "doi-trang-thai", msgId) { AssignedUserId = v.AssignedUserId });
                return Results.Json(new { ok = true, recalledOnChannel = false }, Web);
            }

            // Tin đã rời máy chủ. Kênh nào thu hồi THẬT được thì thử — chỉ Telegram.
            var tinDaGui = (await repo.ListMessagesAsync(a.TenantId, id, 300, ct))
                .FirstOrDefault(m => m.Id == msgId);
            if (tinDaGui?.ExternalMsgId is { Length: > 0 } maNgoai
                && svc.Adapter((ChatChannel)v.Channel) is IMessageRecaller boThuHoi
                && DateTime.UtcNow - tinDaGui.CreatedUtc < boThuHoi.RecallWindow
                && await boThuHoi.RecallAsync(a.TenantId, v.AccountId, v.ContactExternalId,
                                              maNgoai, ct))
            {
                await repo.SoftDeleteMessageAsync(a.TenantId, id, msgId, ct);
                await GhiNhatKyAsync(ctx, repo, sessions, a, id, "thu-hoi-tin",
                    new JsonObject { ["tin"] = msgId, ["kenh"] = true }.ToJsonString(), ct);
                bus.Publish(new(a.TenantId, id, "doi-trang-thai", msgId) { AssignedUserId = v.AssignedUserId });
                return Results.Json(new { ok = true, recalledOnChannel = true }, Web);
            }

            return Results.Json(new { error = "Tin đã gửi đi mất rồi — không thu hồi được nữa" },
                Web, statusCode: 409);
        });

        // Xoá tin — CHỈ trong hộp thư mình. Xoá MỀM: dòng vẫn nằm đó, chỉ đóng dấu, vì người
        // trực có thể đã đọc và đã hành động theo câu đó.
        g.MapDelete("/conversations/{id:long}/messages/{msgId:long}", async (long id, long msgId,
            HttpContext ctx, TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign,
            ChatEventBus bus, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            if (!await repo.SoftDeleteMessageAsync(a.TenantId, id, msgId, ct)) return Results.NotFound();
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "xoa-tin",
                new JsonObject { ["tin"] = msgId }.ToJsonString(), ct);
            bus.Publish(new(a.TenantId, id, "doi-trang-thai", msgId) { AssignedUserId = v.AssignedUserId });
            return Results.Json(new { ok = true }, Web);
        });

        // Sửa tin — CHỈ tin chưa ra khỏi máy. Xem ChatRules.CoTheSuaTin: sửa một tin đã gửi là
        // làm hộp thư nói dối về thứ khách thật sự nhận được.
        g.MapPatch("/conversations/{id:long}/messages/{msgId:long}", async (long id, long msgId,
            EditMsgReq body, HttpContext ctx, TkSessionStore sessions, ChatRepository repo,
            ChatAssignRepository assign, ChatEventBus bus, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (string.IsNullOrWhiteSpace(body.Body))
                return Results.Json(new { error = "Nội dung không được để trống" }, Web, statusCode: 400);
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            if (!await repo.EditPendingMessageAsync(a.TenantId, id, msgId, body.Body.Trim(), ct))
                return Results.Json(new { error = "Tin đã gửi đi rồi nên không sửa được nữa" },
                    Web, statusCode: 409);

            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "sua-tin",
                new JsonObject { ["tin"] = msgId }.ToJsonString(), ct);
            bus.Publish(new(a.TenantId, id, "doi-trang-thai", msgId) { AssignedUserId = v.AssignedUserId });
            return Results.Json(new { ok = true }, Web);
        });

        // Chặn / bỏ chặn khách. CHỈ trong hộp thư của mình: không nền tảng nào cho phía doanh
        // nghiệp chặn một người qua API. Vì thế giao diện tuyệt đối không được gọi là "báo xấu".
        g.MapPost("/conversations/{id:long}/block", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            await repo.SetContactBlockedAsync(a.TenantId, (ChatChannel)v.Channel,
                v.ContactExternalId, true, a.Username, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "chan-khach", null, ct);
            return Results.Json(new { ok = true, blocked = true }, Web);
        });

        g.MapDelete("/conversations/{id:long}/block", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            await repo.SetContactBlockedAsync(a.TenantId, (ChatChannel)v.Channel,
                v.ContactExternalId, false, a.Username, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "bo-chan-khach", null, ct);
            return Results.Json(new { ok = true, blocked = false }, Web);
        });

        // Theo dõi / bỏ theo dõi. KHÔNG đụng assigned_username — theo dõi không phải nhận việc.
        g.MapPost("/conversations/{id:long}/follow", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            var maNguoiXem = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            if (maNguoiXem is null) return ThieuMaNhanVien();
            await repo.SetFollowAsync(a.TenantId, id, maNguoiXem.Value, true, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "theo-doi", null, ct);
            return Results.Json(new { ok = true, followed = true }, Web);
        });

        g.MapDelete("/conversations/{id:long}/follow", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is null) return Results.NotFound();

            var maNguoiXem = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
            if (maNguoiXem is null) return ThieuMaNhanVien();
            await repo.SetFollowAsync(a.TenantId, id, maNguoiXem.Value, false, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "bo-theo-doi", null, ct);
            return Results.Json(new { ok = true, followed = false }, Web);
        });

        // ── Soi lại tệp cũ về kho riêng — CHẠY TAY ──────────────────────────
        //
        // Việc này ĐÃ tự chạy nền cho mọi công ty (ChatMediaBackfillWorker), vì nó là cứu dữ
        // liệu có hạn chót: url ảnh của nhà cung cấp hết hạn sau vài ngày, chờ ai đó bấm thì
        // đến ngày đó không còn gì để cứu.
        //
        // Đường này giữ lại để GỌI NGAY cho một công ty, không phải đợi vòng quét kế tiếp —
        // dùng lúc gấp (sắp tới hạn) hoặc khi cần kiểm chứng ngay sau khi đổi cấu hình kho.
        // Không có nút nào trên giao diện gọi nó, và cố ý vậy.
        //
        // Chạy lại bao nhiêu lần cũng không sao: tin đã soi bị lọc ra ở tầng truy vấn.
        //
        // MỘT LƯỢT là một mẻ, không phải cả hộp thư — gọi lại liên tiếp cho tới khi `examined`
        // về 0. Không phải truyền mốc gì cả: mỗi dòng lấy ra đã được đánh dấu ngay trong CSDL
        // nên lượt sau tự ra mẻ kế. Cắt mẻ vì yêu cầu HTTP có hạn trả lời.
        g.MapPost("/media/backfill", async (int? limit, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatInboundService svc,
            CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();

            // Chặn trên 500: một lượt bấm không được phép chạy hàng giờ rồi chết vì hết hạn
            // yêu cầu — gọi thêm lần nữa là chạy tiếp mẻ kế, vì tiến độ nằm trong CSDL.
            var soToiDa = Math.Clamp(limit ?? 200, 1, 500);
            var tep = await svc.BackfillMediaAsync(a.TenantId, soToiDa, ChatRepository.AnyTier, ct);

            // Ảnh đại diện đi cùng lượt: chúng cũng là url có hạn của nhà cung cấp, và ít hơn
            // hẳn (một dòng mỗi khách) nên một mẻ thường là hết. Bỏ ra ngoài thì lượt chạy tay
            // lúc gấp lại cứu thiếu đúng thứ lộ nhất khi vỡ — khuôn mặt khách ở mọi dòng.
            var anh = await svc.BackfillAvatarsAsync(a.TenantId, soToiDa, ChatRepository.AnyTier, ct);

            return Results.Json(new
            {
                ok = true,
                mirrored = tep.Mirrored, examined = tep.Examined,
                avatarsMirrored = anh.Mirrored, avatarsExamined = anh.Examined,
            }, Web);
        });

        g.MapPost("/conversations/{id:long}/bot", async (long id, BotReq body, HttpContext ctx,
            TkSessionStore sessions, ChatRepository repo, ChatAssignRepository assign, ChatEventBus bus,
            CancellationToken ct) =>
        {
            var p = await SessionAuth.ReadNguoiXemAsync(ctx, sessions, ct);
            if (p == null) return SessionAuth.Unauthorized();
            var (a, xem) = p.Value;
            if (!repo.Configured) return NotConfigured();
            if (await repo.GetConversationAsync(a.TenantId, id, xem, ct) is not { } v) return Results.NotFound();

            // paused=false → bỏ câm ngay; true → câm theo số phút (mặc định 30).
            var phut = body.Paused
                ? Math.Clamp(body.Minutes ?? ChatRules.BotCamPhutMacDinh, 1, 1440) : 0;
            await repo.PauseBotAsync(a.TenantId, id, phut, ct);
            await GhiNhatKyAsync(ctx, repo, sessions, a, id, "tam-dung-bot",
                new JsonObject { ["phut"] = phut }.ToJsonString(), ct);
            bus.Publish(new(a.TenantId, id, "doi-hoi-thoai", null) { AssignedUserId = v.AssignedUserId });
            return Results.Json(new { ok = true }, Web);
        });

        // ── Cấp quyền Zalo OA ───────────────────────────────────────────────
        //
        // Zalo KHÔNG cho copy Refresh Token từ giao diện — phải đi một vòng OAuth: mở đường cấp
        // quyền → quản trị viên OA bấm đồng ý → Zalo đá về callback kèm `code` sống rất ngắn →
        // đổi `code` lấy token. Làm tay thì phải dán URL, chép `code` trên thanh địa chỉ rồi gọi
        // curl; làm ở đây thì người dùng bấm MỘT nút.
        // Kết nối OA mà KHÔNG cần khai gì trước: dùng ứng dụng Zalo cấp nền tảng, nên chỉ cần biết
        // đây là công ty nào. Tài khoản được TẠO Ở BƯỚC CALLBACK, lấy chính id OA làm mã tài khoản
        // — nhờ vậy webhook dùng chung tra ngược ra công ty chỉ bằng một phép so.
        // ── Lấy lại hội thoại cũ (Messenger / Instagram) ─────────────────────
        //
        // Người dùng TỰ BẤM. Một Trang bán hàng lâu năm có thể có hàng chục nghìn tin, và gọi
        // Graph quá nhiều là Facebook chặn tạm cả ứng dụng — lúc đó tin trực tiếp cũng ngừng về.
        // Đó là quyết định của người dùng, không phải thứ nên âm thầm làm thay họ lúc nối.
        g.MapPost("/channels/{channel:int}/accounts/{accountId}/import-history",
            async (int channel, string accountId, HttpContext ctx, TkSessionStore sessions,
            Services.Chat.Channels.ChatHistoryImportQueue hang,
            Services.Chat.Channels.ChatHistoryJobs viec,
            IConfiguration cfg, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();

            var kenh = (ChatChannel)channel;
            if (!Services.Chat.Channels.ChatHistoryImport.Supports(kenh))
                return Results.BadRequest(new
                {
                    error = $"{kenh} không có đường đọc lại hội thoại cũ. "
                          + "Chỉ Facebook, Instagram và Pancake cho phép.",
                });

            if (!viec.BatDau(a.TenantId, kenh, accountId))
                return Results.Conflict(new { error = "Đang lấy dở cho tài khoản này rồi." });

            // Xếp vào hàng đợi rồi trả lời NGAY: đọc vài trăm hội thoại mất vài phút, quá dài
            // để giữ một kết nối HTTP mở — trình duyệt hoặc proxy sẽ cắt và người dùng thấy
            // "lỗi" trong khi việc vẫn đang chạy tốt.
            //
            // Worker chạy MỘT lượt tại một thời điểm cho cả máy chủ, xem ChatHistoryImportQueue.
            await hang.XepAsync(new(a.TenantId, kenh, accountId), ct);
            return Results.Accepted(value: new { started = true });
        });

        // Tra tiến độ lượt lấy. Giao diện hỏi lại vài giây một lần trong lúc chạy.
        g.MapGet("/channels/{channel:int}/accounts/{accountId}/import-history",
            async (int channel, string accountId, HttpContext ctx, TkSessionStore sessions,
            Services.Chat.Channels.ChatHistoryJobs viec, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();

            var t = viec.Xem(a.TenantId, (ChatChannel)channel, accountId);
            if (t is null) return Results.Json(new { running = false, ever = false }, Web);

            return Results.Json(new
            {
                running = !t.Xong,
                ever = true,
                conversations = t.SoHoiThoai,
                messages = t.SoTin,
                more = t.ConNua,
                error = t.Loi,
            }, Web);
        });

        g.MapPost("/channels/{channel:int}/connect-url", async (int channel, HttpContext ctx,
            TkSessionStore sessions,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, IConfiguration cfg, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (ChanKenhAn(cfg, (ChatChannel)channel) is { } an) return an;
            // accountId để TRỐNG ở cả hai nhánh: chưa biết OA/Trang nào cho tới lúc nhà cung cấp
            // trả hồ sơ về. Mã tài khoản sẽ là chính id OA / id Trang.
            if ((ChatChannel)channel == ChatChannel.Zalo)
            {
                var zalo = adapters.OfType<Services.Chat.Channels.ZaloChatAdapter>().FirstOrDefault();
                if (zalo?.HasPlatformApp != true)
                    return Results.BadRequest(new { error = "Máy chủ chưa khai ứng dụng Zalo dùng chung (Chat:Zalo)" });

                var quayVe = PublicOrigin(ctx, cfg) + ZaloCallbackPath;
                var state = moc.Create(a.TenantId, "", quayVe);
                return Results.Json(new
                {
                    url = Services.Chat.Channels.ZaloChatAdapter.PermissionUrlFor(zalo.PlatformAppId!, quayVe, state),
                    redirectUri = quayVe,
                }, Web);
            }

            if ((ChatChannel)channel == ChatChannel.Messenger)
            {
                var fb = adapters.OfType<Services.Chat.Channels.MessengerChatAdapter>().FirstOrDefault();
                if (fb?.HasPlatformApp != true)
                    return Results.BadRequest(new { error = "Máy chủ chưa khai ứng dụng Facebook dùng chung (Chat:Messenger)" });

                var quayVe = PublicOrigin(ctx, cfg) + MessengerCallbackPath;
                var state = moc.Create(a.TenantId, "", quayVe);
                return Results.Json(new { url = fb.PermissionUrlFor(quayVe, state), redirectUri = quayVe }, Web);
            }

            if ((ChatChannel)channel == ChatChannel.WhatsApp)
            {
                var wa = adapters.OfType<Services.Chat.Channels.WhatsAppChatAdapter>().FirstOrDefault();
                if (wa?.HasPlatformApp != true)
                    return Results.BadRequest(new
                    {
                        error = "Máy chủ chưa khai ứng dụng WhatsApp (Chat:WhatsApp — cần cả AppId, "
                              + "AppSecret và ConfigId của luồng Embedded Signup)",
                    });

                var quayVe = PublicOrigin(ctx, cfg) + WhatsAppCallbackPath;
                var state = moc.Create(a.TenantId, "", quayVe);
                return Results.Json(new { url = wa.PermissionUrlFor(quayVe, state), redirectUri = quayVe }, Web);
            }

            if ((ChatChannel)channel == ChatChannel.TikTok)
            {
                var tt = adapters.OfType<Services.Chat.Channels.TikTokChatAdapter>().FirstOrDefault();
                if (tt?.HasPlatformApp != true)
                    return Results.BadRequest(new
                    {
                        error = "Máy chủ chưa khai ứng dụng TikTok (Chat:TikTok — cần cả ClientId và ClientSecret)",
                    });

                var quayVe = PublicOrigin(ctx, cfg) + TikTokCallbackPath;
                var state = moc.Create(a.TenantId, "", quayVe);
                return Results.Json(new { url = tt.PermissionUrlFor(quayVe, state), redirectUri = quayVe }, Web);
            }

            return Results.BadRequest(new { error = "Kênh này không có bước kết nối một chạm" });
        });

        g.MapPost("/channels/{channel:int}/accounts/{accountId}/oauth-url", async (int channel,
            string accountId, HttpContext ctx, TkSessionStore sessions, ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, IConfiguration cfg, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (ChanKenhAn(cfg, (ChatChannel)channel) is { } an) return an;
            if ((ChatChannel)channel != ChatChannel.Zalo)
                return Results.BadRequest(new { error = "Chỉ Zalo OA mới có bước cấp quyền này" });

            var khoa = await cred.GetAsync(a.TenantId, ChatChannel.Zalo, accountId, ct);
            var appId = khoa?.GetValueOrDefault("appId");
            if (string.IsNullOrWhiteSpace(appId))
                return Results.BadRequest(new { error = "Khai App ID và App Secret Key rồi bấm Lưu trước đã" });

            // redirect_uri phải khớp Y HỆT chuỗi khai bên Zalo — nên sinh ở đây một lần rồi giữ
            // luôn trong state, để lượt đổi mã dùng đúng chuỗi đó, không dựng lại và lệch.
            var quayVe = PublicOrigin(ctx, cfg) + ZaloCallbackPath;
            var state = moc.Create(a.TenantId, accountId, quayVe);
            return Results.Json(new
            {
                url = Services.Chat.Channels.ZaloChatAdapter.PermissionUrlFor(appId!, quayVe, state),
                // Trả về để giao diện nhắc dán đúng chuỗi này vào ô Callback URL bên Zalo.
                redirectUri = quayVe,
            }, Web);
        });

        // CÔNG KHAI — Zalo đá trình duyệt về đây bằng chuyển hướng thường, không mang theo
        // X-Session-Id. Ghép lại công ty/tài khoản bằng `state` do máy chủ sinh, dùng một lần.
        g.MapGet("/oauth/zalo/callback", async (string? code, string? state, string? error,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, CancellationToken ct) =>
        {
            if (!string.IsNullOrWhiteSpace(error))
                return PermissionPage(false, $"Zalo báo: {error}");

            var cho = moc.Nhan(state);
            if (cho is null)
                return PermissionPage(false, "Lượt cấp quyền đã hết hạn hoặc đã dùng rồi. Bấm lại nút Cấp quyền OA.");
            if (string.IsNullOrWhiteSpace(code))
                return PermissionPage(false, "Zalo không trả về mã cấp quyền.");

            var zalo = adapters.OfType<Services.Chat.Channels.ZaloChatAdapter>().FirstOrDefault();
            if (zalo is null) return PermissionPage(false, "Kênh Zalo chưa được bật ở máy chủ.");

            var loi = await zalo.ExchangePermissionCodeAsync(cho.Value.TenantId, cho.Value.AccountId, code!,
                cho.Value.RedirectUri, ct);
            return loi is null
                ? PermissionPage(true, "Đã lưu Refresh Token cho tài khoản Zalo OA. Từ giờ hệ thống tự làm mới, bạn không phải làm lại.")
                : PermissionPage(false, loi);
        });

        // CÔNG KHAI — Meta đá trình duyệt về đây. Khác Zalo ở chỗ CHƯA nối được ngay: /me/accounts
        // trả về mọi Trang người này quản trị, phải để họ chọn Trang nào là của công ty.
        g.MapGet("/oauth/messenger/callback", async (string? code, string? state, string? error,
            string? error_description, HttpContext ctx, ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, Services.Chat.Channels.MessengerPageChoices chon,
            CancellationToken ct) =>
        {
            if (!string.IsNullOrWhiteSpace(error))
                return PermissionPage(false, $"Facebook báo: {error_description ?? error}");

            var cho = moc.Nhan(state);
            if (cho is null)
                return PermissionPage(false, "Lượt kết nối đã hết hạn hoặc đã dùng rồi. Bấm lại nút Kết nối Facebook.");
            if (string.IsNullOrWhiteSpace(code))
                return PermissionPage(false, "Facebook không trả về mã cấp quyền.");

            var fb = adapters.OfType<Services.Chat.Channels.MessengerChatAdapter>().FirstOrDefault();
            if (fb is null) return PermissionPage(false, "Kênh Messenger chưa được bật ở máy chủ.");

            var (trang, loi) = await fb.DoiMaLayTrangAsync(code!, cho.Value.RedirectUri, ct);
            if (loi is not null) return PermissionPage(false, loi);

            var daNoi = await ConnectedIdsAsync(cred, cho.Value.TenantId, ct);

            // ⚠️ KHÔNG TRANG NÀO. Trước 14/09/2026 ca này rơi thẳng xuống màn chọn Trang với danh
            // sách RỖNG — người dùng vừa đi hết luồng cấp quyền xong thấy một màn hình trắng trơn,
            // không một lời nào nói vì sao.
            //
            // Đây KHÔNG phải ca hiếm, và cũng không phải lỗi người dùng. Chú thích ở
            // MessengerChatAdapter.Scopes đã ghi đúng hình dạng của nó: Facebook cấp
            // pages_show_list bình thường nhưng /me/accounts trả về rỗng khi thiếu
            // business_management, vì Trang do một Danh mục doanh nghiệp sở hữu không liệt kê ra
            // được. Hai nguyên nhân thường gặp nữa: tài khoản vừa đăng nhập không quản trị Trang
            // nào, hoặc màn hình đồng ý có bước chọn Trang mà người dùng không tích Trang nào.
            //
            // Nói ra cả ba, và cho đường bấm thẳng tới chỗ sửa.
            if (trang!.Count == 0)
                return PermissionPage(false,
                    "Facebook không trả về Trang nào. Ba lý do thường gặp: tài khoản vừa đăng nhập "
                    + "không quản trị Trang nào; ở màn hình đồng ý có bước chọn Trang nhưng chưa "
                    + "tích Trang nào; hoặc Trang thuộc một Danh mục doanh nghiệp và lượt cấp quyền "
                    + "thiếu quyền quản lý doanh nghiệp. Bấm nút dưới để mở phần quyền truy cập, "
                    + "chọn TourKit AI rồi bấm Chỉnh sửa và tích Trang cần nối.",
                    "https://www.facebook.com/settings?tab=business_tools",
                    "Mở phần Quyền truy cập trên Facebook");

            // ⚠️ Facebook trả về TOÀN Trang đã nối từ trước = người dùng vừa đi hết luồng mà
            // KHÔNG thêm được gì. Phải nói thẳng, đừng báo thành công.
            //
            // Vì sao xảy ra: luồng đăng nhập cổ điển NHỚ lựa chọn Trang của lần trước và bỏ qua
            // bước chọn Trang. auth_type=rerequest không chữa được — nó chỉ hỏi lại QUYỀN bị từ
            // chối, không mở lại phần chọn tài sản.
            //
            // Bản trước rơi thẳng vào nhánh "chỉ một Trang thì nối luôn": nó nối lại đúng Trang
            // cũ rồi hiện chữ xanh "Đã nối Trang X". Người dùng tưởng xong, quay lại hộp thư thấy
            // y nguyên, và không có gì trên màn hình gợi ý phải làm gì tiếp. Hỏng mà trông như chạy
            // là kiểu tệ nhất — đã mất thời gian thật vì nó.
            if (trang.All(t => daNoi.Contains(t.PageId)))
                return PermissionPage(false,
                    $"Facebook chỉ trả về Trang đã nối từ trước ({trang[0].Name}), nên không có gì "
                    + "để thêm. Facebook nhớ lựa chọn cũ và bỏ qua bước chọn Trang. "
                    + "Cách thêm Trang khác: ngay trên màn hình đồng ý của Facebook, bấm "
                    + "\"Chỉnh sửa quyền truy cập\" rồi tích thêm Trang. Hoặc bấm nút dưới đây để "
                    + "vào thẳng chỗ quản lý quyền, chọn TourKit AI rồi bấm Chỉnh sửa.",
                    // Đường thẳng tới màn quản lý ứng dụng đã cấp quyền. Chữ hướng dẫn bốn lớp menu
                    // là đúng nhưng gần như không ai đi hết — cho một nút bấm được thì họ tới ngay.
                    "https://www.facebook.com/settings?tab=business_tools",
                    "Mở phần Quyền truy cập trên Facebook");

            // CHỈ MỘT Trang thì nối luôn, đừng hỏi lại.
            //
            // Facebook đã bắt người dùng đi qua ba bước chọn rồi (tài khoản → doanh nghiệp →
            // Trang). Dựng thêm một màn hình "chọn Trang" nữa cho đúng một lựa chọn duy nhất là
            // bắt họ xác nhận lại thứ vừa xác nhận — người dùng đọc ra là "sao cứ lặp mãi".
            //
            // Từ hai Trang trở lên thì màn hình đó có việc thật: Facebook trả về mọi Trang được
            // cấp, mình vẫn phải để họ nói Trang nào là của công ty này.
            if (trang.Count == 1)
            {
                var loiNoi = await fb.ConnectPageAsync(cho.Value.TenantId, trang[0], ct);
                if (loiNoi is not null) return PermissionPage(false, loiNoi);
                var kemIg = await ConnectLinkedInstagramAsync(adapters, cho.Value.TenantId, trang[0], ct);
                return PermissionPage(true,
                    $"Đã nối Trang \"{trang[0].Name}\"{kemIg}. Tin nhắn mới sẽ vào hộp thư ngay.");
            }

            var ma = chon.Create(cho.Value.TenantId, trang);
            return PagePickerPage(ma, trang, daNoi, null);
        });

        // CÔNG KHAI — Meta gọi lại sau luồng Embedded Signup của WhatsApp.
        //
        // Khác Facebook ở chỗ KHÔNG có màn hình chọn: luồng Embedded Signup chỉ cấp quyền cho
        // ĐÚNG MỘT tài khoản WhatsApp, nên phía máy chủ tự dựng lại được cả tài khoản lẫn số điện
        // thoại từ mã cấp quyền. Người dùng không phải nhập gì.
        g.MapGet("/oauth/whatsapp/callback", async (string? code, string? state, string? error,
            string? error_description, HttpContext ctx,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, CancellationToken ct) =>
        {
            if (!string.IsNullOrWhiteSpace(error))
                return PermissionPage(false, $"WhatsApp báo: {error_description ?? error}");

            var cho = moc.Nhan(state);
            if (cho is null)
                return PermissionPage(false,
                    "Lượt kết nối đã hết hạn hoặc đã dùng rồi. Bấm lại nút Kết nối WhatsApp.");
            if (string.IsNullOrWhiteSpace(code))
                return PermissionPage(false, "WhatsApp không trả về mã cấp quyền.");

            var wa = adapters.OfType<Services.Chat.Channels.WhatsAppChatAdapter>().FirstOrDefault();
            if (wa is null) return PermissionPage(false, "Kênh WhatsApp chưa được bật ở máy chủ.");

            var kq = await wa.ConnectFromCodeAsync(cho.Value.TenantId, code!, cho.Value.RedirectUri, ct);
            if (kq.Loi is not null) return PermissionPage(false, kq.Loi);

            var ten = string.IsNullOrWhiteSpace(kq.SoHienThi) ? "WhatsApp" : kq.SoHienThi;
            return PermissionPage(true,
                $"Đã nối số {ten}. Tin nhắn mới sẽ vào hộp thư ngay.");
        });

        // CÔNG KHAI — TikTok gọi lại sau khi người dùng bấm Đồng ý.
        //
        // Cũng không có màn hình chọn: một lượt cấp quyền TikTok gắn với đúng MỘT tài khoản, và
        // mã tài khoản (open_id) chính là thứ dùng để gửi tin — không phải đi tìm thêm mã nào.
        g.MapGet("/oauth/tiktok/callback", async (string? code, string? state, string? error,
            string? error_description, HttpContext ctx,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatOAuthStates moc, CancellationToken ct) =>
        {
            if (!string.IsNullOrWhiteSpace(error))
                return PermissionPage(false, $"TikTok báo: {error_description ?? error}");

            var cho = moc.Nhan(state);
            if (cho is null)
                return PermissionPage(false,
                    "Lượt kết nối đã hết hạn hoặc đã dùng rồi. Bấm lại nút Kết nối TikTok.");
            if (string.IsNullOrWhiteSpace(code))
                return PermissionPage(false, "TikTok không trả về mã cấp quyền.");

            var tt = adapters.OfType<Services.Chat.Channels.TikTokChatAdapter>().FirstOrDefault();
            if (tt is null) return PermissionPage(false, "Kênh TikTok chưa được bật ở máy chủ.");

            var kq = await tt.ConnectFromCodeAsync(cho.Value.TenantId, code!, cho.Value.RedirectUri, ct);
            if (kq.Loi is not null) return PermissionPage(false, kq.Loi);

            var ten = string.IsNullOrWhiteSpace(kq.Ten) ? "TikTok" : kq.Ten;
            return PermissionPage(true,
                $"Đã nối tài khoản \"{ten}\". Tin nhắn mới sẽ vào hộp thư ngay.");
        });

        // CÔNG KHAI — nửa sau của bước nối: người dùng vừa bấm chọn một Trang trên trang picker.
        //
        // Không có phiên nên chốt chặn nằm ở `ma`: máy chủ tự sinh 32 byte ngẫu nhiên, sống 10
        // phút, và CHỈ nối được Trang nằm trong danh sách đã lưu kèm mã đó. Thiếu vế sau thì ai
        // cầm mã cũng nối được Trang bất kỳ chỉ bằng cách đoán một id.
        g.MapPost("/oauth/messenger/select", async (HttpContext ctx, ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.MessengerPageChoices chon, CancellationToken ct) =>
        {
            var form = await ctx.Request.ReadFormAsync(ct);
            var ma = form["ma"].ToString();
            var c = chon.Nhan(ma, form["pageId"].ToString());
            if (c is null)
                return PermissionPage(false, "Lượt chọn đã hết hạn. Bấm lại nút Kết nối Facebook.");

            var fb = adapters.OfType<Services.Chat.Channels.MessengerChatAdapter>().FirstOrDefault();
            if (fb is null) return PermissionPage(false, "Kênh Messenger chưa được bật ở máy chủ.");

            var loi = await fb.ConnectPageAsync(c.Value.TenantId, c.Value.Pages, ct);
            if (loi is not null) return PermissionPage(false, loi);
            var kemIg = await ConnectLinkedInstagramAsync(adapters, c.Value.TenantId, c.Value.Pages, ct);

            // Vẽ lại danh sách thay vì đóng cửa sổ: công ty nhiều chi nhánh nối vài Trang liền tay,
            // đóng phụt sau Trang đầu là bắt họ đăng nhập Facebook lại từ đầu cho Trang thứ hai.
            var con = chon.Xem(ma);
            return PagePickerPage(ma, con?.Pages ?? Array.Empty<Services.Chat.Channels.PageCandidate>(),
                await ConnectedIdsAsync(cred, c.Value.TenantId, ct),
                $"Đã nối Trang \"{c.Value.Pages.Name}\". Tin nhắn mới sẽ vào hộp thư ngay.");
        });

        // ── Khai kết nối kênh ───────────────────────────────────────────────
        // Cần quyền Cấu hình hệ thống: đây là khoá cấp CÔNG TY, ai cầm được là nhắn tin dưới danh
        // nghĩa công ty.
        //
        // MỘT công ty nối được NHIỀU tài khoản mỗi kênh (nhiều Trang Facebook cho các chi nhánh,
        // nhiều OA Zalo, nhiều bot Telegram cho từng đội sale).
        g.MapGet("/channels", async (HttpContext ctx, TkSessionStore sessions,
            ChannelCredentialStore cred, IConfiguration cfg,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();

            var goc = PublicOrigin(ctx, cfg);
            // Máy chủ đã khai ứng dụng cấp nền tảng cho kênh này chưa. Có thì giao diện giấu hết ô
            // nhập và chỉ hiện một nút — khách không phải chạm vào cổng developer của Zalo/Meta.
            var zaloNhanh = adapters.OfType<Services.Chat.Channels.ZaloChatAdapter>()
                                    .FirstOrDefault()?.HasPlatformApp == true;
            var fbNhanh = adapters.OfType<Services.Chat.Channels.MessengerChatAdapter>()
                                  .FirstOrDefault()?.HasPlatformApp == true;
            var waNhanh = adapters.OfType<Services.Chat.Channels.WhatsAppChatAdapter>()
                                  .FirstOrDefault()?.HasPlatformApp == true;
            var ttNhanh = adapters.OfType<Services.Chat.Channels.TikTokChatAdapter>()
                                  .FirstOrDefault()?.HasPlatformApp == true;
            var ra = new List<object>();
            // MỘT lượt đọc cho cả sáu kênh. Bản đầu gọi ListAccountsAsync ngay trong vòng lặp dưới
            // — sáu lượt đi-về SQL Server nối tiếp, đo được 195–227ms trong khi mọi đường chat khác
            // dưới 10ms. Đừng đưa lượt đọc trở lại vào vòng lặp.
            var moiKenh = await cred.ListAllAccountsAsync(a.TenantId, ct);
            var kenhAn = Services.Chat.ChatChannelVisibility.Hidden(cfg);
            foreach (var (kenh, ten, tenNgan, oNhap, moiTaiKhoanMotUrl) in KhaiBao)
            {
                // Kênh đang ẩn thì không bày mục khai của nó ra. Bày ra là mời người dùng đi nối
                // một kênh mà hệ thống sẽ từ chối ở bước sau — xem ChanKenhAn.
                if (kenhAn.Contains(kenh)) continue;
                var dsach = moiKenh.GetValueOrDefault(kenh) ?? new List<ChatAccount>();
                var nhanh = kenh switch
                {
                    ChatChannel.Zalo => zaloNhanh,
                    ChatChannel.Messenger => fbNhanh,
                    ChatChannel.WhatsApp => waNhanh,
                    ChatChannel.TikTok => ttNhanh,
                    // Pancake không cần khoá ứng dụng cấp máy chủ: người khai tự mang token tài
                    // khoản của chính họ. Nên đường nối luôn dùng được, không phụ thuộc cấu hình.
                    ChatChannel.Pancake => true,
                    _ => false,
                };
                // Ứng dụng dùng chung thì URL webhook cũng dùng chung — khai MỘT lần trong ứng dụng
                // của TourKit, khách không phải dán gì. Vẫn trả về để quản trị đối chiếu.
                // Pancake: đường dẫn mang ĐOẠN BÍ MẬT, không mang mã công ty. Lý do nằm ở chỗ
                // Pancake không ký nội dung — đoạn này là thứ duy nhất ngăn người ngoài bơm tin,
                // nên nó phải là chuỗi ngẫu nhiên chứ không phải mã công ty (ai cũng đoán được).
                // Chưa nối trang nào thì chưa có đoạn bí mật: nói thẳng thay vì bày một URL cụt mà
                // người dùng dán sang Pancake rồi ngồi đợi tin không bao giờ tới.
                var duong = kenh == ChatChannel.Pancake
                    ? (dsach.Select(x => x.GiaTri.GetValueOrDefault("webhookSecret"))
                            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) is { } bm
                        ? $"{goc}/api/v1/chat/webhook/pancake/{bm}"
                        : "")
                    : nhanh
                        ? $"{goc}/api/v1/chat/webhook/{kenh.ToString().ToLowerInvariant()}"
                        : $"{goc}/api/v1/chat/webhook/{kenh.ToString().ToLowerInvariant()}/{a.TenantId}";
                ra.Add(new
                {
                    channel = (short)kenh, name = ten, shortName = tenNgan, fields = oNhap,
                    // Máy chủ ĐÃ đủ khoá để nối bằng một nút chưa.
                    noiNhanh = nhanh,
                    // Kênh này CÓ đường một nút hay không — khác hẳn cờ trên.
                    //
                    // Thiếu vế này thì hai trạng thái rất khác nhau bị trộn làm một: "kênh vốn
                    // phải khai tay" (Telegram — bot token là đường DUY NHẤT) và "kênh nối một
                    // nút nhưng quản trị chưa khai khoá ứng dụng" (WhatsApp, TikTok). Trộn lại
                    // thì người dùng nhìn thấy bốn ô kỹ thuật và tưởng đó là việc của mình, đi
                    // tìm mã trong bảng điều khiển Meta — trong khi việc cần làm là báo quản trị
                    // điền một khoá vào máy chủ.
                    // Pancake có đường một nút theo nghĩa KHÁC bốn kênh kia: không OAuth, mà là dán
                    // MỘT token tài khoản rồi hệ tự liệt kê trang cho tick chọn. Người khai vẫn chỉ
                    // làm một việc, nên nó thuộc nhóm này; khác ở chỗ nó không cần khoá ứng dụng
                    // cấp máy chủ, nên luôn sẵn sàng (cờ `noiNhanh` bên dưới của nó luôn bật).
                    hoTroNoiNhanh = kenh is ChatChannel.Zalo or ChatChannel.Messenger
                                         or ChatChannel.WhatsApp or ChatChannel.TikTok
                                         or ChatChannel.Pancake,
                    // Chữ trên nút. Để máy chủ quyết định để giao diện không phải biết tên kênh —
                    // thêm kênh nối-một-chạm mới thì không phải sửa .jsx.
                    nutNoi = kenh switch
                    {
                        ChatChannel.Zalo => "Kết nối Zalo OA",
                        ChatChannel.Messenger => "Kết nối Facebook",
                        ChatChannel.WhatsApp => "Kết nối WhatsApp",
                        ChatChannel.TikTok => "Kết nối TikTok",
                        ChatChannel.Instagram => "Kết nối qua Facebook",
                        ChatChannel.Pancake => "Kết nối Pancake",
                        _ => "Kết nối",
                    },
                    // Kênh này nối KÈM kênh nào (mã kênh), hay tự nối lấy.
                    //
                    // Instagram không có bước cấp quyền riêng: nó đi theo chính Trang Facebook
                    // đã nối — nối Trang là hệ thống tự tìm tài khoản Instagram liên kết vào đó.
                    // Không nói ra thì tab này bày ba ô khai tay và người dùng tưởng phải đi tìm
                    // token ở đâu đó, trong khi việc cần làm nằm ở tab bên cạnh.
                    noiKemKenh = kenh == ChatChannel.Instagram && fbNhanh
                        ? (short?)ChatChannel.Messenger : null,
                    // Kênh này lấy lại được đoạn chat cũ không. Bốn kênh kia KHÔNG có đường nào:
                    // Telegram Bot API không cho đọc quá khứ, Zalo không có đầu đọc hội thoại,
                    // TikTok đòi tư cách Messaging Partner, WhatsApp thì Meta tự đẩy về lúc nối
                    // chứ không phải mình đi đọc. Để giao diện không phải biết danh sách đó.
                    layLichSuDuoc = Services.Chat.Channels.ChatHistoryImport.Supports(kenh),
                    // Telegram: mỗi bot một URL riêng (thân tin không nói bot nào) → URL chung để
                    // trống, giao diện hiện URL riêng ở từng tài khoản. Zalo/Messenger dùng chung.
                    webhookUrl = moiTaiKhoanMotUrl ? null : duong,
                    accounts = dsach.Select(t => new
                    {
                        accountId = t.AccountId,
                        label = t.GiaTri.GetValueOrDefault("label", ""),
                        // Tên/id THẬT do nhà cung cấp trả về sau khi nối — khác "Tên gợi nhớ" người
                        // dùng tự đặt. Nối nhiều OA/Trang mà không có cái này thì không phân biệt
                        // nổi. Zalo cất ở oaName/oaId, Meta ở pageName/pageId; giao diện chỉ cần
                        // MỘT cặp khoá nên gộp ở đây.
                        oaName = t.GiaTri.GetValueOrDefault("oaName", "")
                                 is { Length: > 0 } tenThat ? tenThat
                                 : t.GiaTri.GetValueOrDefault("pageName", "")
                                   is { Length: > 0 } tenTrang ? tenTrang
                                   : t.GiaTri.GetValueOrDefault("botUsername", ""),
                        oaId = t.GiaTri.GetValueOrDefault("oaId", "")
                               is { Length: > 0 } idThat ? idThat
                               : t.GiaTri.GetValueOrDefault("pageId", "")
                                 is { Length: > 0 } idTrang ? idTrang
                                 : t.GiaTri.GetValueOrDefault("botId", ""),
                        configured = IsFullyConfigured(kenh, t.GiaTri, nhanh),
                        // Nền tảng THẬT của trang — chỉ Pancake có, vì chỉ nó là cổng gom. Đã ghi
                        // sẵn lúc nối (xem /channels/pancake/connect) nhưng trước đây không trả ra,
                        // nên màn hình khai kết nối liệt kê một loạt trang mà không nói nổi trang
                        // nào là Facebook, trang nào là Zalo.
                        platform = t.GiaTri.GetValueOrDefault("platform", "") is { Length: > 0 } nt
                                   ? nt : null,
                        webhookUrl = moiTaiKhoanMotUrl ? $"{duong}/{t.AccountId}" : duong,
                        // Giá trị điền sẵn khi sửa — CHỈ trường không phải bí mật. Bí mật thì
                        // tuyệt đối không trả ra: giao diện để trống, gửi rỗng = giữ nguyên.
                        values = oNhap.Where(f => f.Type == "text")
                                      .ToDictionary(f => f.Key, f => t.GiaTri.GetValueOrDefault(f.Key, "")),
                    }),
                });
            }
            return Results.Json(new { items = ra }, Web);
        });

        // Tạo tài khoản mới cho một kênh. Mã tài khoản do MÁY CHỦ sinh, không nhận từ client —
        // nó nằm trên URL webhook công khai nên phải chắc chắn không trùng và không có ký tự lạ.
        // ── Pancake: dán MỘT token → ra danh sách trang để tick chọn ──────────────
        //
        // Pancake có HAI loại khoá và người khai không có cách nào biết mình đang cầm loại nào —
        // cả hai đều là chuỗi dài loằng ngoằng, và màn hình nào cũng gọi nó là "token":
        //
        //   · Khoá TÀI KHOẢN — pages.fm → Tài khoản → Cài đặt cá nhân. Mở mọi trang, hết hạn sau
        //     90 ngày. Dò ra nhiều trang một lúc.
        //   · Khoá TRANG — pancake.vn → (trang) → Cài đặt → Công cụ → "Public API access token".
        //     Chỉ một trang, không hết hạn. Đây là chỗ ĐẶC TẢ Pancake chỉ người dùng tới, và cũng
        //     là màn hình phải dán URL webhook — nên đa số sẽ cầm loại này.
        //
        // Vì vậy KHÔNG bắt người khai chọn loại: tự nhận dạng. Khoá trang là JWT mang sẵn mã trang
        // trong phần tải, đọc ra rồi gọi thử một lượt để chắc nó còn sống. Đoán sai loại thì Pancake
        // chỉ trả đúng ba chữ "Invalid access_token" — không gợi ý nổi người khai phải làm gì.
        //
        // Khoá KHÔNG lưu ở bước này: với khoá tài khoản thì nó mở mọi trang nên chỉ đi qua một lần
        // rồi thôi; với khoá trang thì phải tick chọn xong, bước /connect mới lưu.
        g.MapPost("/channels/pancake/pages", async (PancakeTokenReq body, HttpContext ctx,
            TkSessionStore sessions,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (string.IsNullOrWhiteSpace(body?.UserAccessToken))
                return Results.BadRequest(new { error = "Thiếu token Pancake" });
            if (adapters.OfType<Services.Chat.Channels.PancakeChatAdapter>().FirstOrDefault() is not { } pc)
                return Results.BadRequest(new { error = "Chưa bật kênh Pancake" });

            var token = body!.UserAccessToken!.Trim();

            // Khoá TRANG: mã trang nằm trong chính token.
            if (Services.Chat.Channels.PancakeChatAdapter.DocPageIdTuToken(token) is { } pageId)
            {
                var loiTrang = await pc.VerifyPageTokenAsync(pageId, token, ct);
                if (loiTrang is not null)
                    return Results.BadRequest(new { error = $"Khoá trang không dùng được: {loiTrang}" });
                // Pancake KHÔNG có endpoint tra tên trang bằng khoá trang (đã dò tận nơi, xem
                // GuessPageNameAsync) — phải lấy gián tiếp qua thứ do chính trang tạo ra. Đoán hụt
                // thì để trống cho người khai tự gõ, KHÔNG bịa: một cái nhãn sai trong hộp thư thì
                // sau này không ai truy được nó từ đâu ra.
                var (tenDoan, nenTangDoan) = await pc.GuessPageInfoAsync(pageId, token, ct);
                return Results.Json(new
                {
                    tokenType = "page",
                    // Nền tảng lấy LUÔN ở đây chứ không để null như trước: trang nối bằng khoá
                    // một-trang vì thế không còn mù nguồn, hội thoại của nó hiện được "Pancake ·
                    // Facebook" thay vì mỗi chữ "Pancake". Đoán hụt thì vẫn null, không bịa.
                    pages = new[] { new { id = pageId, name = tenDoan, platform = nenTangDoan,
                                          pageAccessToken = token } }
                }, Web);
            }

            // Khoá TÀI KHOẢN: hỏi Pancake liệt kê trang.
            var (trang, loi) = await pc.ListPagesAsync(token, ct);
            if (loi is not null) return Results.BadRequest(new { error = loi });
            if (trang.Count == 0)
                return Results.BadRequest(new { error = "Token hợp lệ nhưng không quản lý trang nào. "
                    + "Nếu đây là khoá của MỘT trang (Cài đặt → Công cụ bên Pancake) thì nó phải có "
                    + "dạng JWT ba đoạn ngăn bởi dấu chấm — kiểm lại xem copy có thiếu không." });
            return Results.Json(new
            {
                tokenType = "user",
                pages = trang.Select(t => new { id = t.Id, name = t.Name, platform = t.Platform,
                                                pageAccessToken = t.PageAccessToken })
            }, Web);
        });

        // ── Pancake: tick xong → sinh khoá trang + lưu từng trang thành một tài khoản ──
        // Nhận lại NGUỒN cho những Trang đã nối từ trước.
        //
        // Vì sao cần: nguồn thật ("facebook", "zalo"…) chỉ được ghi lúc nối, mà đường nối cũ không
        // ghi nó. Trang nối trước 10/11/2026 vì thế KHÔNG có nguồn, và cả hộp thư hiện "Pancake"
        // — đúng thứ người trực không dùng được. Không có đường này thì cách duy nhất để chữa là
        // nối lại Trang, mà nối lại có thể SINH KHOÁ MỚI và giết khoá đang dùng ở nơi khác.
        //
        // Hỏi bằng chính khoá của TỪNG Trang đã lưu, không cần khoá tài khoản — nên chạy được cả
        // với Trang nối bằng khoá-một-trang.
        //
        // KHÔNG đụng tên gợi nhớ: đó là chữ người khai tự đặt, đè lên là mất công họ gõ lại.
        g.MapPost("/channels/pancake/refresh-source", async (HttpContext ctx,
            TkSessionStore sessions, ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            ILoggerFactory lf, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (adapters.OfType<Services.Chat.Channels.PancakeChatAdapter>().FirstOrDefault() is not { } pc)
                return Results.BadRequest(new { error = "Chưa bật kênh Pancake" });

            var log = lf.CreateLogger("chat.pancake");
            var ds = await cred.ListAccountsAsync(a.TenantId, ChatChannel.Pancake, ct);
            var ra = new List<object>();
            var soDoi = 0;
            foreach (var t in ds)
            {
                var token = t.GiaTri.GetValueOrDefault("pageAccessToken");
                var cu = t.GiaTri.GetValueOrDefault("platform");
                if (string.IsNullOrWhiteSpace(token))
                {
                    // Thiếu khoá thì không hỏi được — nói ra chứ không im lặng bỏ qua, vì nhìn
                    // danh sách trả về người khai phải biết Trang nào chưa chữa được và vì sao.
                    ra.Add(new { accountId = t.AccountId, platform = cu, changed = false,
                                 error = "Trang chưa có khoá — khai lại khoá rồi bấm lại." });
                    continue;
                }

                var (_, nenTang) = await pc.GuessPageInfoAsync(t.AccountId, token!, ct);
                if (string.IsNullOrWhiteSpace(nenTang))
                {
                    // Hỏi hụt KHÔNG được xoá nguồn đang có: một lượt mạng chập chờn mà xoá sạch
                    // thì hộp thư quay về "Pancake" hết, tệ hơn hẳn trước khi bấm.
                    ra.Add(new { accountId = t.AccountId, platform = cu, changed = false,
                                 error = "Pancake không nói Trang này thuộc nền tảng nào." });
                    continue;
                }
                if (string.Equals(nenTang, cu, StringComparison.OrdinalIgnoreCase))
                {
                    ra.Add(new { accountId = t.AccountId, platform = cu, changed = false, error = (string?)null });
                    continue;
                }

                // Ghi ĐÈ nguyên bản cũ kèm nguồn mới: SaveAsync thay cả khối, nên phải chép lại
                // mọi khoá cũ. Thiếu một khoá là Trang mất webhookSecret hoặc mất chính khoá của
                // nó — hỏng nặng hơn hẳn thứ đang đi chữa.
                var o = t.GiaTri.ToDictionary(x => x.Key, x => (string?)x.Value);
                o["platform"] = nenTang;
                try
                {
                    await cred.SaveAsync(a.TenantId, ChatChannel.Pancake, t.AccountId, o, ct);
                    soDoi++;
                    ra.Add(new { accountId = t.AccountId, platform = nenTang, changed = true, error = (string?)null });
                    log.LogInformation("[chat/pancake] tenant={T} trang={P} nhận lại nguồn: {Cu} → {Moi}",
                        a.TenantId, t.AccountId, cu ?? "(trống)", nenTang);
                }
                catch (Exception ex)
                {
                    ra.Add(new { accountId = t.AccountId, platform = cu, changed = false, error = ex.Message });
                    log.LogError(ex, "[chat/pancake] tenant={T} trang={P} lưu nguồn hỏng", a.TenantId, t.AccountId);
                }
            }
            return Results.Json(new { items = ra, changed = soDoi });
        });

        g.MapPost("/channels/pancake/connect", async (PancakeConnectReq body, HttpContext ctx,
            TkSessionStore sessions, ChannelCredentialStore cred,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters,
            Services.Chat.Channels.ChatHistoryImportQueue hangLichSu,
            Services.Chat.Channels.ChatHistoryJobs viecLichSu,
            ILoggerFactory lf, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (string.IsNullOrWhiteSpace(body?.UserAccessToken) || body!.Pages is not { Count: > 0 })
                return Results.BadRequest(new { error = "Chưa chọn trang nào" });
            if (adapters.OfType<Services.Chat.Channels.PancakeChatAdapter>().FirstOrDefault() is not { } pc)
                return Results.BadRequest(new { error = "Chưa bật kênh Pancake" });

            var log = lf.CreateLogger("chat.pancake");
            // MỘT chuỗi bí mật cho cả công ty: người khai copy một lần, dán sang từng trang bên
            // Pancake. Đã nối trang nào trước đó thì giữ nguyên chuỗi cũ — đổi chuỗi là mọi URL đã
            // dán bên Pancake chết sạch cùng lúc.
            var biMat = await ChuoiBiMatPancakeAsync(cred, a.TenantId, ct);

            var xong = new List<object>();
            var hong = new List<object>();
            // Mã trang đã lưu được, giữ riêng để xếp lượt kéo lịch sử ở cuối — `xong` là kiểu vô
            // danh dựng cho JSON trả về, moi lại trường từ đó phải dùng dynamic.
            var maDaNoi = new List<string>();
            foreach (var t in body.Pages)
            {
                if (string.IsNullOrWhiteSpace(t.Id)) continue;

                // Khoá của trang, theo thứ tự ưu tiên:
                //   1. khoá người khai dán kèm trang đó (hoặc Pancake trả sẵn lúc liệt kê),
                //   2. chính khoá đã dán ở ô đầu, nếu đó là khoá TRANG và đúng trang này,
                //   3. cùng đường mới sinh khoá mới.
                // Thứ tự này là cố ý: sinh mới là HUỶ khoá cũ của trang đó, nên trang nào đang
                // dùng khoá cho việc khác (phần mềm khác, hay tích hợp Pancake bên web TourKit)
                // sẽ chết ngay lúc bấm nối. Chỉ sinh khi thật sự không còn đường nào.
                var token = t.PageAccessToken?.Trim();
                if (string.IsNullOrWhiteSpace(token)
                    && Services.Chat.Channels.PancakeChatAdapter
                           .DocPageIdTuToken(body.UserAccessToken) == t.Id?.Trim())
                    token = body.UserAccessToken!.Trim();
                if (string.IsNullOrWhiteSpace(token))
                {
                    var (sinh, loi) = await pc.GeneratePageTokenAsync(body.UserAccessToken!.Trim(), t.Id!, ct);
                    if (sinh is null)
                    {
                        hong.Add(new { id = t.Id, name = t.Name, error = loi });
                        log.LogWarning("[chat/pancake] tenant={T} trang={P} sinh token hỏng: {L}",
                            a.TenantId, t.Id, loi);
                        continue;
                    }
                    token = sinh;
                }

                var o = new Dictionary<string, string?>
                {
                    ["label"] = string.IsNullOrWhiteSpace(t.Name) ? t.Id : t.Name,
                    ["pageId"] = t.Id,
                    ["pageAccessToken"] = token,
                    ["platform"] = t.Platform,
                    ["webhookSecret"] = biMat,
                };
                // Một trang hỏng KHÔNG được làm sập cả lượt: người khai tick 5 trang mà trang thứ
                // ba lỗi thì phải nối xong 4 trang kia và nói rõ trang nào hỏng, chứ không trả 500
                // rồi để họ đoán. Trước khi có khối này, một mã trang dài quá cột CSDL làm cả lượt
                // nối trả "Internal server error" — không chỉ ra nổi trang nào, vì sao.
                try
                {
                    await cred.SaveAsync(a.TenantId, ChatChannel.Pancake, t.Id!.Trim(), o, ct);
                    xong.Add(new { id = t.Id, name = t.Name, platform = t.Platform });
                    maDaNoi.Add(t.Id!.Trim());
                }
                catch (Exception ex)
                {
                    hong.Add(new { id = t.Id, name = t.Name, error = ex.Message });
                    log.LogError(ex, "[chat/pancake] tenant={T} trang={P} lưu hỏng", a.TenantId, t.Id);
                }
            }

            // Kéo hội thoại cũ NGAY, không bắt người dùng đi tìm nút.
            //
            // Khác Facebook/Instagram (ở đó vẫn phải bấm tay) vì Pancake ở hoàn cảnh khác: webhook
            // chỉ đẩy tin MỚI, nên trang vừa nối xong là một hộp thư trống trơn — không có gì để
            // nhìn, và người khai không có cách nào biết mình đã nối đúng hay sai.
            //
            // An toàn vì hàng đợi chạy MỘT lượt tại một thời điểm cho cả máy chủ (xem
            // ChatHistoryImportQueue): nối 4 trang là 4 lượt NỐI TIẾP, không phải 4 lượt dồn cùng
            // lúc — đúng thứ Pancake chặn. Xếp hàng xong trả lời ngay, không giữ yêu cầu HTTP.
            foreach (var ma in maDaNoi)
            {
                // BatDau giữ chỗ để lượt thứ hai (bấm nối lại) không xếp chồng lên lượt đang chạy.
                if (!viecLichSu.BatDau(a.TenantId, ChatChannel.Pancake, ma)) continue;
                try { await hangLichSu.XepAsync(new(a.TenantId, ChatChannel.Pancake, ma), ct); }
                catch (Exception ex)
                {
                    // Xếp hàng hỏng KHÔNG được làm hỏng lượt nối: trang đã lưu rồi, người dùng vẫn
                    // bấm "Lấy hội thoại cũ" lại được.
                    viecLichSu.KetThuc(a.TenantId, ChatChannel.Pancake, ma,
                        new(0, 0, false, "Không xếp được vào hàng đợi: " + ex.Message));
                    log.LogWarning(ex, "[chat/pancake] tenant={T} trang={P} không xếp được lượt kéo lịch sử",
                        a.TenantId, ma);
                }
            }

            log.LogInformation("[chat/pancake] tenant={T} nối {N} trang, hỏng {H}",
                a.TenantId, xong.Count, hong.Count);
            return Results.Json(new { ok = xong.Count > 0, connected = xong, failed = hong,
                                      dangLayLichSu = xong.Count > 0 }, Web);
        });

        g.MapPost("/channels/{channel:int}/accounts", async (int channel, Dictionary<string, string?> body,
            HttpContext ctx, TkSessionStore sessions, ChannelCredentialStore cred, IConfiguration cfg,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!Enum.IsDefined(typeof(ChatChannel), (short)channel))
                return Results.BadRequest(new { error = "Kênh không hợp lệ" });
            if (ChanKenhAn(cfg, (ChatChannel)channel) is { } an) return an;

            // ⚠️ Pancake BẮT BUỘC lấy page_id làm mã tài khoản, không được sinh ngẫu nhiên: webhook
            // của Pancake dùng chung MỘT đường cho mọi trang và định tuyến ra công ty bằng chính
            // page_id trong gói tin. Đặt mã ngẫu nhiên thì khai xong vẫn không tin nào vào được, mà
            // màn hình lại hiện "đã khai đủ".
            string accountId;
            if ((ChatChannel)channel == ChatChannel.Pancake)
            {
                var pid = body.GetValueOrDefault("pageId");
                if (string.IsNullOrWhiteSpace(pid))
                    return Results.BadRequest(new { error = "Thiếu Page ID — Pancake định tuyến tin theo mã trang" });
                accountId = pid!.Trim();
                // Chuỗi bí mật webhook: dùng CHUNG một chuỗi cho mọi trang của công ty (một URL dán
                // nhiều nơi). Đã có trang nào khai rồi thì lấy lại đúng chuỗi đó.
                if (string.IsNullOrWhiteSpace(body.GetValueOrDefault("webhookSecret")))
                    body["webhookSecret"] = await ChuoiBiMatPancakeAsync(cred, a.TenantId, ct);
            }
            else accountId = Guid.NewGuid().ToString("N")[..8];

            var loi = await ConnectTelegramBotAsync(adapters, ctx, cfg, a.TenantId, accountId,
                (ChatChannel)channel, body, ct);
            if (loi is not null) return Results.BadRequest(new { error = loi });

            await cred.SaveAsync(a.TenantId, (ChatChannel)channel, accountId, body, ct);
            return Results.Json(new { ok = true, accountId }, Web);
        });

        g.MapPut("/channels/{channel:int}/accounts/{accountId}", async (int channel, string accountId,
            Dictionary<string, string?> body, HttpContext ctx, TkSessionStore sessions,
            ChannelCredentialStore cred, IConfiguration cfg,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!Enum.IsDefined(typeof(ChatChannel), (short)channel))
                return Results.BadRequest(new { error = "Kênh không hợp lệ" });

            // Dan bot token MOI thi phai dang ky lai dia chi nhan tin - chuoi bi mat cu gan voi
            // token cu, giu lai la webhook cam ma khong bao gi. De trong o token = giu nguyen.
            var loi = await ConnectTelegramBotAsync(adapters, ctx, cfg, a.TenantId, accountId,
                (ChatChannel)channel, body, ct);
            if (loi is not null) return Results.BadRequest(new { error = loi });

            await cred.SaveAsync(a.TenantId, (ChatChannel)channel, accountId, body, ct);
            return Results.Json(new { ok = true }, Web);
        });

        g.MapDelete("/channels/{channel:int}/accounts/{accountId}", async (int channel, string accountId,
            HttpContext ctx, TkSessionStore sessions, ChannelCredentialStore cred, ChatRepository repo,
            IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!Enum.IsDefined(typeof(ChatChannel), (short)channel))
                return Results.BadRequest(new { error = "Kênh không hợp lệ" });

            // ⚠️ Nói với nhà cung cấp TRƯỚC khi xoá khoá — xoá trước thì không còn khoá nào để
            // gọi lệnh huỷ, và họ nện vào đường đã chết mãi mãi. Mỗi kênh tự biết phải gọi gì
            // (hoặc không có gì để gọi); chỗ này không được biết tên kênh nào cả.
            var boNoi = adapters.FirstOrDefault(x => x.Channel == (ChatChannel)channel);
            var daGo = boNoi is null || await boNoi.DisconnectAsync(a.TenantId, accountId, ct);

            // CỐ Ý không xoá hội thoại cũ của tài khoản này: lịch sử chat với khách là dữ liệu
            // nghiệp vụ, gỡ kết nối chỉ nghĩa là "thôi không nhận/gửi qua tài khoản này nữa".
            var xoa = await cred.DeleteAsync(a.TenantId, (ChatChannel)channel, accountId, ct);
            // Không gắn với hội thoại nào — gỡ kết nối là việc ở mức tài khoản kênh.
            await GhiNhatKyAsync(ctx, repo, sessions, a, null, "go-ket-noi",
                new JsonObject
                {
                    ["kenh"] = channel,
                    ["taiKhoan"] = accountId,
                    // Ghi lại để về sau còn truy: gỡ mà nhà cung cấp không nhận thì webhook cũ vẫn
                    // sống, và triệu chứng lúc đó ("sao tự nhiên có tin lạ") không gợi được về đây.
                    ["daBaoNhaCungCap"] = daGo,
                }.ToJsonString(), ct);
            return Results.Json(new { ok = true, removed = xoa, providerNotified = daGo }, Web);
        });

        // ── Cấu hình trợ lý chat ────────────────────────────────────────────
        //
        // ĐỌC thì mọi nhân viên trực chat đều cần (giao diện hiện trạng thái bot bật/tắt);
        // SỬA thì cần quyền cấu hình hệ thống — đây là giọng nói của cả công ty với khách.
        g.MapGet("/bot-settings", async (HttpContext ctx, TkSessionStore sessions,
            ChatBotSettingsRepository repo, IConfiguration cfg, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();

            var v = await repo.GetAsync(a.TenantId, ct);
            return Results.Json(new
            {
                enabled = v.Enabled,
                // Số giây giữ tin lại trước khi gửi. Giao diện cần để biết có vẽ nút Thu hồi
                // hay không; 0 = quản trị đã tắt, đừng vẽ dải đếm ngược làm gì.
                undoSendSeconds = ChatRules.HoanGuiGiay(ChatSender.Agent,
                    cfg.GetValue("Chat:UndoSendSeconds", 5)),
                persona = v.Persona,
                greeting = v.Greeting,
                muteMinutes = v.MuteMinutes,
                historyTurns = v.HistoryTurns,
                tourLookup = v.TourLookup,
                tourLookupByUser = v.TourLookupByUser,
                // Giới hạn do máy chủ nói ra để giao diện không phải chép cứng — sửa mốc ở
                // Domain là màn hình đổi theo, không lệch.
                limits = new
                {
                    personaChars = ChatBotSettings.MaxPersonaChars,
                    minHistory = ChatBotSettings.MinHistoryTurns,
                    maxHistory = ChatBotSettings.MaxHistoryTurns,
                },
            }, Web);
        });

        g.MapPut("/bot-settings", async (BotSettingsReq body, HttpContext ctx,
            TkSessionStore sessions, ChatBotSettingsRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!repo.Configured) return NotConfigured();

            // Kẹp giá trị nằm ở Domain (Normalized) chứ không ở đây: worker đọc cùng bộ luật đó,
            // và kiểm hai nơi là hai nơi lệch nhau.
            await repo.SaveAsync(a.TenantId, new ChatBotSettings(
                body.Enabled, body.Persona, body.Greeting,
                body.MuteMinutes ?? ChatRules.BotCamPhutMacDinh, body.HistoryTurns ?? 12,
                body.TourLookup ?? false, body.TourLookupByUser ?? false), ct);

            return Results.Json(new { ok = true }, Web);
        });

        // ── Mẫu trả lời nhanh ───────────────────────────────────────────────
        // ĐỌC thì mọi nhân viên trực chat đều cần; SỬA/XOÁ thì cần quyền cấu hình hệ thống —
        // đây là bộ câu dùng chung cả đội, một người sửa là cả đội đổi theo.
        g.MapGet("/quick-replies", async (HttpContext ctx, TkSessionStore sessions,
            ChatQuickReplyRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!repo.Configured) return NotConfigured();
            // ⚠️ Bóc nút ra MẢNG THẬT, đừng trả nguyên chuỗi JSON trong CSDL. Trả chuỗi thì
            // giao diện gọi .length lên nó và ra SỐ KÝ TỰ — màn hình hiện "68 nút" cho một mẫu
            // có hai nút, còn chỗ chèn mẫu vào ô soạn thì .map lên chuỗi và hỏng hẳn.
            var ds = await repo.ListAsync(a.TenantId, ct);
            return Results.Json(new
            {
                items = ds.Select(m => new
                {
                    m.Id, m.Trigger, m.Body,
                    buttons = ChatRules.ReadButtons(m.Buttons)
                        .Select(b => new { chu = b.Label, url = b.Url }),
                }),
            }, Web);
        });

        g.MapPut("/quick-replies", async (QuickReplyReq body, HttpContext ctx,
            TkSessionStore sessions, ChatQuickReplyRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!repo.Configured) return NotConfigured();
            if (string.IsNullOrWhiteSpace(body.Body))
                return Results.BadRequest(new { error = "Chưa nhập nội dung mẫu" });
            try
            {
                // Nút KHÔNG cắt theo kênh ở đây: mẫu dùng chung cho cả sáu kênh, mà mỗi kênh
                // một giới hạn. Cắt lúc GỬI, khi đã biết hội thoại thuộc kênh nào.
                var nutMau = body.Buttons is { Count: > 0 } dsN
                    ? new JsonArray(dsN.Select(x => (JsonNode)new JsonObject
                      {
                          ["chu"] = x.Label,
                          ["url"] = x.Url,
                      }).ToArray()).ToJsonString()
                    : null;
                var id = await repo.UpsertAsync(a.TenantId, body.Trigger, body.Body.Trim(), ct,
                    buttonsJson: nutMau);
                return Results.Json(new { ok = true, id }, Web);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        g.MapDelete("/quick-replies/{id:long}", async (long id, HttpContext ctx,
            TkSessionStore sessions, ChatQuickReplyRepository repo, CancellationToken ct) =>
        {
            var a = SessionAuth.Read(ctx, sessions);
            if (a == null) return SessionAuth.Unauthorized();
            if (!await SessionAuth.CanConfigSystemAsync(a.SessionId, sessions, ct))
                return SessionAuth.ForbiddenConfigSystem();
            if (!repo.Configured) return NotConfigured();
            return Results.Json(new { ok = true, removed = await repo.DeleteAsync(a.TenantId, id, ct) }, Web);
        });
    }

    /// <summary>
    /// Địa chỉ CÔNG KHAI của bản chạy này — dùng cho cả URL webhook lẫn callback cấp quyền.
    ///
    /// <para>Mặc định lấy theo địa chỉ của chính yêu cầu đang tới. Nhưng lúc dev thì đó là
    /// <c>localhost</c>, mà Zalo/Meta <b>không gọi vào localhost được</b> — nên cho phép đè bằng
    /// <c>Chat:PublicBaseUrl</c> (dán URL đường hầm ngrok vào đó).</para>
    /// </summary>
    /// <summary>
    /// Nối bot Telegram bằng MỘT nút: xác thực token → sinh chuỗi bí mật → đăng ký địa chỉ nhận
    /// tin. Kết quả bơm thẳng vào <paramref name="body"/> để chỗ gọi lưu MỘT lần.
    /// </summary>
    /// <returns><c>null</c> = xong (hoặc không phải việc của kênh này); khác <c>null</c> = câu lỗi
    /// hiện cho người dùng.</returns>
    private static async Task<string?> ConnectTelegramBotAsync(
        IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, HttpContext ctx,
        IConfiguration cfg, string tenantId, string accountId, ChatChannel kenh,
        Dictionary<string, string?> body, CancellationToken ct)
    {
        if (kenh != ChatChannel.Telegram) return null;

        // Ô token để trống = người dùng đang sửa tên gợi nhớ, hoặc mới tạo bản nháp. Không đăng ký
        // lại: chuỗi bí mật hiện có vẫn đúng với token hiện có.
        body.TryGetValue("botToken", out var token);
        if (string.IsNullOrWhiteSpace(token)) return null;

        var tg = adapters.OfType<Services.Chat.Channels.TelegramChatAdapter>().FirstOrDefault();
        if (tg is null) return "Kênh Telegram chưa được bật trên máy chủ";

        // ⚠️ Mỗi bot MỘT đường riêng, có mã tài khoản trên URL — thân tin Telegram không nói bot
        // nào, định danh duy nhất nằm ở chính đường dẫn đã khai lúc đăng ký.
        var duong = $"{PublicOrigin(ctx, cfg)}/api/v1/chat/webhook/telegram/{tenantId}/{accountId}";
        var kq = await tg.ConnectBotAsync(token, duong, ct);
        if (!kq.Ok) return kq.Loi;

        body["webhookSecret"] = kq.ChuoiBiMat;
        if (!string.IsNullOrWhiteSpace(kq.BotId)) body["botId"] = kq.BotId;
        if (!string.IsNullOrWhiteSpace(kq.Username)) body["botUsername"] = kq.Username;

        // Chưa đặt tên gợi nhớ thì lấy @tên bot. Nối ba bot mà cả ba đều trống tên thì trong danh
        // sách không phân biệt nổi cái nào với cái nào.
        if (string.IsNullOrWhiteSpace(body.GetValueOrDefault("label"))
            && !string.IsNullOrWhiteSpace(kq.Username))
            body["label"] = "@" + kq.Username;

        return null;
    }

    /// <summary>
    /// Bot token của một tài khoản Telegram. Lùi về <c>Telegram:BotToken</c> dùng chung khi tài
    /// khoản chưa có khoá riêng — giữ tương thích với bản một-bot cũ, y như trong bộ nối.
    /// </summary>
    private static async Task<string?> TelegramTokenAsync(ChannelCredentialStore cred,
        IConfiguration cfg, string tenantId, string? accountId, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(accountId))
        {
            var c = await cred.GetAsync(tenantId, ChatChannel.Telegram, accountId!, ct);
            if (c is not null && c.TryGetValue("botToken", out var rieng) && !string.IsNullOrWhiteSpace(rieng))
                return rieng;
        }
        var chung = cfg["Telegram:BotToken"];
        return string.IsNullOrWhiteSpace(chung) ? null : chung;
    }

    /// <summary>Đổi <c>file_id</c> thành byte thật. Hai lượt gọi: hỏi đường, rồi tải.</summary>
    /// <remarks>Token nằm TRONG đường dẫn nên tuyệt đối không ghi URL ra nhật ký.</remarks>
    private static async Task<IResult> TelegramFileAsync(IHttpClientFactory httpFac, string token,
        string fid, CancellationToken ct)
    {
        var http = httpFac.CreateClient();
        using var meta = await http.GetAsync(
            $"https://api.telegram.org/bot{token}/getFile?file_id={Uri.EscapeDataString(fid)}", ct);
        var raw = await meta.Content.ReadAsStringAsync(ct);
        var duong = JsonNode.Parse(raw)?["result"]?["file_path"]?.ToString();
        if (string.IsNullOrWhiteSpace(duong)) return Results.NotFound();

        var res = await http.GetAsync($"https://api.telegram.org/file/bot{token}/{duong}", ct);
        if (!res.IsSuccessStatusCode) return Results.NotFound();
        var bytes = await res.Content.ReadAsByteArrayAsync(ct);
        return Results.File(bytes, res.Content.Headers.ContentType?.ToString() ?? "application/octet-stream");
    }

    /// <summary>
    /// Ảnh đại diện cho giao diện. Đường TƯƠNG ĐỐI nghĩa là ảnh phải đi qua máy chủ mình (Telegram
    /// — vì đường tải thật của họ chứa bot token), nên phải gắn thêm mã phiên: thẻ &lt;img&gt; không
    /// gửi được tiêu đề xác thực. Đường tuyệt đối (Zalo/Meta) thì để nguyên.
    /// </summary>
    private static string? ContactAvatarUrl(string? url, string sessionId)
        => string.IsNullOrWhiteSpace(url) || !url.StartsWith('/') ? url
           : $"{url}?sessionId={Uri.EscapeDataString(sessionId)}";

    /// <summary>
    /// Nối luôn tài khoản Instagram liên kết với Trang vừa nối, nếu có.
    ///
    /// <para>Instagram Direct đi qua CHÍNH Trang đó — cùng ứng dụng Meta, cùng token, cùng khoá ký.
    /// Nên bắt khách bấm thêm một nút nữa là bắt họ làm một việc máy tự làm được.</para>
    ///
    /// <para>⚠️ Không bao giờ chặn việc nối Trang: Trang không có Instagram là chuyện bình thường.</para>
    /// </summary>
    /// <returns>Đoạn chữ nối thêm vào câu báo thành công, hoặc rỗng.</returns>
    private static async Task<string> ConnectLinkedInstagramAsync(
        IEnumerable<Services.Chat.Channels.IChatChannelAdapter> adapters, string tenantId,
        Services.Chat.Channels.PageCandidate trang, CancellationToken ct)
    {
        var ig = adapters.OfType<Services.Chat.Channels.InstagramChatAdapter>().FirstOrDefault();
        if (ig is null) return "";
        var id = await ig.ConnectFromPageAsync(tenantId, trang.PageId, trang.Name, trang.AccessToken, ct);
        return id is null ? "" : " và tài khoản Instagram liên kết";
    }

    private static string PublicOrigin(HttpContext ctx, IConfiguration cfg)
    {
        var dat = cfg["Chat:PublicBaseUrl"];
        return string.IsNullOrWhiteSpace(dat)
            ? $"{ctx.Request.Scheme}://{ctx.Request.Host}"
            : dat.TrimEnd('/');
    }

    /// <param name="Values">Giá trị từng ô, khoá theo <c>ChatTemplateSlot.Key</c>.</param>
    public record SendTemplateReq(string? TemplateId, Dictionary<string, string>? Values);

    /// <summary>
    /// Chữ ghi vào hội thoại cho một tin mẫu.
    ///
    /// <para>Nền tảng KHÔNG trả về nội dung cuối cùng sau khi ghép ô, và bên mình cũng không
    /// dựng lại được (bản xem trước có thể thiếu, mẫu có thể đổi). Nên ghi tên mẫu kèm giá trị
    /// đã điền — đủ để sau này ai đọc lại hội thoại cũng biết khách đã nhận gì.</para>
    /// </summary>
    private static string MoTaMauDaGui(Services.Chat.Channels.ChatTemplate mau,
        IReadOnlyDictionary<string, string> giaTri)
    {
        var oDien = mau.Slots.Count == 0
            ? ""
            : " — " + string.Join(" · ", mau.Slots.Select(x => giaTri.GetValueOrDefault(x.Key, "")));
        return $"[Tin mẫu] {mau.Name}{oDien}";
    }

    private const string ZaloCallbackPath = "/api/v1/chat/oauth/zalo/callback";

    /// <remarks>Chuỗi này phải nằm trong <b>Valid OAuth Redirect URIs</b> của ứng dụng bên Meta,
    /// khớp từng ký tự. Đổi ở đây là phải sửa cả bên đó.</remarks>
    private const string MessengerCallbackPath = "/api/v1/chat/oauth/messenger/callback";

    /// Đường Meta gọi lại sau khi người dùng đi hết luồng Embedded Signup của WhatsApp.
    private const string WhatsAppCallbackPath = "/api/v1/chat/oauth/whatsapp/callback";

    /// Đường TikTok gọi lại sau khi người dùng bấm Đồng ý.
    private const string TikTokCallbackPath = "/api/v1/chat/oauth/tiktok/callback";

    /// <summary>Id các Trang công ty này đã nối — để trang chọn Trang không mời nối lại cái đã có.</summary>
    private static async Task<HashSet<string>> ConnectedIdsAsync(ChannelCredentialStore cred, string tenantId,
        CancellationToken ct)
    {
        var ds = await cred.ListAccountsAsync(tenantId, ChatChannel.Messenger, ct);
        return ds.Select(t => t.GiaTri.GetValueOrDefault("pageId", t.AccountId))
                 .Where(x => !string.IsNullOrWhiteSpace(x))
                 .ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Trang CHỌN TRANG — nửa sau của bước nối Facebook, thứ Zalo không cần.
    ///
    /// <para>Là HTML dựng tay chứ không phải một trang React vì nó chạy trong cửa sổ phụ Meta vừa
    /// đá về: <b>không có phiên đăng nhập</b>, nên không nạp được ứng dụng chính. Một form thuần,
    /// mỗi Trang một nút, mã <c>ma</c> là thứ duy nhất chứng minh lượt chọn này là thật.</para>
    /// </summary>
    private static IResult PagePickerPage(string ma, IReadOnlyList<Services.Chat.Channels.PageCandidate> trang,
        HashSet<string> daNoi, string? thongDiep)
    {
        var b = new System.Text.StringBuilder();
        b.Append("<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\">");
        b.Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">");
        b.Append("<title>Chọn Trang Facebook</title><style>");
        b.Append("body{font-family:system-ui,sans-serif;padding:28px 24px;line-height:1.6;color:#0F172A;max-width:520px;margin:0 auto}");
        b.Append("h2{margin:0 0 4px;font-size:20px}p{margin:0 0 20px;color:#64748B}");
        b.Append(".ok{background:#F0FDF4;border:1px solid #BBF7D0;color:#15803D;padding:10px 12px;border-radius:8px;margin:0 0 16px}");
        b.Append("ul{list-style:none;padding:0;margin:0;border:1px solid #E2E8F0;border-radius:10px;overflow:hidden}");
        b.Append("li{display:flex;align-items:center;gap:12px;padding:12px 14px;border-top:1px solid #E2E8F0}");
        b.Append("li:first-child{border-top:0}");
        b.Append(".ten{flex:1;min-width:0}.ten b{display:block;font-weight:600;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}");
        b.Append(".ten small{color:#94A3B8;font-variant-numeric:tabular-nums}");
        b.Append("button{font:inherit;font-size:14px;padding:7px 14px;border-radius:8px;border:0;cursor:pointer}");
        b.Append("button.chinh{background:#0F172A;color:#fff}button.phu{background:#F1F5F9;color:#475569}");
        b.Append("button:active{transform:translateY(1px)}");
        b.Append(".da{color:#15803D;font-size:13px;font-weight:600}");
        b.Append("</style></head><body>");
        b.Append("<h2>Chọn Trang để nối</h2>");
        b.Append("<p>Chỉ Trang bạn chọn mới vào hộp thư. Nối xong một Trang có thể chọn tiếp Trang khác, "
            + "hoặc đóng cửa sổ này.</p>");
        if (thongDiep is not null) b.Append("<div class=\"ok\">").Append(System.Net.WebUtility.HtmlEncode(thongDiep)).Append("</div>");

        if (trang.Count == 0)
            b.Append("<p>Không có Trang nào để chọn.</p>");
        else
        {
            b.Append("<form method=\"post\" action=\"/api/v1/chat/oauth/messenger/select\">");
            b.Append("<input type=\"hidden\" name=\"ma\" value=\"").Append(System.Net.WebUtility.HtmlEncode(ma)).Append("\"><ul>");
            foreach (var t in trang)
            {
                var xong = daNoi.Contains(t.PageId);
                b.Append("<li><span class=\"ten\"><b>").Append(System.Net.WebUtility.HtmlEncode(t.Name))
                 .Append("</b><small>").Append(System.Net.WebUtility.HtmlEncode(t.PageId)).Append("</small></span>");
                if (xong) b.Append("<span class=\"da\">Đã nối</span>");
                b.Append("<button class=\"").Append(xong ? "phu" : "chinh")
                 .Append("\" name=\"pageId\" value=\"").Append(System.Net.WebUtility.HtmlEncode(t.PageId)).Append("\">")
                 .Append(xong ? "Nối lại" : "Nối Trang này").Append("</button></li>");
            }
            b.Append("</ul></form>");
        }
        b.Append("</body></html>");
        return Results.Content(b.ToString(), "text/html; charset=utf-8");
    }

    /// <summary>
    /// Trang nhỏ trả về sau khi cấp quyền. Hỏng thì để nguyên cho người dùng đọc lý do — đóng
    /// phụt mất câu lỗi là kiểu tệ nhất, họ chỉ thấy "không có gì xảy ra".
    ///
    /// <para>⚠️ <b>Không được chỉ gọi <c>window.close()</c>.</b> Lệnh đó chỉ chạy được với cửa sổ
    /// do chính script mở ra. Trên ĐIỆN THOẠI, luồng cấp quyền thường đi ngay trong tab hiện tại
    /// (trình duyệt di động chặn cửa sổ bật lên), nên <c>close()</c> im lặng không làm gì và người
    /// dùng mắc kẹt ở trang trắng này — cấp quyền xong xuôi mà trông như hỏng.</para>
    ///
    /// <para>Nên: có cửa sổ mẹ thì đóng như cũ; không có thì quay về thẳng hộp thư.</para>
    /// </summary>
    /// <param name="duongDan">Đường bấm thẳng tới chỗ người dùng cần đi (tuỳ chọn). Chữ hướng dẫn
    ///   "vào Facebook → Cài đặt → …" đúng nhưng bắt người ta tự mò qua bốn lớp menu; một đường
    ///   bấm được thì họ tới nơi ngay.</param>
    /// <param name="chuDuongDan">Chữ trên đường bấm đó.</param>
    private static IResult PermissionPage(bool xong, string thongDiep,
        string? duongDan = null, string? chuDuongDan = null)
    {
        var mau = xong ? "#16A34A" : "#DC2626";
        // BÁO VỀ CỬA SỔ MẸ trước khi đóng. Thiếu vế này thì cấp quyền xong, cửa sổ phụ tự đóng,
        // nhưng màn khai kênh ở tab mẹ vẫn hiện trạng thái CŨ — người dùng phải tự tải lại trình
        // duyệt mới thấy tài khoản vừa nối. Chủ dự án báo 14/09/2026.
        //
        // Gửi kèm origin của chính mình và bên nhận cũng kiểm origin: postMessage không kiểm thì
        // bất kỳ trang nào mở được tab này cũng bắn được lệnh làm mới vào.
        var tuDong = xong
            ? "<script>setTimeout(function(){"
              + "try{if(window.opener&&!window.opener.closed)"
              + "window.opener.postMessage({tourkit:'chat-kenh-xong'},location.origin);}catch(e){}"
              + "if(window.opener&&!window.opener.closed){window.close();}"
              + "else{location.href='/chat-inbox';}},1500)</script>"
            : "";
        var html = $"""
            <!doctype html><html lang="vi"><head><meta charset="utf-8">
            <title>Cấp quyền kênh chat</title></head>
            <body style="font-family:system-ui,sans-serif;padding:32px;line-height:1.6">
            <h2 style="color:{mau};margin:0 0 8px">{(xong ? "Đã cấp quyền" : "Cấp quyền không xong")}</h2>
            <p>{System.Net.WebUtility.HtmlEncode(thongDiep)}</p>
            {(duongDan is null ? "" : $"""
              <p><a href="{System.Net.WebUtility.HtmlEncode(duongDan)}" target="_blank" rel="noopener noreferrer"
                    style="display:inline-block;margin:4px 0 8px;padding:9px 14px;border-radius:8px;
                           background:#1877F2;color:#fff;text-decoration:none;font-weight:600">
                {System.Net.WebUtility.HtmlEncode(chuDuongDan ?? "Mở Facebook")}</a></p>
              """)}
            <p style="color:#64748B">{(xong ? "Đang quay lại hộp thư…" : "Quay lại hộp thư rồi thử lại.")}</p>
            {tuDong}</body></html>
            """;
        return Results.Content(html, "text/html; charset=utf-8");
    }

    /// <summary>
    /// Đã khai đủ khoá để tài khoản này chạy được chưa.
    ///
    /// <para><paramref name="nenTang"/> = máy chủ có ứng dụng dùng chung cho kênh này không. Tài
    /// khoản nối bằng một nút KHÔNG lưu khoá ứng dụng (chúng nằm ở appsettings), nên nếu vẫn đòi
    /// đủ các ô đó thì mọi tài khoản nối theo luồng mới đều hiện "chưa khai đủ" — sai, và người
    /// dùng sẽ đi khai tay lại một thứ đang chạy tốt.</para>
    /// </summary>
    private static bool IsFullyConfigured(ChatChannel kenh, IReadOnlyDictionary<string, string> g, bool nenTang) => kenh switch
    {
        ChatChannel.Zalo => g.ContainsKey("refreshToken")
                            && (nenTang || (g.ContainsKey("appId") && g.ContainsKey("secretKey"))),
        ChatChannel.Messenger => g.ContainsKey("pageId") && g.ContainsKey("pageAccessToken")
                                 && (nenTang || (g.ContainsKey("appSecret") && g.ContainsKey("verifyToken"))),
        ChatChannel.Telegram => g.ContainsKey("botToken") && g.ContainsKey("webhookSecret"),
        // Instagram đi bằng chính Page Access Token của Trang đã nối, nên chỉ cần hai ô này.
        ChatChannel.Instagram => g.ContainsKey("igId") && g.ContainsKey("pageAccessToken"),
        ChatChannel.WhatsApp => g.ContainsKey("phoneNumberId") && g.ContainsKey("accessToken"),
        ChatChannel.TikTok => g.ContainsKey("openId") && g.ContainsKey("businessId")
                              && g.ContainsKey("accessToken"),
        // Pancake KHÔNG ký nội dung webhook, nên thiếu webhookSecret là coi như chưa khai xong —
        // dù đã có khoá gửi tin. Có khoá mà thiếu chuỗi bí mật thì gửi đi được nhưng không nhận
        // được tin nào, và trên màn hình trông y hệt một kênh đã nối xong.
        ChatChannel.Pancake => g.ContainsKey("pageAccessToken") && g.ContainsKey("webhookSecret"),
        _ => false,
    };

    /// <summary>
    /// Chuỗi bí mật webhook Pancake của MỘT công ty — dùng chung cho mọi trang.
    ///
    /// <para>Vì sao dùng chung: Pancake bắt khai webhook ở phần Công cụ của TỪNG trang và không có
    /// API khai hộ, nên nối 5 trang là dán 5 lần. Một chuỗi chung thì copy một lần dán nhiều lần.
    /// URL riêng từng trang cũng không an toàn hơn đáng kể, vì đằng nào cũng phải đối chiếu
    /// <c>page_id</c> mới tin được gói tin.</para>
    ///
    /// <para><b>Đã có trang nào khai rồi thì LẤY LẠI chuỗi cũ.</b> Sinh chuỗi mới là mọi URL đã dán
    /// bên Pancake chết cùng lúc, và không có cảnh báo nào — chỉ là tin ngừng về.</para>
    /// </summary>
    private static async Task<string> ChuoiBiMatPancakeAsync(ChannelCredentialStore cred,
        string tenantId, CancellationToken ct)
    {
        var ds = await cred.ListAccountsAsync(tenantId, ChatChannel.Pancake, ct);
        var cu = ds.Select(x => x.GiaTri.GetValueOrDefault("webhookSecret"))
                   .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        return string.IsNullOrWhiteSpace(cu)
            ? Services.Chat.Channels.PancakeChatAdapter.SinhChuoiBiMat()
            : cu!;
    }

    /// Thân POST /channels/pancake/pages — chỉ mang token tài khoản, không lưu lại.
    public record PancakeTokenReq(string? UserAccessToken);

    /// Một trang người dùng đã tick. <paramref name="PageAccessToken"/> có giá trị = dán lại token
    /// sẵn có (KHÔNG sinh mới, tránh huỷ token đang dùng cho việc khác).
    public record PancakePagePick(string? Id, string? Name, string? Platform, string? PageAccessToken);

    /// Thân POST /channels/pancake/connect.
    public record PancakeConnectReq(string? UserAccessToken, List<PancakePagePick>? Pages);

    /// <summary>
    /// Ghi một dòng nhật ký dưới danh nghĩa NGƯỜI ĐANG THAO TÁC.
    ///
    /// <para>Mã người lấy từ PHIÊN qua <c>EnsureCrmUserIdAsync</c>, không lấy từ thân yêu cầu và
    /// cũng không lấy tên đăng nhập: toàn cụm chat khoá theo MÃ, một loại khoá duy nhất (đặc tả
    /// mục 4b).</para>
    ///
    /// <para>⚠️ <b>Tra mã hụt thì BỎ QUA lượt ghi + cảnh báo, TUYỆT ĐỐI không ghi <c>null</c>.</b>
    /// Trong <c>chat_audit</c>, <c>user_id = NULL</c> đã mang nghĩa <b>hệ thống</b> (vòng quay chia
    /// việc ở <c>ChatInboundService</c>). Để null của "không tra ra mã" lọt xuống là ghi đè nghĩa
    /// đó — nhật ký sẽ khai rằng máy tự làm trong khi thật ra có người bấm, tức là làm hỏng đúng
    /// thứ sinh ra để tra. Nhét một số ma thuật (0, -1) còn tệ hơn: số đó rồi sẽ đụng một mã nhân
    /// viên thật.</para>
    ///
    /// <para>Bỏ qua chứ không ném: nhật ký hỏng không được làm hỏng thao tác chính — nhân viên
    /// bấm đóng hội thoại mà nhận lỗi chỉ vì thiếu một id phụ là đổi một sự cố ghi chép thành
    /// một sự cố vận hành. Cùng lý lẽ với <c>ChatRepository.AppendAuditAsync</c> (không bao giờ ném).</para>
    /// </summary>
    private static async Task GhiNhatKyAsync(HttpContext ctx, ChatRepository repo,
        TkSessionStore sessions, SessionAuth.Ctx a, long? hoiThoaiId, string hanhDong,
        string? chiTiet = null, CancellationToken ct = default)
    {
        var maNguoi = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
        if (maNguoi is null)
        {
            ctx.RequestServices.GetRequiredService<ILoggerFactory>()
               .CreateLogger("chat.nhatky")
               .LogWarning("[chat/nhật ký] BỎ QUA {HD} (hội thoại {H}): phiên của {U} không tra ra "
                   + "mã nhân viên. Không ghi null vì null nghĩa là HỆ THỐNG.",
                   hanhDong, hoiThoaiId, a.Username);
            return;
        }
        await repo.AppendAuditAsync(a.TenantId, hoiThoaiId, maNguoi, hanhDong, chiTiet, ct);
    }

    /// <summary>
    /// Thao tác RIÊNG CỦA TỪNG NGƯỜI (theo dõi, đánh dấu chưa đọc) mà không tra ra mã nhân viên.
    ///
    /// <para>Ba bảng dấu vết cá nhân khoá theo <c>user_id NOT NULL</c> — không có mã thì không có
    /// gì để ghi. Trả 400 kèm lời chỉ dẫn chứ KHÔNG trả <c>ok=false</c> hay 200 im lặng: hai kiểu
    /// đó nói dối rằng đã làm xong, và người dùng bấm lại mãi không hiểu vì sao không có gì đổi.
    /// Cùng câu chữ với nhánh nhận việc, vì cùng một nguyên nhân và cùng một cách chữa.</para>
    ///
    /// <para>⚠️ KHÁC hẳn nhật ký (<see cref="GhiNhatKyAsync"/>): nhật ký là hiệu ứng phụ nên bỏ
    /// qua trong im lặng có cảnh báo, còn đây là chính việc người dùng yêu cầu.</para>
    /// </summary>
    private static IResult ThieuMaNhanVien()
        => Results.Json(new { error = "Không xác định được mã nhân viên của bạn — đăng nhập lại rồi thử lại." },
            statusCode: StatusCodes.Status400BadRequest);

    private static IResult NotConfigured()
        => Results.Json(new { error = "Chưa khai cơ sở dữ liệu chat (ConnectionStrings:Chat)" }, statusCode: 503);

    /// <summary>
    /// Ai có quyền chat, dùng vé của người đang thao tác. Lấy vé hỏng (phiên cũ, ERP từ chối đăng
    /// nhập lại) thì lùi về bản đã lưu — không để chuyện vé làm hỏng thao tác chính. <c>null</c> =
    /// không biết, chỗ gọi KHÔNG lọc. Xem <see cref="ChatAgentPermissions"/>.
    /// </summary>
    private static async Task<IReadOnlySet<int>?> ChatAgentsAsync(ChatAgentPermissions agents,
        TkSessionStore sessions, string tenantId, string sessionId, CancellationToken ct)
    {
        string jwt;
        try { jwt = await sessions.GetValidJwtAsync(sessionId, ct); }
        catch (Exception) when (!ct.IsCancellationRequested) { return agents.GetCachedOnly(tenantId); }
        return await agents.GetAsync(tenantId, jwt, ct);
    }

    /// Mã của một dòng trong danh sách nhân viên — dòng mới dựng là đối tượng vô danh, dòng đọc từ
    /// đệm Redis là JsonElement, nên đi qua JSON cho cả hai.
    private static int? StaffId(object staff) => ChatStaffDirectory.StaffId(staff);

    /// <summary>
    /// Ô cần nhập cho từng kênh. MỘT nguồn — giao diện đọc để tự vẽ form, thêm kênh không phải
    /// sửa giao diện.
    /// </summary>
    /// <remarks><c>MoiTaiKhoanMotUrl</c>: Telegram cần URL riêng cho từng bot (thân tin không cho
    /// biết bot nào); Zalo/Messenger nhiều tài khoản chung một URL.</remarks>
    /// <param name="Type">"text" (điền sẵn lại được) · "secret" (KHÔNG bao giờ trả ra client) ·
    /// "note" (chỉ là dòng hướng dẫn, không phải ô nhập).</param>
    /// <summary>
    /// Chốt chặn thứ hai cho kênh đang ẩn: KHÔNG cho nối thêm tài khoản mới.
    ///
    /// <para>Giấu mục khai khỏi màn hình (xem <c>GET /channels</c>) mới là chặn nửa vời — tab mở
    /// từ trước lúc đổi cấu hình, bản lưu trong trình duyệt, hay một lệnh gọi thẳng đều đi vòng
    /// qua được. Nối lén được một Trang là tin khách chảy vào một kênh công ty không định mở.</para>
    ///
    /// <para>CHỈ chặn đường NỐI MỚI. Sửa/xoá/nạp lịch sử của tài khoản đã nối vẫn cho qua: ẩn một
    /// kênh không có nghĩa là nhốt luôn thứ đang chạy — người vận hành còn phải dọn được.</para>
    /// </summary>
    private static IResult? ChanKenhAn(IConfiguration cfg, ChatChannel kenh)
        => Services.Chat.ChatChannelVisibility.IsHidden(cfg, kenh)
            ? Results.BadRequest(new { error = "Kênh này đang tắt trên hệ thống. Liên hệ quản trị nếu cần mở lại." })
            : null;

    /// <param name="Hint">Chữ mờ trong ô — cho VÍ DỤ về định dạng, không lặp lại nhãn. Ô token
    /// dài mà không có ví dụ thì người khai không biết mình dán đúng thứ chưa.</param>
    private record FieldSpec(string Key, string Label, string Type = "text", string Hint = "");

    /// <param name="TenNgan">Tên cho dải tab. Từ khi có SÁU kênh, tên đầy đủ làm dải tab vỡ
    /// thành hai dòng cao thấp lệch nhau. Tên đầy đủ vẫn dùng cho tiêu đề mục bên dưới — chỗ đó
    /// có chỗ và cần nói rõ ("Zalo OA" khác Zalo cá nhân, "Instagram Direct" là tin nhắn riêng).</param>
    private static readonly (ChatChannel Kenh, string Ten, string TenNgan, FieldSpec[] O, bool MoiTaiKhoanMotUrl)[] KhaiBao =
    {
        (ChatChannel.Zalo, "Zalo OA", "Zalo", new[]
        {
            new FieldSpec("label",        "Tên gợi nhớ", "text",   "OA Hà Nội"),
            new FieldSpec("appId",        "App ID",      "text",   "1234567890123456789"),
            new FieldSpec("secretKey",    "App Secret Key", "secret", "Ứng dụng → Cài đặt. Dùng để GỬI tin"),
            new FieldSpec("oaSecretKey",  "OA Secret Key",  "secret", "Sản phẩm → Official Account → Cài đặt chung. Dùng để NHẬN tin"),
            new FieldSpec("refreshToken", "Refresh Token", "secret", "Để trống — bấm \"Cấp quyền OA\" là tự điền"),
            new FieldSpec("note",
                "Zalo cấp HAI khoá bí mật khác nhau: App Secret Key để gửi, OA Secret Key để nhận. "
                + "Bỏ trống OA Secret Key thì hệ thống dùng tạm App Secret Key — nếu tin khách không "
                + "vào hộp thư thì gần như chắc chắn là do thiếu ô này.", "note"),
            new FieldSpec("note2",
                "Đây là OA RIÊNG của chat, độc lập với OA khai cho bản tin sáng ở Tự động hoá.", "note"),
        }, false),
        (ChatChannel.Messenger, "Facebook Messenger", "Messenger", new[]
        {
            new FieldSpec("label",           "Tên gợi nhớ", "text", "Trang chi nhánh Q1"),
            new FieldSpec("pageId",          "ID Trang",    "text", "102938475610293"),
            new FieldSpec("pageAccessToken", "Page Access Token", "secret", "EAAG… (lấy ở Meta for Developers)"),
            new FieldSpec("appSecret",       "App Secret",  "secret", "Dùng để kiểm chữ ký webhook"),
            new FieldSpec("verifyToken",     "Verify Token", "secret", "Bạn tự đặt, dán y hệt vào Meta"),
            new FieldSpec("note",
                "Bốn ô này CHỈ dùng khi công ty tự tạo ứng dụng riêng trên Meta for Developers. "
                + "Bình thường bấm \"Kết nối Facebook\" là xong — không phải khai gì.", "note"),
        }, false),
        (ChatChannel.Instagram, "Instagram Direct", "Instagram", new[]
        {
            new FieldSpec("label",           "Tên gợi nhớ", "text", "IG chi nhánh Q1"),
            new FieldSpec("igId",            "ID tài khoản Instagram", "text", "17841400000000000"),
            new FieldSpec("pageAccessToken", "Page Access Token", "secret",
                "Token của Trang Facebook mà tài khoản Instagram này liên kết vào"),
            new FieldSpec("note",
                "Hai ô này CHỈ dùng khi vì lý do nào đó hệ thống không tự tìm ra tài khoản "
                + "Instagram lúc nối Trang. Bình thường không phải khai gì.", "note"),
            new FieldSpec("note2",
                "Tài khoản phải là Instagram Professional, đã liên kết với Trang Facebook đó, "
                + "và đã bật \"Cho phép truy cập tin nhắn\" trong cài đặt Instagram. Thiếu một "
                + "trong ba thì Facebook không trả tài khoản Instagram nào về cả.", "note"),
        }, false),
        (ChatChannel.WhatsApp, "WhatsApp", "WhatsApp", new[]
        {
            new FieldSpec("label",         "Tên gợi nhớ", "text", "Số hotline tour nước ngoài"),
            new FieldSpec("phoneNumberId", "Phone Number ID", "text", "1088888888888888"),
            new FieldSpec("wabaId",        "WhatsApp Business Account ID", "text", "1099999999999999"),
            new FieldSpec("accessToken",   "Access Token", "secret", "Token hệ thống của WABA"),
            new FieldSpec("appSecret",     "App Secret", "secret",
                "Để trống nếu dùng chung ứng dụng Meta với Facebook"),
            new FieldSpec("note",
                "Bốn ô này CHỈ dùng khi công ty tự tạo ứng dụng riêng trên Meta for Developers. "
                + "Bình thường bấm \"Kết nối WhatsApp\" là xong — không phải khai gì.", "note"),
            new FieldSpec("note2",
                "WhatsApp cần tài khoản doanh nghiệp đã xác minh và một số điện thoại RIÊNG "
                + "(số đã dùng cho ứng dụng WhatsApp thường thì không khai được). Ngoài 24 giờ kể "
                + "từ tin của khách chỉ gửi được mẫu đã duyệt, không gửi chữ tự do.", "note"),
        }, false),
        (ChatChannel.TikTok, "TikTok", "TikTok", new[]
        {
            new FieldSpec("label",        "Tên gợi nhớ", "text", "TikTok bán tour"),
            new FieldSpec("openId",       "Open ID tài khoản", "text", "_000AbCdEf…"),
            new FieldSpec("businessId",   "Business ID", "text", "7000000000000000000"),
            new FieldSpec("accessToken",  "Access Token", "secret", "Token của ứng dụng TikTok for Business"),
            new FieldSpec("clientSecret", "Client Secret", "secret", "Dùng để kiểm chữ ký webhook"),
            new FieldSpec("note",
                "Bốn ô này CHỈ dùng khi công ty tự tạo ứng dụng riêng trên TikTok for Business. "
                + "Bình thường bấm \"Kết nối TikTok\" là xong — không phải khai gì.", "note"),
            new FieldSpec("note2",
                "TikTok cần ứng dụng TikTok for Business đã được duyệt quyền nhắn tin. Kênh này "
                + "chỉ gửi được CHỮ và ẢNH; tệp, âm thanh, video thì gửi đường dẫn bằng tin chữ.", "note"),
        }, false),
        (ChatChannel.Pancake, "Pancake", "Pancake", new[]
        {
            new FieldSpec("label",           "Tên gợi nhớ", "text", "Fanpage Hà Nội"),
            new FieldSpec("pageId",          "Page ID",     "text", "Mã trang trong Pancake"),
            new FieldSpec("pageAccessToken", "Page Access Token", "secret",
                "Pancake → trang → Cài đặt → Công cụ. Không hết hạn trừ khi sinh lại"),
            new FieldSpec("note",
                "Bình thường bấm \"Kết nối Pancake\", dán API Access Token của tài khoản rồi tick "
                + "các trang muốn nối — hai ô trên tự điền. Chỉ khai tay khi tài khoản của bạn "
                + "không phải quản trị viên của trang.", "note"),
            new FieldSpec("note2",
                "SAU KHI nối còn MỘT việc phải làm tay: copy \"Địa chỉ nhận tin\" ở trên rồi dán "
                + "vào Pancake → trang → Cài đặt → Công cụ → Webhook, làm cho TỪNG trang. Pancake "
                + "không có cách khai hộ. Chưa dán thì tin mới không chảy về hộp thư.", "note"),
            new FieldSpec("note3",
                "Mỗi trang bật Webhook ăn thêm 1 connection slot trong gói Pancake của công ty. "
                + "Hết slot thì phải nâng gói hoặc mua thêm trước khi nối.", "note"),
            new FieldSpec("note4",
                "Pancake gom Facebook/Instagram/TikTok/Zalo. Trang nào đã nối THẲNG vào hộp thư ở "
                + "tab khác thì đừng nối lại qua đây — mỗi tin của khách sẽ vào hộp thư hai lần, "
                + "thành hai hội thoại tách rời.", "note"),
        }, false),
        (ChatChannel.Telegram, "Telegram", "Telegram", new[]
        {
            // Các bước ĐỨNG TRƯỚC ô nhập: người khai đọc cách lấy mã rồi mới có cái để dán. Ô
            // "Bot token" đứng một mình giả định họ đã biết lấy ở đâu — mà đó đúng là chỗ tắc.
            new FieldSpec("buoc",
                "Mở [@BotFather](https://t.me/BotFather) trong Telegram."
                + "|Gửi **/newbot**, đặt tên hiển thị rồi đặt tên đăng nhập kết thúc bằng **bot**."
                + "|BotFather trả về một dòng mã dạng **8012345678:AAH…** — chép rồi dán xuống dưới.",
                "steps"),
            new FieldSpec("label",         "Tên gợi nhớ", "text", "Bot đội sale lẻ"),
            new FieldSpec("botToken",      "Bot token",   "secret", "123456:ABC-DEF… (dán mã BotFather đưa)"),
            new FieldSpec("note",
                "Bấm Lưu là xong — hệ thống tự kiểm tra mã, tự đặt chuỗi bí mật và tự đăng ký địa "
                + "chỉ nhận tin với Telegram. Bạn không phải gõ lệnh nào bên ngoài.", "note"),
        }, true),
    };

    /// <summary>Bản rút gọn cho chỗ chưa cần tên Trang.</summary>
    /// <summary>
    /// Một bậc cảm xúc, dọn sẵn cho giao diện: điểm, chữ, biểu tượng, việc nên làm, và cờ có cần
    /// báo người phụ trách không — tất cả lấy từ thang ở <see cref="ConversationSentiment"/>.
    ///
    /// <para>Gửi cả <c>canBao</c> chứ không để giao diện tự so <c>bac &lt;= 2</c>: ngưỡng là luật
    /// nghiệp vụ, phải nằm một chỗ. Hôm nào đổi ngưỡng mà .jsx còn giữ con số cũ thì màn hình và
    /// máy chủ nói hai chuyện khác nhau, không ai biết bên nào đúng.</para>
    /// </summary>
    /// <summary>Chuỗi rỗng hoặc toàn khoảng trắng coi như KHÔNG có. Người dùng xoá trắng một ô
    /// trong hộp thoại nghĩa là "để máy tự điền", không phải "gửi chuỗi rỗng sang CRM".</summary>
    private static string? Gon(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private static object ShapeSentiment(SentimentLevel muc, DateTime? luc, int soTinHieu)
    {
        var m = ConversationSentiment.Info(muc);
        return new
        {
            level = (short)m.Level,
            label = m.Label,
            icon = m.Icon,
            action = m.Action,
            needsEscalation = ConversationSentiment.NeedsEscalation(m.Level),
            // Bao nhiêu tín hiệu góp nên con số này. Giao diện CẦN nó: một biểu tượng duy nhất và
            // hai mươi biểu tượng cho ra cùng một bậc, nhưng mức đáng tin khác hẳn nhau.
            signals = soTinHieu,
            at = luc,
        };
    }

    private static object Shape(ChatConversation v, string sessionId)
        => Shape(v, sessionId, null);

    /// <param name="moTaTk">Bản đồ (kênh, mã tài khoản) → tên Trang/OA + nền tảng thật, đọc MỘT
    /// lượt cho cả trang danh sách (<c>ChannelCredentialStore.MoTaTaiKhoanAsync</c>). Null hoặc
    /// không khớp thì <c>accountLabel</c>/<c>accountSource</c> về null và giao diện lùi về hiện
    /// đúng tên kênh như trước — không khớp là chuyện bình thường (Trang đã gỡ khai báo nhưng hội
    /// thoại cũ còn đó), không phải lỗi.</param>
    private static object Shape(ChatConversation v, string sessionId,
        IReadOnlyDictionary<(short, string), MoTaTaiKhoan>? moTaTk)
    {
        var moTa = moTaTk is not null && moTaTk.TryGetValue((v.Channel, v.AccountId), out var mt)
                 ? mt : (MoTaTaiKhoan?)null;
        // Mốc đọc RIÊNG của người đang xem. Chưa mở lần nào thì lùi về mốc chung cũ — không thì
        // mọi hội thoại cũ bật lại thành "chưa đọc" cho tất cả mọi người ngay sau khi nâng cấp.
        var docToi = v.MyLastReadAt ?? v.AgentLastReadAt;
        return new
        {
            v.Id, v.Channel, v.ContactExternalId, v.AccountId, v.Status, v.AssignedUsername,
            // Mã người phụ trách — khoá THẬT để quyết định (đặc tả mục 4b). AssignedUsername ở
            // trên chỉ còn để HIỂN THỊ tên với dữ liệu cũ; sau hai commit gần nhất không đường
            // nào ghi cột tên nữa nên nó luôn null với hội thoại mới. Thiếu trường này thì nút
            // giao diện đọc theo assignedUsername không bao giờ đổi nhãn "Nhận việc" → "Bỏ nhận",
            // và route DELETE /assign mới không có đường nào bấm tới.
            v.AssignedUserId,
            v.Followed,
            // Khách bị chặn — giao diện phải hiện rõ, không thì người trực tưởng kênh hỏng khi
            // tin gửi đi cứ bị bỏ qua.
            blocked = v.BlockedUtc is not null,
            v.LastActivityAt, v.LastPreview, v.ContactRepliedAt,
            displayName = v.DisplayName,
            avatarUrl = ContactAvatarUrl(v.AvatarUrl, sessionId),
            // Khách đến từ đâu. Nhà cung cấp chỉ nói MỘT LẦN lúc mở cuộc trò chuyện, nên đây là
            // bản ghi duy nhất — không có API nào tra ngược được.
            referral = v.ReferralSource is null && v.ReferralRef is null && v.ReferralAdId is null
                ? null : new { source = v.ReferralSource, gtRef = v.ReferralRef, adId = v.ReferralAdId },
            // Bot có đang bị câm không — giao diện hiện rõ, không thì nhân viên tưởng bot hỏng.
            botPaused = v.BotResumeAt is { } m && m > DateTime.UtcNow,
            // ...và câm ĐẾN BAO GIỜ. Máy chủ vốn luôn biết mốc này nhưng trước 14/09/2026 không
            // gửi xuống, nên màn hình chỉ nói được "đang tạm dừng" — trong khi nút tạm dừng gửi
            // mặc định 30 phút rồi bot tự nói lại. Người trực tưởng đã tắt hẳn, nửa tiếng sau bot
            // chen vào giữa cuộc họ đang xử lý tay, và không có gì trên màn hình giải thích nổi.
            botResumeAt = v.BotResumeAt is { } r && r > DateTime.UtcNow ? r : (DateTime?)null,
            // Cảm xúc hội thoại, thang 5 bậc. Gửi kèm CHỮ và VIỆC NÊN LÀM chứ không gửi trơ con
            // số: thang nằm ở máy chủ (Domain/Chat/ConversationSentiment.cs), chép nó sang .jsx
            // là có hai bản sự thật rồi sớm muộn lệch nhau.
            // null = CHƯA CHẤM ĐƯỢC, không phải trung tính — giao diện phải hiện khác nhau.
            sentiment = ConversationSentiment.Aggregate(v.SentimentSum, v.SentimentCount) is { } sc
                ? ShapeSentiment(sc, v.SentimentAt, v.SentimentCount)
                : null,
            // Chưa đọc = khách nhắn sau lần CHÍNH MÌNH mở gần nhất.
            unread = v.ContactRepliedAt is { } cr && (docToi is null || cr > docToi),
            // Tên Trang/OA đang nhận tin. null = công ty chỉ nối MỘT tài khoản trên kênh này, nên
            // không có gì để phân biệt và giao diện bỏ qua.
            accountLabel = moTa?.Ten,
            // Khách đang nhắn TỪ ĐÂU — "facebook", "zalo"… Khác với `channel` là đường tin đi vào:
            // qua cổng gom Pancake thì huy hiệu "Pancake" nói đúng đường đi nhưng không nói được
            // thứ người trực cần, là khách này tới từ Facebook hay từ Zalo.
            //
            // null KHÔNG phải lỗi: Trang nối bằng khoá-một-trang đời đầu không ghi được nền tảng
            // (Pancake không có đường tra), và Trang đã gỡ khai báo thì hội thoại cũ không còn mô
            // tả nào. Giao diện lùi về hiện đúng tên kênh như trước.
            accountSource = moTa is { } m2 ? ChatSource.Cua(v.Channel, m2.NenTang) : null,
        };
    }

    /// <param name="AttachmentKind">"anh" | "tep" — bỏ trống khi không đính kèm.</param>
/// <param name="Buttons">Nút gắn dưới tin. Bỏ trống = tin chữ thường.</param>
public record SendReq(string? Text, string? AttachmentUrl = null, string? AttachmentKind = null,
    string? AttachmentName = null, long? AttachmentSize = null,
    List<ChatButton>? Buttons = null);
    /// Chỉ MỘT trường, KHÔNG nullable. Nhả việc đi đường DELETE riêng, nên không còn phải phân
    /// biệt "khoá vắng mặt" với "khoá mang null" — tức không cần đọc thân thô, tức không có bẫy
    /// Content-Type ném 500.
    public record AssignReq(int UserId);

    /// <param name="TenPhieu">Tiêu đề Cơ hội bán hàng. Bỏ trống thì máy chủ dựng "Chat: {tên
    /// khách}" — không để trống hẳn, vì danh sách phiếu bên CRM chỉ hiện tiêu đề.</param>
    /// <summary>
    /// Thân yêu cầu tạo Cơ hội. MỌI trường đều tuỳ chọn: bỏ trống thì máy chủ tự dựng như cũ.
    ///
    /// <para>Người dùng xem bản nháp trong hộp thoại rồi sửa trước khi gửi (chủ dự án chốt
    /// 12/09/2026) — nên những gì họ sửa phải đi được xuống đây. Trước đó chỉ nhận mỗi tiêu đề,
    /// mọi thứ khác máy chủ tự quyết và người dùng không xem được trước khi nó đi.</para>
    /// </summary>
/// <param name="NguoiPhuTrachs">Mã người phụ trách, CSV — đúng kiểu CRM đòi. Bỏ trống thì để
/// CRM tự xử theo mặc định của nó.</param>
    public record CreateTicketReq(string? TenPhieu, string? TenKH = null, string? SoDienThoaiKH = null,
        string? EmailKH = null, string? DiaChiKH = null, string? NoiDungPhieu = null,
        int? SoLuong = null, decimal? Gia = null,
        int? QuantityChild = null, decimal? GiaChild = null,
        int? QuantityBaby = null, decimal? GiaBaby = null,
        string? NguoiPhuTrachs = null);
    /// <param name="CustomerId">Bỏ trống = GỠ nối khách CRM khỏi hội thoại này.</param>
    /// <param name="CustomerName">Tên khách lúc nối — giao diện đang có sẵn khi người dùng bấm
    /// chọn, nên gửi kèm. Không có đường lấy khách theo mã bên CRM, không gửi thì màn hình chỉ
    /// hiện được con số.</param>
    public record LinkCrmReq(int? CustomerId, string? CustomerName = null, string? CustomerCode = null);
    /// <param name="Tag">Nhãn thô — server tự chuẩn hoá (bỏ dấu, hạ chữ thường, gạch nối).</param>
    public record TagReq(string? Tag);

    /// <summary>Thêm một nhãn vào DANH MỤC. Người dùng gõ chữ có dấu; slug do máy chủ tự sinh.</summary>
    public record TagCatalogReq(string? Name);
    public record NoteReq(string? Body);
    public record StatusReq(short Status);
    public record BotReq(bool Paused, int? Minutes);

    /// <summary>Bản nháp AI đã soạn, cất trong Redis. <c>MocHoiThoai</c> là mốc hoạt động của hội
    /// thoại LÚC SOẠN — dùng để biết nháp đã cũ chưa, không phải để hiển thị.</summary>
    private record NhapAiLuu(string Chu, DateTime Luc, DateTime MocHoiThoai);

    /// <summary>
    /// Nháp sống bao lâu. Một ngày: nháp của ca sáng còn dùng được ở ca chiều, nhưng để lâu hơn
    /// thì nó chỉ còn là rác chiếm chỗ — hội thoại nào cũng đã đi rất xa sau một ngày.
    /// </summary>
    private static readonly TimeSpan NhapAiSong = TimeSpan.FromHours(24);

    /// <summary>Gợi ý khách CRM theo số điện thoại sống bao lâu. Xem chú thích ở đường crm-search
    /// về việc vì sao 15 phút chứ không phải 24 giờ như các khoá cấu hình.</summary>
    private static readonly TimeSpan CrmTimSong = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Khoá Redis cho bản nháp AI: <c>chat:nhap:{công ty}:{hội thoại}:{người}</c>.
    ///
    /// <para><b>Theo TỪNG NGƯỜI, không dùng chung hội thoại.</b> Nháp là bản viết dở của riêng
    /// người bấm soạn; hai nhân viên cùng mở một hội thoại mà thấy nháp của nhau thì vừa khó hiểu
    /// vừa dễ gửi nhầm câu người khác đang cân nhắc.</para>
    ///
    /// <para>Trả <c>null</c> khi không tra được mã nhân viên — lúc đó bỏ qua việc đệm chứ không
    /// lùi về khoá theo phiên: mã phiên xoay vòng, đệm theo nó là mỗi lần đăng nhập lại sinh một
    /// đống khoá mồ côi sống hết hạn mới chết. Không đệm được thì tính năng vẫn chạy, chỉ là bấm
    /// lại — đệm là tiện nghi, không phải điều kiện.</para>
    /// </summary>
    private static async Task<string?> KhoaNhapAiAsync(SessionAuth.Ctx a, long hoiThoaiId,
        TkSessionStore sessions, CancellationToken ct)
    {
        var ma = await sessions.EnsureCrmUserIdAsync(a.SessionId, ct);
        return ma is null ? null : $"chat:nhap:{a.TenantId}:{hoiThoaiId}:{ma}";
    }
    public record EditMsgReq(string? Body);

    /// <param name="Trigger">Lệnh gọi thô — server tự chuẩn hoá (bỏ dấu, hạ chữ thường).</param>
    /// <param name="Buttons">Nút kèm mẫu. Bỏ trống hoặc rỗng = XOÁ nút đang có — màn hình sửa
    /// mẫu luôn gửi lên trạng thái đầy đủ, và "bỏ hết nút" phải làm được.</param>
    /// <param name="Persona">Lời dặn RIÊNG của công ty. NỐI THÊM vào khung an toàn, không thay
    /// thế — xem <see cref="ChatBotSettings.BuildSystemPrompt"/>.</param>
    public record BotSettingsReq(bool Enabled, string? Persona, string? Greeting,
        int? MuteMinutes, int? HistoryTurns, bool? TourLookup = null,
        bool? TourLookupByUser = null);

    public record QuickReplyReq(string Trigger, string Body, List<ChatButton>? Buttons = null);

    public record AssignSettingsReq(short Mode, bool ScopeOwnOnly, bool AutoAssignOnReply,
                                    int[]? MemberIds);
}
