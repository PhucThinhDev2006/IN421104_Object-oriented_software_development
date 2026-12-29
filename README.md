# EduHub Ch06: Testing, Docker và CI/CD

Dự án xuyên suốt **EduHub** của học phần **IN4211 · Phát triển phần mềm hướng đối tượng**.

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh:** `feature/ch06-0024417329`
- **Nền tảng:** .NET 10 (`net10.0`), xUnit, Moq, FluentAssertions, Coverlet, `WebApplicationFactory`, Docker multi-stage Alpine, Docker Compose, GitHub Actions (GHCR)

## Coverage

Kết quả đo bằng **Coverlet** sau Bước 3 (35 unit test, chưa tính integration test):
- **Tổng Line coverage (chỉ unit test):** `36.1%`
  - `EduHub.Domain`: **`96.4%`**
  - `EduHub.Application`: **`95.0%`**
  - `EduHub.Infrastructure`: `23.7%`
  - `EduHub.API`: `0%`
- **Phần chưa được phủ ở tầng unit test:** `Program.cs`, `DbSeeder`, `EduHubDbContext`, các repository EF Core và các controller (`EduHub.API`) — do đây là phần hạ tầng/khởi động web nên phù hợp kiểm chứng bằng **integration test** (`WebApplicationFactory` ở Bước 5). *(Con số tổng sau khi bật integration test sẽ được cập nhật ở Bước 9.)*

## Các chương trước

- **Ch01 (`Ch01.Console.sln`):** Domain modeling 5 entity và console demo.
- **Ch02 (`Ch02.Refactor.sln`):** Refactoring SOLID, 4 GoF patterns và xUnit AAA.
- **Ch03 (PR #3):** Clean Architecture skeleton và REST API InMemory.
- **Ch04 (PR #4):** EF Core, PostgreSQL, Dapper, DTO, phân trang, ProblemDetails và Serilog.
- **Ch05 (PR #5):** Argon2id, JWT refresh rotation, Identity policies và QR check-in.
