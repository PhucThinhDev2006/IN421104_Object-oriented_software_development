# EduHub Ch05: Authentication và Security (JWT + QR Check-in)

Dự án xuyên suốt **EduHub** của học phần **IN4211 · Phát triển phần mềm hướng đối tượng**.

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh:** `ch05/0024417329`
- **Nền tảng:** .NET 10 (`net10.0`), ASP.NET Core Identity, JWT Bearer, Argon2id, HMAC-SHA256 QR, PostgreSQL 16 (Docker), xUnit & Moq

## Câu hỏi thiết kế & bảo mật

### 1. Vì sao QR check-in phải có chữ ký, và nếu không có chữ ký thì kẻ xấu làm giả bằng cách nào? *(Nhiệm vụ 4)*
- Nếu QR chỉ chứa `eventId` hoặc JSON thuần không có chữ ký, bất kỳ ai biết `eventId` đều có thể tự dựng mã QR giả để điểm danh hộ, hoặc tự sửa thời gian phát hành (`issuedAt`) để dùng lại QR đã hết hạn.
- EduHub đóng gói payload dạng `base64url({ eventId, issuedAt }).base64url(HMAC-SHA256(body, secret))` với thời hạn 15 phút.
- Server luôn kiểm tra chữ ký HMAC bằng so sánh thời gian hằng số (`FixedTimeEquals`) **trước** khi đọc JSON và kiểm tra hạn dùng; sửa dù chỉ 1 ký tự cũng làm sai chữ ký (`400`), và kiểm tra kèm `eventId` để chặn dùng QR của sự kiện khác.

### 2. CSRF và `AllowAnyOrigin` *(Nhiệm vụ 5)*
- **(a) Vì sao API dùng JWT ở header `Authorization` ít bị tấn công CSRF hơn cookie?** Trình duyệt **tự động đính kèm cookie** vào mọi request cross-site (nên trang lạ dễ lừa người dùng gửi lệnh), trong khi header `Authorization: Bearer <token>` phải do mã JavaScript chủ động gắn — trang khác origin không đọc/gắn được nên API trả `401`.
- **(b) Vì sao `AllowAnyOrigin` kết hợp token là thói quen xấu?** Mở CORS cho mọi origin cho phép bất kỳ trang web lạ nào gửi request từ trình duyệt của người dùng tới API; nếu có lỗi XSS hoặc cấu hình kèm credentials, rủi ro đánh cắp dữ liệu/token tăng mạnh. Vì vậy policy `EduHubWeb` chỉ cho phép danh sách origin cụ thể trong `Cors:AllowedOrigins`.

## Cấu hình secret & cách chạy

> **Không commit secret thật vào Git.** Giá trị `JwtSettings:Secret` trong `appsettings.json` luôn để trống (xem mẫu tại [.env.example](.env.example)).

```bash
# 1. Bật PostgreSQL 16 (nếu cổng 5432/5433 bị chiếm trên Windows, chạy cổng trống như 5434)
docker compose up -d postgres

# 2. Cấu hình JWT secret (>= 32 byte) bằng user-secrets (nằm ngoài repo)
dotnet user-secrets set "JwtSettings:Secret" "<chuoi-ngau-nhien-it-nhat-32-ky-tu>" --project EduHub.API

# 3. Build và chạy 9 unit test
dotnet build EduHub.sln
dotnet test EduHub.sln

# 4. Chạy API (Swagger UI: http://localhost:5050/swagger)
dotnet run --project EduHub.API
```

Ba tài khoản mẫu do `DbSeeder` tạo sẵn (mật khẩu băm **Argon2id** lưu dạng `base64(salt):base64(hash)`):
- `admin@eduhub.local` (`Admin`)
- `organizer@eduhub.local` (`Member` + claim `permission = qr.issue`)
- `member@eduhub.local` (`Member`)
*(Mật khẩu demo xem tại `EduHub.Infrastructure/Persistence/DbSeeder.cs`.)*

## Ảnh minh chứng Swagger

> *Em chụp màn hình Swagger UI gọi `POST /api/auth/login` trả `200` (hoặc dán thẳng vào mô tả PR #5) và bổ sung vào đây nhé!*

## Các chương trước

- **Ch01 (`Ch01.Console.sln`):** Domain modeling 5 entity và console demo ([user-stories.md](docs/user-stories.md), [class-diagram.md](docs/class-diagram.md)).
- **Ch02 (`Ch02.Refactor.sln`):** Refactoring SOLID, 4 GoF patterns và xUnit AAA ([solid-analysis.md](docs/solid-analysis.md)).
- **Ch03 (lịch sử Git / PR #3):** Clean Architecture skeleton và REST API InMemory.
- **Ch04 (lịch sử Git / PR #4):** EF Core, PostgreSQL, Dapper, DTO, phân trang, ProblemDetails và Serilog.
