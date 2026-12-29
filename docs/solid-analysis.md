# Phân tích vi phạm SOLID trong `ClubManager`

Phân tích dựa trên file `Ch02.Refactor/ClubManager.cs` (God class cố tình vi phạm SOLID trước khi refactor).

## Vi phạm 1 — `CreateClub` làm quá nhiều việc
Dòng **35–64** (`CreateClub`) vi phạm **SRP** (Single Responsibility Principle) vì một method duy nhất đang gánh 4 lý do để thay đổi: kiểm tra dữ liệu đầu vào (dòng 38–41), lưu CLB vào `_clubs` (dòng 44–45), ghi log ra file (dòng 48), và gửi thông báo cho chủ nhiệm CLB (dòng 52–63).
Hậu quả: Khi cần đổi luật kiểm tra tên, đổi cách lưu trữ, đổi định dạng log hoặc đổi nội dung thông báo, lập trình viên đều phải sửa vào cùng một method — dễ gây lỗi dây chuyền và rất khó viết unit test tách biệt từng phần.
Cách sửa: Đưa validate vào `Club.Create(...)`, lưu qua `IClubRepository`, ghi log qua `IAppLogger`, gửi thông báo qua `INotificationService`; tách `ClubService` chỉ đảm nhiệm điều phối luồng nghiệp vụ.

## Vi phạm 2 — Chuỗi `if/else` cứng khi chọn kênh thông báo
Dòng **52–63** (`CreateClub`) và dòng **82–83** (`AddMemberToClub`) vi phạm **OCP** (Open/Closed Principle) vì logic chọn kênh gửi đang rẽ nhánh cứng theo đuôi `@gmail.com`, `@yahoo.com`, hoặc in thẳng email và Slack.
Hậu quả: Mỗi lần cần thêm một kênh mới (SMS, Zalo, Teams...) hoặc đổi cách gửi của một kênh hiện có, ta bắt buộc phải mở code cũ của `ClubManager` ra sửa, tiềm ẩn rủi ro làm hỏng các kênh đang chạy ổn định.
Cách sửa: Tạo interface `INotificationService` với các class riêng (`EmailNotificationService`, `SmsNotificationService`, `SlackNotificationService`) và dùng **Factory** (`NotificationServiceFactory`) để khởi tạo theo `NotificationChannel`.

## Vi phạm 3 — Phụ thuộc trực tiếp vào `File` và `Console`
Dòng **48, 79, 94, 111** (`File.AppendAllText`) và dòng **54, 58, 62, 82–83, 97, 108** (`Console.WriteLine`) vi phạm **DIP** (Dependency Inversion Principle) vì lớp nghiệp vụ cấp cao đang gắn chặt với công nghệ I/O cấp thấp (`File`, `Console`) và tự nắm giữ `List<Club>`, `List<Member>` (dòng 30–31) thay vì phụ thuộc abstraction.
Hậu quả: Không thể unit test logic nghiệp vụ mà không tạo file thật `club-log.txt` trên ổ đĩa; khi muốn đổi từ ghi file sang cơ sở dữ liệu hoặc Logger khác ở Chương 3–4, phải viết lại gần như toàn bộ class.
Cách sửa: Tạo các interface `IAppLogger`, `INotificationService`, `IClubRepository`, `IMemberRepository`, truyền phụ thuộc qua **constructor injection**; chỉ `Program.cs` (Composition Root) mới dùng `new` cho class cụ thể.

## Vi phạm 4 — `CreateEvent` trộn nghiệp vụ với việc phát thông báo
Dòng **88–99** (`CreateEvent`) vi phạm **SRP** và **OCP** vì ngoài việc tạo sự kiện và ghi log, method này còn tự duyệt toàn bộ `_members` để in email thông báo cho từng thành viên (dòng 96–97).
Hậu quả: Mỗi khi có thêm một hành động phản ứng lúc sự kiện mới được tạo (ví dụ: gửi SMS, đẩy thông báo lên Slack, cập nhật lịch), ta phải sửa thẳng vào `CreateEvent`, khiến class ngày càng phình to.
Cách sửa: Tách `EventService` và áp dụng **Observer** (`IEventObserver` với `LogNotifier`, `EmailNotifier`). `EventService` chỉ phát tín hiệu `OnEventCreated(ev, club)` cho các observer đã đăng ký.

## Vi phạm 5 — `PrintClubReport` gắn cứng định dạng Console và ghi log
Dòng **103–113** (`PrintClubReport`) vi phạm **SRP** (vừa tổng hợp thống kê, vừa in Console, vừa ghi file log ở dòng 111) và **OCP** (muốn xuất thêm CSV, JSON hay PDF đều phải sửa trực tiếp method này).
Hậu quả: Không tái sử dụng được dữ liệu thống kê cho API/web ở các chương sau và khó mở rộng định dạng xuất báo cáo mới.
Cách sửa: Tách `ReportService` và áp dụng **Strategy** (`IReportStrategy` với `ConsoleReportStrategy`, `CsvReportStrategy`) để hoán đổi định dạng báo cáo ngay lúc chạy.

## Vi phạm 6 — Interface/class "ôm đồm" và lộ danh sách nội bộ
Toàn bộ class `ClubManager` (dòng **28–117**) vi phạm **ISP** (Interface Segregation Principle) ở góc độ thiết kế dịch vụ: một caller chỉ cần xem báo cáo hoặc chỉ cần tạo sự kiện cũng bị buộc phụ thuộc vào toàn bộ các nghiệp vụ còn lại. Ngoài ra, dòng **116** (`GetAllClubs()`) trả thẳng `List<Club>` nội bộ thay vì `IReadOnlyList<Club>` (vi phạm đóng gói), và dòng **72** gán cứng giới hạn `50` thành viên.
Hậu quả: Code bên ngoài có thể gọi `manager.GetAllClubs().Clear()` phá hỏng dữ liệu đang lưu, và khó thay thế/mock từng phần nhỏ khi viết unit test.
Cách sửa: Tách thành các interface nhỏ theo đúng trách nhiệm (`IClubService`, `IEventService`, `IReportService`, `IClubRepository` trả `IReadOnlyList<Club>`), chuyển luật giới hạn thành viên về `Club.HasRoom(...)`, và bọc `LoggingClubRepository` (**Decorator**) để ghi log truy cập repository.