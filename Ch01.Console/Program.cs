using EduHub.Ch01.Domain;

// ═══════════════════════════════════════════════════════════════
//  EduHub Ch01 — Console demo (luồng nghiệp vụ đầy đủ)
//  Dùng hằng số cho separator, KHÔNG hardcode chuỗi lặp lại.
// ═══════════════════════════════════════════════════════════════

const string Separator = "────────────────────────────────────────────";

Console.WriteLine("=== EduHub — Club & Event Management ===");

// TODO 1: Tạo CLB "Tech Club" với mô tả phù hợp         → Club.Create(...)
Console.WriteLine(Separator);
var club = Club.Create("Tech Club", "CLB Công nghệ thông tin và Lập trình");
Console.WriteLine($"[1] CLB: {club.Name} — {club.Description}");
// TODO 2: Tạo 3 Member, thêm vào CLB                      → Member.Create(...), club.AddMember(...)
Console.WriteLine(Separator);
var m1 = Member.Create("Nguyễn An", "an@dthu.edu.vn", "DH24001");
var m2 = Member.Create("Trần Bình", "binh@dthu.edu.vn", "DH24002");
var m3 = Member.Create("Lê Chi", "chi@dthu.edu.vn", "DH24003");

club.AddMember(m1);
club.AddMember(m2);
club.AddMember(m3);

Console.WriteLine($"[2] Thành viên CLB ({club.MemberCount()}):");
foreach (var member in club.Members)
{
    Console.WriteLine($"    - {member} | Active: {member.IsActive()}");
}
// TODO 3: Tạo sự kiện "Workshop AI", capacity = 50        → Event.Create(club.Id, ...)
Console.WriteLine(Separator);
var workshop = Event.Create(club.Id, "Workshop AI", new DateTime(2026, 12, 30, 8, 0, 0, DateTimeKind.Utc), capacity: 50, isOnline: false);

var mode = workshop.IsOnline ? "Online" : "Trực tiếp";
Console.WriteLine($"[3] Sự kiện: {workshop.Title} | Ngày: {workshop.Date:dd/MM/yyyy} | Sức chứa: {workshop.Capacity} | Hình thức: {mode}");
// TODO 4: 2 Member đăng ký (kiểm tra HasCapacity) → Pending → gọi Confirm()
Console.WriteLine(Separator);
List<Registration> registrations = new();
var applicants = new[] { m1, m2 };

Console.WriteLine("[4] Đăng ký & xác nhận phiếu:");
foreach (var applicant in applicants)
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($" - {applicant}: sự kiện đã hết chỗ!");
        continue;
    }

    var registration = Registration.Create(applicant.Id, workshop.Id);
    registrations.Add(registration);
    registration.Confirm(); // Luật chuyển trạng thái nằm trong Registration
    Console.WriteLine($" - {applicant}: {registration.Status}");
}
// TODO 5: 1 Member check-in                               → CheckIn.Create(registration, ...)
Console.WriteLine(Separator);
List<CheckIn> checkIns = new();
var checkIn = CheckIn.Create(registrations[0], CheckInMethod.QrCode);
checkIns.Add(checkIn);
Console.WriteLine($"[5] {checkIn.Summary()}");
// TODO 6: In báo cáo tham dự: số đăng ký, số check-in, danh sách tên
Console.WriteLine(Separator);
Console.WriteLine("[6] Báo cáo tham dự:");
Console.WriteLine($"    - Đã đăng ký: {registrations.Count}/{workshop.Capacity}");
Console.WriteLine($"    - Đã check-in: {checkIns.Count}");
Console.WriteLine("    - Chi tiết:");

foreach (var reg in registrations)
{
    var member = club.Members.First(m => m.Id == reg.MemberId);
    var attended = checkIns.Any(c => c.RegistrationId == reg.Id);
    var attendanceText = attended ? "Đã check-in" : "Chưa check-in";
    Console.WriteLine($"      * {member}: {reg.Status} | {attendanceText}");
}

Console.WriteLine(Separator);
Console.WriteLine("[7] Kiểm tra luật nghiệp vụ (Cancel → Confirm):");
registrations[1].Cancel();
try
{
    registrations[1].Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"    - Đã chặn đúng: {ex.Message}");
}
Console.WriteLine("\n✅ Demo complete!");
