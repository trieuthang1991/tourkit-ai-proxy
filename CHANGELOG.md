<!--
  QUY TẮC (BẮT BUỘC — xem docs/conventions.md):
  • Mỗi lần public code (merge main/dev, release, deploy) PHẢI thêm 1 mục ở đây.
  • Viết CHO NGƯỜI DÙNG CUỐI: theo trải nghiệm ("Bạn có thể…", "Trước đây … nay …").
  • KHÔNG đưa mã commit/SHA, tên file/hàm/class, tên bảng SQL, thuật ngữ kỹ thuật vào đây.
  • Cấu trúc: "## Phiên bản dd/MM/yyyy — <tên>" → "### ✨ Tính năng mới" → "### 🔧 Đã khắc phục"
    (nói rõ người dùng gặp gì, nay hết thế nào) → tùy chọn "### 📌 Lưu ý" / "## 🔜 Sắp có".
  • Mới nhất ở TRÊN CÙNG. Tiếng Việt, giọng thân thiện.
-->
# Có gì mới

Những cập nhật gần đây của TRAV-AI, viết cho người dùng. Mới nhất ở trên cùng.

---

## 🔜 Sắp có
- **Kết nối AI.** Bạn sẽ có thể hỏi số liệu TourKit ngay trong Claude hay Cursor mà mình đang dùng: tạo một khoá riêng cho từng thiết bị ở mục "Kết nối AI", dán vào công cụ, rồi hỏi doanh thu, công nợ, khách hàng… như đang trò chuyện với trợ lý số liệu. Bạn tự thu hồi khoá bất cứ lúc nào. Tính năng sẽ được mở dần.
- **Nhờ Claude và ChatGPT làm việc thay bạn, không chỉ hỏi số liệu.** Khi đã kết nối TourKit, bạn có thể nói
  "tạo lịch hẹn với khách Lan 9h sáng mai", "giao việc gọi lại khách cho anh Hùng", "kiểm tra mail mới",
  "trả lời mail của khách này", "đánh giá khách Minh" hay "chấm điểm cơ hội của chị Thủy" — giống hệt trợ lý
  TRAVAI. Trước mỗi lần ghi vào CRM hoặc gửi thư, ứng dụng luôn hỏi bạn đồng ý; mọi việc làm theo đúng quyền
  tài khoản của bạn. Lịch hẹn và việc được tạo trong CRM sau ít phút.
- **Kết nối TourKit thẳng trong Claude và ChatGPT.** Không cần tạo hay dán khoá: thêm TourKit vào Claude hoặc ChatGPT, đăng nhập tài khoản TRAV-AI của bạn rồi bấm "Cho phép" là hỏi được số liệu ngay. Ở mục "Kết nối AI" bạn thấy những ứng dụng đã kết nối, lần dùng gần nhất, và ngắt kết nối bất cứ lúc nào chỉ với hai lần bấm.

---

## Phiên bản 02/12/2026 — AI Import NCC: sửa được phần "Điều kiện chung"

### 🔧 Đã khắc phục
- **Phần "Điều kiện chung" trong bản xem trước không sửa được.** Sau khi AI bóc xong báo giá, mọi
  ô khác đều gõ đè được, riêng khối "Điều kiện chung" chỉ hiện ra để đọc. Đây lại đúng là phần
  được ghi vào ô "Ghi chú" của nhà cung cấp khi lưu, nên AI bóc thừa một dòng rác hay sót một
  điều kiện là bạn phải sang hệ thống gõ lại bằng tay toàn bộ.
  Nay mỗi dòng điều kiện là một ô sửa được: gõ đè để sửa, bấm dấu **×** để bỏ dòng thừa, bấm
  **"Thêm dòng"** để ghi thêm. Dòng nào để trống sẽ được bỏ qua khi lưu.
- **AI không bóc được điều kiện nào thì trước đây mất luôn chỗ để ghi.** Khối "Điều kiện chung"
  bị ẩn hẳn khi trống — đúng lúc bạn cần tự nhập nhất. Nay khối vẫn hiện kèm nút "Thêm dòng".

---

## Phiên bản 16/11/2026 — Trang Hướng dẫn mở lại được

### 🔧 Đã khắc phục
- **Bấm vào một bài trong trang Hướng dẫn chỉ thấy "Không tải được hướng dẫn cho tính năng này".**
  Nội dung các bài và ảnh minh hoạ chưa được đưa lên máy chủ cùng bản cập nhật. Nay mọi bài hướng dẫn
  (Tính giá Tour, Hộp thư AI, Tự động hoá, TRAVAI…) mở được đầy đủ, kèm ảnh.

---

## Phiên bản 10/11/2026 — Hộp thư chat: rõ nguồn khách, đủ ảnh, tắt được kênh chưa dùng

### ✨ Tính năng mới
- **Hộp thư nói rõ khách nhắn từ đâu.** Hội thoại đi qua Pancake trước đây chỉ hiện chữ "Pancake"
  — không biết khách tới từ Facebook, Zalo hay TikTok, trong khi đó là thứ quyết định cách xưng hô
  và thời hạn còn được phép trả lời. Nay danh sách hiện thẳng dấu hiệu của nền tảng thật, và dòng
  tiêu đề trên khung chat ghi đủ "Pancake · Facebook · tên Trang".
- **Dải lọc bên trái nay chia theo nơi khách nhắn, không theo đường tin đi vào.** Trước đây mọi
  hội thoại nhận hộ qua Pancake dồn chung vào một ô "Pancake", nên không có cách nào xem riêng
  khách Facebook hay khách Zalo. Nay dải lọc hiện đúng "Facebook · Zalo · TikTok…" như chính
  trang Pancake, kèm số hội thoại từng nơi — bấm vào là chỉ còn khách của nơi đó. Khách nhắn
  thẳng vào Zalo và khách nhắn qua Pancake về cùng một Trang Zalo nằm chung một ô, vì với người
  trực đó là cùng một chỗ.
- **Lọc tới từng Trang.** Chọn một nơi rồi mà nơi đó có nhiều Trang (hai Fanpage Facebook chẳng
  hạn) thì có thêm hàng nút để chọn riêng từng Trang, kèm số hội thoại của Trang đó.
- **Xem được từng Trang đang lấy tin từ đâu.** Vào *Kết nối kênh → Pancake*, mỗi Trang nay ghi rõ
  nguồn của nó (Facebook, Zalo…). Trang nào chưa xác định được thì ghi thẳng "chưa rõ nguồn" chứ
  không bỏ trống, để bạn biết vì sao hộp thư còn hiện "Pancake".
- **Nút "Nhận lại nguồn" cho các Trang nối từ trước.** Những Trang nối trước bản này chưa lưu
  nguồn, nên vẫn dồn chung vào ô "Pancake". Bấm một lần là hệ thống tự hỏi lại Pancake cho từng
  Trang rồi điền vào — **không** phải nối lại Trang, **không** đổi tên bạn đã đặt, và **không**
  sinh khoá mới (nối lại có thể làm hỏng khoá đang dùng ở nơi khác).
- **Tắt bớt kênh chat công ty chưa dùng.** Quản trị có thể tắt những kênh công ty chưa mở — ví dụ
  Facebook khi chưa xin được Facebook chấp thuận, và tin Facebook đang đi vòng qua Pancake. Kênh
  đã tắt không còn hiện ở màn hình kết nối và không nối mới được, nên nhân viên không bấm nhầm
  vào một kênh chưa nối được.

### 🔧 Đã khắc phục
- **Thiếu ảnh đại diện khách ở danh sách hội thoại.** Với hội thoại qua Pancake, ảnh khách hiện
  trong khung chat nhưng danh sách bên trái lại chỉ hiện chữ cái đầu — và chỉ xảy ra với một số
  người, nên rất khó nhận ra. Nay ảnh được lấy ngay từ lúc nhận tin và lưu về kho riêng, nên
  danh sách hiện đúng ảnh như trên Pancake.
- Ảnh của những khách đang bị thiếu sẽ tự hiện lại **ngay khi người đó nhắn tin tiếp theo** — bạn
  không phải làm gì cả.

### 📌 Lưu ý
- **Tắt một kênh KHÔNG làm mất tin nhắn cũ.** Mọi hội thoại đã có vẫn nằm trong mục "Tất cả", vẫn
  có ô lọc riêng và vẫn trả lời bình thường. Tắt chỉ có nghĩa là thôi không mời nối thêm.
- **Ô lọc "Facebook" vẫn hiện dù kênh Facebook đang tắt** — vì tin Facebook đang về qua Pancake,
  và ô lọc nói về nơi khách nhắn chứ không nói về đường tin đi vào.
- **Hộp thư còn hiện "Pancake" sau khi cập nhật là bình thường** — các Trang nối từ trước chưa lưu
  nguồn. Vào *Kết nối kênh → Pancake* bấm **Nhận lại nguồn** một lần là xong. Trang nào Pancake
  không nói được nguồn thì vẫn để "Pancake", hệ thống không đoán bừa.
- Bật lại chỉ là một dòng trong cấu hình máy chủ, không phải cài đặt lại phần mềm.

---

## Phiên bản 06/11/2026 — AI Import NCC: file dài không còn hỏng cả lượt

### 🔧 Đã khắc phục
- **Tải báo giá dài lên thì báo lỗi khó hiểu.** File nhiều trang (bảng giá hợp đồng cả năm chẳng
  hạn) làm hỏng cả lượt bóc, và màn hình chỉ hiện một dòng kỹ thuật không nói được chuyện gì.
  Nay AI đọc phần đầu của file và **vẫn trả về bảng giá**, kèm lời nhắc rõ đã đọc tới đâu để bạn
  biết mà kiểm phần cuối hoặc tách file tải tiếp.
- **Thông báo lỗi nói được việc cần làm.** Khi dịch vụ AI từ chối, thay vì một dòng tên kỹ thuật,
  nay hiện đúng tình huống: file quá dài thì bảo tách bớt trang, hết hạn mức thì bảo chờ, khoá
  hỏng thì bảo báo quản trị.
- **Lỗi hiện ra một dòng tiếng Anh khó hiểu — chỉ trên bản chạy thật.** Khi AI từ chối file, lời
  giải thích bị thay mất trên đường về trình duyệt, nên màn hình chỉ còn một dòng tiếng Anh về
  dấu ngoặc nhọn. Thử ở máy nội bộ thì vẫn thấy đúng lý do, nên lỗi này rất khó nhận ra. Nay lý
  do thật về được tới màn hình trên cả bản chạy thật.
- **Khi mạng chen ngang thì nói rõ là mạng.** Lượt tải file bị chặn hoặc bị cắt giữa chừng nay
  hiện đúng tình huống (xử lý quá lâu nên bị cắt, hệ thống vừa khởi động lại, file quá nặng bị
  chặn từ ngoài…) kèm **mã tra cứu** để bạn gửi cho kỹ thuật tìm đúng lượt đó.

### 📌 Lưu ý
- Lúc bóc file dài, bảng kết quả có thể **thiếu dòng ở cuối** — phần nhắc trên màn hình sẽ nói rõ.
  Cần đủ thì tách file rồi tải phần còn lại, hoặc dán thẳng phần bảng giá vào ô nhập text.

---

## Phiên bản 04/11/2026 — Nối Pancake vào hộp thư chat

### ✨ Tính năng mới
- **Kênh Pancake.** Hộp thư chat nhận được tin khách từ Pancake và trả lời ngay trong hộp thư, nằm
  cạnh Zalo, Messenger, Instagram, WhatsApp, TikTok và Telegram. Tin mới hiện lên ngay, không phải
  bấm tải lại.
- **Dán loại token nào cũng được.** Pancake có hai chỗ cho token và nhìn bằng mắt không phân biệt
  nổi: khoá của **một trang** (trong Cài đặt → Công cụ của chính trang đó) và khoá của **cả tài
  khoản** (pages.fm → Tài khoản → Cài đặt cá nhân). Ô nhập chỉ có một, hệ thống tự nhận ra bạn
  đang dán loại nào. Dán khoá cả tài khoản thì nó liệt kê mọi trang bạn quản lý để tick chọn một
  lần; dán khoá một trang thì nối đúng trang đó, và bạn tự đặt tên cho trang hiện trong hộp thư.
- **Lọc theo trang.** Kênh nào đang nối từ 2 trang trở lên thì trên đầu danh sách hội thoại có thêm
  một hàng tên trang: bấm "Fanpage Hà Nội" là chỉ còn khách của trang đó, bấm "Tất cả" để xem gộp
  lại. Hàng này dùng được cho mọi kênh, không riêng Pancake — công ty nối 2 OA Zalo cũng có.

- **Tự điền tên trang.** Dán khoá một trang thì tên trang được tìm giúp từ bài đăng hoặc hội thoại
  của chính trang đó, điền sẵn vào ô — sửa lại được nếu không ưng. Không tìm ra thì ô để trống cho
  bạn tự đặt, hệ thống không tự bịa một cái tên.
- **Lấy hội thoại cũ cho Pancake.** Trang vừa nối thì hộp thư trống cho tới khi có khách nhắn.
  Nối xong hệ thống **tự kéo** các hội thoại đã có về, không phải bấm gì; xong sẽ báo kèm số hội
  thoại lấy được. Muốn lùi xa hơn nữa thì bấm "Lấy hội thoại cũ" ở thẻ của trang — mỗi lượt vừa
  cập nhật tin mới vừa lùi thêm một quãng về quá khứ.
- **Thấy ai nói câu nào trong nhóm.** Hội thoại nhóm (nhóm Zalo gom qua Pancake) hiện đúng tên và
  ảnh đại diện của từng người gửi, thay vì cả nhóm chung một khuôn mặt. Tên nhóm vẫn là nhãn của
  cả dòng trong danh sách.
- **Thông báo của nhóm.** "Ai đó đã rời khỏi nhóm", "Ai đó đã thêm ai vào nhóm" nay hiện thành một
  dòng xám giữa hội thoại, đúng như bên Pancake.
- **Thẻ ngân hàng.** Khách gửi thẻ chuyển khoản Zalo thì hộp thư hiện tên ngân hàng kèm số tài
  khoản (chép và tìm kiếm lại được) và mã QR để quét.

### 🔧 Đã khắc phục
- **Ảnh và tệp khách gửi không hiện.** Ảnh qua Pancake bị mất hẳn, chỉ còn một dòng trống; tệp thì
  hiện "Tệp đính kèm" thay vì tên thật như *ZNS.OHIDO.102026.xlsx*. Nay ảnh, tài liệu, nhãn dán và
  liên kết đều hiện đúng, kèm tên tệp. Lỗi tên tệp vốn có ở **mọi kênh**, không riêng Pancake — nay
  Zalo, Messenger, Telegram cũng hiện đúng tên và dung lượng.
- **Nhắc tên ra dãy số.** Câu có nhắc đồng nghiệp hiện `@6043324489577600945` thay vì `@Hoai Thu`.
- **Bấm vào hội thoại ra trang trắng.** Một số hội thoại Pancake báo lỗi máy chủ khi mở.
- **Trợ lý trả lời tin cũ.** Lượt nhập lịch sử đầu tiên khiến trợ lý sinh câu trả lời cho những tin
  từ nhiều tháng trước. Nay tin cũ đi đường riêng: giữ đúng giờ gửi gốc, không đánh thức trợ lý,
  không tính là chưa đọc.
- **Trả lời không tới khách.** Mọi tin nhân viên gửi qua Pancake đều bị từ chối — nay gửi được.
- **Khoá trang hỏng mà báo "0 hội thoại".** Khi ai đó tạo lại token bên Pancake, hệ thống im lặng
  trả về không có gì. Nay nói rõ phải vào đâu lấy khoá mới.
- **Lịch sử dừng ở một mốc rồi bấm mãi không lùi thêm.**

### 📌 Lưu ý
- Sau khi nối còn **một việc phải làm tay**: copy "Địa chỉ nhận tin" trong màn Cài đặt hộp thư rồi
  dán vào Pancake → từng trang → Cài đặt → Công cụ → Webhook. Pancake không cho khai hộ, nên nối
  bao nhiêu trang thì dán bấy nhiêu lần. **Chưa dán thì tin mới không về.**
- Mỗi trang bật Webhook **ăn thêm 1 connection slot** trong gói Pancake của công ty. Hết slot thì
  phải nâng gói hoặc mua thêm trước khi nối.
- **Đừng nối một trang bằng cả hai đường.** Trang nào đã nối thẳng ở tab Messenger / Instagram /
  TikTok / Zalo thì đừng nối lại qua Pancake: mỗi tin của khách sẽ vào hộp thư hai lần, thành hai
  hội thoại tách rời, và hai nhân viên có thể trả lời cùng một khách mà không nhìn thấy nhau.
- **Khoá trang sẵn có được giữ nguyên.** Nếu trang đã có khoá dùng cho việc khác, hệ thống dùng
  lại khoá đó chứ không tạo khoá mới — tạo mới là huỷ khoá cũ, làm chết phần mềm khác đang cắm
  vào cùng trang.

---

## Phiên bản 28/10/2026 — Phân quyền chat nội bộ

### ✨ Tính năng mới
- **Chat nội bộ theo phân quyền.** Chỉ người được tick một trong hai quyền mới thấy chat:
  - **Xem đoạn chat mình được phân công**: thấy các cuộc trò chuyện mình được thêm vào.
  - **Xem tất cả đoạn chat**: thấy mọi cuộc trò chuyện của công ty.
- Người không được tick quyền nào sẽ không thấy nút Chat trên thanh trên cùng, trên các đơn hàng, và trang Chat báo
  chưa được phân quyền.
- **Chỉ trưởng nhóm thêm được người.** Nhóm chat đã tạo xong thì không ai tự vào được nữa, kể cả người tự rời hay bị
  bỏ ra: bấm Chat trên đơn không còn đưa họ vào lại. Người có quyền "Xem tất cả đoạn chat" vẫn xem được (chỉ đọc).

### 🔧 Đã khắc phục
- Đổi quyền chat cho nhân viên trên CRM trước đây không có hiệu lực với chat (vẫn giữ quyền cũ). Nay quyền mới có
  hiệu lực trong vòng 5 phút, hoặc ngay khi người đó đăng nhập lại.

### 📌 Lưu ý
- Quyền vừa đổi trên CRM có hiệu lực với chat trong vòng 5 phút, hoặc ngay khi người dùng đăng nhập lại.

---

## Phiên bản 27/10/2026 — Trang Chat riêng

### ✨ Tính năng mới
- **Trang Chat toàn màn hình** như các ứng dụng nhắn tin quen thuộc. Bấm nút Chat trên thanh trên cùng của CRM là
  sang trang Chat thay vì bung khung nhỏ. Màn hình rộng có ba cột: danh sách cuộc trò chuyện bên trái, cuộc đang mở ở
  giữa, thông tin nhóm (thành viên, trưởng nhóm, đổi tên, thêm người) bên phải.
- **Lọc nhanh** danh sách theo Tất cả, Chưa đọc, Đơn và cơ hội, Nhóm, 1-1.
- **Mở trong trang Chat**: ô chat nhỏ trên các màn đơn hàng có thêm nút chuyển sang trang Chat, mở đúng cuộc đang xem.
- Đường dẫn trang Chat giữ cuộc đang mở, tải lại trang hoặc gửi link cho người khác vẫn vào đúng cuộc đó.
- Trên điện thoại, trang Chat đi lần lượt: danh sách, cuộc trò chuyện, rồi thông tin nhóm.
- **Quyền "Xem tất cả đoạn chat" nay áp cho cả chat nội bộ.** Người được cấp quyền này thấy mọi cuộc trò chuyện
  của công ty, kể cả cuộc mình chưa được thêm vào, không phụ thuộc nhóm, chi nhánh hay quyền xem đơn hàng.
  Cuộc mình chưa ở được mở ở chế độ chỉ xem; muốn nhắn thì nhờ trưởng nhóm thêm vào.

### 🔧 Đã khắc phục
- **Đơn FIT không tạo được đoạn chat**: trước đây bấm Chat trên đơn FIT báo không tìm thấy đơn. Nay ai xem được đơn FIT
  đều tạo được đoạn chat; nhóm chat tự có người tạo đơn và toàn bộ sale được thêm vào tour, bỏ tài khoản đại lý và CTV.
- Màn xem chi tiết vé máy bay lẻ có thêm nút Chat, nằm trước nút Chốt quyết toán.
- Nhóm chat của đơn có nhiều người không còn bị cắt bớt ở 50 người.

### 📌 Lưu ý
- Quyền vừa được cấp có hiệu lực trong vòng 5 phút, hoặc ngay khi người dùng đăng nhập lại CRM.

---

## Phiên bản 27/10/2026 — Trưởng nhóm trong chat nội bộ

### ✨ Tính năng mới
- **Mỗi nhóm chat có một trưởng nhóm**, hiện nhãn "Trưởng nhóm" trong danh sách thành viên. Người tạo nhóm là
  trưởng nhóm. Với nhóm chat của một đơn hàng, trưởng nhóm là người tạo đơn: người tạo đơn được tự thêm vào
  nhóm ngay khi có người nhắn đầu tiên, kể cả với nhóm chat đơn có từ trước (trừ khi người tạo đơn đã tự rời).
- **Chỉ trưởng nhóm được bỏ người khác ra khỏi nhóm.** Thành viên được thêm vào vẫn nhắn tin, thêm người và tự rời
  nhóm bình thường, nhưng không còn thấy nút "Bỏ" bên cạnh người khác.
- **Trao quyền trưởng nhóm**: trong cấu hình nhóm, trưởng nhóm bấm **Trao quyền** cạnh tên một thành viên (bấm
  lần nữa để xác nhận). Nhóm chat của đơn hàng luôn do người tạo đơn làm trưởng nhóm, nên không có nút này.
- **Trưởng nhóm rời nhóm** thì quyền tự chuyển cho người vào nhóm sớm nhất trong số còn lại, nhóm không bao giờ bị
  bỏ trống người quản lý.
- **Xoá nhóm với mọi người**: trưởng nhóm có thêm mục **Xoá nhóm (mọi người)** trong menu ba chấm. Nhóm biến mất
  khỏi danh sách của tất cả thành viên. Mở lại chat của đơn đã xoá nhóm sẽ bắt đầu một nhóm mới.

### 🔧 Đã khắc phục
- Trước đây ảnh lớn hơn 15 MB vẫn gửi được nếu sau khi tự thu nhỏ còn dưới 15 MB. Nay ảnh gốc quá 15 MB bị
  chặn ngay khi chọn, kèm thông báo "Ảnh quá 15 MB".

---

## Phiên bản 19/10/2026 — Chat nội bộ ngay trong TRAV-AI

### ✨ Tính năng mới
- **Nhắn tin nội bộ giữa nhân viên** ngay trong TRAV-AI, không phải mở ứng dụng khác. Bấm nút chat ở góc phải dưới
  để xem các cuộc trò chuyện, số tin chưa đọc hiện ngay trên nút.
- **Nhắn một người, hoặc tạo nhóm.** Bấm **Trò chuyện mới**, chọn người, đặt tên nhóm nếu cần.
  Mở lại cuộc trò chuyện với cùng một người thì luôn quay về đúng cuộc cũ, không sinh thêm.
- **Ô chat nhỏ nổi**, mở được tối đa hai ô cùng lúc như các ứng dụng nhắn tin quen thuộc. Thu gọn
  ô vẫn thấy số tin mới; bấm để phóng sang khung lớn khi cần.
- **Khung lớn hai cột**: bấm nút phóng to để xem danh sách bên trái và cuộc trò chuyện bên phải.
  Lựa chọn được nhớ cho lần sau.
- **Gửi ảnh và tệp**: bấm nút kẹp giấy, **dán thẳng ảnh chụp màn hình** (Ctrl+V), hoặc kéo thả tệp
  vào khung chat. Nhận ảnh, PDF, Word, Excel, PowerPoint, TXT, CSV, ZIP, RAR; tối đa 15 MB mỗi tệp.
- **Đổi tên phòng, thêm hoặc bớt người, rời phòng** bằng nút bánh răng ở đầu mỗi nhóm.
- **Nút Chat trên mỗi cơ hội.** Ở màn **Cơ hội**, bấm **Chat** trên dòng, trên thẻ hoặc trong ngăn chi
  tiết là mở ô trao đổi của cơ hội đó. Ai nhìn thấy cơ hội thì vào được phòng của cơ hội đó.
- **Bấm nhầm không sao.** Bấm **Chat** chỉ mở một ô để bạn gõ; cuộc trò chuyện chỉ thật sự được tạo khi
  bạn gửi tin đầu tiên (lúc đó người phụ trách mới được thêm vào). Đóng ô khi chưa gửi là không để lại gì:
  không có cuộc trò chuyện trống, không làm phiền ai. Cơ hội đã có cuộc trao đổi mà bạn chưa tham gia thì
  ô báo rõ, gửi một tin là bạn vào và thấy các tin trước đó.
- **Sửa tin đã gửi**: di chuột vào tin của bạn, bấm **Sửa**; người khác thấy nội dung mới kèm chữ
  "đã sửa".
- **Thu hồi tin của mình** khi gửi nhầm: tin biến mất với mọi người ngay lập tức. Nút thu hồi cần
  bấm hai lần để tránh lỡ tay.
- **Xoá cuộc trò chuyện phía bạn**: bấm biểu tượng thùng rác ở đầu cuộc trò chuyện (bấm hai lần).
  Cuộc trò chuyện biến khỏi danh sách của riêng bạn, người khác vẫn thấy bình thường. Khi có tin mới,
  nó hiện lại và chỉ còn những tin từ sau lúc bạn xoá.
- Tin mới hiện ngay, không cần tải lại trang. Đang gõ dở mà có tin tới thì chữ của bạn vẫn còn nguyên,
  kể cả khi đang gõ dấu tiếng Việt.
- **Dòng thông báo trong phòng**: khi ai đó đổi tên phòng, thêm hoặc bớt người, hay rời phòng, cả phòng
  thấy một dòng nhỏ ở giữa, ví dụ "Hà đã thêm Minh vào phòng". Dòng này không tính là tin chưa đọc.
- **Phòng chung đặt tên cố định**, ví dụ nhóm cả công ty hoặc nhóm Marketing: các màn hình khác trong hệ
  thống có thể mở thẳng một phòng theo tên riêng. Lần đầu sẽ tạo phòng, các lần sau luôn mở đúng phòng đó
  với đủ lịch sử.
- **Mở nhiều cuộc trò chuyện cùng lúc** trên máy tính, giống Messenger: bấm một cuộc trong danh sách là nó mở
  thành ô chat nhỏ, bấm cuộc khác là thêm ô bên cạnh (tối đa 3 ô trên màn rộng). Cuộc nào hết chỗ thì thu thành
  hình tròn trên nút chat, có số tin chưa đọc; bấm vào là mở lại.
- **Gửi tin không phải chờ**: bấm Gửi là tin hiện ngay và ô soạn trống ngay để bạn gõ tiếp. Mạng chậm hay lỗi
  thì tin hiện "Chưa gửi được" kèm nút **Gửi lại** hoặc **Bỏ**, chữ bạn đã gõ không mất.
- **Ảnh được thu nhỏ trước khi gửi**: ảnh chụp từ điện thoại vài MB chỉ còn vài trăm KB, gửi nhanh hơn hẳn mà
  vẫn rõ. Ảnh hay tệp đang tải lên có thanh tiến độ kèm phần trăm; gửi tin ngay lúc ảnh chưa tải xong cũng được.
- **Nút Xem lại đơn hàng / cơ hội** ngay đầu cuộc trò chuyện: đang trao đổi về một cơ hội thì bấm là mở đúng
  cơ hội đó trên CRM (đăng nhập sẵn). Các màn hình gắn chat có thể kèm đường dẫn riêng cho từng cuộc, mọi
  người trong phòng đều thấy nút.
- **Trên điện thoại**, khung chat mở toàn màn hình như ứng dụng nhắn tin, đọc và gõ thoải mái hơn.
- **Thả cảm xúc lên tin nhắn** như Messenger: 👍 ❤️ 😆 😮 😢 😡. Trên máy tính, rê chuột vào tin rồi bấm biểu
  tượng mặt cười; trên điện thoại, nhấn giữ tin. Dưới tin hiện số người đã thả, rê vào để xem là ai. Mỗi người
  một biểu tượng trên một tin: chọn cái khác là đổi, bấm lại cái đang chọn là gỡ. Cảm xúc không tính là tin
  chưa đọc.

### 🔧 Đã khắc phục
- Sửa hoặc thu hồi một tin **cũ** (đã trôi lên xa) giờ cũng đổi ngay trên màn hình người khác.
- Người có rất nhiều cuộc trò chuyện không còn bị **đóng nhầm** ô chat đang mở khi có ai đổi tên phòng.
- Tin tới lúc bạn đang ở **tab khác** không còn bị tính là đã đọc. Quay lại tab thì phòng đang mở mới
  được đánh dấu đã đọc.
- Ảnh vừa tải xong không còn đẩy tin mới nhất khuất khỏi khung.
- **Danh sách cuộc trò chuyện tải dần**: mở ra hiện ngay 30 cuộc gần nhất, cuộn xuống cuối là tự tải thêm.
  Trước đây chỉ thấy được 100 cuộc gần nhất, cuộc cũ hơn không có cách nào tìm lại.
- **Tìm trong tất cả cuộc trò chuyện**, kể cả cuộc cũ chưa hiện trong danh sách: gõ tên phòng, mã đơn/cơ hội
  hoặc tên người trong phòng. Gõ không dấu cũng tìm ra ("le van phuc" ra "Lê Văn Phúc").
- **Cuộn lên là tự hiện tin cũ hơn**, không phải bấm nút; chỗ bạn đang đọc giữ nguyên.
- Nhân viên **mới vào** thêm được vào phòng ngay, không phải chờ vài tiếng.
- **Ô chat gọn hơn**: tiêu đề ô chat nhỏ hiện đủ tên phòng. Cấu hình phòng, mở khung lớn và xoá cuộc trò
  chuyện gom vào nút **⋯**. Chữ trong ô chat nhỏ lại cho vừa khung, ô soạn tin còn một dòng và tự cao lên
  khi bạn gõ dài.
- **Sửa và Thu hồi** giờ là hai biểu tượng nhỏ hiện cạnh tin khi bạn rê chuột vào, không còn đẩy lệch tin.
- Mở một cuộc trò chuyện trong khung lớn thì ô chat nhỏ của chính nó tự đóng, không hiện trùng hai nơi.
- Bấm **Chat** lại trên một cơ hội đã có phòng thì mở nhanh hơn, và không còn kéo lại người đã rời phòng
  hoặc đã bị bỏ ra.
- Trên điện thoại, nút chat **không còn che nút "Thêm"** của thanh menu dưới: nút nay nằm ngay phía trên menu.
- Trên điện thoại, mở chat thì **trang phía sau không còn cuộn theo**. Chữ, ô nhập và nút trong khung chat gọn lại
  cho vừa màn hình nhỏ; nút Sửa / Thu hồi tin của bạn chuyển vào bảng nhấn giữ, không còn chen cạnh mỗi tin.
- Nút chat và các biểu tượng **mềm mại hơn**: nút tròn, nét biểu tượng mảnh hơn, số tin chưa đọc là chấm đỏ.
- **Tin nhắn gọn hơn, giống hộp thư chat đa kênh**: không còn in giờ dưới từng tin. Tin liền nhau của cùng một
  người trong 5 phút gom thành một cụm, tên chỉ hiện một lần. Giờ hiện ở dải giữa khung (đầu ngày, và khi cuộc
  trò chuyện ngắt quãng từ 20 phút). Muốn xem giờ một tin: rê chuột lên tin, hoặc chạm vào tin trên điện thoại.
- Cuộn lên xem tin cũ chỉ hiện một vạch tải mảnh ở mép trên, không còn dòng chữ "Đang tải…" nhảy lên nhảy xuống.

### 📌 Lưu ý
- Mọi nhân viên đăng nhập TRAV-AI đều nhắn được, không cần cấp quyền riêng. Riêng phòng của một cơ hội thì
  chỉ ai nhìn thấy cơ hội đó mới vào được.
- Cuộc trò chuyện một-một không đổi tên hay thêm người được. Cần bàn nhiều người, hãy tạo nhóm.
- Ai có đường link của một tệp đã gửi là mở được tệp đó. Đừng gửi giấy tờ nhạy cảm qua đây.
- Phòng chung đặt tên cố định thì ai trong công ty biết tên phòng đều vào được. Chuyện cần giữ kín hãy
  dùng nhóm thường.
- Tính năng bật theo từng hệ thống; nếu chưa thấy nút chat, hãy liên hệ quản trị.

---

## Phiên bản 12/10/2026 — Hộp thư chat chỉ giao việc cho người có quyền chat

### 🔧 Đã khắc phục
- **Trước đây** ô chọn người phụ trách hội thoại và ô chọn đội trực liệt kê **mọi nhân viên bán
  hàng**, kể cả người không có quyền chat. Giao cho họ thì hội thoại rơi vào chỗ không ai thấy, vì
  người nhận không mở được hộp thư. **Nay** hai ô này chỉ hiện người **có quyền xem hộp thư chat**
  trong phân quyền CRM, và hệ thống cũng từ chối nếu ai đó cố giao cho người không có quyền.
- Người **đã ở trong đội trực** mà sau đó bị rút quyền chat sẽ được **tự động bỏ qua khi chia
  việc xoay vòng**. Trong **Phân công chat**, tên họ hiện **gạch ngang** kèm lời nhắc; cấp lại quyền
  chat là họ có lượt ngay, không cần thêm lại vào đội.

### 📌 Lưu ý
- Đổi quyền chat bên CRM thì hộp thư cập nhật theo trong khoảng **10 phút**.
- Ô chọn **người bán** khi tạo cơ hội từ hộp thư **không đổi** — vẫn hiện đủ mọi nhân viên bán hàng.

---

## Phiên bản 03/10/2026 — Dùng tài khoản AI của chính công ty bạn

### ✨ Tính năng mới
- **Khai key AI riêng của công ty.** Ngoài cách nạp lượt như trước, nay công ty có thể dùng tài khoản
  **ChatGPT, Claude hoặc Grok** của chính mình. Vào **Tích hợp → Key AI riêng**, chọn nhà cung cấp,
  dán key rồi bấm **Kiểm tra & lưu**. Từ lúc đó mọi tính năng AI của công ty chạy bằng tài khoản của
  bạn và **không trừ lượt**.

  Vài điều đáng biết:
  - Hệ thống **gọi thử ngay khi bạn bấm lưu** — key sai hoặc hết tiền sẽ bị từ chối kèm lý do rõ ràng,
    không lưu gì cả.
  - Nếu sau này tài khoản AI của bạn **hết tiền hoặc key bị thu hồi**, hệ thống **tự chuyển sang dùng
    lượt chung** để công việc không bị gián đoạn. Trang **Key AI riêng** sẽ hiện cảnh báo để bạn biết,
    và trong lúc đó **lượt bị trừ như thường** cho tới khi bạn nạp tiền hoặc nhập key mới.
  - Muốn tạm quay về dùng lượt chung mà không xoá key: bỏ tích ô **Dùng key riêng cho mọi tính năng AI**.
  - Key được mã hoá khi lưu và không bao giờ hiện lại đầy đủ — trên màn hình chỉ thấy vài ký tự đầu và cuối.
  - Chỉ người có quyền **Cấu hình hệ thống** mới thấy và chỉnh được mục này.

### 📌 Lưu ý
- Mục này đang được mở dần cho từng hệ thống. Nếu chưa thấy trong menu **Tích hợp**, liên hệ bộ phận
  quản trị để được bật.

---

## Phiên bản 02/10/2026 — Hộp thư Zalo hiện đúng tên khách, và gửi tin nhanh hơn

### 🔧 Đã khắc phục
- **Khách Zalo nay hiện đúng tên và ảnh đại diện.** Trước đây mọi hội thoại Zalo đều hiện một dãy
  số dài thay cho tên khách, và không có ảnh — nhìn vào hộp thư không biết ai đang nhắn, phải mở
  từng cuộc ra đọc nội dung mới đoán được. Nguyên nhân: Zalo không gửi kèm tên khách trong tin
  nhắn, phải hỏi riêng mới có, mà hệ thống lại chưa bao giờ hỏi. Nay mỗi khách mới nhắn tới là hệ
  thống tự hỏi Zalo lấy tên và ảnh, tự làm mới sau mỗi tuần để khách đổi ảnh thì hộp thư cũng đổi
  theo. Các hội thoại Zalo cũ sẽ lần lượt có tên khi khách nhắn tin tiếp.

- **Nhân viên bấm Gửi thì tin đi nhanh hơn, bớt được khoảng một nửa thời gian chờ.** Trước đây tin
  của nhân viên nằm chờ lâu hơn hẳn khoảng vài giây dành cho nút **Thu hồi** — có lúc gần gấp đôi,
  và không đều nhau nên lúc nhanh lúc chậm không rõ vì sao. Nay tin đi đúng vào thời điểm đã hẹn.
  Nút Thu hồi vẫn giữ nguyên như cũ, bạn vẫn có từng ấy giây để đổi ý.

### 📌 Lưu ý
- Khoảng chờ trước khi tin đi là để bạn kịp bấm **Thu hồi**. Nếu đội của bạn muốn tin đi ngay lập
  tức và không cần nút đó, bộ phận quản trị chỉnh được khoảng chờ này về 0.

---

## Phiên bản 17/09/2026 — Nạp lượt AI: nội dung chuyển khoản đọc được

### 🔧 Đã khắc phục
- **Nội dung chuyển khoản khi nạp lượt AI không còn là một dãy ký tự khó hiểu.** Trước đây bạn mở
  app ngân hàng lên chỉ thấy một mã lạ, không biết mình đang trả cho việc gì, kế toán soi sổ phụ
  ngân hàng cũng không đọc ra công ty nào vừa chuyển. Nay nội dung ghi rõ tên công ty và mục đích,
  ví dụ: *"TKAI-8E1FBB-6AAA0748-667D Cong ty CP Tourkit thanh toan nap them luot AI"*.

### ✨ Tính năng mới
- **Màn "Đơn nạp lượt" trong khu quản trị.** Xem toàn bộ đơn nạp của mọi công ty: mã đơn, tên công
  ty, người bấm nạp, số tiền, số lượt, đã thu hay đang chờ tiền, thu lúc nào — kèm tổng tiền đã thu
  và bộ lọc theo trạng thái. Bấm vào mã đơn là copy được để dò với sổ phụ ngân hàng.

### 📌 Lưu ý
- Nội dung để **không dấu** — đây là cố ý: tiếng Việt có dấu đi qua các cổng ngân hàng hay bị lỗi
  phông hoặc bị cắt mất chữ.
- **Mã đơn nằm ở ĐẦU nội dung**, cũng là cố ý: một số ngân hàng giới hạn độ dài nội dung và cắt bớt
  phần đuôi. Mã đứng đầu thì dù bị cắt, hệ thống vẫn nhận ra tiền của bạn để cộng lượt.
- Vẫn **giữ nguyên nội dung** khi chuyển khoản như trước. Sửa hay xoá phần mã ở đầu thì hệ thống
  không nhận ra đơn của bạn.

---

## Phiên bản 14/09/2026 — Màn hình Cài đặt hộp thư mở nhanh hơn hẳn

### ✨ Tính năng mới
- **Trợ lý chat trả lời được câu hỏi về tour.** Trước đây khách nhắn "tour Đà Nẵng tháng 12 bao
  nhiêu, còn chỗ không" thì trợ lý chỉ biết hẹn *"để em kiểm rồi báo lại"* — nó không đọc được kho
  tour của bạn nên không được phép nói bất kỳ con số nào. Nay bạn bật được mục **Cho trợ lý tra dữ
  liệu tour** trong *Cài đặt trợ lý*: khách hỏi tới tour là trợ lý tự tra kho rồi trả lời kèm tên
  tour, khoảng giá, ngày khởi hành và **số chỗ còn**.

  Vài điều đáng yên tâm: trợ lý **chỉ đọc**, không bao giờ đặt hay giữ chỗ thay bạn. Nó chỉ xem
  được dữ liệu tour — không chạm tới cơ hội bán hàng, danh sách khách hay số liệu tài chính. Và nó
  vẫn **không được tự nghĩ ra số**: cái gì không có trong kho thì nó nói thật là sẽ kiểm rồi báo
  lại, y như trước. Số chỗ thì thay đổi liên tục nên trợ lý luôn nhắc khách xác nhận lại trước khi
  chốt.

  Mục này **mặc định tắt**, bạn tự bật khi thấy sẵn sàng. Nhân viên bấm **Gợi ý** cũng được trợ lý
  tra giúp, và chỉ thấy đúng phần dữ liệu mà tài khoản của chính người đó được xem.

### 🔧 Đã khắc phục
- **Hết hộp thoại "lạ" của trình duyệt.** Các câu hỏi xác nhận và lời báo lỗi — gỡ Trang, xoá hồ sơ
  thẩm định, xoá tác vụ tự động, sửa tin chưa gửi, cộng lượt… — trước đây bật lên bằng hộp xám mặc
  định của trình duyệt: khác hẳn giao diện, có máy còn hiện kèm tên miền trông y như cảnh báo lừa
  đảo. Nay tất cả dùng chung một kiểu hộp thoại với phần còn lại của hệ thống, ở cả trang người
  dùng lẫn trang quản trị.
- **Biết được danh sách kênh đang xem là cũ hay mới.** Màn hình **Kết nối kênh** nay ghi *"Cập nhật
  lúc …"* kèm nút **Làm mới**. Trước đây danh sách chỉ tự tải lại khi bạn vừa lưu hoặc vừa cấp quyền
  xong — nên nếu trình duyệt chặn cửa sổ cấp quyền, bạn lỡ đóng nó sớm, hoặc bạn vừa sửa gì đó bên
  trang quản trị của Zalo/Facebook/TikTok, màn hình vẫn hiện bản cũ mà không báo. Giờ nhìn giờ là
  biết, và bấm một cái là hỏi lại máy chủ, không phải tải lại cả trang.
- **Nút "Tạo Cơ hội" hết lẫn với mấy nút phụ.** Trong hộp thư chat, nút mở Cơ hội bán hàng trước đây
  nhỏ và xám y hệt *Đổi*, *Gỡ nối*, *Nối khách CRM* ngay cạnh, nên mắt lướt qua mất. Nay nó đứng
  riêng một hàng, căn giữa và tô màu cam — nhìn một cái là thấy.
- **Hộp thoại nhập liệu hiện đúng câu hỏi.** Trước đây vài chỗ hỏi "nhập gì" nhưng chỉ hiện một ô
  trống, và nút xác nhận luôn ghi *Thêm vào danh sách* dù việc đang làm là chuyện khác. Nay câu hỏi
  hiện đầy đủ và nút ghi đúng việc. Hộp thông báo cũng hết mọc thêm một nút trống bên cạnh **OK**.
- **Cài đặt hộp thư chat không còn khựng khi mở.** Trước đây vào tab **Kênh** phải chờ rõ rệt mới
  thấy danh sách Zalo OA, Trang Facebook, Instagram, WhatsApp, TikTok, Telegram — dù nội dung chỉ
  là mấy dòng. Lý do: hệ thống đi hỏi từng kênh một, hỏi xong kênh này mới hỏi kênh kế tiếp. Nay
  hỏi gọn một lượt cho cả sáu kênh, màn hình hiện **nhanh hơn khoảng năm lần**. Danh sách, thứ tự
  và mọi thông tin hiển thị giữ nguyên như cũ.

---

## Phiên bản 11/09/2026 — Hộp thư chat: lọc theo nhãn, biết khách nhắn vào Trang nào

### ✨ Tính năng mới
- **Nhờ trợ lý soạn nháp trả lời.** Cạnh ô soạn có thêm nút **Gợi ý**: bấm một cái là trợ lý đọc
  đoạn hội thoại rồi soạn sẵn một câu trả lời, **đổ thẳng vào ô soạn cho bạn sửa** — không tự gửi
  đi. Nếu bạn đang gõ dở thì câu gợi ý nối xuống dưới, không xoá mất chữ bạn vừa gõ. Trợ lý ở đây
  chịu đúng những ràng buộc như khi nó tự trả lời khách: không bịa giá tour, lịch khởi hành hay số
  chỗ còn, và vẫn theo lời dặn riêng công ty bạn đã đặt.

  Nút này dành cho những lượt trợ lý **không** trả lời — khi bạn đã tắt trợ lý, khi nó đang nhường
  bạn sau lúc bạn vừa nhắn, hoặc khi công ty hết lượt AI. Nếu trợ lý đang lo chính câu đó, màn hình
  sẽ nói rõ và mời bạn tạm dừng trợ lý trước, để khách không nhận hai câu trả lời khác nhau.
- **Gợi ý sẵn khách CRM trùng số điện thoại.** Khi khách chat đã cho số, hộp thư tự tìm trong CRM
  và bày ra ngay dưới phần *Khách hàng*: *"Có thể là khách này"*. Bấm một cái là nối, không phải gõ
  lại con số đang hiện ngay phía trên. Hệ thống **không tự nối** kể cả khi chỉ tìm thấy đúng một
  người — trùng số điện thoại là chuyện có thật (số công ty, số người nhà), và nối nhầm thì trợ lý
  sẽ đọc lịch sử mua của người khác để nói chuyện với khách này.
- **Ghi nhật ký chăm sóc từ ngay trong hội thoại.** Hội thoại đã nối khách CRM sẽ có nút *Ghi nhận
  chăm sóc*: bấm một cái là nội dung trao đổi được trích lại và **xếp hàng chờ đồng bộ** sang hồ sơ
  khách bên CRM. Các lượt đã ghi hiện ngay dưới nút kèm trạng thái — *đang chờ · đang xử lý · đã
  sang CRM · lỗi* — để bạn biết việc của mình đang ở đâu thay vì bấm lại lần nữa.
- **Tạo Cơ hội bán hàng từ hội thoại.** Từ hội thoại đã nối khách, bạn đặt tiêu đề rồi xếp hàng tạo
  một Cơ hội mang theo đoạn chat và đường dẫn quay lại hội thoại. Cần quyền *thêm Cơ hội bán hàng*
  như khi tạo trực tiếp trên CRM. Việc xếp hàng hiện trạng thái ngay dưới nút.
  **Lưu ý:** phần tiếp nhận bên CRM còn đang hoàn thiện, nên trong giai đoạn này việc sẽ báo
  *lỗi* ngay sau khi xếp hàng. Cơ hội chưa được tạo — hãy tạo trực tiếp trên CRM cho tới khi có
  thông báo mới.
- **Lọc hội thoại theo nhãn.** Thanh lọc có thêm hàng nhãn của công ty: bấm một hay nhiều nhãn để
  chỉ thấy khách đang mang nhãn đó. Chọn nhiều thì thấy khách mang **bất kỳ** nhãn nào trong số đã
  chọn, bấm lại một nhãn là bỏ nó ra, còn dấu × ở cuối hàng bỏ hết. Số đếm ở hàng trạng thái ngay
  trên đi theo bộ lọc, không đếm cả công ty nữa. Công ty chưa đặt nhãn nào thì hàng này không hiện.
- **Biết khách đang nhắn vào Trang nào.** Công ty nối từ hai Trang Facebook hay hai OA Zalo trở lên
  sẽ thấy tên Trang ngay đầu dòng xem trước và trên đầu khung chat — người trực biết mình đang trả
  lời dưới tên nào. Nối một Trang thì không hiện gì thêm, vì không có gì để phân biệt.

### 🔧 Đã khắc phục
- **Biểu tượng kênh trên ảnh khách quá nhỏ để nhìn ra.** Dấu hiệu nhỏ ở góc ảnh đại diện (cho biết
  hội thoại đến từ Zalo, Messenger hay Telegram) hiển thị nhỏ hơn cả cỡ đáng ra phải có. Nay nó to
  hơn rõ rệt, và ảnh đại diện trong danh sách cũng được phóng lên cho dễ nhận mặt khách.
- **Cài đặt "trợ lý nhường bao nhiêu phút sau khi nhân viên trả lời" không có tác dụng.** Con số
  bạn đặt chỉ được áp dụng khi nhân viên trả lời từ ứng dụng của kênh (Zalo, Messenger…). Trả lời
  ngay trong hộp thư — cách gần như ai cũng dùng — thì hệ thống vẫn để nguyên 30 phút, và không có
  gì báo cho bạn biết. Nay cả hai đường đều theo đúng con số bạn đặt.

---

## Phiên bản 10/09/2026 — Import NCC: hết cảnh số nhảy lung tung sang ô giá

### 🔧 Đã khắc phục
- **Cột Số lượng, STT, Số đêm không còn bị hiểu nhầm thành giá.** Trước đây hệ thống coi mọi cột
  có nhiều số là cột tiền, nên nhập một bảng báo giá bình thường cũng ra những dòng giá vô nghĩa
  lấy từ cột số thứ tự hoặc số lượng.
- **Báo giá chưa điền giá thì để trống, không tự bịa ra số nữa.** Nhập một bảng danh mục dịch vụ
  chưa có tiền, trước đây hệ thống vẫn tóm đại một cột số rồi dựng thành giá. Nay giữ nguyên tên
  dịch vụ và để trống phần tiền.
- **Số lượng lấy đúng từ cột Số lượng trong file.** Trước đây mọi dòng đều bị đặt cứng bằng 1.

### 📌 Lưu ý
- Bảng thiếu tiêu đề cột thì hệ thống đoán theo độ lớn con số — từ 1.000 trở lên mới coi là tiền.
  Nếu bảng của bạn có giá dưới 1.000 (ví dụ tính bằng nghìn đồng), nên đặt tên cột rõ là "Giá" để
  hệ thống nhận đúng.

---

## Phiên bản 10/09/2026 — Nạp lượt AI: nhận được tiền chuyển qua nhiều cổng hơn

### 🔧 Đã khắc phục
- **Chuyển khoản mà nội dung bị ngân hàng lược mất dấu gạch nối vẫn được cộng lượt.** Một số cổng
  thanh toán và ngân hàng tự bỏ ký tự đặc biệt trong nội dung chuyển khoản, khiến mã đơn
  `TKAI-xxxxxx-xxxxxxxx-xxxx` bị dính liền thành một chuỗi. Trước đây hệ thống không nhận ra mã đó
  nữa — tiền vào tài khoản nhưng lượt không lên và không có thông báo nào. Nay hệ thống hiểu được
  cả hai dạng.

### 📌 Lưu ý
- Nội dung chuyển khoản vẫn nên **giữ nguyên như hệ thống sinh ra** — bấm nút sao chép trên màn
  hình quét mã, đừng gõ tay. Chữ thừa do ngân hàng chèn thêm (ví dụ "TT CK QR") thì không sao.
- Đơn nạp lượt vẫn chỉ có hiệu lực **15 phút**. Chuyển sau khoảng đó thì cần tạo đơn mới.

---

## Phiên bản 09/09/2026 — Hộp thư chat đi theo phân quyền của CRM

### ✨ Tính năng mới

- **Ai được vào hộp thư chat nay do phân quyền trên CRM quyết định.** Có quyền *xem đoạn chat*
  hoặc *xem tất cả đoạn chat* thì thấy mục **Hộp thư chat**; không có quyền nào thì mục đó không
  hiện, và gõ thẳng đường dẫn cũng không vào được.
- **Xem tất cả hay chỉ xem phần được giao cũng theo quyền.** Ai có quyền *xem tất cả đoạn chat*
  thì thấy mọi hội thoại của công ty và giao việc được cho bất kỳ ai; ai chỉ có quyền *xem đoạn
  chat* thì thấy đúng phần đã giao cho mình.

### 🔧 Đã khắc phục

- **Dựng đội trực phải thêm từng người một.** Ô chọn người đóng lại sau mỗi lần bấm, nên lập đội
  tám người là tám lần mở ô, gõ tìm, bấm, rồi mở lại. Nay chọn xong ô vẫn mở và giữ nguyên chữ
  đang tìm: gõ *sale* một lần rồi thêm liền mấy người. Danh sách hiện cả công ty kèm dấu tích
  cho ai đã ở trong đội, nên bấm nhầm thì bấm lại là bỏ ra, không phải đóng ô đi tìm thẻ. Danh
  sách người nay nổi lên trên cửa sổ thay vì chen vào trong, nên mở ra không làm cửa sổ cao vọt
  rồi phải cuộn tìm lại nút lưu.
- **Màn hình *Phân công* nói cùng một chuyện tới bốn lần.** Khi chưa chọn ai vào vòng quay, màn
  hình vừa ghi *chưa có ai*, vừa nhắc ở nút, vừa hiện thêm một hộp cảnh báo ở tận cuối, xa chỗ
  phải sửa. Nay còn một dòng nhắc, đặt ngay dưới ô chọn người. Phần giải thích vì sao có hội
  thoại không ai phụ trách gấp vào một nút mở, ai cần thì xem.
- **Danh sách nhãn chiếm quá nhiều chỗ.** Mỗi nhãn ăn hai dòng, kèm một cột mã số không dùng vào
  việc gì và một nút *Xoá* đỏ trên mọi dòng, nên vài chục nhãn là một bức tường chữ đỏ. Nay mỗi
  nhãn một dòng, bỏ cột mã số, nút xoá thành biểu tượng mờ; danh sách dài thì cuộn trong khung
  chứ không đẩy ô thêm nhãn đi mất, và từ chín nhãn trở lên có thêm ô lọc theo tên (gõ không
  dấu vẫn ra). Hộp hỏi lại kèm số khách đang mang nhãn vẫn giữ nguyên.
- **Ô chọn người phụ trách trống trơn, không giao việc được cho ai.** Màn hình *Phân công* và ô giao
  việc trong hộp thư không đổ ra được người nào, kèm câu báo dẫn sai hướng là đội trực còn trống —
  trong khi công ty có đủ nhân viên. Nguyên nhân là phiên làm việc với CRM hết hạn mà không được gia
  hạn lại, nên danh sách nhân viên về rỗng. Nay danh sách luôn lấy được, kể cả sau khi hệ thống vừa
  khởi động lại.
- **Báo “lỗi hệ thống” cho những việc không phải lỗi hệ thống.** Một số thao tác gửi thiếu thông tin
  nhận về câu *Internal server error*, khiến bạn tưởng hệ thống hỏng và ngồi chờ, trong khi chỉ cần
  điền lại cho đủ. Nay báo đúng là yêu cầu chưa hợp lệ.
- **Quyền trong hộp thư chat trước đây dựa vào TÊN ĐĂNG NHẬP**, không dựa vào phân quyền thật.
  Hệ quả sai theo cả hai chiều, và cả hai đều đã xảy ra: người quản lý có quyền xem toàn bộ
  nhưng tên đăng nhập không phải "admin" thì bị kẹp lại chỉ thấy phần của mình; còn tài khoản
  không được cấp quyền chat nào vẫn mở được hộp thư. Nay đi đúng theo phân quyền bạn đặt trên
  CRM — không phải khai lại ở đâu cả.
- **Ô xem trước thư nháp hiện đầy mã HTML.** Lúc AI đang soạn, ô xem trước in ra nguyên chuỗi
  `<p>Kính gửi anh Nam,</p><br/>` thay vì câu chữ — đúng lúc bạn cần đọc xem thư sắp gửi trông
  thế nào thì lại không đọc được. Nay hiện chữ sạch, giữ nguyên xuống dòng và gạch đầu dòng.
- **Tạm dừng nhận việc — công tắc của chính người trực.** Đi họp, đi ăn, hết ca thì bấm một cái
  trên hộp thư: hội thoại mới sẽ không chia cho bạn nữa, xong bấm lại để nhận việc trở lại. Bạn
  vẫn ở trong đội trực suốt thời gian đó nên không phải nhờ ai thêm mình vào lại. Hệ thống
  **không cho người cuối cùng còn nhận việc tạm dừng** — nếu không thì khách nhắn tới sẽ không
  ai nhận mà chẳng ai hay.
- **Hội thoại cũ không bao giờ được chia cho ai.** Vòng quay chỉ chia việc *lúc khách nhắn tới*,
  nên hội thoại khách nhắn xong rồi im — hoặc đã có từ trước khi bạn bật xoay vòng, hoặc lúc đội
  trực còn trống — nằm lại mãi không ai phụ trách. Tệ hơn: nhân viên thường **không nhìn thấy**
  những hội thoại đó, nên khách ngồi chờ mà cả đội không biết. Nay trong *Phân công* có nút
  **Chia lại cho đội trực**: bấm một cái là số tồn đọng được chia theo đúng vòng quay, và màn
  hình báo lại đã chia bao nhiêu.
- **Nhật ký thao tác đọc không ra chuyện.** Ba loại thao tác hiện lên bằng mã kỹ thuật thay vì
  tiếng Việt — trong đó có đúng hai loại tự động: *tự động chia việc* và *tự nhận khi trả lời*,
  tức hai dòng cần nhất khi bạn hỏi "việc này máy giao hay người giao?". Người được giao thì
  hiện mã số thay vì tên. Nay đọc thành câu hoàn chỉnh, ví dụ *"Hệ thống tự động chia việc cho
  Kế toán 1"*, và rê chuột vào mốc thời gian là thấy giờ chính xác thay vì chỉ "5 phút trước".
- **Màn hình chờ lâu sau khi đăng nhập.** Mỗi lần mở app đều hỏi lại CRM toàn bộ danh sách
  quyền, có lượt mất hơn 3 giây. Nay dùng lại bản đã lấy trong phiên nên vào thẳng. Vừa đổi
  quyền bên CRM mà muốn thấy ngay thì đăng nhập lại.

---

## Phiên bản 09/09/2026 — Bản tin sáng gọi đúng tên khách

### 🔧 Đã khắc phục

- **Bản tin sáng nhắc khách quen bằng mã số thay vì tên.** Mục *khách hạng A/B lâu chưa mua lại*
  đọc ra thành "Liên hệ khách hạng B lâu chưa mua lại: 17646 (61 ngày)" — đúng cái mục bảo bạn đi
  gọi khách, mà lại không nói được đang gọi ai. Nay hiện tên khách. Hiếm khi không tra ra tên thì
  ghi *Khách #17646* để bạn còn biết đó là một mã cần tra, chứ không phải một con số vô danh.
- **Ô chọn người phụ trách trống thì báo sai nguyên nhân.** Trước đây màn hình luôn nói "đội trực
  chat còn trống — nhờ quản trị thêm người", kể cả khi sự thật là không lấy được danh sách nhân
  viên từ CRM — thêm bao nhiêu người vào đội trực cũng không hết. Nay mỗi trường hợp một câu
  riêng, và câu nào cũng chỉ đúng việc cần làm tiếp.

---

## Phiên bản 08/09/2026 — Hộp thư chat: gọn lại một bước, và nhãn ra ngay khung chat

### ✨ Tính năng mới

- **Nhãn khách nay nằm ngay trên ô soạn tin.** Bấm một cái là gắn, bấm dấu × là bỏ — không phải mở
  hồ sơ bên phải nữa (trên điện thoại thì trước đây gần như không dùng được). Kể cả khi hết hạn trả
  lời cho khách, bạn vẫn gắn nhãn được.
- **Bộ nhãn dùng chung cho cả công ty.** Trước đây mỗi người tự gõ nên cùng một ý lại thành
  "khach-vip", "vip", "khachvip" — lọc kiểu gì cũng thiếu. Nay bạn chọn từ danh sách có sẵn, và nhãn
  nào gõ mới cũng tự vào danh sách cho lần sau. Nhãn cũ được giữ nguyên, không mất cái nào.
- **Quản lý nhãn** trong *Cài đặt hộp thư → Nhãn*: xem nhãn nào đang gắn cho bao nhiêu khách, đổi
  tên cho dễ đọc, xoá nhãn không dùng nữa (có hỏi lại kèm số khách bị ảnh hưởng).
- **Chọn người chăm sóc nay có ô tìm kiếm.** Công ty đông người thì danh sách thả xuống cũ phải cuộn
  cả trăm dòng và tên bị cắt cụt. Nay gõ vài chữ là ra, gõ không dấu cũng được.
- **Cấu hình chia việc chuyển vào ngay trong hộp thư** — nút *Phân công* cạnh *Kết nối kênh*. Trước
  đây nó là một mục menu riêng, phải rời màn đang làm rồi tự tìm đường quay lại.
- **Hồ sơ khách chia thành ba thẻ**: *Chăm sóc*, *Khách hàng*, *Nhật ký*. Trước đây tất cả xếp dọc
  trong một cột dài gấp ba màn hình.
- **Đội trực chat chỉ còn xuất hiện ở chế độ chia xoay vòng** — nơi nó thật sự có việc. Ở chế độ
  thủ công, ai có quyền thì giao cho người mình muốn, không phải điền danh sách nào trước. Danh
  sách cũng đổi cách hiển thị: chỉ bày người **đã chọn** thành từng thẻ, thêm người thì dùng ô tìm
  kiếm. Trước đây nó đổ cả trăm cái tên ra một lưới ô tích, phải dò mắt qua hết mới biết ai đang
  trong vòng quay.

### 🔧 Đã khắc phục

- Nút chăm sóc **hiện chữ "Đã nhận chăm sóc" ngay cả khi người giữ việc là đồng nghiệp** — đọc thành
  "mình đã nhận" trong khi việc là của người khác, và bấm vào thì không có gì xảy ra. Nay nói rõ ai
  đang phụ trách, và chỉ hiện nút khi bạn thật sự nhận được.
- **Nhận việc và giao việc bị trộn làm một** trên thanh tiêu đề chật. Nay tách hẳn: *Nhận chăm sóc*
  là nhận về mình, một chạm; giao cho người khác thì chọn người rồi bấm *Gán* — không còn chuyện
  trượt tay một dòng là hội thoại của khách nhảy sang người khác mà không hỏi lại.
- **Ghi chú nội bộ bấm Lưu không ăn thua.** Nội dung không bao giờ được lưu, và những ghi chú đã có
  thì hiện ra trắng trơn — chỉ thấy tên người ghi và thời gian. Nay lưu được và đọc lại được; ghi
  chú cũ của bạn cũng hiện lại đầy đủ, không mất chữ nào.
- **Nhật ký thao tác đổ ra hàng chục dòng cùng lúc.** Nay hiện vài dòng gần nhất, còn lại xem thêm
  khi cần.
- Chữ trong dãy nút lọc bị **dính sát viền**, và biểu tượng kênh bên trái quá nhỏ — đã chỉnh lại.
- Vài nút đứng cạnh nhau **cao thấp không đều** nên hàng nút trông lệch — nay bằng nhau.
- Màn hình *Phân công chat* trước đây **mở lên là trắng** ở bản đã phát hành (bản chạy thử thì
  bình thường), nên gần như không ai vào được. Nay vào được ở mọi bản.
- Ở chế độ thủ công, nhân viên **không giao được việc cho đồng nghiệp** nếu chưa ai lập đội trực —
  báo lỗi *"Đội trực chat chưa được cấu hình"* dù việc đang làm chẳng liên quan gì tới chia xoay
  vòng. Nay chế độ thủ công không đòi đội trực nữa.

### 📌 Lưu ý

- Mục *Quyền xem & tự nhận* đã bỏ khỏi màn phân công — phần phân quyền thuộc về CRM. Cài đặt cũ của
  bạn vẫn được giữ nguyên và vẫn có hiệu lực.

---

## Phiên bản 08/09/2026 — Hết lượt AI: báo rõ ràng và mở luôn màn nạp lượt

### ✨ Tính năng mới
- **Hết lượt AI ở bất kỳ màn nào cũng hiện một hộp thoại thống nhất.** Trước đây mỗi màn báo một
  kiểu — chỗ thì một dòng lỗi kỹ thuật, chỗ thì im lặng — nên nhiều người không biết là công ty đã
  hết lượt chứ không phải hệ thống hỏng. Nay bạn thấy ngay hộp thoại **"Hết lượt sử dụng AI"**, bấm
  **Nạp thêm lượt** là vào thẳng màn chọn gói và quét mã chuyển khoản.
- Số lượt trên thanh trên cũng tự cập nhật lại ngay lúc đó, không phải tải lại trang.

### 🔧 Đã khắc phục
- **Trợ lý số liệu** báo *"lỗi server"* khi hết lượt. Nay nói đúng: đã dùng hết bao nhiêu lượt và
  cần nạp thêm.
- **AI phân tích cơ hội** báo *"đã chấm thành công 0 cơ hội"* khi hết lượt — đọc như đã chạy xong
  bình thường. Nay dừng ngay khi hết lượt và nói rõ *"mới chấm được N cơ hội, nạp thêm lượt để chấm
  tiếp"*; những cơ hội đã chấm xong trước đó vẫn giữ nguyên kết quả.
- Tương tự cho **chấm hạng khách hàng** hàng loạt và **soạn nháp thư** — trước đây cũng bị báo sai
  hoặc báo lỗi khó hiểu khi hết lượt.

---

## Phiên bản 07/09/2026 — Giao việc trong hộp thư chat

### ✨ Tính năng mới

- Mỗi cuộc trò chuyện nay có **người phụ trách**. Chọn người ngay trên đầu khung chat.
- Hai cách chia việc: **giao tay**, hoặc **chia lần lượt** cho đội trực chat — cuộc nào chưa có
  người phụ trách thì tự chia cho người kế tiếp.
- Bật được chế độ **nhân viên chỉ xem cuộc trò chuyện của mình**; quản trị viên vẫn xem tất cả.
- **Quản trị viên giao việc được ngay, không cần lập đội trực trước.** Đội trực là danh sách dùng
  cho cách *chia lần lượt*; nếu bạn chỉ muốn giao tay thì không phải lập nó. Nhân viên thường vẫn
  chỉ chuyển việc được cho người trong đội trực.

### 🔧 Đã khắc phục

- Nút "Nhận việc" nay ghi rõ là **"Nhận chăm sóc"**, và cột người phụ trách hiện **tên đầy đủ**
  thay cho tên đăng nhập khó đọc.

### 📌 Lưu ý khi cập nhật

- Phần giao việc và phân quyền xem là **tính năng bật riêng**. Sau khi cập nhật, mục *Phân công
  chat* trong menu sẽ **ẩn cho tới khi được bật** — hộp thư chat vẫn chạy bình thường. Nhờ bộ
  phận kỹ thuật bật giúp nếu bạn cần dùng.

## Phiên bản 29/08/2026 — Nhắn tin trên điện thoại, và quyền riêng tư của khách

### ✨ Tính năng mới
- **Khách tự xoá được dữ liệu của mình.** TRAV-AI nay có [trang chính sách bảo mật](https://travelai.vn/privacy)
  và [điều khoản dịch vụ](https://travelai.vn/dieu-khoan) công khai, nói rõ chúng tôi nhận dữ liệu
  gì, dùng làm gì và ai được chạm vào.

  Khách hàng của bạn muốn xoá dữ liệu thì có hai đường: gửi email yêu cầu, hoặc vào cài đặt
  Facebook gỡ ứng dụng và chọn xoá — cách sau **xoá ngay lập tức** rồi trả về một mã tra cứu, mở
  mã đó là thấy đã xoá bao nhiêu cuộc trò chuyện, bao nhiêu tin nhắn.

  *Lưu ý:* chúng tôi chỉ xoá được bản lưu trong hệ thống mình. Bản nằm trên Facebook, Zalo hay
  Telegram thuộc quyền các nền tảng đó.

- **Chọn được trợ lý nào trả lời khách.** Trước đây trợ lý trong hộp thư chat chạy bằng mặc định
  của nhà cung cấp, không đổi được — trong khi mọi tính năng khác đều chọn được. Nay nó cũng chọn
  được như những phần còn lại, nên bạn cân đối được giữa chất lượng câu trả lời và chi phí.

### 🔧 Đã khắc phục
- **Trang chính sách và điều khoản nay có thông tin công ty, và bấm được từ chân trang.** Hai
  đường dẫn *Chính sách bảo mật* / *Điều khoản sử dụng* ở chân trang chủ trước đây bấm vào không
  đi đâu cả. Nay mở đúng trang, và cuối mỗi trang có tên công ty, địa chỉ hai văn phòng cùng số
  điện thoại, mã số thuế — thứ Facebook cần thấy khi xét duyệt hồ sơ doanh nghiệp. Nhân đó sửa
  luôn địa chỉ Hà Nội ở chân trang: đang ghi *Tầng 4, Tòa nhà 242…* trong khi giấy đăng ký kinh
  doanh là *Tầng 3, Số nhà 242…*.
- **Nối thêm Trang Facebook thứ hai: không còn báo "xong" giả.** Bạn đã nối một Trang, nay muốn
  nối thêm Trang khác cùng tài khoản. Trước đây đi hết luồng thì màn hình hiện chữ xanh *"Đã nối
  Trang…"* — nhưng nối lại đúng Trang cũ, quay về hộp thư thấy y nguyên, và không có gì gợi ý phải
  làm gì tiếp. Nay màn hình nói thẳng là Facebook chỉ trả về Trang cũ, kèm cách xử lý: ngay trên
  màn hình đồng ý của Facebook bấm **Chỉnh sửa quyền truy cập** rồi tích thêm Trang bạn muốn nối.

  *Vì sao vậy:* Facebook nhớ lựa chọn Trang của lần trước và tự bỏ qua bước chọn Trang. Đó là cách
  Facebook làm, không phải lỗi phần mềm — nhưng lẽ ra phải nói cho bạn biết thay vì báo thành công.
- **Nối Facebook, Zalo trên điện thoại: bấm là chạy.** Trước đây bấm nút kết nối trên điện thoại
  thì **không có gì xảy ra** — không mở màn hình đăng nhập, không báo lỗi, không giải thích. Trên
  máy tính thì vẫn được, nên rất khó đoán. Nay chạy đúng trên cả hai.
- **Cấp quyền xong không còn mắc kẹt ở trang trắng.** Trên điện thoại, sau khi đồng ý cấp quyền,
  màn hình đứng lại ở một trang trống dù việc đã xong — nhiều người tưởng hỏng nên làm lại từ đầu.
  Nay tự quay về hộp thư.

### 📌 Lưu ý
Trang Facebook nào đã nối **từ trước bản này** cần vào **Kết nối kênh** bấm nối lại một lượt, để
nhận thêm loại tin mới (khách thả cảm xúc). Facebook chỉ nhận danh sách loại tin lúc kết nối.

---

## Phiên bản 28/08/2026 — Thêm 6 ngày để trả lời khách Facebook

### ✨ Tính năng mới
- **Gửi nhầm thì rút lại được.** Sau khi bấm gửi, tin nằm chờ vài giây và có dải **Đang gửi sau
  Ns — Thu hồi** ngay dưới tin. Bấm là tin **không bao giờ đến tay khách**, ở tất cả các kênh.
  Quản trị đặt được số giây này (mặc định 5, đặt 0 để tắt và gửi ngay như trước).

  Riêng **Telegram** còn thu hồi được cả tin **đã gửi**, trong vòng 48 giờ — khách không còn thấy
  tin đó nữa.

  *Lưu ý:* hết vài giây đó thì Facebook, Instagram, WhatsApp, Zalo và TikTok **không cho thu hồi**
  — đó là quy định của họ, không phải giới hạn của phần mềm. Lúc đó bạn chỉ xoá được tin khỏi hộp
  thư của mình, còn khách vẫn thấy; màn hình nói rõ như vậy.

- **Bốn thao tác mới cho mỗi hội thoại**, nằm trong nút **⋯** ở đầu khung chat hoặc ngay trên
  từng dòng danh sách khi bạn rê chuột vào. **Đánh dấu chưa đọc** — trả lại dấu chưa đọc khi
  bạn lỡ mở nhầm, chỉ ảnh hưởng tới mình bạn chứ không tới đồng nghiệp. **Theo dõi hội thoại**
  — ngó một ca khó mà không phải nhận việc, nhiều người cùng theo dõi được, và có bộ lọc
  **Tôi theo dõi** ở đầu danh sách. **Chặn trong hộp thư** — khách quấy rối thì hộp thư ẩn họ
  đi và trợ lý ngừng trả lời. Riêng **Gỡ / Sửa tin** thì rê chuột vào chính tin đó.

  *Lưu ý quan trọng:* chặn và xoá **chỉ có tác dụng trong hộp thư của bạn**. Facebook, Instagram,
  WhatsApp, Zalo và TikTok không cho phép doanh nghiệp chặn khách hay thu hồi tin đã gửi — nên
  khách vẫn nhắn tới được và vẫn thấy tin cũ. Màn hình nói rõ điều này trước khi bạn bấm. Tin đã
  xoá không biến mất khỏi hội thoại mà hiện thành dòng *"Tin đã bị xoá khỏi hộp thư"*, để bạn
  không tưởng mình nhớ nhầm. Nút **Sửa** chỉ hiện với tin **chưa gửi đi được** (đang chờ hoặc gửi
  hỏng) — tin đã tới tay khách thì sửa bản của mình chỉ làm hộp thư ghi sai thứ khách thật sự nhận.

- **Có chỗ chỉnh trợ lý chat rồi.** Mở **Cài đặt hộp thư → Trợ lý**: bật/tắt trợ lý, viết
  những gì nó cần biết về công ty bạn (chuyên tuyến nào, xưng hô ra sao, không nhận đoàn
  dưới bao nhiêu khách), đặt câu chào, và chọn nhân viên trả lời xong thì trợ lý im bao lâu.
  Trước đây tất cả những thứ này nằm cứng trong máy chủ, mọi công ty dùng chung một kiểu.

  *Lưu ý:* phần bạn viết **thêm vào** chứ không thay thế các luật an toàn. Trợ lý vẫn không
  bao giờ tự báo giá, lịch khởi hành hay số chỗ còn — nó chưa đọc dữ liệu thật của công ty.

- **Quản lý mẫu trả lời nhanh ngay trong app.** Mở **Cài đặt hộp thư → Mẫu trả lời**: thêm,
  sửa, xoá mẫu và gắn nút bấm cho từng mẫu. Trước đây không có màn hình nào — mẫu chỉ tạo
  được bằng cách nhờ người kỹ thuật, nên gần như không ai dùng.

- **Gửi kèm nút bấm cho khách.** Bấm **+ Nút** ở ô soạn, đặt chữ trên nút rồi gửi. Hai kiểu:
  để trống đường dẫn thì khách bấm là **coi như họ nhắn đúng câu đó** — trợ lý trả lời tiếp
  bình thường, hợp cho câu hỏi kiểu "Anh quan tâm tuyến nào?" với ba nút Nhật · Hàn · Đài;
  điền đường dẫn thì bấm là mở trang. Nút đã gửi hiện lại trong dòng tin để sau này đọc lại
  vẫn biết khách được mời chọn gì.

  *Lưu ý:* mỗi nơi cho số nút khác nhau — Facebook và Instagram 13 nút (3 nếu có nút mở
  trang), Zalo 5, WhatsApp 3, Telegram 8. Soạn quá thì hệ thống bỏ bớt và **báo cho bạn biết**
  ngay sau khi gửi. TikTok không có nút; WhatsApp không nhận nút mở trang trong tin thường.

- **Hết hạn trả lời vẫn nhắn được cho khách, bằng tin mẫu đã duyệt.** Trước đây quá 24 giờ
  (Facebook, WhatsApp) hoặc 48 giờ (Zalo) là hộp thư câm hẳn — không gửi được xác nhận đặt
  tour, không nhắc ngày khởi hành, không báo đổi giờ bay. Nay ngay tại chỗ báo "hết hạn" có
  thêm nút **Gửi tin mẫu**: chọn một mẫu công ty đã đăng ký và được nền tảng duyệt, điền vài ô
  rồi gửi. Ô nào có ví dụ sẵn thì hệ thống điền trước cho bạn sửa.

  *Lưu ý:* mẫu phải đăng ký bên nền tảng trước (Zalo ZNS · Meta Business) và chờ họ duyệt —
  duyệt xong là tự hiện ở đây, không phải khai lại. Mẫu đang chờ duyệt vẫn hiện nhưng chưa bấm
  gửi được. **Tin mẫu có thể tính phí và không thu hồi được**, nên màn hình nhắc trước khi gửi.
  Zalo gửi tin mẫu **theo số điện thoại**, nên hội thoại nào chưa có số của khách thì chưa gửi
  được — màn hình nói rõ và chỉ chỗ điền số.

- **Nối WhatsApp và TikTok chỉ còn một nút.** Trước đây hai kênh này bắt bạn tự vào bảng điều
  khiển của Meta và TikTok tìm bốn dòng mã kỹ thuật rồi chép sang — hầu như không ai làm được
  nếu không có người kỹ thuật ngồi cạnh. Nay bấm **Kết nối WhatsApp** hoặc **Kết nối TikTok**,
  đăng nhập tài khoản của bạn, chọn số điện thoại (hoặc tài khoản) rồi quay về — xong. Hệ thống
  tự lấy hết những mã đó.

  *Lưu ý:* ô khai tay vẫn còn, dành cho công ty nào đã tự tạo ứng dụng riêng bên Meta/TikTok.

- **Lấy lại các đoạn chat cũ của Facebook và Instagram.** Nối kênh xong, những cuộc trò chuyện
  có từ trước đó không tự về hộp thư. Nay mở **Kết nối kênh**, chọn tài khoản rồi bấm **Lấy hội
  thoại cũ** — hệ thống kéo về, mất vài phút, tin nào đã có thì bỏ qua. Trợ lý **không** trả lời
  lại những tin cũ này, và chúng nằm đúng ngày giờ thật chứ không dồn lên đầu hộp thư.

  *Lưu ý:* chỉ Facebook và Instagram lấy lại được. Telegram, Zalo và TikTok thì nền tảng không
  cho đọc lại quá khứ — kênh mới nối chỉ nhận tin từ lúc nối trở đi. WhatsApp có lấy được, nhưng
  chỉ khi công ty chuyển sang từ ứng dụng WhatsApp Business và chỉ trong 24 giờ đầu sau khi nối.

### 🔧 Đã khắc phục
- **Hộp thư chat dùng được trên điện thoại.** Trước đây mở trên điện thoại là ba cột bị bóp
  vào một màn 390px — mỗi cột còn một khe hẹp, phải kéo ngang mới thấy, và không gõ nổi tin.
  Nay theo lối Zalo/Messenger: **một màn hình một việc**. Danh sách hội thoại chiếm trọn màn
  (dải kênh nằm ngang trên đầu, vuốt được); chạm một hội thoại là khung chat chiếm trọn, có nút
  **←** để quay lại; hồ sơ khách (nút **ⓘ**) trượt lên từ đáy và chạm ra ngoài là đóng. Ô soạn
  luôn nằm trên bàn phím ảo — bật bàn phím lên là khung tự ngắn lại, không còn cảnh gõ mà không
  thấy mình gõ gì. Chữ trong ô nhập đủ lớn để iPhone không tự phóng to trang khi chạm vào. Nút
  **⋯** trên tin của mình nay hiện mờ thường trực thay vì chỉ hiện khi rê chuột (điện thoại
  không có chuột để rê). Cửa sổ thấp (mở bảng công cụ lập trình dọc, máy tính bảng xoay ngang)
  thì cả trang cuộn chứ khung không bị cụt còn một hội thoại rưỡi.
- **Nút lọc "Tôi theo dõi" không còn rơi xuống hàng riêng** nữa — bốn nút lọc đứng đều trên
  một hàng; ở cột hẹp thì xếp 2×2 thay vì đè chữ lên nhau.
- **Gõ `/` để chèn mẫu trả lời nay hiện đúng chỗ, ngay trên ô soạn.** Trước đây bảng mẫu bung
  ra ở tận đỉnh trang, ngoài tầm nhìn, nên tưởng như bấm không ăn.
- **Biết máy đang làm gì, thay vì ngồi đoán.** Chỗ nào phải chờ nay đều nói ra: mở một hội
  thoại thì hiện sẵn khung tin mờ đúng chỗ tin sắp hiện, danh sách cũng vậy. Đáng kể nhất là
  lúc **gửi ảnh hoặc tệp** — trước đây bấm chọn xong màn hình đứng im hàng chục giây, không
  biết nên chờ hay bấm lại. Nay có tên tệp kèm **phần trăm thật**, và khi máy đã nhận đủ thì
  đổi sang *"đang lưu vào kho"* để bạn biết vẫn còn một chặng nữa chứ không phải bị treo.
- **Danh sách hội thoại gọn và dễ liếc hơn.** Nhãn trạng thái giãn ra, mỗi dòng thoáng hơn, và
  thao tác dồn vào nút **⋯** thay vì bày bảy nút chữ cạnh nhau — trước đây chúng tràn dòng
  trên màn hình hẹp và bắt bạn đọc hết bảy nhãn mỗi lần chỉ để bấm một cái.
- **Telegram: khách chưa đặt ảnh đại diện thì tin không vào được hộp thư.** Đây là lỗi nặng và
  âm thầm: một câu "Xin chào" bình thường cũng mất, chỉ vì lúc đi lấy hồ sơ khách thì Telegram
  trả về danh sách ảnh RỖNG và hệ thống vấp ở đúng chỗ đó. Khách vẫn thấy tin mình đã gửi, còn
  bên bạn thì không có gì — không báo lỗi, không dấu vết. Nay đã sửa, và những tin lỡ mất trước
  đó vẫn nằm trong hàng đợi nên khôi phục lại được.
- **Khách thả cảm xúc trên Facebook: nay hộp thư hiện.** Trước đây khách thả tim hay biểu tượng
  vào tin của bạn thì hộp thư không hiện gì cả — trong khi Instagram thì có. Nay Facebook cũng
  hiện, kể cả lúc khách gỡ ra.

  *Lưu ý:* Trang Facebook nào đã nối **từ trước bản này** cần vào **Kết nối kênh** bấm nối lại một
  lượt — Facebook chỉ nhận danh sách loại tin lúc kết nối.
- **Khách bấm nút "Gửi tới Messenger" trên website: nay biết họ đến từ đâu.** Trước đây đường này
  không được ghi nhận, nên trang đích nào kéo được khách về thì không có số liệu. Nay hiện trong
  mục "Đến từ" của hội thoại như các nguồn khác.
- **Ảnh khách gửi không còn biến mất sau vài ngày.** Facebook, Instagram, WhatsApp, Zalo và
  Telegram đều chỉ cho xem ảnh trong một thời gian ngắn — Facebook là **5 ngày** — sau đó ảnh
  trong hộp thư thành ô vỡ và **không cách nào lấy lại**. Ảnh hoá đơn, hộ chiếu, ảnh phòng
  khách sạn khách gửi đều mất theo. Nay mọi ảnh và tệp khách gửi được **giữ lại bản riêng của
  công ty bạn** ngay khi nhận, nên mở lại hội thoại một năm sau vẫn xem được. Ảnh đại diện của
  khách cũng vậy — trước đây nó cũng hết hạn và cả danh sách hội thoại hiện một dãy khuôn mặt vỡ.

  Ảnh **đã nhận từ trước** cũng được cứu: hệ thống tự lặng lẽ tải về dần trong nền, bạn không
  phải bấm gì. Ảnh chụp bằng điện thoại đời mới được thu nhỏ vừa đủ đọc rõ chữ, nên hộp thư mở
  nhanh hơn trước.

  *Lưu ý:* ảnh nào đã quá hạn trước khi bản này chạy thì không cứu được nữa — hệ thống bỏ qua
  thay vì thử mãi.
- **Trợ lý nhớ được đoạn hội thoại, không còn trả lời lạc đề.** Trước đây nó chỉ đọc đúng câu
  khách vừa gửi, nên khách hỏi "Tour Nhật bao nhiêu ạ?" rồi hỏi tiếp "Thế còn tháng 10?" là
  nó không biết đang nói về tour nào. Khách nào cũng nhắn kiểu đó, nên trợ lý lạc đề gần như
  mọi cuộc dài quá hai lượt. Nay nó đọc lại các tin gần nhất trước khi trả lời — số tin do bạn
  đặt trong Cài đặt hộp thư.
- **Màn hình xem lại một kênh đã nối gọn hẳn.** Trước đây mở một bot Telegram ra là gặp lại ba
  bước hướng dẫn cách tạo bot — thứ chỉ cần lúc thêm mới — cùng một ô mã bot che sao mời bạn gõ
  vào, mà để trống thì không ai đoán được là giữ hay xoá. Nay màn hình đó chỉ còn thứ bạn thật
  sự mở nó ra để làm: đổi tên gợi nhớ. Mã bot hiện thành dòng **đã lưu** kèm nút **Đổi**, bấm
  mới ra ô nhập. Mã bot và địa chỉ nhận tin nén thành hai dòng nhỏ ở cuối để đối chiếu khi cần.
- **Instagram không còn bắt bạn đi tìm mã.** Kênh này vốn nối kèm theo Trang Facebook, nhưng
  giao diện lại bày ô nhập như thể phải khai riêng. Nay nó chỉ thẳng sang **Kết nối Facebook**.
- **Kênh chưa được quản trị khai khoá thì nói rõ ra.** Trước đây WhatsApp và TikTok cứ đổ bốn ô
  kỹ thuật ra màn hình, làm bạn tưởng phải tự vào bảng điều khiển Meta hay TikTok tìm mã. Nay
  màn hình nói đúng việc cần làm: kênh này nối bằng một nút, chỉ là quản trị hệ thống chưa khai
  khoá — báo họ giúp bạn.
- **TikTok không còn tự ngắt sau một ngày.** Chìa khoá TikTok cấp chỉ sống 24 giờ. Trước đây hệ
  thống không tự xin chìa mới, nên đúng một ngày sau khi nối là mọi tin gửi đi đều hỏng — mà
  câu báo lỗi không hề nhắc tới chuyện hết hạn nên rất khó đoán ra. Nay hệ thống tự gia hạn
  trước khi hết, bạn không phải làm gì.
- **WhatsApp: nhận cả tin nhân viên trả lời thẳng từ điện thoại.** Trước đây hộp thư chỉ thấy
  câu khách hỏi, không thấy câu đã trả lời từ ứng dụng WhatsApp trên máy — nên trợ lý trả lời
  đè lên người thật. Nay cả hai chiều đều hiện lên.
- **Khách nhắn Facebook/Instagram từ hôm trước: nay vẫn trả lời được.** Trước đây quá 24 giờ
  kể từ tin của khách là ô soạn khoá lại — khách nhắn tối thứ Sáu, sáng thứ Hai bạn vào thì
  đã không gõ được gì, dù mở Messenger ra vẫn nhắn bình thường. Hoá ra Facebook cho **nhân
  viên** trả lời tới **7 ngày**, chỉ là trợ lý tự động thì không. Nay hộp thư mở đúng như
  vậy: quá 24 giờ, bạn vẫn nhắn tay được thêm 6 ngày nữa, và có một dòng nhắc ngay trên
  khung chat cho biết từ lúc đó trợ lý đã ngừng trả lời hộ — để bạn không tưởng nhầm là vẫn
  có người trực.

  *Lưu ý:* chỉ Facebook và Instagram có thêm 6 ngày này. Zalo vẫn 48 giờ, WhatsApp vẫn 24
  giờ rồi phải dùng mẫu đã duyệt — đó là quy định của từng nền tảng.

---

## Phiên bản 27/08/2026 — Sáu kênh chat trong một hộp thư

### ✨ Tính năng mới
- **Thêm WhatsApp và TikTok.** Hộp thư nay gom đủ sáu nơi khách hay nhắn: Zalo, Facebook,
  Instagram, WhatsApp, TikTok và Telegram — trả lời tất cả ở cùng một chỗ, không phải mở sáu
  ứng dụng.

  *Lưu ý:* WhatsApp cần tài khoản doanh nghiệp đã xác minh và một số điện thoại riêng; ngoài 24
  giờ kể từ tin của khách thì chỉ gửi được mẫu đã duyệt. TikTok cần ứng dụng doanh nghiệp đã
  được duyệt quyền nhắn tin, và chỉ gửi được chữ với ảnh — tệp thì gửi đường dẫn bằng tin chữ.
  Cả hai kênh này chưa chạy thử với tài khoản thật, nên hãy thử một cuộc trước khi giao cho cả
  đội dùng.
- **Tin nhắn Instagram vào thẳng hộp thư.** Nếu tài khoản Instagram của công ty đã liên kết với
  Trang Facebook, thì chỉ cần nối Trang như trước là xong — hệ thống tự nhận ra và nối luôn
  Instagram, **không phải bấm thêm nút nào**. Khách nhắn Direct hiện cạnh tin Zalo, Facebook và
  Telegram trong cùng một hộp thư, trả lời cùng một chỗ.

  *Lưu ý:* tài khoản Instagram phải là loại **Professional** và đã bật "Cho phép truy cập tin
  nhắn" trong cài đặt Instagram. Instagram cho trả lời trong **24 giờ** kể từ tin của khách,
  giống Facebook. Instagram chỉ báo "khách đã xem", không báo "đã nhận" — nên dấu tích ở kênh
  này nhảy thẳng từ một tích sang hai tích.
- **Nối bot Telegram chỉ còn dán một dòng mã.** Trước đây muốn đưa tin Telegram vào hộp thư,
  bạn phải tự nghĩ ra một chuỗi bí mật, chép địa chỉ trên màn hình, rồi tự gõ một câu lệnh ở
  ngoài trình duyệt — gần như không ai làm được nếu không có người kỹ thuật ngồi cạnh. Nay chỉ
  cần dán mã bot lấy từ BotFather rồi bấm **Lưu**: hệ thống tự kiểm tra mã, tự lo phần còn lại,
  và tự lấy tên bot làm tên gợi nhớ cho bạn. Gõ sai mã thì hiện đúng lý do thay vì chỉ báo
  "Lưu không được".
- **Khách Telegram nay được đối xử như khách Facebook.** Cảm xúc khách thả lên một tin hiện ngay
  trong hộp thư và gỡ ra thì mất theo; khách bấm nút thì bạn thấy đúng chữ trên nút họ bấm;
  khách nhìn thấy ba chấm trong lúc trợ lý soạn câu trả lời; và ảnh đại diện của khách hiện
  cạnh tin thay vì một ô chữ cái.
- **Biết khách Telegram đến từ đâu.** Nếu bạn phát liên kết chat có gắn dấu riêng cho từng chiến
  dịch (quảng cáo, mã QR tại quầy, đường dẫn trên website), hộp thư ghi lại nguồn đó ngay khi
  khách mở cuộc trò chuyện — thay vì nhận một câu lệnh khó hiểu như trước.

### 🔧 Đã khắc phục
- **Bản tin sáng tự chạy tiếp, không bắt bạn đăng nhập lại.** Trước đây nếu hệ thống không lấy
  được số liệu của bạn thì bản tin chỉ đơn giản không tới — không báo gì, và bạn không có cách
  nào biết. Nay hệ thống **tự lấy quyền của bạn** để chạy tiếp, bạn không phải làm gì cả.
  Chỉ khi tài khoản của bạn bị khoá hoặc xoá bên CRM thì mới cần người xử lý — lúc đó bạn nhận
  một thư nói rõ, đăng ký được tạm tắt, và chỗ **Tự động hoá → Bản tin của tôi** hiện luôn lý do
  cùng nút bật lại.
- **Đăng nhập một chạm từ CRM không còn bị văng ra sau mỗi lần cập nhật.** Ai vào Trav-ai bằng
  cách bấm thẳng từ CRM (không gõ mật khẩu) thì phiên làm việc bị mất mỗi lần hệ thống khởi
  động lại, phải quay về CRM bấm lại từ đầu. Nay phiên được giữ nguyên.
- **Bản tin sáng tới được cả người đăng nhập một chạm.** Đây là hệ quả nặng hơn của cùng một
  lỗi: những người này bị hệ thống xem như *chưa từng đăng nhập*, nên bản tin sáng lặng lẽ bỏ
  qua họ — không báo lỗi, không ai biết, chỉ là sáng ra không có bản tin. Kiểm trên dữ liệu
  thật: 6 phiên đang bị bỏ oan, nay nhận lại đủ.
- **Khách gửi video hoặc file nhạc qua Telegram không còn là một dòng trắng.** Trước đây những
  loại này lọt vào hộp thư thành một dòng trống: hội thoại nhảy lên đầu danh sách, báo có tin
  chưa đọc, mà mở ra không thấy gì — bạn không có cách nào biết khách vừa gửi cái gì.
- **Ảnh và tệp khách gửi qua Telegram không còn báo "chưa tải được".** Hệ thống lấy nhầm chìa
  của con bot dùng cho bản tin sáng thay vì bot của chính công ty bạn, nên mọi tệp đều mở không
  ra. Nay mở bình thường.
- **Gỡ kết nối bot Telegram nay báo cho Telegram ngừng gửi.** Trước đây gỡ xong Telegram vẫn gửi
  tin vào một địa chỉ đã bỏ, mãi mãi.

---

## Phiên bản 26/08/2026 — Hộp thư chat: tin hiện ngay, cuộn không sót

### ✨ Tính năng mới
- **Tin mới hiện ra ngay, không phải chờ.** Trước đây hộp thư tự tải lại vài giây một lần, nên tin
  khách vừa nhắn có thể mất tới bốn giây mới thấy — và máy vẫn tải lại đều đặn kể cả lúc chẳng có
  gì mới. Nay tin được đẩy tới ngay khi có: khách nhắn, đồng nghiệp trả lời, hay dấu tích chuyển
  sang "đã nhận"/"đã xem" đều hiện gần như tức thì. Bạn không phải làm gì thêm.
- **Cuộn danh sách hội thoại không còn lặp hay sót.** Khi hộp thư đang bận, danh sách cũ hay hiện
  lại một hội thoại bạn vừa đọc và bỏ qua một hội thoại chưa đọc. Nay cuộn tới đâu chắc tới đó, và
  có tin mới cũng không bị cuốn ngược về đầu danh sách giữa lúc bạn đang đọc.

- **Nối Facebook chỉ còn một nút bấm.** Trước đây muốn đưa tin nhắn Trang Facebook vào hộp thư,
  công ty phải tự tạo một ứng dụng bên Meta, lấy bốn loại mã khác nhau rồi tự bật nhận tin cho
  từng Trang. Nay bạn bấm **"Kết nối Facebook"**, đăng nhập Facebook, chọn Trang của công ty trong
  danh sách hiện ra — xong. Không phải nhập mã nào, cũng không phải vào trang quản trị của Meta.
  Quản trị nhiều Trang thì chọn xong Trang này có thể chọn tiếp Trang khác ngay trong cửa sổ đó.

- **Nối Zalo OA chỉ còn một nút bấm.** Trước đây mỗi công ty phải tự vào trang dành cho lập trình
  viên của Zalo, tạo một ứng dụng, tìm hai loại khoá bí mật rồi khai địa chỉ nhận tin — tám bước
  kỹ thuật trước khi nhắn được tin đầu tiên. Nay bạn chỉ bấm **"Kết nối Zalo OA"**, đăng nhập Zalo,
  chọn OA của công ty và bấm đồng ý. Không phải nhập mã nào cả.
- **Gắn nhãn và ghi chú cho khách.** Trong hồ sơ bên phải có thêm mục **"Nhãn"** và **"Ghi chú
  nội bộ"**. Nhãn theo khách chứ không theo cuộc trò chuyện, nên khách nhắn lại sau vài tháng bạn
  vẫn thấy nhãn cũ. Ghi chú **chỉ nhân viên đọc được, khách không bao giờ thấy**.
- Gõ nhãn có dấu cũng được — hệ thống tự bỏ dấu khi lưu, nên "Khách VIP" và "khach vip" là **một**
  nhãn chứ không thành hai.
- **Nối khách đang chat với hồ sơ khách trong CRM.** Mở hồ sơ bên phải, bấm **"Nối khách CRM"**,
  gõ tên hoặc số điện thoại rồi chọn. Trước đây mục này luôn hiện "chưa nối" vì không có cách nào
  nối cả. Nối nhầm thì bấm **"Gỡ nối"**. Bạn chỉ tìm được những khách mà tài khoản của bạn vốn
  được phép xem.
- **Xem được ai đã làm gì với một hội thoại.** Mở hồ sơ khách bên phải, cuộn xuống mục **"Nhật ký
  thao tác"**: ai nhận việc, ai chuyển cho ai, ai đóng hội thoại, ai tạm dừng trợ lý — kèm thời
  điểm. Trước đây những việc này không để lại dấu vết nào, nên khi khách thắc mắc thì không tra
  được. Nội dung tin nhắn **không** bị chép lại vào đây, tin vẫn nằm nguyên ở khung trò chuyện.

### 🔧 Đã khắc phục
- **Nút "Nhận việc" giờ mới thật sự nhận việc.** Trước đây bấm nút này không gán hội thoại cho
  bạn — thậm chí còn gỡ người đang phụ trách ra. Nút trông như chạy nên không ai để ý.
- **Công ty nào đã tự khai ứng dụng Zalo riêng vẫn dùng được như cũ**, và form khai tay nay tách
  rõ hai khoá bí mật mà Zalo cấp: một khoá để gửi tin, một khoá để nhận tin. Trước đây chỉ có một
  ô nên tuỳ bạn dán khoá nào mà một trong hai chiều lặng lẽ không chạy.
- **Dấu "chưa đọc" nay là của riêng bạn.** Trước đây đồng nghiệp mở một hội thoại là dấu chưa
  đọc biến mất với **tất cả mọi người** — bạn không hề mở mà vẫn mất dấu, nên tin của khách trôi
  qua mà không ai để ý. Nay mỗi người có dấu chưa đọc riêng. Các hội thoại cũ giữ nguyên trạng
  thái như trước, không tự bật đỏ lại.
- **Hai người không còn giẫm chân nhau khi cùng bấm nhận một hội thoại.** Trước đây ai bấm sau sẽ
  âm thầm giành mất việc của người bấm trước, mà **cả hai đều thấy "của tôi"** rồi cùng trả lời một
  khách — khách nhận hai câu khác nhau từ một công ty. Nay người bấm sau được báo rõ **ai đang xử
  lý** hội thoại đó.

### 📌 Lưu ý
- Nếu mạng chập chờn hoặc đường truyền bị chặn, hộp thư **tự quay về cách cũ** là thỉnh thoảng tải
  lại — chậm hơn một chút nhưng không đứng im.
- Nên mở hộp thư ở **một thẻ trình duyệt** thôi. Mở quá nhiều thẻ cùng lúc có thể làm các thao tác
  khác trong app chậm đi.

---

## Phiên bản 29/08/2026 — Quyền trên TRAV-AI khớp đúng quyền trên CRM

### 🔧 Đã khắc phục
- **Khách hàng và Thẩm định Visa nay theo đúng quyền bên CRM.** Trước đây tài khoản đại lý hoặc
  cộng tác viên — vốn chỉ được phép đặt chỗ — vẫn mở được danh sách khách hàng và cụm thẩm định
  visa trên TRAV-AI, dù bên CRM họ không có quyền đó. Nay ai không có quyền sẽ không thấy hai mục
  này trong menu, và mở thẳng đường dẫn cũng nhận thông báo không có quyền.
- **Tiền của từng dòng dịch vụ trong đơn đồng bộ lên CRM đã tính đúng.** Trước đây phần thu ghi số
  tiền *chưa gồm VAT*, nên đơn nào có thuế là số trên CRM lệch so với báo giá đã gửi khách. Nay
  khớp đúng cách CRM tự tính.

### 📌 Lưu ý
- Người quản trị cấu hình bộ **câu hỏi Visa** vẫn vào được màn đó dù không có quyền thẩm định visa —
  đây là hai việc khác nhau, cố ý không gộp.

---

## Phiên bản 26/08/2026 — Báo giá dựng xong đưa thẳng thành đơn trên CRM

### ✨ Tính năng mới
- **Đưa báo giá lên CRM ngay từ bước cuối.** Ở bước "Xuất báo giá" nay có nút **Đồng bộ lên CRM**.
  Bạn chọn đơn thuộc loại **Tour đoàn** hay **Khách lẻ**, bấm một cái là đơn hiện luôn bên CRM —
  không phải nhập lại tay. Trước đây tour dựng ở đây chỉ nằm lại trong phần tính giá, xong rồi
  không biết đưa đi đâu.
- Với **Tour đoàn**, bạn điền tên và số điện thoại khách; hệ thống tự tìm khách trong CRM theo số
  điện thoại, chưa có thì tạo mới. Với **Khách lẻ**, đơn được tạo theo số chỗ và giá mỗi khách
  đúng như bảng giá bạn vừa chốt.
- Tour đã đưa lên CRM sẽ hiện thẻ **"Đã lên CRM"** kèm mã đơn. Bấm đồng bộ lần nữa hệ thống sẽ
  nhắc thay vì tạo thêm một đơn trùng.

### 🔧 Đã khắc phục
- **Tài khoản đại lý / cộng tác viên không còn tự dựng được báo giá.** Trước đây những tài khoản
  chỉ được phép đặt chỗ vẫn vào được phần Tính giá Tour và tạo báo giá. Nay phần này chỉ mở cho
  người có quyền tạo tour trên CRM — ai không có quyền sẽ không thấy mục này trong menu, và mở
  thẳng đường dẫn cũng không vào được.
- **Nút đóng không còn che đồng hồ đếm ngược** ở màn hình nạp thêm lượt AI. Trước đây dấu × nằm
  đè lên ô đếm ngược nên không đọc được còn bao nhiêu phút để chuyển khoản.

### 📌 Lưu ý
- Với đơn **Khách lẻ**, hệ thống tự suy ra điểm đón, điểm trả từ hành trình và đoán phương tiện
  theo lịch trình — bạn nên mở đơn trên CRM xem lại hai mục này trước khi chốt.
- Đơn **Khách lẻ** không gắn kèm thông tin khách hàng (đây là loại tour bán theo chỗ). Cần lưu
  khách vào CRM thì chọn **Tour đoàn**.
- Việc đồng bộ là **bạn chủ động bấm**, không tự chạy khi gửi báo giá cho khách.

---

## Phiên bản 25/08/2026 — Chặt hơn ở phần quản trị, và vài lỗi âm thầm

### 🔧 Đã khắc phục
- **Trang quản trị: chỉ người đã đăng nhập mới xem/nạp được lượt AI.** Trước đây có một đường
  cũ cho phép xem lượt của mọi công ty và cộng lượt mà không cần đăng nhập, miễn là biết đường
  dẫn. Nút "Nạp lượt" bạn vẫn dùng không đổi gì.
- **Lưu nháp báo giá tour không còn báo lỗi.** Một số trường hợp bấm lưu nháp bị báo "không lưu
  được" dù không thiếu thông tin gì.
- **Giờ nhận thư hiển thị đúng theo múi giờ.** Trước đây giờ nhận của thư được lưu lệch, chỉ
  tình cờ hiện đúng trên máy đặt giờ Việt Nam; xem từ máy đặt múi giờ khác thì sai.

### 📌 Lưu ý
- Mật khẩu đăng nhập trang quản trị nay có thể để ở **dạng đã mã hoá** trong cấu hình. Bạn đăng
  nhập vẫn như cũ, không phải nhớ gì thêm.

---

## Phiên bản 25/08/2026 — Gợi ý trạng thái quay lại khi cấu hình bản tin

### 🔧 Đã khắc phục
- **Ô "trạng thái nào còn phải làm" nay có gợi ý sẵn trở lại.** Khi bạn mở phần cài đặt bản tin
  và chọn trạng thái cho Cơ hội bán hàng, hệ thống sẽ tự đánh dấu trước những trạng thái mà nó
  cho là còn đang chạy, bạn chỉ việc soát lại. Trước đây ô này thường trống trơn, bấm "Phân loại
  lại" bao nhiêu lần cũng không ra gì, và không có thông báo nào cho biết vì sao — nên nhiều
  người tưởng tính năng bị bỏ. Phần cài đặt cho Công việc vẫn chạy bình thường từ trước, nên rất
  dễ nghĩ là do dữ liệu của mình chứ không phải do hệ thống.
- Càng nhiều trạng thái thì càng hay gặp: công ty nào có danh sách trạng thái dài chính là công
  ty gần như không bao giờ thấy gợi ý.

---

## Phiên bản 25/08/2026 — Biết khách đã nhận và đã đọc tin chưa

### ✨ Tính năng mới
- **Dấu tích cho biết tin đã tới đâu.** Tin bạn gửi cho khách nay hiện rõ: một dấu là đã gửi đi,
  hai dấu là đã tới máy khách, hai dấu đậm là khách đã mở đọc. Trước đây mọi tin đều dừng ở một
  dấu nên không biết khách đã thấy chưa.
- Áp dụng cho **Zalo** (báo khi khách đã đọc) và **Facebook Messenger** (báo cả hai mức).
  **Telegram** không cung cấp thông tin này nên tin gửi qua Telegram chỉ hiện "đã gửi" — di chuột
  lên dấu tích sẽ thấy giải thích, đây không phải lỗi.

### 📌 Lưu ý
- Dấu tích chỉ chạy **tiến**, không lùi. Nếu nền tảng báo tin về muộn hơn thứ tự thật, hệ thống
  giữ mức cao nhất đã biết thay vì hạ xuống — nên bạn sẽ không thấy tin "đang đọc rồi lại chưa đọc".

---

## Phiên bản 25/08/2026 — Hộp thư chat: không sót tin, trả lời nhanh bằng /lệnh

### ✨ Tính năng mới
- **Mẫu trả lời nhanh.** Những câu bạn phải gõ đi gõ lại cho khách — bảng giá, lịch khởi hành,
  lời chào — nay lưu thành mẫu. Trong ô soạn tin, gõ dấu `/` rồi vài chữ đầu là danh sách mẫu
  hiện ra, bấm một cái là nội dung điền sẵn, sửa thêm rồi gửi. Lệnh gọi **không cần bỏ dấu**:
  mẫu đặt tên "giá" thì gõ `/gia` vẫn ra, không phải dừng lại bật bộ gõ tiếng Việt.
  Cả đội trực chat dùng chung một bộ mẫu, một người sửa là mọi người thấy ngay.

### 🔧 Đã khắc phục
- **Tin của khách không còn nguy cơ biến mất.** Trước đây nếu máy chủ được khởi động lại hoặc
  cập nhật đúng lúc khách vừa nhắn, tin đó có thể mất hẳn mà không ai biết — kênh đã coi như
  gửi thành công nên không gửi lại. Nay tin được ghi lại ngay khi vừa tới, rồi mới xử lý; máy
  chủ có tắt giữa chừng thì bật lên vẫn xử lý tiếp đúng tin đó.
- **Khách nhắn nhanh hai lần không còn bị bot trả lời hai lần.** Khi kênh gửi trùng cùng một
  tin, hệ thống nay nhận ra và bỏ qua bản thứ hai.
- **Ô soạn tin hết bị hai viền chồng nhau** khi bạn bấm vào để gõ.
- **Các nút trong màn hình chat nay cùng một cỡ, một kiểu.** Trước đó mỗi nút một dáng, nhìn
  lộn xộn và khó biết nút nào là hành động chính.
- **Khai kết nối kênh gọn hơn hẳn.** Trước đây cả ba kênh đổ hết ra một màn hình, mỗi kênh lại
  bọc thêm khung nên phải cuộn nhiều và rối mắt. Nay là ba thẻ chuyển qua lại, mỗi lúc chỉ hiện
  kênh bạn đang khai. Các ô nhập mã, khoá bí mật đều có **ví dụ mờ sẵn trong ô** để bạn biết
  mình dán đúng thứ chưa.
- **Ảnh và tệp bạn gửi cho khách không còn bị mất.** Khi hệ thống lưu tệp trên máy chủ của bạn
  (thay vì trên đám mây), tệp có thể bị ghi nhầm ra ngoài thư mục ứng dụng — hậu quả là mở lại
  hội thoại cũ thì ảnh hiện ô vỡ, và cập nhật phiên bản là mất luôn. Nay tệp luôn nằm đúng chỗ.
  Ảnh cũ đã bị mất trước đó thì không khôi phục được, phải gửi lại.
- **Báo lỗi khi đặt mẫu trả lời đã đọc được.** Bỏ trống lệnh gọi thì trước đây câu báo lỗi kèm
  một đoạn chữ kỹ thuật khó hiểu.

---

## Phiên bản 25/08/2026 — Nhà cung cấp từ AI không còn làm lỗi trang web

### 🔧 Đã khắc phục
- **Nhà cung cấp tạo bằng AI làm lỗi phần thẻ hướng dẫn viên bên web.** Khi bạn nhập bảng giá
  bằng AI, thông tin người liên hệ của nhà cung cấp được lưu theo một kiểu khác với lúc bạn nhập
  tay bên web. Hậu quả là mở đúng nhà cung cấp đó bên web rồi thêm/sửa/xoá thẻ hướng dẫn viên,
  xuất giấy giới thiệu, hay xem thống kê thẻ thì trang báo lỗi và không làm gì được. Nay thông
  tin người liên hệ được lưu giống hệt như khi nhập tay, nên các chức năng trên chạy bình thường.

### 📌 Lưu ý
- Bản sửa này áp dụng cho nhà cung cấp tạo **từ nay trở đi**. Những nhà cung cấp đã tạo bằng AI
  trước đó vẫn giữ kiểu lưu cũ và vẫn gây lỗi — nhờ bộ phận kỹ thuật chạy dọn một lần là xong.

---

## Phiên bản 24/08/2026 — Hộp thư chat: nhiều tài khoản, gửi ảnh, bật/tắt gọn

### ✨ Tính năng mới
- **Một công ty nối được nhiều tài khoản cho mỗi kênh.** Trước đây mỗi kênh chỉ khai được một nơi
  nhận. Nay bạn thêm bao nhiêu Trang Facebook, Zalo OA hay bot Telegram cũng được — mỗi chi nhánh
  một Trang, mỗi đội sale một bot. Tin của khách luôn được trả lời bằng đúng tài khoản mà khách đã
  nhắn tới, không lẫn sang nơi khác.
- **Khai kết nối kênh chuyển thành cửa sổ riêng.** Bấm "Kết nối kênh" là mở ra một cửa sổ gọn, khai
  xong đóng lại — danh sách hội thoại không còn bị đẩy tụt xuống mỗi lần bạn mở phần cài đặt.
- **Gửi ảnh và tệp cho khách.** Ô soạn tin có thêm nút kẹp giấy: chọn ảnh hoặc tệp, xem trước rồi
  mới bấm gửi, kèm được lời chú thích. Chọn nhầm thì gỡ ra trước khi gửi.
- **Xem được ảnh và tệp khách gửi.** Trước đây khách gửi ảnh thì bạn chỉ thấy một ô trống. Nay ảnh
  hiện ngay trong khung chat, bấm vào xem cỡ đầy đủ; tệp thì hiện tên và dung lượng để tải về; khách
  gửi vị trí thì bấm ra bản đồ.
- **Chọn được nơi lưu ảnh/tệp**: trên máy chủ của bạn, hoặc trên dịch vụ lưu trữ đám mây. Không cần
  đăng ký dịch vụ nào vẫn dùng được ngay.

### 🔧 Đã khắc phục
- **Tắt tính năng chat giờ tắt sạch.** Trước đây tắt rồi mà gõ thẳng địa chỉ trang vẫn vào được, và
  vài chức năng bên trong vẫn đáp lại thay vì báo đã tắt. Nay tắt là menu ẩn, trang báo rõ "chưa mở",
  và mọi chức năng của hộp thư chat đều ngừng hẳn — trong khi Trợ lý số liệu vẫn chạy bình thường.
- **Chữ trên bong bóng tin nhắn của bạn đã dễ đọc hơn.** Nền cam trước đây quá sáng nên chữ trắng
  nhoè, nhìn cả ngày thì mỏi mắt.
- **Giờ trong tin nhắn không còn lặp lại ngày.** Mỗi ngày đã có một vạch ngăn ghi "Hôm nay"/"Hôm qua",
  nên trong từng tin chỉ hiện giờ phút.
- **Lý do không gửi được chỉ hiện một lần.** Trước đây khi hết hạn trả lời khách, câu giải thích hiện
  ở hai chỗ trông như hai lỗi khác nhau.
- **Tiêu đề trang không còn bị thanh công cụ che.**

### 📌 Lưu ý
- Ảnh và tệp gửi qua chat được các nền tảng (Zalo, Facebook, Telegram) tự tải về từ đường dẫn công
  khai. Vì vậy **đừng gửi giấy tờ nhạy cảm** qua đường này.

## Phiên bản 21/08/2026 — Hộp thư chat

### ✨ Tính năng mới
- **Khách nhắn ở đâu cũng về một chỗ.** Có thêm mục **"Hộp thư chat"**: tin khách nhắn tới
  **Zalo OA, Facebook Messenger hoặc Telegram** đều chảy về cùng một hộp thư, trợ lý trả lời trước,
  bạn đọc và tiếp quản khi cần. Bấm **"Kết nối kênh"** để lấy địa chỉ nhận tin rồi dán vào trang
  quản trị của từng kênh. Mỗi hội thoại giao được cho một nhân viên, đóng lại khi xong, và tạm dừng trợ lý nếu
  muốn tự trả lời.

  Vài điểm đáng biết:
  - **Trợ lý tự im khi bạn vào cuộc.** Bạn gửi một tin là trợ lý ngừng nói trong 30 phút, để không
    có chuyện khách nhận hai câu trả lời khác nhau. Kể cả khi bạn trả lời từ chính ứng dụng Zalo.
  - **Ba màu cho ba bên** — khách, trợ lý, và nhân viên — nên nhìn là biết câu nào do máy trả lời.
  - **Mỗi kênh một hạn trả lời khác nhau** — Zalo 48 giờ, Messenger 24 giờ kể từ tin cuối của
    khách; Telegram thì không giới hạn. Quá hạn thì ô soạn tự khoá kèm lời giải thích, thay vì để
    bạn gõ xong mới báo không gửi được.
  - **Trợ lý không bịa giá.** Chưa nối dữ liệu tour nên gặp câu hỏi về giá hay lịch khởi hành, nó
    hỏi thêm thông tin và hẹn báo lại — không tự nghĩ ra con số.

### 📌 Lưu ý
- Tính năng đang **tắt mặc định**, cần bật cho từng công ty.
- Để khách nhắn được vào đây, công ty phải khai địa chỉ nhận tin trong trang quản trị Zalo OA.
- Instagram, WhatsApp và chat trên web làm sau.

---

## Phiên bản 20/08/2026 — Cảnh báo tới đúng người

### ✨ Tính năng mới
- **Nghe bản tin ngay trong TRAVAI.** Trước đây muốn nghe bản tin sáng bạn phải vào Bảng tin —
  tức là phải ngồi trước màn hình mới bấm được, trong khi bản tin lại đúng là thứ hợp để nghe
  lúc đang lái xe hay vừa ngủ dậy. Nay trên trang trợ lý giọng nói có nút **"Bản tin"**: mở ra
  là thấy danh sách bản tin gần đây (của bạn và của công ty), chọn cái nào bấm **Nghe** cái đó,
  bấm lần nữa để dừng.

- **Trang hướng dẫn cho Nhà cung cấp.** Phần nhập bảng giá nhà cung cấp bằng AI trước đây nằm lẫn
  trong bài *Tính giá Tour*, nên mở mục lục Hướng dẫn không thấy dòng nào tên nó — nhiều người
  tưởng chưa có hướng dẫn. Nay có bài riêng **"Nhà cung cấp & Import giá"**, kèm ảnh minh hoạ đầy
  đủ cho từng bước: tra cứu trong danh sách, xem nhanh bảng giá đã lưu, tải file lên, sửa chỗ AI
  bóc chưa đúng, và lưu vào hệ thống.

### 🔧 Đã khắc phục
- **Thư nhắc thu tiền gửi tour của người khác cho bạn.** Trên Bảng tin, cảnh báo "tour sắp đi mà
  khách chưa trả đủ" vốn chỉ hiện với người phụ trách tour đó. Nhưng bản gửi qua email lại gộp
  *tất cả* tour vào một thư rồi gửi cho *mọi* người đã bật nhận email — kèm tên khách và số tiền
  còn thiếu. Nay **mỗi người nhận một thư riêng, chỉ chứa tour của mình**. Ai chưa khai email thì
  cảnh báo vẫn nằm trên Bảng tin, và phần tóm tắt lần chạy nói rõ còn bao nhiêu người như vậy để
  bạn nhắc họ khai. Muốn một bản đầy đủ cho kế toán hay quản lý thì gõ địa chỉ vào ô
  *"Gửi thêm tới"* — chỗ đó vẫn nhận trọn danh sách như cũ.

- **Nhân viên đọc được số liệu của cả công ty.** Những thẻ không gắn với ai cụ thể — điển hình là
  *"doanh thu tuần vừa rồi giảm bao nhiêu phần trăm"* — trước đây hiện trên Bảng tin của **mọi**
  tài khoản trong công ty. Nay chỉ tài khoản có quyền **Cấu hình hệ thống** mới thấy, giống như
  phần cài đặt cấp công ty ở trang Tự động hoá. Thẻ có người phụ trách thì không đổi gì: vẫn chỉ
  người đó thấy.

- **Trang Hướng dẫn hiện chữ lạ chèn giữa câu.** Nhiều đoạn trong tài liệu bị chèn ký tự
  `<br>` ngay giữa dòng, đọc rất khó chịu. Lỗi có ở cả 9 bài, nay đã sạch. Phần khung ghi chú có
  gạch đầu dòng cũng được trình bày thành danh sách cho dễ đọc, thay vì dính liền vào câu trên.

### 📌 Lưu ý
- Nếu công ty bạn đang bật *"Gửi thêm qua email"* cho tác vụ **Canh thanh toán**, hãy nhắc nhân
  viên bán tour vào **Tự động hoá → Nơi nhận của tôi** khai email. Chưa khai thì họ sẽ không nhận
  được thư — trước đây thư đi vòng qua người khác nên chuyện này bị che mất.

---

## Phiên bản 20/08/2026 — Mở CRM báo đúng lỗi

### 🔧 Đã khắc phục
- **Bấm "Danh sách Khách hàng CRM" hiện một câu lỗi không ai hiểu.** Câu hiện ra là
  *"Không mở được CRM: Unexpected token '<'…"* — nghe như lỗi của TRAV-AI, nhưng thật ra bên CRM mới
  là nơi trục trặc, còn lời giải thích của nó bị chặn lại giữa đường nên không tới được màn hình.
  Nay bạn đọc được **đúng nguyên nhân** ngay trên thông báo, thay vì một câu lỗi kỹ thuật vô nghĩa.
  Áp dụng cho mọi nút mở sang CRM: danh sách khách hàng, danh sách cơ hội, và mở một cơ hội cụ thể.

### 📌 Lưu ý
- Bản này làm lỗi **hiện ra đúng**. Nếu bấm nút mà vẫn chưa mở được CRM, thông báo giờ sẽ nói rõ
  vướng ở đâu — gửi nguyên câu đó cho bộ phận kỹ thuật là đủ để xử lý.

---

## Phiên bản 19/08/2026 — Bản tin sáng gửi đúng nội dung

### 🔧 Đã khắc phục
- **Bản tin sáng gửi đi phần AI đang nghĩ, không phải bản tin.** Thư nhận được là một đoạn AI tự nhủ
  — *"Chúng ta cần trả lời câu hỏi…"*, *"Yêu cầu: Chọn tối đa 7 việc…"* — rồi đứt ngang giữa câu.
  Nguyên nhân: hạn mức chữ cho AI quá chật, nó nghĩ chưa xong đã hết chỗ nên chẳng viết được câu nào,
  và phần nghĩ dở bị đem đi gửi. Nay hạn mức đã nới rộng, và **nếu AI vẫn chỉ kịp nghĩ thì hệ thống
  tự chuyển sang bản tin dạng bảng số** thay vì gửi chữ vô nghĩa. Áp dụng cho cả bản tin nhân viên
  bán hàng lẫn bản tin điều hành.

### 📌 Lưu ý
- Trang theo dõi hàng đợi gửi (dành cho quản trị) nay hiện thêm cột **Kênh** và **người nhận đúng
  theo kênh**. Trước đây tin Telegram/Zalo luôn hiện "— chưa có người nhận" vì trang chỉ biết đọc
  địa chỉ email — tức đúng những dòng gửi hỏng lại là những dòng không tra được đã gửi cho ai.

---

## Phiên bản 18/08/2026 (bản 5) — Trang Hướng dẫn: đủ ảnh, mở được mọi bài

### ✨ Tính năng mới
- **Bài hướng dẫn "Trợ lý số liệu" nay có ảnh minh hoạ.** Trước đây bài này **không có một ảnh nào**
  — đọc toàn chữ, khó hình dung nút nào ở đâu. Nay đủ 9 ảnh cho cả 8 bước: màn đăng nhập, giao diện
  2 cột, danh sách gợi ý câu hỏi, kết quả số liệu, nút đổi kiểu biểu đồ, chế độ so sánh 2 kỳ, ghi âm
  bằng giọng nói, và bảng "Cách vận hành".
- **Bổ sung ảnh cho các bước còn thiếu** ở *Chấm điểm khách hàng*, *AI phân tích Cơ hội* và *Hộp thư
  AI* — đều là những bước đang chạy dở (thanh tiến trình chấm hàng loạt, đồng bộ hộp thư, hộp xác
  nhận trước khi gửi thư cho khách), tức đúng lúc người dùng hay phân vân "thế này là đúng chưa".

### 🔧 Đã khắc phục
- **Bài "Nhắc chăm lại khách ngủ quên" không mở được.** Bài đã viết xong nhưng chưa được khai vào
  danh mục, nên không có trong cột bên trái và bấm link từ bài *Tự động hóa* sang cũng chỉ quay về
  trang mục lục. Nay bài đã nằm trong danh mục và mở bình thường.
- **Bấm link dẫn sang hướng dẫn khác thì bị quăng về trang mục lục.** Mọi liên kết giữa các bài đều
  hỏng theo cùng một kiểu. Nay bấm là sang đúng bài, ngay trong trang Hướng dẫn.
- **Hướng dẫn TRAVAI chỉ đường tới những nút không còn tồn tại.** Bài bảo bạn "chọn giọng đọc và
  bấm Nghe thử" — hai nút đó đã bỏ từ khi giọng đọc chuyển sang chạy ở máy chủ, nên ai làm theo
  cũng không tìm thấy. Bài cũng nói chế độ "Luôn nghe" **chỉ dùng được trên máy tính** trong khi
  điện thoại đã dùng được, và nói cần trình duyệt Edge mới có giọng tiếng Việt — nay không còn phụ
  thuộc trình duyệt nào. Đã sửa lại toàn bộ theo đúng màn hình hiện tại.
- **Trang hướng dẫn hiện lẫn ghi chú nội bộ.** Dưới nhiều ảnh có dòng *"📸 Cần chụp: …"* — lời dặn
  cho người đi chụp màn hình, không phải nội dung để bạn đọc. Có bài hiện tới 12 dòng như vậy. Nay
  chỗ nào đã có ảnh thì dòng đó tự ẩn; chỗ nào ảnh chưa chụp mới giữ lại làm chỗ trống.

---

## Phiên bản 18/08/2026 (bản 4) — Đọc được nguyên văn kết quả mỗi lần chạy

### 🔧 Đã khắc phục
- **Bảng "20 lần gần nhất" cắt cụt mất phần đáng đọc nhất.** Mỗi dòng chỉ hiện được một hàng chữ,
  phần còn lại thay bằng dấu ba chấm — mà đúng những thứ bạn cần lại nằm ở **cuối câu**: bao nhiêu
  khách bị bỏ vì vừa nhắc rồi, bao nhiêu tour bỏ qua vì chưa gán người phụ trách, và tỉ lệ khách
  được gọi lại sau khi nhắc. Muốn đọc phải rê chuột vào chờ dòng chú thích hiện ra, mà gần như
  không ai biết để rê. Nay tóm tắt tự xuống dòng, đọc thẳng trong bảng.
- **Trên điện thoại thì còn khó đọc hơn nữa.** Hai cột phụ (chạy tay hay theo lịch, mất mấy giây)
  chiếm gần hết bề ngang, chừa cho phần tóm tắt vài chữ mỗi hàng. Nay xem trên điện thoại sẽ ẩn hai
  cột đó đi và hiện trọn nội dung — vì trên màn cảm ứng không có cách nào rê chuột để đọc phần
  bị giấu.

---

## Phiên bản 18/08/2026 (bản 3) — Nhắc chăm khách: hết nhắc trùng, và đo được là có ai gọi không

### ✨ Tính năng mới
- **📞 Biết được lời nhắc có ai làm theo không.** Lịch sử chạy của tác vụ *Nhắc chăm lại khách ngủ
  quên* nay có thêm dòng: *"Trong 26 khách đã nhắc 30 ngày qua, 6 người đã được liên hệ sau đó
  (23%)"*. Đây là con số cho bạn biết tính năng có đáng bật hay không — trước đây không có cách nào
  trả lời.
- **⏸️ Nhắc rồi thì thôi, không nhắc lại mỗi sáng.** Hai ô cấu hình mới: *nhắc lại sau bao nhiêu
  ngày* (mặc định 7) và *mỗi khách nhắc tối đa mấy lần* (mặc định 3). Bộ đếm **tự về 0 khi khách
  được chăm sóc thật**, nên khách đã gọi rồi mà sau này ngủ quên lại vẫn được nhắc tiếp.

- **📤 Nhắc chăm khách gửi được ra ngoài Bảng tin.** Bật *"Gửi thêm tới kênh riêng của nhân viên"*
  thì danh sách gọi điện đi thẳng tới email/Telegram/Zalo mà chính nhân viên đó đã khai — khỏi phải
  nhớ mở phần mềm. Ai chưa khai vẫn nhận trong Bảng tin như thường.
- **🙋 Khách chưa có ai phụ trách cũng có chỗ báo.** Khai email/Telegram/Zalo ở ô *"Khách chưa có
  người phụ trách"* thì nhóm này được gửi riêng cho người bạn chỉ định — để họ **gán người phụ
  trách**, chứ không phải gọi hộ một lần rồi đâu lại vào đấy. **Không khai thì bỏ qua như hiện
  nay**, chỉ đếm trong lịch sử chạy.

### 🔧 Đã khắc phục
- **Cùng một khách bị nhắc lại mỗi sáng cho tới khi có người gọi.** Danh sách phình to dần, vài tuần
  là không ai buồn mở nữa — đúng lúc nó bắt đầu có khách thật sự cần gọi.
- **Tác vụ chỉ nhìn 200 khách mới nhất.** Trong khi công ty có hàng chục nghìn khách, và nhóm dễ ngủ
  quên lại là khách *cũ*. Nay hệ thống nhờ phần mềm lọc sẵn đúng nhóm "lâu chưa chăm sóc" rồi mới
  lấy về — phủ hết, mà không chậm hơn.
- **Danh sách đứng im sau vài ngày.** Khi 20 khách chi nhiều nhất đều đã được nhắc, tác vụ báo
  "không có ai mới" và không bao giờ chuyển sang khách tiếp theo. Nay lọc trước rồi mới cắt, kèm ghi
  rõ *"còn N khách để lượt sau"*.
- **Dòng tóm tắt lần chạy trộn hai mốc số liệu** nên đọc ra con số sai. Nay mọi số trong câu đều quy
  về được: *"131 tới hạn → bỏ 20 đã nhắc → lấy 20 → 6 thẻ cho 6 nhân viên"*.

---

## Phiên bản 18/08/2026 (bản 2) — Cảnh báo gửi đúng người, không còn "ai cũng thấy"

### ✨ Tính năng mới
- **🎯 Cảnh báo giờ tới đúng người phụ trách.** Trước đây *Canh thanh toán*, *Sẵn sàng khởi hành* và
  *Nhắc chăm khách* đều đổ chung vào Bảng tin cho **cả công ty** — ai cũng thấy nghĩa là ai cũng
  nghĩ người khác lo. Nay mỗi thẻ ghi đích danh người đang phụ trách tour hoặc khách đó, chỉ người
  ấy thấy.
- **📋 Nhắc chăm khách chia theo từng nhân viên.** Trước là một danh sách chung dài dằng dặc; nay
  mỗi người một thẻ, chỉ chứa khách của mình — mở ra là biết hôm nay phải gọi ai.
- **📨 Cảnh báo doanh thu bất thường gửi được ra ngoài.** Thêm ô khai người nhận qua **email,
  Telegram, Zalo** — nhiều người thì cách nhau bằng dấu phẩy hoặc xuống dòng. Để trống thì cảnh báo
  vẫn vào Bảng tin như cũ. Đây là số liệu tài chính cả công ty nên cố ý bắt khai đích danh, không
  tự gửi cho mọi người.

### 🔧 Đã khắc phục
- **Cảnh báo ghi "Phụ trách: ?" dù hệ thống biết là ai.** Với một số loại tour, tên người phụ trách
  không được lấy ra nên thẻ hiện dấu hỏi, người đọc tưởng tour chưa giao cho ai. Nay hiện đúng tên.

### 📌 Lưu ý
- **Tour ghép (GIT) phần lớn không có người phụ trách riêng** — một chuyến nhiều người cùng bán.
  Những tour đó nay **được bỏ qua** thay vì báo cho cả công ty, và số bị bỏ qua được ghi rõ trong
  lịch sử chạy của tác vụ để bạn biết. Nếu muốn theo dõi nhóm tour này, hãy gán người phụ trách cho
  tour trong phần mềm.
- Chạy lại một tác vụ trong cùng ngày sẽ báo **"đã nhắc hôm nay"** và không tạo thẻ mới — đó là
  chống trùng, không phải lỗi.

---

## Phiên bản 18/08/2026 — Trang Tự động hoá gọn lại, phần khai Zalo dễ hiểu hơn

### ✨ Tính năng mới
- **📥 "Nơi nhận của tôi" và "Zalo OA của công ty" nay gấp gọn lại.** Hai khối này chỉ khai một lần
  rồi gần như không đụng nữa, nhưng trước đây luôn mở toang ở đầu trang — mỗi lần vào bạn phải cuộn
  qua cả chục ô đã điền xong từ lâu. Nay chúng nằm gọn một dòng, bấm vào mới mở ra.
- **👀 Đóng lại vẫn biết mình đã khai xong chưa.** Ngay trên dòng tiêu đề có một dấu nhỏ nói rõ tình
  trạng: đang nhận qua đâu, hay *"Thiếu nơi nhận: Email"*, hay *"Chưa khai — kênh Zalo chưa gửi
  được"*. Bật một kênh mà bỏ trống địa chỉ là lỗi trước giờ không hề báo — sáng hôm sau không thấy
  bản tin tới thì mới biết. Nay nhìn một cái là thấy.

### 🔧 Đã khắc phục
- **Không còn phải chọn "dùng OA nào".** Ô chọn giữa OA riêng và OA của nhà cung cấp gây phân vân
  không cần thiết: hai kiểu đều khai đúng bốn thông tin như nhau, chỉ khác chỗ lấy giá trị ở đâu.
  Nay bỏ hẳn ô chọn, chỉ còn bốn ô nhập.
- **"Refresh token lần đầu" không ai hiểu là gì.** Nay ô đó ghi đúng tên Zalo in trên màn hình của
  họ — *Refresh Token* — kèm hướng dẫn bốn bước "lấy ở đâu", và một dòng giải thích vì sao hệ thống
  cần chuỗi này chứ không phải chuỗi còn lại, cùng việc bạn chỉ phải dán đúng một lần.
- **Mở phần khai Zalo ra là thấy ngay dòng báo lỗi đỏ** dù bạn chưa làm gì sai. Nay chỉ báo khi bạn
  đã điền dở, còn ô trống thì không bị coi là lỗi.
- **Trên điện thoại, các ô nhập phình cao gấp mấy lần bình thường** và những dòng ghi chú bị xé thành
  các cột chữ chồng lên nhau, đọc không ra nghĩa. Nay hiển thị đúng.

---

## Phiên bản 17/08/2026 (bản 2) — Trang giới thiệu để Google và Zalo đọc được

### ✨ Tính năng mới
- **🔍 Trang giới thiệu giờ tìm thấy được trên Google.** Trước đây nội dung trang chỉ hiện ra sau khi
  trình duyệt chạy xong, nên máy tìm kiếm nhìn vào thấy trang trắng. Nay chữ được gửi kèm ngay từ
  đầu: tiêu đề, giới thiệu, tên 9 tính năng, ba bước bắt đầu.
- **🔗 Dán link ra Zalo, Facebook, LinkedIn giờ hiện ảnh và tiêu đề.** Trước đây chia sẻ link ra chỉ
  được một dòng trống, vì các nền tảng đó không chạy được trang. Nay có tiêu đề, mô tả và ảnh xem trước.
- **📄 Tiêu đề riêng cho từng trang.** Trước đây mọi trang đều mang một tiêu đề tiếng Anh chung. Nay
  mỗi trang một tiêu đề tiếng Việt đúng nội dung — nhìn tab trình duyệt là biết đang mở gì.

### 🔧 Đã khắc phục
- **Màn hình làm việc nội bộ có thể lọt vào kết quả tìm kiếm.** Hộp thư, Tự động hoá, Trợ lý… đều
  đang mở cho máy tìm kiếm thu thập. Nay chúng được đánh dấu không đưa vào kết quả — người ngoài tìm
  Google sẽ ra trang giới thiệu, không phải một màn hình đăng nhập.
- **Địa chỉ không tồn tại vẫn trả về như trang bình thường.** Gõ một đường dẫn sai thì hệ thống báo
  "vẫn ổn", nên máy tìm kiếm lưu lại cả những địa chỉ rác. Nay báo đúng là không tìm thấy.
- **Hai địa chỉ khác nhau cùng dẫn tới trang giới thiệu** khiến điểm đánh giá bị chia đôi. Nay đã
  khai rõ đâu là địa chỉ chính.

### 📌 Lưu ý
- Sau khi lên bản này, nên khai địa chỉ trang trong Google Search Console và gửi sơ đồ trang
  (`/sitemap.xml`) để Google đọc lại sớm hơn.

---

## Phiên bản 17/08/2026 — Khai nơi nhận một lần, và tin Zalo mang tên công ty bạn

### ✨ Tính năng mới
- **📬 "Nơi nhận của tôi" — khai một lần, dùng cho tất cả.** Email, Telegram và số Zalo của bạn nay
  nằm ở một khối riêng ngay đầu mục *Theo người dùng* trong *Tự động hoá*. Trước đây chúng nằm lẫn
  trong thẻ bản tin sáng, nên mỗi khi có thêm loại thông báo mới là bạn lại phải khai địa chỉ thêm
  một lần nữa. Nay khai một lần, mọi thông báo đều dùng — bản tin sáng, cảnh báo, và những thứ ra sau.
- **💬 Tin Zalo gửi bằng tài khoản OA của chính công ty bạn.** Trước đây tin nhắn Zalo đi qua tài
  khoản chung của bên cung cấp dịch vụ, nghĩa là khách của bạn nhận tin mang tên một công ty khác.
  Nay công ty tự khai OA riêng trong *Tự động hoá → Theo tổ chức*, ngay dưới tài khoản tự động.
  Mỗi loại thông báo khai một mẫu tin riêng, vì Zalo duyệt mẫu theo nội dung. Chưa khai xong thì
  Zalo không gửi và nói rõ còn thiếu gì — hệ thống **không** tự gửi thay bằng tài khoản của bên khác.
- **📧 Cảnh báo thu tiền gửi được qua email.** Bật trong thẻ *Canh thanh toán trước khởi hành*: mỗi
  lần quét gửi **một thư gộp** mọi tour còn nợ tới những người đã khai email ở "Nơi nhận của tôi",
  chứ không phải mỗi tour một thư. Cần thêm hộp thư chung của kế toán thì điền riêng.
- **🔁 Giới hạn số lần nhắc.** Cũng trong thẻ đó: mỗi tour nhắc nhiều nhất một lần mỗi ngày, và dừng
  hẳn sau số lần bạn đặt (mặc định 3). Trước đây tour còn nợ bị nhắc lại **mỗi ngày cho tới lúc khởi
  hành** — nới cửa sổ lên 30 ngày là 30 lần cho cùng một tour.
- **⚙️ Chọn được loại tour cần quét, số ngày và mức nợ đáng nhắc.** Thẻ *Canh thanh toán* trước đây
  không có tuỳ chọn nào, mọi thứ cố định sẵn.

### 🔧 Đã khắc phục
- **Hai tác vụ về tour chỉ nhìn thấy một loại tour.** *Kiểm tra sẵn sàng khởi hành* và *Canh thanh
  toán* thực ra chỉ đọc được tour lẻ (FIT). Hậu quả: phần nhắc hồ sơ visa **chưa từng chạy lần nào**,
  phần canh chỗ ngồi không thấy tour ghép nào, và nợ của tour ghép không ai canh. Tệ nhất là nó
  **trông vẫn bình thường** — vẫn báo "đã quét N tour". Nay bạn tự chọn loại tour cần quét (mặc định
  tour lẻ + tour ghép), và nếu bật kiểm visa mà chưa chọn loại phù hợp thì hệ thống nói thẳng là
  phần đó không chạy.
- **Ô "loại tour cần visa" bắt gõ mã số khó hiểu.** Trước đây ô này yêu cầu nhập con số như `102` mà
  không ai ngoài người viết phần mềm biết nghĩa. Nay là danh sách chọn có tên thật, kèm giải thích
  rõ đây là "loại đơn nào được coi là hồ sơ visa" chứ không phải "tour nào đi nước ngoài".
- **"Còn nợ" nay tính đúng như bộ lọc trên màn hình tìm kiếm tour.** Trước đây tác vụ tự lấy doanh
  thu trừ đã thu, có thể khác con số bạn thấy khi bấm lọc *Chưa thu hết*. Nay dùng chính bộ lọc đó,
  nên cảnh báo và màn hình luôn nói cùng một con số.
- **Số tiền trên bảng tin hiện không thống nhất.** Hai thẻ cạnh nhau có thể hiện `7.350.000đ` và
  `7,350,000đ`, tuỳ máy chủ nào chạy. Nay thống nhất theo cách viết Việt Nam.
- **Sửa email trong bản tin có thể vô tình tắt đăng ký của bạn.** Nay chỗ khai địa chỉ tách riêng nên
  không còn đụng tới loại bản tin và giờ nhận.

### 📌 Lưu ý
- Cụm bản tin và cảnh báo vẫn nằm sau công tắc bật/tắt riêng, mặc định **chưa mở**. Chưa thấy trên
  máy bạn thì không phải hỏng.
- Muốn dùng Zalo, công ty cần chuẩn bị: OA riêng, mã ứng dụng, khoá bí mật, **mã làm mới lần đầu**
  (lấy khi cấp quyền cho ứng dụng trên trang quản lý OA), và mẫu tin đã được Zalo duyệt cho từng
  loại thông báo.

---

## Phiên bản 15/08/2026 — Ghi chú khách hàng hiện đúng tiếng Việt

### ✨ Tính năng mới
- **📉 Tự canh doanh thu bất thường.** Bật **Canh doanh thu bất thường** trong *Tự động hoá*: mỗi lần
  chạy, hệ thống so doanh thu tuần vừa rồi với mức thường của mấy tuần trước. Lệch quá ngưỡng bạn đặt
  thì báo vào **Bảng tin** — *"tuần vừa rồi giảm 42% so với mức thường 820 triệu/tuần của 4 tuần trước"*.
  Bạn tự chọn lấy mấy tuần làm mức thường và lệch bao nhiêu phần trăm thì báo, vì ngành tour lên xuống
  theo mùa — đặt thấp quá thì tuần nào cũng có cảnh báo, mà cảnh báo tuần nào cũng có thì không còn là
  cảnh báo. Tăng vọt cũng được báo (ở mức thông tin, không tô đỏ) và tắt riêng được nếu bạn chỉ muốn
  nghe tin xấu. **Không tốn lượt AI.**
- **📞 Nhắc gọi lại khách cũ đã lâu không ai liên hệ.** Bật **Nhắc chăm lại khách ngủ quên**: hệ thống
  tìm những khách đã từng mua nhưng lâu rồi không ai chăm, gom thành **một** danh sách trong Bảng tin —
  kèm hạng khách, số tiền họ đã chi, số ngày im lặng và **số điện thoại để gọi ngay**. Khách chi nhiều
  xếp lên trước, vì người gọi chỉ đọc mấy dòng đầu.
  Bạn đặt bao lâu thì coi là "ngủ quên", chỉ nhắc hạng nào, và mỗi lần tối đa mấy khách.
  **Hệ thống KHÔNG gửi gì cho khách hàng** — chỉ nhắc bạn, còn gọi ai và nói gì là bạn quyết.
  **Không tốn lượt AI.**
- **📈 Bản tin điều hành nói luôn "đà này có kịp kế hoạch không".** Khai chỉ tiêu doanh thu tháng
  trong phần cài đặt của *Bản tin điều hành*, mỗi sáng bạn sẽ thấy thêm một dòng: theo tốc độ bán từ
  đầu tháng tới nay thì cả tháng ước đạt bao nhiêu, bằng bao nhiêu phần trăm kế hoạch, và một câu
  nhận định — *vượt kế hoạch* / *hụt nhẹ, còn kịp bù* / *khó đạt*.
  Số thực đạt và chỉ tiêu luôn in kèm để bạn tự đối chiếu.
  **Bốn ngày đầu tháng hệ thống chỉ báo số thực đạt chứ không ước** — sớm quá thì một hợp đồng lớn
  cũng đủ làm con số sai lệch nhiều lần, mà đây là bản tin gửi giám đốc.
  Chưa khai chỉ tiêu thì bản tin giữ nguyên như cũ, không hiện gì thêm.
- **🎟️ Biết tour nào sắp đầy để đẩy bán nốt.** *Kiểm tra sẵn sàng khởi hành* trước đây chỉ báo cái
  còn thiếu. Nay tour ghép gần kín chỗ cũng được nhắc — *"đã kín 17/20 chỗ, còn 3 chỗ"* — để bạn dồn
  sức bán nốt vài chỗ cuối thay vì để trống. Đây là tin vui nên thẻ hiện ở mức thông tin, không tô đỏ
  như cảnh báo. Tour đã đầy hẳn thì không nhắc, vì chẳng còn gì để bán.
- **📅 Chuyện chỗ ngồi được soát sớm hơn hẳn.** Phần tiền và hồ sơ visa vẫn nhắc ở mốc 7 / 3 / 1 ngày
  trước khi đi. Riêng chuyện chỗ ngồi nay soát từ **3 tuần trước** (21 / 14 / 7 ngày) — vì bán nốt
  chỗ cuối hay quyết định dồn chuyến mà tới sát ngày mới biết thì đã hết đường xoay. Bạn tự đổi được
  các mốc này trong phần cài đặt của tác vụ.

### 🔧 Đã khắc phục
- **📝 Ghi chú chăm sóc không còn hiện thành chữ lạ.** Ghi chú bạn gõ trong CRM có dấu tiếng Việt —
  ví dụ *"không có nhu cầu"* — khi hiện lại trong TRAV-AI bị biến thành `khong c&oacute; nhu cầu`,
  đọc không ra. Nay hiện đúng như lúc bạn gõ.
  Chỗ nào cũng được sửa: **thẻ chuẩn bị gặp khách**, **bản chấm hạng khách hàng** và **chấm điểm cơ
  hội bán hàng**. Đáng nói hơn phần nhìn: trước đây trợ lý cũng phải đọc bản chữ méo đó, nên có lúc
  hiểu sai ý ghi chú và khuyên lệch — nay nó đọc đúng thứ bạn viết.

- **👥 Hết báo nhầm "chưa đủ khách" cho tour đã đủ.** Khi đếm khách của một tour, hệ thống bỏ sót
  những chỗ đang **giữ**. Tour đã kín 7 trên 20 chỗ bị tính thành 6, nên công ty đặt mức tối thiểu 7
  vẫn nhận cảnh báo "chưa đủ khách" — trong khi tour đã đủ. Nay chỗ đang giữ được tính là đã chiếm,
  và thẻ nói rõ *"7/20 chỗ (6 đã đặt + 1 giữ chỗ)"* để bạn biết phần nào còn có thể rơi.

- **🔊 Nghe bản tin dài không còn bị cụt giữa chừng mà không biết.** Nút **Nghe** đọc được một độ dài
  nhất định. Trước đây bản tin vượt quá thì tiếng nói dừng giữa từ, không báo gì — bạn nghe xong tưởng
  bản tin chỉ có thế. Nay chỗ dừng rơi vào cuối câu, và có dòng nhắc *"bản tin dài, chỉ đọc được phần
  đầu"* để bạn biết phần còn lại cần đọc bằng mắt. Bản tin dài bình thường vẫn đọc trọn như cũ.

### 📌 Lưu ý
- Vì nội dung ghi chú nay khác trước, những khách đã chấm hạng sẽ được **chấm lại một lượt** cho khớp
  với chữ đã sửa — mỗi công ty khoảng một, hai trăm khách, xong là thôi. Bạn không cần làm gì cả.

- **Hai tính năng mới mở dần theo từng công ty.** *Kiểm tra sẵn sàng khởi hành* và *Hỏi trợ lý trước
  khi đi gặp khách* (giới thiệu ở bản 14/08) được bật riêng cho từng công ty, không mở đại trà ngay.
  Nên nếu bạn vào *Tự động hoá* mà chưa thấy thẻ **Kiểm tra sẵn sàng khởi hành**, hoặc hỏi trợ lý
  *"chuẩn bị giúp tôi gặp khách A"* mà nó trả lời như tra cứu khách thường — **không phải hỏng**, chỉ
  là công ty bạn chưa được mở. Nhắn cho bên hỗ trợ là bật được ngay, không mất dữ liệu gì.

---

## Phiên bản 14/08/2026 — Nhắc trước ngày đi và chuẩn bị trước khi gặp khách

### ✨ Tính năng mới
- **🛫 Nhắc kiểm tra tour trước ngày khởi hành.** Bật **Kiểm tra sẵn sàng khởi hành** trong *Tự động hoá*,
  hệ thống sẽ soát các tour sắp đi và báo vào **Bảng tin** những tour còn thiếu điều kiện: chưa thu đủ
  tiền, chưa đủ khách tối thiểu, hoặc là tour cần visa nên nhớ soát lại hồ sơ. Mỗi tour chỉ nhắc **ba
  lần** — còn 7 ngày (còn kịp xoay), còn 3 ngày (cảnh báo) và ngày cuối — thay vì nhắc lại mỗi sáng cho
  tới lúc bạn không buồn đọc nữa. Tour nào đủ điều kiện thì im lặng, không làm phiền.
  Bạn tự chọn mốc nhắc, mục nào cần soát, và mức khách tối thiểu của công ty mình.
- **🤝 Hỏi trợ lý trước khi đi gặp khách.** Nói với trợ lý *"chiều nay tôi gặp khách A, chuẩn bị giúp
  tôi"* — trợ lý gom lại khách đó là ai, đã đi những tour nào, từng phàn nàn gì, thư gần nhất đã được
  trả lời chưa, rồi gợi ý **nên nói gì** và **cần tránh gì** trong một phút. Bảng bên phải hiện đúng
  những dữ liệu đã dùng, để bạn tra lại con số nào lấy từ đâu.
  Chỉ chạy khi bạn hỏi, nên không tốn lượt cho những cuộc gặp bạn không cần chuẩn bị.

### 🔧 Đã khắc phục
- **📬 Thư giống hệt nhau không còn bị xếp vào các nhóm khác nhau.** Trước đây cùng một loại thông báo
  gửi đi gửi lại có lần bị coi là *Spam*, có lần *Khác*, có lần *Xác nhận* — mở Hộp thư AI ra thấy lộn
  xộn không hiểu vì sao. Nay hệ thống được chỉ rõ từng nhóm nghĩa là gì và xử lý thế nào khi phân vân,
  nên cùng một thư sẽ luôn vào cùng một nhóm.
- **📥 Thông báo của hệ thống không còn bị coi là spam.** Thư nội bộ, biên nhận, cảnh báo bảo mật — kể
  cả **bản tin sáng của chính TRAV-AI** — từng bị xếp vào *Spam* và nằm im ở đó. Nay chúng vào *Khác*
  để bạn vẫn nhìn thấy. Ngược lại, thư quảng cáo vẫn nằm đúng chỗ trong *Spam*.
- **🔁 Sửa được nhóm của một email đã phân loại sai.** Trước đây mỗi email chỉ được phân loại đúng một
  lần lúc tải về, xếp nhầm là chịu. Nay mở email lên, bấm **↻ Phân loại lại** ngay cạnh tên nhóm.
- **📨 Email chuyển tiếp không còn mở ra trắng trơn.** Khi ai đó chuyển tiếp thư cho bạn theo kiểu
  *đính kèm nguyên thư gốc* (Outlook và nhiều phần mềm công ty làm vậy), Hộp thư AI chỉ hiện phần vỏ —
  thường là trống — nên nhìn như email lỗi. Nay nội dung thư gốc được hiện đầy đủ bên dưới một dòng
  phân cách ghi rõ ai gửi, ngày nào, tiêu đề gì; thư chuyển tiếp qua nhiều người vẫn đọc được tới thư
  trong cùng.
- **📎 Biết được email có tệp đính kèm và tên tệp là gì.** Trước đây email mà toàn bộ nội dung nằm
  trong tệp Excel/PDF (báo cáo, hợp đồng, bảng giá) mở lên chỉ thấy mấy dòng chữ ký — không có dấu
  hiệu nào cho biết là có tệp, nên trông như email lỗi. Nay cuối thư có dòng liệt kê tên các tệp, tính
  cả tệp nằm trong thư được chuyển tiếp. Logo trong chữ ký không bị tính là tệp đính kèm.

### 📌 Lưu ý
- Nếu trợ lý chưa viết được phần gợi ý (mạng lỗi, hết lượt AI), bạn vẫn thấy đầy đủ dữ liệu thô về
  khách — sắp bước vào gặp mà báo lỗi trắng thì không giúp được gì.
- Những email đã tải về từ trước vẫn giữ nhóm cũ. Muốn sửa thì cho phân loại lại từng email — hệ thống
  cố ý không tự chạy lại toàn bộ hộp thư vì mỗi email tốn một lượt AI.
- Email chuyển tiếp **đã nằm sẵn trong hộp thư** thì bấm **↻ Đọc lại nội dung** ở đầu trang một lần —
  hệ thống tải lại nội dung từ Gmail cho các email cũ. Nhóm phân loại, trạng thái xử lý và nháp bạn
  đang soạn được giữ nguyên, và thao tác này **không tốn lượt AI** nào.
- Hộp thư AI **chưa mở/tải được tệp đính kèm** — mới chỉ cho biết là có tệp và tên tệp. Nội dung nằm
  trong tệp Excel/PDF thì bạn vẫn phải mở bằng Gmail.

---

## Phiên bản 14/08/2026 — Bản tin đến đúng giờ và tự cấu hình được

### ✨ Tính năng mới
- **⏰ Bản tin được chuẩn bị sẵn từ trước.** Hệ thống soạn bản tin của bạn trước giờ nhận một chút, đến
  giờ chỉ việc gửi đi. Nhờ vậy bản tin tới đúng giờ hơn, kể cả lúc hệ thống đang bận.
- **📥 Bản tin luôn được lưu trong app.** Dù bạn chỉ chọn nhận qua Zalo hay Telegram, bản tin vẫn luôn
  nằm ở tab **Bảng tin** để đọc lại hoặc bấm **Nghe** — không sợ lỡ một buổi sáng là mất luôn.
- **✅ Không cần chọn kênh nào cũng được.** Trước đây bật nhận bản tin là bắt buộc phải tick ít nhất một
  nơi nhận. Nay bạn có thể chỉ đọc trong app, không cần email/Zalo/Telegram.
- **📱 Nhận bản tin qua Zalo chỉ cần nhập số điện thoại.** Trước đây ô này đòi một mã người dùng Zalo —
  thứ mà hầu như không ai biết lấy ở đâu. Nay bạn điền số của mình là xong, nhập kiểu nào cũng được
  (`0912345678`, `+84 912 345 678`, có dấu chấm hay khoảng trắng), hệ thống tự chỉnh về đúng dạng.
  Công ty cũng **không phải khai gì thêm** để bật kênh này.
- **🎛️ Tự chọn bản tin sáng gồm những mục nào.** Trong *Tự động hoá* → thẻ **Bản tin sáng cho nhân viên
  bán hàng**, mỗi mục (cơ hội cần gọi lại, cơ hội cần dọn hồ sơ, báo giá bỏ dở, lịch hẹn, việc cần làm,
  tour thiếu tiền, khách quen, hộp thư) nay có công tắc riêng — không cần thì tắt, bản tin gọn lại đúng
  thứ bạn quan tâm. Mục nào có ngưỡng riêng (bao nhiêu ngày thì coi là "im lặng", "kẹt", "bỏ dở") thì
  ô chỉnh nằm ngay dưới công tắc của mục đó.
- **🏷️ Chọn đúng trạng thái cơ hội cần chăm.** Mỗi công ty đặt tên trạng thái một kiểu, nên thay vì để
  hệ thống đoán, bạn chọn thẳng những trạng thái mà nhân viên CÒN phải chăm (ví dụ "Đang tư vấn", "Đã
  báo giá"). Để trống thì hệ thống vẫn tự bỏ qua các cơ hội đã hủy / đã chốt như trước.
- **📋 Bản tin điều hành cho biết còn bao nhiêu việc chưa xong.** Thêm mục *Công việc chưa hoàn thành*:
  tổng số việc của cả công ty còn treo, kèm số việc đã quá hạn. Trạng thái nào tính là "chưa xong" thì
  bạn tự chọn — mỗi công ty đặt tên khác nhau, có nơi "Đang kiểm tra" nghĩa là đã làm xong chờ duyệt.
- **🤖 AI viết lại bản tin cho dễ đọc.** Số liệu vẫn do hệ thống tính, AI chỉ sắp xếp và diễn đạt lại
  cho mạch lạc, nêu rõ nên làm gì trước. Có thể tắt trong cấu hình nếu bạn thích bản liệt kê thuần.
- **🔎 Xem ngay hệ thống đang hiểu trạng thái của bạn thế nào.** Trong *Tự động hoá* → **Theo tổ chức**
  → *Luật chung của bản tin* có khối **“Cách hiểu trạng thái của công ty bạn”**: bấm **Xem cách hiểu** để
  thấy từng trạng thái đang được xếp là *còn phải làm* hay *đã xong*, và **Phân loại lại** để nhờ AI đọc
  lại — không cần mở từng mục cấu hình đi tìm.
- **🧠 Hệ thống tự hiểu tên trạng thái của công ty bạn.** Mỗi nơi đặt tên một kiểu — "Kết thúc", "Đã
  bàn giao", "Chốt đơn" — nên lần đầu mở phần cấu hình, hệ thống tự đọc danh sách trạng thái của chính
  công ty bạn và chọn sẵn những trạng thái *còn phải chăm*. Bạn xem được nó đang hiểu từng trạng thái
  ra sao, sửa lại nếu chưa đúng, hoặc bấm **Phân loại lại**. Chỉ chạy một lần rồi nhớ, đổi tên trạng
  thái trong CRM thì tự nhận ra và làm lại.
- **✅ Chọn thế nào là việc "chưa xong".** Mục *Việc cần làm hôm nay* nay cho bạn chỉ định những trạng
  thái còn phải làm — ví dụ có công ty coi "Đang kiểm tra" là đã xong, chờ duyệt.
- **📊 Bản tin điều hành cũng cấu hình được.** Trước đây bản tin cho giám đốc cố định một khuôn. Nay
  chọn được **kỳ so sánh** (cùng kỳ tháng trước / cùng kỳ **năm** trước / không so sánh — du lịch theo
  mùa nên so tháng trước dễ đánh lừa), bật/tắt từng mục (top nhân viên và lấy mấy người, cơ hội mới,
  lịch hẹn, cảnh báo thanh toán), và chọn có để AI viết lời hay in thẳng bảng số.
- **🔀 Chọn loại bản tin bằng một ô chọn.** Trước đây hai loại bản tin bày thành hai thẻ cạnh nhau,
  dễ tưởng phải khai cả hai. Nay chỉ còn một thẻ, chọn loại ở ô trên cùng.
- **🧭 Tách rõ phần của bạn và phần của công ty.** Trong *Tự động hoá*: mục **Theo người dùng** chỉ còn
  đăng ký nhận của riêng bạn (nhận hay không, mấy giờ, ở đâu); còn các luật áp cho mọi người — đưa mục
  nào vào bản tin, ngưỡng bao nhiêu ngày, trạng thái nào còn phải chăm — chuyển xuống khối **Luật chung
  của bản tin** trong mục *Theo tổ chức*, một người khai một lần.
- **🔘 Bật nhận là đủ.** Trước đây phải bật hai chỗ mới nhận được tin: đăng ký của bạn và lịch gửi của
  công ty. Nay bạn bật nhận là hệ thống tự lo phần còn lại.

### 🔧 Đã khắc phục
- **Mất bản tin của cả ngày khi hệ thống bận đúng khung giờ gửi.** Trước đây nếu hệ thống khởi động lại
  hoặc bận đúng giờ bạn chọn, bản tin hôm đó im lặng không tới và cũng không gửi bù. Nay hệ thống nhớ
  việc còn dang dở và gửi bù ngay khi hoạt động lại.
- **Một kênh hỏng làm mất bản tin ở kênh đó cả ngày.** Trước đây nếu Zalo hoặc Telegram lỗi lúc gửi, hệ
  thống vẫn coi như "đã gửi xong" và không đụng tới nữa. Nay mỗi nơi nhận được theo dõi riêng, hỏng ở
  đâu thì thấy rõ ở đó — quản trị viên mở trang theo dõi là biết ngay kênh nào chưa tới tay.
- **Trang theo dõi bản tin (quản trị) nói đúng hơn.** Cột "Hôm nay" nay tách rõ *đã gửi* / *gửi hỏng* /
  *đang chờ tới giờ*, thay vì gộp chung khiến bản tin chưa tới giờ trông như đang lỗi.

- **Nhập sai số Zalo nay báo ngay lúc lưu.** Trước đây điền nhầm (số bàn, thiếu số) vẫn lưu được, rồi
  sáng hôm sau không thấy tin mà chẳng biết vì sao. Nay hệ thống báo ngay khi bạn còn đang nhìn màn hình.
- **Bản tin sáng bảo gọi lại cơ hội đã hủy.** Trước đây mục "cơ hội cần gọi lại" gom cả những cơ hội đã
  hủy hoặc đã chốt xong — nhân viên mở ra thấy một danh sách dài toàn việc không cần làm. Nay chỉ còn
  cơ hội đang thực sự theo đuổi.
- **Một cơ hội xuất hiện ở hai mục cùng lúc.** Cùng một cơ hội vừa nằm ở "cần gọi lại" vừa ở "cần dọn hồ
  sơ", đọc xong tưởng có hai việc. Nay mỗi cơ hội chỉ nằm ở đúng một mục.
- **Form cấu hình khó đọc, chỉnh một mục phải tìm ở ba chỗ.** Trước đây các ô được xếp theo kiểu dữ liệu
  nên công tắc một chỗ, ngưỡng ngày một chỗ khác. Nay mọi thứ của cùng một mục nằm liền nhau, và nhãn
  với ô nhập đứng cùng một dòng thay vì mỗi ô một dòng như cũ — nhìn hết cấu hình mà không phải cuộn dài.
- **Không tìm thấy chỗ đặt giờ nhận bản tin.** Khối *Bản tin của tôi* — nơi chọn giờ nhận và nơi nhận —
  bị mất khỏi màn hình từ một bản cập nhật trước đó trong ngày, không báo lỗi gì cả nên chỉ đơn giản là
  không còn chỗ nào để đặt. Nay đã trở lại, và nếu vì lý do nào đó không nạp được thì màn hình sẽ nói rõ
  thay vì im lặng bỏ trống.
- **Bản tin nhắc đi gặp khách mà cuộc hẹn đã xong.** Mục *Lịch hẹn hôm nay* và *Việc cần làm* trước đây
  gom cả cuộc hẹn đã đánh dấu xong và việc đã hoàn thành/đã huỷ. Nay chỉ còn thứ thật sự phải làm.
- **Bản tin nhắc lại cuộc hẹn đã trôi qua.** Hẹn quá ngày thì không làm bù được nữa, nhắc chỉ làm bản
  tin dài thêm — nay bỏ hẳn. Việc quá hạn thì vẫn nhắc, vì vẫn làm được.
- **Không hiểu ô "tần suất kiểm tra" để làm gì.** Nay ô này đổi tên thành *Kiểm tra ai đến giờ, mỗi…* và
  nói rõ: bản tin không gửi theo giờ đặt ở đó, mỗi người tự chọn giờ nhận riêng; con số này chỉ quyết
  định bản tin có thể lệch giờ tối đa bao nhiêu.
- **Nút bật/tắt nơi nhận trông khác phần còn lại của trang.** Phần *Nơi nhận* dùng ô tick mặc định của
  trình duyệt trong khi cả trang dùng công tắc — nay đã thống nhất.
- **Bản tin điều hành ghi sai đơn vị tiền.** Có lúc bản tin viết "lỗ 644 tỷ" trong khi con số thật là
  644 triệu — lệch đúng một bậc. Nguyên nhân: phần viết lời tự quy đổi sang tỷ/triệu. Nay mọi cách đọc
  đều do hệ thống tính sẵn, phần viết lời không được tự đổi đơn vị nữa.
- **Bản tin điều hành nói "hôm nay" cho số của cả nửa tháng.** Ba con số doanh thu – chi phí – lợi nhuận
  là luỹ kế từ đầu tháng, nhưng bản tin mở đầu bằng "tình hình hôm nay…". Nay nêu rõ khoảng ngày.
- **Lãi chuyển thành lỗ chỉ hiện ra một con số phần trăm khó hiểu.** Trước đây ghi "-101%" — vừa vô
  nghĩa vừa đọc nhẹ hơn thực tế, trong khi đó mới là điều đáng lưu ý nhất. Nay ghi thẳng *chuyển từ lãi
  sang lỗ*; lỗ nặng thêm cũng ghi rõ là *lỗ nặng thêm bao nhiêu %* thay vì một dấu cộng gây hiểu ngược.
- **Số lỗ dễ bị đọc nhầm thành lãi.** Dòng "Lợi nhuận: -644.211.149đ" bắt người đọc tự để ý dấu trừ giữa
  một dãy chữ số. Nay ghi thẳng **Lỗ: 644.211.149đ**.
- **Bản tin đem doanh số nhân viên so với doanh thu công ty.** Hai con số này đo theo hai cách khác nhau
  nên cộng lại không khớp, đọc xong tưởng số liệu mâu thuẫn. Nay bản tin không đặt chúng cạnh nhau nữa.
- **Bản tin kết luận "kinh doanh khó khăn" từ số liệu chưa kiểm.** Khi một chỉ số biến động quá mạnh
  (thường là do dữ liệu chưa nhập đủ), bản tin nay nhắc *cần kiểm tra lại số liệu* thay vì khẳng định
  công ty đang tốt hay xấu.
- **Bản tin điều hành chỉ đọc lại bảng số bằng lời.** Nay luôn kết bằng 1–2 câu khuyến nghị nên làm gì
  tiếp, bám đúng số đang có.
- **Chưa nhập chi phí thì bản tin trông như đang lãi trọn doanh thu.** Công ty chưa ghi chi phí vào hệ
  thống sẽ thấy "Chi phí: 0đ" và dòng lợi nhuận bằng đúng doanh thu — đọc lướt là tưởng lãi hết. Nay ghi
  rõ *Chi phí: chưa ghi nhận trong hệ thống* và *Lợi nhuận (CHƯA trừ chi phí)*.
- **Kết luận "kinh doanh khả quan" từ mức tăng phần trăm trên nền doanh thu nhỏ.** Vài chục triệu thì
  "+21%" chỉ là vài triệu. Nay bản tin nói con số tuyệt đối thay vì nhấn vào phần trăm.
- **Số đếm không có dấu phân cách nghìn.** "2345 cuộc hẹn quá hạn" nay là "2.345 cuộc", khớp với cách
  hiển thị của mọi số tiền quanh nó.
- **Bản tin sáng có lúc bỏ sót nguyên một mục.** Đã gặp: 47–61 việc cần làm — trong đó có việc ưu
  tiên cao — biến mất khỏi bản tin, mà dòng tổng kết cuối thư cũng không nhắc, nên đọc xong tưởng hôm
  nay không có việc gì. Nay mục nào có dữ liệu thì bản tin luôn nhắc tới ít nhất một lần; riêng *lịch
  hẹn hôm nay* và *tour sắp đi còn thiếu tiền* thì bắt buộc liệt kê — đó là loại trễ một ngày là mất.
  Dòng tổng kết cuối thư cũng đã phủ đủ mọi mục thay vì chỉ một nửa.
- **Hết lượt AI làm hỏng cả phần chọn sẵn trạng thái, mà không nói vì sao.** Công ty hết lượt AI sẽ
  không được phân loại trạng thái, hệ thống lặng lẽ quay về cách đoán theo từ khoá quen thuộc (Hủy, Đã
  chốt…) — với công ty đặt tên trạng thái theo quy trình riêng thì cách đoán đó gần như không lọc được
  gì, dẫn tới bản tin nhắc cả cơ hội đã đóng. Nay: **việc chọn sẵn trạng thái không còn tính vào số lượt
  AI** (đây là bước cài đặt, không phải bạn dùng AI), nên công ty nào cũng chạy được ngay. Nếu vì lý do
  khác mà chưa có kết quả, màn hình nói rõ nguyên nhân thay vì im lặng.
- **Số việc quá hạn lớn hơn cả tổng số việc chưa xong.** Bản tin có lúc ghi "335 việc chưa hoàn thành,
  trong đó 591 việc đã quá hạn" — hai con số đếm theo hai cách khác nhau nên đặt cạnh nhau thành vô lý.
  Nay cả hai đếm trên đúng những trạng thái bạn đã chọn.

### 📌 Lưu ý
- Ô **"Trong app"** trong phần *Bản tin của tôi* nay luôn bật và không tắt được — đó là nơi lưu bản tin
  để bạn xem/nghe lại, không phải một kênh gửi.
- Tin nhắn Zalo là **lời nhắc ngắn** kèm ngày, không phải toàn bộ bản tin — đây là giới hạn của Zalo.
  Nội dung đầy đủ bạn đọc ở tab **Bảng tin**.
- **Công ty phải khai luật chung trước thì mọi người mới đăng ký nhận được.** Chưa khai mà cho bật thì
  bản tin sẽ chạy bằng thiết lập mặc định chưa ai xem qua, nhắc theo ngưỡng phỏng đoán — thà chặn lại và
  chỉ đúng chỗ cần khai. Nếu bạn thấy ô *Nhận bản tin này* bị mờ, nhờ người phụ trách vào *Tự động hoá*
  → **Theo tổ chức** → *Luật chung của bản tin* khai rồi bấm **Lưu cấu hình**.
- Danh sách trạng thái chọn sẵn là **phỏng đoán theo tên** — hệ thống không có cách nào biết chắc trạng
  thái nào của công ty bạn nghĩa là "đã xong". Xem lại một lượt rồi bấm Lưu; sau đó lời nhắc sẽ tự mất.

---

## Phiên bản 13/08/2026 — Nghe bản tin sáng + chọn bản tin theo vai trò

### ✨ Tính năng mới
- **🔊 Nghe bản tin sáng.** Vào tab **Bảng tin**, bấm nút **Nghe** trên bản tin để nghe đọc bằng giọng
  — tiện khi đang lái xe hay bận tay, không rảnh đọc. Bấm lần nữa để dừng.
- **👤 Mỗi người một loại bản tin theo vai trò.** Nhân viên bán hàng nhận *bản tin công việc*; giám đốc
  nhận *bản tin điều hành*. Bạn chọn **một** loại hợp với vai trò của mình — chọn loại này thì loại kia
  tự tắt, khỏi rối và khỏi trùng.
- **✉️ Email bản tin gọn gàng hơn.** Bản tin gửi qua email nay có bố cục đẹp, dễ đọc, kèm phần chân thư
  hướng dẫn đổi giờ/kênh nhận.

### 🔧 Đã khắc phục
- Nút Nghe: trước đây bấm nhanh nhiều lần có thể bị **kẹt ở "Đang tải…"** hoặc phát nhầm bản tin khác —
  nay bấm tới đâu chạy mượt tới đó, đổi bản tin là đọc ngay bản mới.
- Khi không nghe được (trình duyệt chặn hoặc chưa bật giọng đọc), nay hiện **thông báo rõ ràng** thay vì
  im lặng khiến bạn không biết chuyện gì.
- Nút Nghe hiển thị **đúng trạng thái đang phát**, dễ nhận biết hơn.

### 📌 Lưu ý
- Trên **iPhone (Safari)**, lần đầu bấm Nghe đôi khi cần **chạm thêm một lần** để phát — chúng tôi đang
  tiếp tục tối ưu.

---

## Phiên bản 12/08/2026 — Bản tin sáng tự động + Bảng tin

### ✨ Tính năng mới
- **📰 Bản tin sáng tự động.** Mỗi sáng bạn nhận sẵn bản tin, không phải tự vào hỏi:
  - *Nhân viên bán hàng:* việc cần làm hôm nay — cơ hội cần gọi lại, lịch hẹn, việc, báo giá cần đeo bám,
    tour sắp đi còn thiếu tiền.
  - *Giám đốc:* doanh thu / chi phí / lợi nhuận so với cùng kỳ, kèm điều đáng lưu ý nhất.
- **⏰ Tự chọn giờ và nơi nhận.** Chọn giờ nhận (giờ Việt Nam) và kênh: **trong app, email, Telegram,
  Zalo** — bật/tắt từng kênh tuỳ ý.
- **🔔 Bảng tin trong app.** Xem lại mọi bản tin và cảnh báo ở một nơi, có **chuông báo số chưa đọc**.
  Đây là nơi chắc chắn nhất — vẫn còn đủ ở đây kể cả khi email hay Telegram trục trặc.
- **💰 Cảnh báo thu tiền trước khởi hành.** Tour sắp đi (trong 7 ngày) mà khách chưa trả đủ → hệ nhắc
  ngay để kịp xử lý.
- **🧪 Gửi thử.** Bấm **Gửi thử** để kiểm tra kênh nhận đã hoạt động chưa — không ảnh hưởng bản tin thật
  sáng hôm sau.
- **🛡️ Riêng tư theo quyền.** Mỗi người chỉ thấy số liệu trong phạm vi quyền của tài khoản mình.
- **📊 Trang theo dõi cho quản trị.** Admin có trang **Bản tin** để theo dõi đăng ký của cả hệ thống và
  chỉ rõ nếu có ai đó đăng ký nhưng chưa nhận được (chưa bật lịch, bỏ trống nơi nhận, hoặc kênh gửi lỗi).

### 🔧 Đã khắc phục
- Trước đây nếu **một kênh gửi bị lỗi buổi sáng** (ví dụ Telegram), bản tin coi như **mất luôn**, không
  gửi lại — nay hệ **tự thử lại** đúng kênh đó, không bỏ sót tin.
- Giờ hiển thị trên bản tin từng bị **lệch 7 tiếng** — nay đúng giờ Việt Nam.
- Bản tin giám đốc từng **báo động nhầm** "cần xử lý ngay" với những việc tồn đọng cũ tích luỹ nhiều năm
  — nay gọi đúng là **"tồn đọng"** nên đọc không bị hiểu lầm là đang khẩn cấp trong ngày.
- Ô **chọn giờ** từng hiển thị sai giờ đã lưu (lưu 21h nhưng lại hiện 5h) — nay đủ 0–23h và hiển thị đúng.
- Nay **báo lỗi ngay lúc lưu** nếu thiếu thông tin (chưa chọn kênh, bật email mà chưa nhập địa chỉ…),
  thay vì để bạn chờ tới sáng mới phát hiện không nhận được.

---

## 🔜 Sắp có
- **Đăng nhập nhanh sang TRAV-AI thẳng từ TourkitERP** — chỉ bấm một nút, không phải nhập lại mật khẩu.
  (Đang hoàn thiện và kiểm tra kỹ trước khi mở.)
- **Thông báo chat nội bộ trên điện thoại** — có người nhắn trong đơn mà bạn không mở máy tính thì điện
  thoại sẽ báo. Mỗi đơn chỉ báo một lần rồi nghỉ vài phút, nên hai người nhắn qua lại cả chục câu cũng
  không làm máy bạn rung liên tục. (Đã dựng xong phần gửi, đang chờ màn hình chat trên ứng dụng.)
