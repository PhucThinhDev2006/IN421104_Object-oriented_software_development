# EduHub Ch02: Refactoring với SOLID và Design Patterns

Dự án xuyên suốt **EduHub** của học phần **IN4211 · Phát triển phần mềm hướng đối tượng**.

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh hiện tại:** `feature/solid-refactor` (Ch02)
- **Nền tảng:** .NET 10 (`net10.0`), C#, xUnit, Nullable enabled

## Phân tích SOLID (tóm tắt)

Chi tiết đầy đủ kèm số dòng dẫn chiếu nằm tại [docs/solid-analysis.md](docs/solid-analysis.md).

| Vi phạm trong `ClubManager` | Nguyên tắc | Hướng đã refactor |
|---|---|---|
| `CreateClub` vừa validate, lưu, ghi log, gửi thông báo | **SRP** | Validate về `Club.Create()`, tách `IClubRepository`, `IAppLogger`, `INotificationService`, `ClubService` |
| Chuỗi `if/else` theo `@gmail.com`, `@yahoo.com` | **OCP** | Tách `INotificationService` và `NotificationServiceFactory` |
| Gọi thẳng `File.AppendAllText` và `Console.WriteLine` | **DIP** | Tiêm interface qua constructor; chỉ `Program.cs` (Composition Root) gọi `new` |
| `CreateEvent` tự duyệt danh sách gửi email | **SRP + OCP** | Tách `EventService` và áp dụng `IEventObserver` |
| `PrintClubReport` gắn cứng Console và ghi file log | **SRP + OCP** | Tách `ReportService` và áp dụng `IReportStrategy` |
| God class ôm mọi chức năng, `GetAllClubs()` lộ `List<Club>` | **ISP + Encapsulation** | Chia nhỏ service/repository, trả `IReadOnlyList<Club>` |

## Sơ đồ lớp (bốn Design Pattern)

```mermaid
classDiagram
    %% Factory
    class INotificationService {
        <<interface>>
        +Send(to, message) void
    }
    class EmailNotificationService
    class SmsNotificationService
    class SlackNotificationService
    class INotificationServiceFactory {
        <<interface>>
        +Create(channel) INotificationService
    }
    class NotificationServiceFactory
    INotificationService <|.. EmailNotificationService
    INotificationService <|.. SmsNotificationService
    INotificationService <|.. SlackNotificationService
    INotificationServiceFactory <|.. NotificationServiceFactory
    NotificationServiceFactory ..> INotificationService : creates

    %% Decorator
    class IClubRepository {
        <<interface>>
        +Add(club) void
        +GetAll() IReadOnlyList~Club~
        +GetById(id) Club?
    }
    class InMemoryClubRepository
    class LoggingClubRepository {
        -IClubRepository _inner
        -IAppLogger _logger
    }
    IClubRepository <|.. InMemoryClubRepository
    IClubRepository <|.. LoggingClubRepository
    LoggingClubRepository o-- IClubRepository : wraps

    %% Strategy
    class IReportStrategy {
        <<interface>>
        +Name string
        +Render(stats) string
    }
    class ConsoleReportStrategy
    class CsvReportStrategy
    class ReportService {
        +CollectStats() IReadOnlyList~ClubStat~
        +Generate(strategy) string
    }
    IReportStrategy <|.. ConsoleReportStrategy
    IReportStrategy <|.. CsvReportStrategy
    ReportService ..> IReportStrategy : uses

    %% Observer
    class IEventObserver {
        <<interface>>
        +OnEventCreated(ev, club) void
    }
    class LogNotifier
    class EmailNotifier
    class EventService {
        -List~IEventObserver~ _observers
        +Subscribe(observer) void
        +Unsubscribe(observer) void
        +CreateEvent(clubId, title, date) Event
    }
    IEventObserver <|.. LogNotifier
    IEventObserver <|.. EmailNotifier
    EventService o-- IEventObserver : notifies
```

## Vì sao chọn bốn pattern cho EduHub

- **Factory (`NotificationServiceFactory`):** Trước khi refactor, `ClubManager.CreateClub` rẽ nhánh cứng `if/else` theo đuôi email. Factory gom toàn bộ quyết định khởi tạo kênh thông báo (`Email`, `Sms`, `Slack`) vào một nơi duy nhất; thêm kênh mới không phải sửa `ClubService`.
- **Decorator (`LoggingClubRepository`):** EduHub cần ghi log mọi lần đọc/ghi dữ liệu CLB nhưng không muốn trộn logic log vào `InMemoryClubRepository` (hoặc `EfClubRepository` ở Chương 4). Bọc qua `IClubRepository` giúp bật/tắt log chỉ bằng một dòng ở `Program.cs`.
- **Strategy (`IReportStrategy`):** Ban CLB cần xem cùng một bộ số liệu thống kê dưới nhiều định dạng (`Console`, `CSV`). Strategy tách phần định dạng khỏi `ReportService` để dễ bổ sung `JSON`/`PDF` sau này mà không sửa code tính thống kê (đúng OCP).
- **Observer (`IEventObserver`):** Khi tạo sự kiện mới, hệ thống cần báo cho nhiều bên (ghi log, gửi email cho thành viên, sau này có thể thêm SMS/Slack). Observer thay vòng lặp gửi email cứng trong `CreateEvent`, cho phép đăng ký/hủy người nghe linh hoạt lúc chạy.

## Cách chạy

```bash
dotnet build Ch02.Refactor.sln
dotnet run --project Ch02.Refactor
```

## Cách test

```bash
dotnet test Ch02.Refactor.sln
```

Kết quả mong đợi: `0 Warning(s), 0 Error(s)`, `Total tests: 12, Passed: 12, Failed: 0, Skipped: 0` (phủ `Club.Create`, biên `HasRoom` ở `0/49/50`, `Event.Register` mới & trùng, `Event.CheckIn` hợp lệ & chưa đăng ký).

---

## Các chương trước

- **Ch01 (`Ch01.Console.sln`):** Mô hình hóa domain 5 entity (`Member`, `Club`, `Event`, `Registration`, `CheckIn`) và demo console. Tài liệu: [docs/user-stories.md](docs/user-stories.md), [docs/class-diagram.md](docs/class-diagram.md).
