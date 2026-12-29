using System.Text;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

// ═══════════════════════════════════════════════════════════════
//  EduHub Ch02 — Composition Root (nơi duy nhất dùng `new` cho
//  các lớp hạ tầng/dịch vụ cụ thể và ráp phụ thuộc qua constructor)
// ═══════════════════════════════════════════════════════════════

Console.OutputEncoding = Encoding.UTF8;

IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
INotificationService notifier = notificationFactory.Create(NotificationChannel.Email);
IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();

var clubService = new ClubService(clubRepo, memberRepo, logger, notifier);
var eventService = new EventService(clubRepo, eventRepo);
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(memberRepo, notifier));
var reportService = new ReportService(clubRepo, memberRepo, eventRepo);

Console.WriteLine("=== EduHub Ch02 — Refactored with SOLID ===");

var club = clubService.CreateClub("Tech Club", "Câu lạc bộ công nghệ", "president@dthu.edu.vn");
var memberA = clubService.AddMember(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
var memberB = clubService.AddMember(club.Id, "Trần Thị B", "b@student.dthu.edu.vn");

var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));
eventService.Register(ev.Id, memberA.Id);
eventService.Register(ev.Id, memberB.Id);
eventService.CheckIn(ev.Id, memberA.Id);

IReportStrategy consoleStrategy = new ConsoleReportStrategy();
IReportStrategy csvStrategy = new CsvReportStrategy();

Console.WriteLine($"\n--- Demo Strategy: báo cáo {consoleStrategy.Name} ---");
Console.WriteLine(reportService.Generate(consoleStrategy));

Console.WriteLine($"\n--- Demo Strategy: báo cáo {csvStrategy.Name} ---");
Console.WriteLine(reportService.Generate(csvStrategy));

Console.WriteLine("\n--- Demo Factory: gửi thử qua tất cả kênh thông báo ---");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    notificationFactory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}");
}
