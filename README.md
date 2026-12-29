# EduHub Ch04: EF Core, PostgreSQL và Full API

Dự án xuyên suốt **EduHub** của học phần **IN4211 · Phát triển phần mềm hướng đối tượng**.

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh:** `feature/ch04-0024417329`
- **Nền tảng:** .NET 10 (`net10.0`), EF Core 10 (Npgsql), PostgreSQL 16 (Docker), Dapper, Serilog, ProblemDetails (RFC 9457), xUnit & Moq

## Ghi chú thiết kế (Nhiệm vụ 2)

### 1. Vì sao có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?
- `Event` là aggregate có nghiệp vụ phức tạp (lọc theo `clubId`, tìm kiếm không phân biệt hoa/thường, phân trang trong SQL và kiểm tra ràng buộc sức chứa khi cập nhật/đăng ký), cần cô lập bằng `IEventRepository` để test handler dễ dàng với Moq.
- Với `Member`, trong phạm vi Ch04 hệ thống chỉ cần kiểm tra thành viên tồn tại (`MemberExistsAsync`) khi đăng ký sự kiện — đưa thẳng phương thức đó vào `IRegistrationRepository` gọn hơn và tránh sinh ra một repository thừa.
- Không dùng generic `IRepository<T>` vì lớp trừu tượng chung chung không thêm giá trị nghiệp vụ (chỉ bọc lại `DbSet<T>` vốn đã có sẵn) và dễ làm lộ các thao tác không phù hợp với từng aggregate.

### 2. `IUnitOfWork` có cần thiết khi `DbContext` đã là Unit of Work không?
- **Một lý do giữ:** Tách lớp `Application` hoàn toàn khỏi EF Core — handler vẫn lưu tất cả thay đổi trong một transaction (`SaveChangesAsync` đúng 1 lần) và có thể mock `IUnitOfWork` bằng Moq mà không phải tham chiếu `Microsoft.EntityFrameworkCore`.
- **Một lý do bỏ:** Trong nhóm/dự án nhỏ chấp nhận để `Application` biết `DbContext` (hoặc `IApplicationDbContext`), lớp `EfUnitOfWork` trở thành một wrapper mỏng không thêm logic mới.

## Bản đồ API (Ch04)

| Nhóm | Endpoint | Mô tả | Status codes |
|---|---|---|---|
| **Clubs** | `GET /api/clubs?search=&page=&pageSize=` | Tìm kiếm & phân trang CLB | `200` |
| | `GET /api/clubs/{id}` | Chi tiết CLB | `200 / 404` |
| | `POST /api/clubs` | Tạo CLB | `201 / 400` |
| | `PUT /api/clubs/{id}` | Cập nhật CLB | `200 / 400 / 404` |
| | `DELETE /api/clubs/{id}` | Xoá CLB (cascade xoá Event) | `204 / 404` |
| **Events** | `GET /api/events?clubId=&search=&page=&pageSize=` | Lọc, tìm kiếm & phân trang sự kiện | `200` |
| | `GET /api/events/{id}` | Chi tiết sự kiện | `200 / 404` |
| | `POST /api/events` | Tạo sự kiện (kiểm CLB tồn tại, `[FutureDate]`, `Capacity > 0`) | `201 / 400` |
| | `PUT /api/events/{id}` | Cập nhật sự kiện (không giảm `Capacity` < số đang đăng ký) | `200 / 400 / 404` |
| | `DELETE /api/events/{id}` | Xoá sự kiện | `204 / 404` |
| **Registrations** | `POST /api/events/{eventId}/registrations` | Đăng ký theo thứ tự `404 → 404 → 409 → 400 → 201` | `201 / 400 / 404 / 409` |
| | `GET /api/events/{eventId}/registrations` | Danh sách thành viên đã đăng ký | `200 / 404` |
| | `DELETE /api/events/{eventId}/registrations/{registrationId}` | Huỷ đăng ký (`Status = "Cancelled"`, không xoá dòng) | `204 / 404` |
| **Reports (Dapper)** | `GET /api/reports/events?minRegistered=0` | Báo cáo lượt đăng ký còn hiệu lực (SQL thuần `LEFT JOIN` + `GROUP BY` + tham số) | `200` |

## Cách chạy

```bash
# 1. Bật PostgreSQL 16
# Lưu ý trên Windows: nếu cổng 5432/5433 bị chiếm bởi PostgreSQL cài sẵn, đặt cổng trống (ví dụ DB_PORT=5434)
# và truyền biến môi trường ConnectionStrings__DefaultConnection tương ứng.
$env:DB_PORT="5434"
docker compose up -d
docker compose ps

# 2. Áp migration (API ở môi trường Development cũng tự migrate và SeedAsync khi khởi động)
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5434;Database=eduhub;Username=postgres;Password=secret"
dotnet ef database update --project EduHub.Infrastructure --startup-project EduHub.API

# 3. Chạy API (Swagger UI: http://localhost:5000/swagger)
dotnet run --project EduHub.API --urls http://localhost:5000
```

## Cách test

```bash
dotnet build EduHub.sln
dotnet test EduHub.sln
```

Kết quả mong đợi: `0 Warning(s), 0 Error(s)`, `Passed: 6, Failed: 0, Skipped: 0, Total: 6`.

## Kịch bản demo 6 bước (trên Swagger / Postman)

1. Đăng ký `SV001` vào **Hackathon nhỏ** (`capacity = 2`) → `201 Created`.
2. Đăng ký lại `SV001` → `409 Conflict` (`application/problem+json` + `traceId`).
3. Đăng ký `SV002` → `201 Created`.
4. Đăng ký `SV003` → `400 Bad Request` (`"Sự kiện đã đạt giới hạn."`).
5. Gọi `GET /api/reports/events?minRegistered=0` → `Hackathon nhỏ` (`registered: 2, fillRate: 100`), `Workshop .NET 10` (`registered: 0, fillRate: 0`).
6. Xem log Serilog trên console: có dòng `WRN` cho lỗi nghiệp vụ và `INF HTTP ... responded ...` cho từng request.

## Các chương trước

- **Ch01 (`Ch01.Console.sln`):** Domain modeling 5 entity và console demo ([user-stories.md](docs/user-stories.md), [class-diagram.md](docs/class-diagram.md)).
- **Ch02 (`Ch02.Refactor.sln`):** Refactoring SOLID, 4 GoF patterns và xUnit AAA ([solid-analysis.md](docs/solid-analysis.md)).
- **Ch03 (`EduHub.sln` bản trước trong lịch sử Git / PR #3):** Clean Architecture skeleton và REST API InMemory.
