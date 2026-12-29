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

## Cách chạy

```bash
# 1. Bật PostgreSQL 16 (nếu cổng 5432 hoặc 5433 bị chiếm trên Windows, đổi sang cổng trống ví dụ DB_PORT=5434)
docker compose up -d
docker compose ps

# 2. Áp migration (API ở Development cũng tự migrate và SeedAsync khi khởi động)
dotnet ef database update --project EduHub.Infrastructure --startup-project EduHub.API

# 3. Chạy API (Swagger UI: http://localhost:5000/swagger)
dotnet run --project EduHub.API --urls http://localhost:5000
```

## Cách test

```bash
dotnet build EduHub.sln
dotnet test EduHub.sln
```

## Các chương trước

- **Ch01 (`Ch01.Console.sln`):** Domain modeling 5 entity và console demo ([user-stories.md](docs/user-stories.md), [class-diagram.md](docs/class-diagram.md)).
- **Ch02 (`Ch02.Refactor.sln`):** Refactoring SOLID, 4 GoF patterns và xUnit AAA ([solid-analysis.md](docs/solid-analysis.md)).
- **Ch03 (`EduHub.sln` bản trước trong lịch sử Git / PR #3):** Clean Architecture skeleton và REST API InMemory.
