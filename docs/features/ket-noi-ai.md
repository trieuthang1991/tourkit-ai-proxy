# Kết nối AI — hỏi số liệu TourKit ngay trong ChatGPT và Claude

## 1. Tính năng này làm gì

Bạn đã quen hỏi ChatGPT hoặc Claude để viết email, soạn chương trình tour? Giờ bạn có thể hỏi luôn **số liệu thật của công ty** ngay trong đó: *"Doanh thu tháng này bao nhiêu?"*, *"Top 10 khách mua nhiều nhất năm nay?"*, *"Tour Nhật tháng 1 còn chỗ không?"*.

Bạn chỉ cần kết nối TourKit vào ChatGPT hoặc Claude **một lần**. Sau đó, mỗi khi bạn hỏi, AI tự vào TourKit lấy đúng số liệu, rồi trả lời bằng tiếng Việt, kẻ bảng, vẽ biểu đồ hoặc viết thành báo cáo cho bạn. Bạn không phải mở từng màn hình báo cáo hay chép số qua lại nữa.

Nếu công ty bạn đã mở, AI còn **làm được việc thay bạn** giống trợ lý TRAVAI: tạo lịch hẹn, giao việc, kiểm tra và trả lời email, đánh giá khách, chấm điểm cơ hội (xem mục 3.6). Trước mỗi lần ghi vào TourKit hoặc gửi thư, AI luôn hỏi bạn đồng ý. AI không xoá, không sửa dữ liệu có sẵn, và chỉ xem hay làm được đúng những gì tài khoản TourKit của bạn được phép.

**Địa chỉ kết nối (dùng chung cho ChatGPT và Claude):**

`https://travelai.vn/mcp`

Gõ đúng y như trên: có `https`, **không** có `www`, **không** có dấu `/` ở cuối. Sai một ký tự là không kết nối được.

## 2. Ai nên dùng

- **Quản lý, giám đốc chi nhánh**: xem nhanh doanh thu, lợi nhuận, so sánh chi nhánh, thị trường, dòng sản phẩm; nhờ AI viết luôn báo cáo ngắn.
- **Nhân viên kinh doanh**: tra cơ hội bán hàng đang chờ, khách mua nhiều, khách lâu chưa chăm, tour còn chỗ để tư vấn khách.
- **Chăm sóc khách hàng**: lịch hẹn hôm nay, lịch hẹn quá hạn, khách sinh nhật trong tháng.
- **Điều hành tour**: các đoàn sắp khởi hành, chi tiết giá và dịch vụ của một tour.
- **Kế toán**: phiếu thu, phiếu chi, phiếu đang chờ duyệt, công nợ.
- Bất kỳ ai **đã quen dùng ChatGPT hoặc Claude** và muốn kết hợp số liệu TourKit với khả năng phân tích, viết lách của AI.

Nếu bạn chỉ cần xem số liệu nhanh mà không dùng ChatGPT/Claude, TourKit đã có sẵn trang [Trợ lý số liệu](tro-ly-so-lieu.md) — không cần kết nối gì thêm.

## 3. Hướng dẫn sử dụng từng bước

### 3.1. Trước khi bắt đầu

Hãy kiểm tra đủ 4 điều sau:

- **Tài khoản TourKit** của bạn đang đăng nhập được vào TRAV-AI (travelai.vn).
- **Tài khoản ChatGPT hoặc Claude**, tốt nhất là tài khoản **của công ty** (ChatGPT Business/Enterprise, Claude Team/Enterprise). Tính năng kết nối công cụ ngoài thường chỉ có ở các gói trả phí.
- Bạn dùng **máy tính**, mở ChatGPT/Claude trên **trình duyệt web** (chatgpt.com hoặc claude.ai) để làm phần kết nối.
- Trong TRAV-AI, menu bên trái, khối **Tích hợp** có mục **Kết nối AI**. Nếu không thấy mục này, tức là công ty bạn chưa bật tính năng — hãy báo quản trị viên.

Với tài khoản công ty, thường **chỉ quản trị viên** mới được thêm kết nối mới. Nếu bạn làm theo hướng dẫn mà không thấy các nút nói bên dưới, hãy nhờ quản trị viên thêm TourKit một lần cho cả công ty; sau đó mỗi người tự bấm kết nối và đăng nhập bằng tài khoản TourKit **của chính mình**.

Giao diện ChatGPT và Claude thay đổi khá thường xuyên. Nếu tên nút hơi khác hướng dẫn, hãy tìm mục có chữ **Plugins**, **Connectors** hoặc **Apps**.

**Mẹo:** Vào TRAV-AI, mở **Tích hợp → Kết nối AI**, ở khung **Thêm TourKit vào Claude.ai / ChatGPT** có sẵn địa chỉ kết nối. Bấm nút **Chép địa chỉ** để chép, khỏi phải gõ tay. Trang này còn có phần **Tạo khoá mới** — phần đó dành cho công cụ lập trình (Claude Code, Cursor…), bạn **không cần** dùng khi kết nối ChatGPT hoặc Claude bản web.

### 3.2. Kết nối TourKit vào ChatGPT

Phần này làm **một lần duy nhất** trên mỗi tài khoản ChatGPT.

**Bước 1.** Mở **chatgpt.com** trên máy tính và đăng nhập.

**Bước 2.** Ở thanh bên trái, bấm **Plugins**.

**Bước 3.** Bấm nút **Add** (nút màu đen ở góc phải phía trên).

![Trang Plugins của ChatGPT: mục Plugins ở thanh bên trái và nút Add ở góc phải](../images/ket-noi-ai/chatgpt-1-mo-plugins.jpg)

Không thấy mục **Plugins**? Xem câu hỏi "Tôi không thấy mục Plugins" ở phần 5.

**Bước 4.** Trong menu vừa mở, chọn **Add custom MCP server**.

![Menu Add, chọn dòng Add custom MCP server](../images/ket-noi-ai/chatgpt-2-add-custom-mcp-server.jpg)

**Bước 5.** Một bảng điền thông tin hiện ra. Ở ô **Name**, gõ: `TourKit`

**Bước 6.** Ở ô **Description (optional)**, có thể gõ: `Số liệu kinh doanh, tour, khách hàng từ TourKit` (không bắt buộc, nhưng nên ghi để dễ nhận ra).

**Bước 7.** Ở mục **Connection**, để nguyên lựa chọn **Server URL**, rồi dán địa chỉ `https://travelai.vn/mcp` vào ô bên dưới.

**Bước 8.** Ở mục **Authentication**, kiểm tra đang chọn **OAuth** (thường đã chọn sẵn). Nếu không phải OAuth thì chọn lại OAuth.

**Bước 9.** Mục **Icon (optional)** và **Advanced OAuth settings**: **không cần đụng tới**, để nguyên.

**Bước 10.** Tích vào ô **I understand and want to continue** (đây là lời nhắc chung của ChatGPT cho mọi kết nối ngoài).

**Bước 11.** Bấm **Create as a plugin**.

![Bảng Add custom MCP server đã điền: Name, Connection, Authentication OAuth, ô tích xác nhận và nút Create as a plugin](../images/ket-noi-ai/chatgpt-3-dien-form.jpg)

**Bước 12.** Hộp **TourKit** hiện ra. Bấm **Continue to TourKit**.

![Hộp TourKit với nút Continue to TourKit](../images/ket-noi-ai/chatgpt-4-continue-to-tourkit.jpg)

**Bước 13.** Trình duyệt mở trang TRAV-AI. Nếu bạn chưa đăng nhập TRAV-AI, trang sẽ hiện ô đăng nhập — đăng nhập bằng **tài khoản TourKit của bạn**.

**Bước 14.** Trang hiện dòng chữ **"ChatGPT muốn truy cập TourKit của bạn"**. Trước khi bấm, hãy đọc kỹ:

- **Đăng nhập với tài khoản**: phải là **tên của bạn**. Nếu là tên người khác (máy dùng chung), bấm **Đăng xuất** ở dòng "Không phải tài khoản này?" phía dưới, rồi đăng nhập lại bằng tài khoản của bạn.
- **Quyền được cấp**: đọc số liệu kinh doanh theo đúng quyền tài khoản của bạn. Nếu công ty đã mở phần làm việc thay bạn, dòng này ghi thêm giao việc, tạo lịch hẹn, gửi và trả lời email.
- **Sau khi xong sẽ quay về**: phải là `chatgpt.com`.

**Bước 15.** Bấm **Cho phép**. (Bấm **Từ chối** nếu bạn đổi ý — sẽ không có gì được cấp quyền.)

![Trang TRAV-AI hỏi quyền: tên tài khoản, quyền được cấp, nơi quay về, nút Từ chối và Cho phép](../images/ket-noi-ai/trang-cho-phep.jpg)

**Bước 16.** Trình duyệt tự quay về ChatGPT. Bạn thấy một thông báo màu xanh dạng **"... is now connected"** (phần đầu là tên bạn đã đặt ở ô Name, ví dụ "TourKit is now connected"). Vậy là xong phần kết nối.

![Thông báo màu xanh báo đã kết nối thành công](../images/ket-noi-ai/chatgpt-5-da-ket-noi.jpg)

### 3.3. Hỏi số liệu trong ChatGPT

Làm mỗi khi bạn muốn hỏi số liệu TourKit:

**Bước 1.** Bấm **New chat** ở thanh bên trái để mở cuộc trò chuyện mới.

**Bước 2.** Bấm dấu **+** ở đầu ô nhập câu hỏi.

**Bước 3.** Trong danh sách hiện ra, chọn **TourKit** (dòng có mô tả "Số liệu kinh doanh, tour, khách hàng từ TourKit"). Nếu danh sách dài, cuộn xuống để tìm.

![Menu dấu + trong ô chat, chọn dòng TourKit](../images/ket-noi-ai/chatgpt-6-chon-tourkit.jpg)

**Bước 4.** Kiểm tra trong ô nhập đã hiện chữ **TourKit** màu xanh. Có chữ này nghĩa là ChatGPT sẽ lấy số liệu từ TourKit cho câu hỏi của bạn.

**Bước 5.** Gõ câu hỏi, ví dụ: *Doanh thu và lợi nhuận tháng 11/2026 so với tháng 10/2026?* rồi bấm Enter.

![Ô nhập có chữ TourKit màu xanh và câu hỏi đã gõ](../images/ket-noi-ai/chatgpt-7-go-cau-hoi.jpg)

**Bước 6.** Chờ vài giây. ChatGPT sẽ tự lấy số liệu từ TourKit rồi trả lời: thường có đoạn tóm tắt bằng lời, bảng số liệu (ví dụ doanh thu, chi phí, lợi nhuận từng tháng), phần chênh lệch tăng/giảm, và có thể kèm biểu đồ. Nếu ChatGPT hỏi xác nhận trước khi dùng TourKit, bấm đồng ý để tiếp tục.

**Bước 7.** Hỏi tiếp ngay trong cuộc trò chuyện đó, ví dụ *"Vẽ biểu đồ cột cho bảng trên"* hoặc *"Viết thành báo cáo ngắn gửi giám đốc"*.

### 3.4. Kết nối TourKit vào Claude

> Ghi chú cho người biên tập: phần Claude chưa được chụp ảnh và chưa kiểm trên giao diện thật. Các bước dưới đây theo hướng dẫn có sẵn trên trang Kết nối AI. Cần chụp và chèn ảnh cho từng bước (mục Customize, mục Connectors, nút Add custom connector, ô dán địa chỉ, nút Add, chọn TourKit trong cuộc trò chuyện), đồng thời đối chiếu lại tên nút.

Phần này làm **một lần duy nhất** trên mỗi tài khoản Claude.

**Bước 1.** Mở **claude.ai** trên máy tính và đăng nhập.

**Bước 2.** Mở mục **Customize**, chọn **Connectors**. (Nếu không thấy **Customize**, tìm mục **Connectors** trong phần **Settings** — cài đặt.)

**Bước 3.** Bấm **Add custom connector**.

**Bước 4.** Nếu có ô tên, gõ: `TourKit`

**Bước 5.** Dán địa chỉ `https://travelai.vn/mcp` vào ô địa chỉ (URL). Các phần cài đặt nâng cao (nếu có): **để trống**.

**Bước 6.** Bấm **Add**.

**Bước 7.** Claude mở trang TRAV-AI. Nếu chưa đăng nhập, đăng nhập bằng **tài khoản TourKit của bạn**. Nếu Claude chưa tự mở trang này, bấm nút kết nối (**Connect**) cạnh TourKit trong danh sách Connectors.

**Bước 8.** Trang hiện dòng **"Claude muốn truy cập TourKit của bạn"** (giống hệt trang ở phần ChatGPT, chỉ khác tên ứng dụng). Kiểm tra dòng **Đăng nhập với tài khoản** đúng là tên bạn, dòng **Sau khi xong sẽ quay về** là `claude.ai`, rồi bấm **Cho phép**.

![Trang TRAV-AI hỏi quyền, dùng chung cho Claude và ChatGPT](../images/ket-noi-ai/trang-cho-phep.jpg)

**Bước 9.** Trình duyệt quay về Claude, TourKit hiện là đã kết nối.

**Bước 10.** Để hỏi số liệu: mở cuộc trò chuyện mới, bấm nút công cụ cạnh ô nhập và đảm bảo **TourKit** đang được bật, rồi gõ câu hỏi. Lần đầu Claude có thể hỏi bạn có cho phép dùng TourKit không — chọn cho phép (nếu có lựa chọn "luôn cho phép" thì chọn để lần sau khỏi hỏi lại).

### 3.5. Hỏi gì được?

AI lấy được các nhóm số liệu dưới đây. Câu hỏi càng gần với các mẫu này, câu trả lời càng chính xác.

**Doanh thu, lợi nhuận, tài chính**

- *"Doanh thu, chi phí, lợi nhuận tháng này?"*
- *"Doanh thu 6 tháng gần nhất theo từng tháng, vẽ biểu đồ"*
- *"Chi tiết tài chính quý 4/2026: thực thu, công nợ, thực chi, lợi nhuận ròng, hoa hồng"*
- *"Phiếu chi đang chờ duyệt"* · *"Phiếu thu đã duyệt tháng 11"*

**Chi nhánh, thị trường, dòng sản phẩm**

- *"So sánh doanh thu các chi nhánh năm nay"*
- *"Thị trường nào doanh thu cao nhất năm 2026?"* · *"Có những thị trường nào?"*
- *"Lợi nhuận theo loại tour: FIT, GIT, LandTour, Visa…"*

**Nhân viên**

- *"Top 10 nhân viên bán tốt nhất quý này"*
- *"Hiệu suất của chị Lan tháng 11: số khách, cơ hội, tỉ lệ chốt đơn, so với tháng trước"*
- *"Danh sách nhân viên chi nhánh Hà Nội"*

**Khách hàng**

- *"Top 10 khách mua nhiều nhất năm nay"*
- *"Khách sinh nhật tháng này"*
- *"Khách 30 ngày chưa được chăm sóc"* (có thể chọn mốc 7, 15, 30 hoặc 90 ngày)
- *"Danh sách khách doanh nghiệp"*
- *"Khách đến từ kênh nào nhiều nhất năm nay?"* (hiệu quả marketing theo nguồn: Facebook, Zalo, giới thiệu…)

**Tour**

- *"Các tour sắp khởi hành"*
- *"Có tour đi Nhật khởi hành tháng 1 không? Giá bao nhiêu, còn mấy chỗ?"*
- *"Tour Hàn Quốc đó giá trẻ em bao nhiêu, gồm những dịch vụ gì, đón ở đâu, huỷ thì sao?"*
- *"Tour FIT đang mở bán"* · *"Các tour đã huỷ tháng này"*

**Cơ hội bán hàng**

- *"Cơ hội bán hàng đang chờ xử lý"*
- *"Cơ hội từ nguồn Website tháng này"*
- *"Cơ hội thuộc thị trường Hàn Quốc"*

**Công việc, lịch hẹn, thông báo**

- *"Việc của tôi hôm nay"* · *"Việc trễ hạn"* · *"Việc ưu tiên cao"*
- *"Lịch hẹn chăm sóc khách tuần này"* · *"Lịch hẹn quá hạn"*
- *"Tôi có thông báo hoặc việc gì cần duyệt không?"*

**AI không làm được:** sửa hoặc xoá dữ liệu có sẵn (sửa booking, đổi trạng thái, duyệt phiếu…), tạo booking, nhắn tin Zalo/Messenger cho khách, xem những gì tài khoản của bạn không có quyền xem.

### 3.6. Nhờ AI làm việc thay bạn

Phần này chỉ có khi công ty bạn đã mở tính năng. Nếu AI trả lời là không có công cụ để làm, hãy hỏi quản trị viên.

**Bước 1.** Nói việc cần làm bằng lời bình thường, ví dụ:

- *"Tạo lịch hẹn tư vấn tour Nhật với khách Nguyễn Thị Lan lúc 9h sáng mai, anh Hùng phụ trách"*
- *"Giao việc gọi lại khách 0982xxxxxx cho chị Mai, hạn 17h chiều nay, ưu tiên cao"*
- *"Kiểm tra mail mới"* rồi *"Trả lời mail của khách hỏi tour Hàn, báo giá trẻ em 8 triệu"*
- *"Gửi email cho anh Minh ở minh@congty.vn, tiêu đề Xác nhận lịch khởi hành, nội dung…"*
- *"Đánh giá khách Trần Văn Nam"* · *"Sắp gặp khách Lan, chuẩn bị giúp tôi"* · *"Chấm điểm cơ hội của chị Thủy"*

**Bước 2.** Với việc **ghi vào TourKit hoặc gửi thư** (tạo lịch hẹn, giao việc, trả lời mail, gửi mail mới), AI sẽ trình bày lại đầy đủ: khách nào, ai phụ trách, giờ nào, nội dung thư. Đọc kỹ, sửa nếu cần.

**Bước 3.** Đồng ý bằng cách trả lời *"Đồng ý"*, và bấm **Allow / Confirm** nếu ChatGPT hoặc Claude hiện hộp hỏi quyền.

**Bước 4.** AI báo kết quả. Lịch hẹn và việc được đưa vào hàng đợi, xuất hiện trong TourKit **sau ít phút**. Thư được gửi ngay từ hộp thư Gmail bạn đã cài ở mục Hộp thư AI.

Lưu ý:

- Gửi và trả lời email cần bạn đã cài hộp thư Gmail trong **Hộp thư AI**. Chưa cài thì AI sẽ báo.
- Giao việc và tạo lịch hẹn cần tài khoản của bạn có quyền tạo việc / tạo lịch hẹn trong TourKit. Không có quyền thì AI báo từ chối.
- Tên nhân viên hoặc khách trùng nhau thì AI sẽ hỏi lại bạn chọn đúng người.
- Đã gửi thư là không thu hồi được — luôn đọc lại nội dung trước khi đồng ý.

### 3.7. Mẹo hỏi cho ra kết quả tốt

- **Nói rõ khoảng thời gian**: "tháng 11/2026", "quý 4/2026", "từ 1/10 đến 30/11" tốt hơn "gần đây", "dạo này".
- **Gọi đúng tên**: tên nhân viên, tên chi nhánh, tên thị trường, điểm đến của tour — gõ giống như trong TourKit.
- **Ghép phân tích vào câu hỏi**: thêm *"…rồi so với cùng kỳ năm ngoái"*, *"…vẽ biểu đồ cột"*, *"…viết thành báo cáo 5 gạch đầu dòng"*.
- **Hỏi tiếp trong cùng cuộc trò chuyện**: *"Còn chi nhánh Hồ Chí Minh thì sao?"* — AI nhớ những gì vừa hỏi.
- **Danh sách dài**: mỗi lần AI chỉ lấy tối đa 20 dòng. Cần thêm thì nói *"Cho xem tiếp trang sau"*.
- **Muốn chắc AI dùng số thật**: thêm *"lấy số liệu từ TourKit"* vào câu hỏi, hoặc hỏi lại *"Số này lấy từ báo cáo nào trong TourKit?"*.
- **Mỗi chủ đề một cuộc trò chuyện**: đổi sang việc khác thì mở **New chat**, chọn lại TourKit, để AI không lẫn ngữ cảnh cũ.

### 3.8. Xem và ngắt kết nối

Bạn có thể xem những ứng dụng AI nào đang được kết nối với tài khoản của bạn, và cắt quyền bất cứ lúc nào.

**Bước 1.** Vào TRAV-AI, menu bên trái, khối **Tích hợp**, bấm **Kết nối AI** (hoặc mở thẳng `https://travelai.vn/mcp-connect`).

**Bước 2.** Xem khung **Ứng dụng đã kết nối**. Mỗi dòng là một lần bạn đã bấm **Cho phép**, ghi tên ứng dụng (ChatGPT, Claude…), thời điểm kết nối và lần dùng cuối.

**Bước 3.** Ở dòng muốn ngắt, bấm **Thu hồi**.

**Bước 4.** Nút đổi thành **Bấm lần nữa để ngắt** — bấm thêm lần nữa để xác nhận. Màn hình báo **Đã ngắt kết nối "…"**.

![Trang Kết nối AI, khung Ứng dụng đã kết nối với các nút Thu hồi](../images/ket-noi-ai/ung-dung-da-ket-noi.jpg)

Sau khi thu hồi, ứng dụng đó mất quyền gần như ngay lập tức (chậm nhất khoảng 1 phút). Cách này dùng được cả khi bạn không còn mở được ChatGPT/Claude, ví dụ khi mất máy.

Mục TourKit vẫn còn trong danh sách của ChatGPT/Claude cho tới khi bạn tự gỡ nó ở trang Plugins (ChatGPT) hoặc Connectors (Claude). Nếu sau này muốn dùng lại, chỉ cần kết nối lại và bấm **Cho phép**.

## 4. Lưu ý quan trọng và giới hạn

**Quyền và phạm vi**

- AI đọc số liệu, và nếu công ty đã mở thì tạo lịch hẹn, giao việc, gửi thư thay bạn — luôn hỏi bạn đồng ý trước. AI không sửa, không xoá dữ liệu có sẵn.
- AI dùng **đúng quyền của tài khoản TourKit đã bấm Cho phép**. Trong TourKit bạn không xem được gì thì qua AI cũng không xem được. Vì vậy hãy luôn kiểm tra tên tài khoản ở trang **Cho phép** trước khi bấm.
- Mỗi người kết nối bằng **tài khoản TourKit của chính mình**. Không dùng chung một kết nối cho nhiều người.

**Giới hạn**

- Mỗi lần AI lấy tối đa **20 dòng** dữ liệu. Danh sách dài hơn thì hỏi xem tiếp trang sau.
- Mỗi kết nối được gọi tối đa **60 lần mỗi phút**. Hỏi dồn dập quá, AI có thể báo lỗi — chờ khoảng một phút rồi hỏi lại.
- Một số báo cáo lớn (ví dụ danh sách khách lâu chưa chăm sóc) có thể mất **khoảng 10 giây** ở lần hỏi đầu. Lần sau nhanh hơn.
- Khi **phiên đăng nhập TourKit của bạn hết** (bạn đăng xuất hoặc bị đăng xuất), kết nối cũng ngừng. Bạn cần kết nối lại và bấm **Cho phép** lần nữa.
- AI có thể **diễn giải nhầm** câu hỏi (ví dụ hiểu sai khoảng thời gian). Số trong TourKit mới là chuẩn — hãy kiểm lại trên TourKit trước khi dùng cho quyết định quan trọng hoặc gửi cho khách.

**Bảo mật dữ liệu**

- Câu hỏi của bạn và số liệu TourKit trả về sẽ được gửi tới **máy chủ của OpenAI (ChatGPT) hoặc Anthropic (Claude) đặt tại Mỹ**.
- **Không** hỏi kéo hàng loạt thông tin cá nhân của khách (danh sách số điện thoại, email, số hộ chiếu…) khi công việc không thật sự cần.
- Dùng tài khoản ChatGPT/Claude **của công ty**, không dùng tài khoản cá nhân cho dữ liệu công ty.
- Chỉ kết nối những công cụ AI mà công ty cho phép.
- Trên **máy dùng chung**: đăng xuất TRAV-AI sau khi dùng, và kiểm tra kỹ tên tài khoản ở trang **Cho phép**.
- **Nghỉ việc, đổi máy hoặc mất máy**: vào **Kết nối AI → Ứng dụng đã kết nối → Thu hồi** ngay.

## 5. Câu hỏi thường gặp và xử lý lỗi

**Tôi không thấy mục Plugins trong ChatGPT.**
Vào **Settings** (cài đặt, bấm vào tên bạn ở góc dưới bên trái) → **Apps & Connectors** → **Advanced settings** → bật **Developer mode**. Sau đó mục **Plugins** sẽ hiện ở thanh bên trái. Với tài khoản công ty, chỉ **quản trị viên** mới bật được — hãy nhờ quản trị viên. Nếu dùng gói miễn phí, có thể gói của bạn chưa có tính năng này.

**Tôi đã kết nối xong nhưng bấm dấu + không thấy TourKit trong danh sách.**
Thử lần lượt:
- Cuộn xuống trong danh sách — TourKit có thể nằm phía dưới.
- Kiểm tra bạn đang ở đúng tài khoản/không gian làm việc ChatGPT nơi đã thêm TourKit (nếu bạn có cả tài khoản cá nhân và tài khoản công ty).
- Mở **New chat** mới rồi bấm lại dấu **+**; hoặc tải lại trang (F5).
- Vào lại **Plugins** xem TourKit còn đó không. Nếu không còn, làm lại phần 3.2.

**Hôm nay AI bỗng báo không kết nối được, hoặc bắt tôi đăng nhập lại.**
Phiên đăng nhập TourKit của bạn đã hết (bạn đăng xuất hoặc bị đăng xuất), nên kết nối cũng hết theo. Làm theo hướng dẫn ChatGPT/Claude hiện ra để đăng nhập lại TRAV-AI và bấm **Cho phép**. Nếu không thấy hướng dẫn nào, vào lại **Plugins** (ChatGPT) hoặc **Connectors** (Claude), mở TourKit và kết nối lại; vẫn không được thì gỡ TourKit ra và thêm lại từ đầu theo phần 3.2 hoặc 3.4.

**Tôi lỡ bấm Cho phép bằng tài khoản của người khác (máy dùng chung). Phải làm sao?**
Lúc đó ChatGPT/Claude của bạn đang đọc số liệu theo quyền của người kia — cần sửa ngay:
1. Báo người có tài khoản đó vào **Kết nối AI → Ứng dụng đã kết nối** và bấm **Thu hồi** dòng vừa tạo (mỗi người chỉ thấy và thu hồi được kết nối của chính mình).
2. Trên trình duyệt, đăng xuất TRAV-AI, đăng nhập lại bằng tài khoản của bạn.
3. Kết nối lại TourKit trong ChatGPT/Claude, và ở trang **Cho phép** kiểm tra dòng **Đăng nhập với tài khoản** là tên bạn rồi mới bấm.

Để tránh lần sau: ở trang **Cho phép**, nếu thấy tên người khác thì bấm **Đăng xuất** (dòng "Không phải tài khoản này?") trước.

**AI trả lời chung chung, không có số liệu thật của công ty.**
Thường là do cuộc trò chuyện **chưa bật TourKit**. Kiểm tra ô nhập có chữ **TourKit** màu xanh (ChatGPT) hoặc TourKit đang bật trong nút công cụ (Claude). Nếu chưa có, bấm dấu **+** và chọn **TourKit**, rồi hỏi lại. Bạn cũng có thể thêm *"lấy số liệu từ TourKit"* vào câu hỏi. Nếu vẫn không được, có thể kết nối đã hết — xem câu hỏi về đăng nhập lại ở trên.

**Trong danh sách có hai mục TourKit (ví dụ "TourKit" và "TourKitMCP"). Chọn cái nào?**
Đó là do TourKit đã được thêm hai lần. Chọn mục bạn tạo gần nhất (thường là mục đúng tên `TourKit`). Để gọn, gỡ mục thừa trong trang **Plugins** của ChatGPT, rồi vào TRAV-AI **Kết nối AI → Ứng dụng đã kết nối** bấm **Thu hồi** những dòng cũ không còn dùng (căn theo cột thời gian "Dùng lần cuối").

**AI có xem được dữ liệu tôi không có quyền không?**
Không. AI dùng đúng quyền tài khoản TourKit của bạn.

**AI có sửa, xoá hay gửi gì cho khách được không?**
AI không sửa, không xoá dữ liệu có sẵn. Nếu công ty đã mở tính năng, AI gửi được email (từ hộp thư Gmail của bạn), tạo lịch hẹn và giao việc — nhưng luôn trình bày lại và chờ bạn đồng ý trước (mục 3.6). AI không nhắn Zalo/Messenger cho khách.

**Tôi bảo AI tạo lịch hẹn nhưng AI nói không làm được.**
Công ty bạn chưa mở phần "làm việc thay bạn", hoặc vừa mở nhưng kết nối của bạn được tạo từ trước. Hỏi quản trị viên; nếu đã mở, mở **New chat** và thử lại. Vẫn không được thì ngắt kết nối (mục 3.8) rồi kết nối lại.

**AI trả lời chậm hoặc báo lỗi khi tôi hỏi liên tục.**
Một số báo cáo lớn mất khoảng 10 giây ở lần đầu. Ngoài ra mỗi kết nối chỉ được gọi tối đa 60 lần mỗi phút — nếu hỏi dồn dập, hãy chờ khoảng một phút rồi hỏi lại.

**Số AI đưa ra khác với số tôi xem trong TourKit.**
Hỏi lại và ghi rõ khoảng thời gian, chi nhánh. Bạn cũng có thể yêu cầu *"Cho tôi xem số liệu gốc lấy từ TourKit"*. Số trong TourKit là chuẩn — AI có thể hiểu nhầm câu hỏi (ví dụ lấy nhầm tháng).

**Dùng trên điện thoại được không?**
Phần kết nối nên làm trên máy tính. Sau khi đã kết nối, bạn có thể thử dùng trong ứng dụng ChatGPT/Claude trên điện thoại cùng tài khoản; tuỳ phiên bản ứng dụng, mục TourKit có thể chưa hiện trên điện thoại.

**Tôi nghỉ việc hoặc mất máy thì sao?**
Vào **Kết nối AI → Ứng dụng đã kết nối** (từ bất kỳ máy nào đăng nhập được TRAV-AI) và bấm **Thu hồi** tất cả các dòng. Nếu không tự làm được, báo quản trị viên ngay.
