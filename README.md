<div align="center">

# EduHub

**Hệ thống Quản lý Câu lạc bộ, Sự kiện & Điểm danh QR**
*Dự án xuyên suốt học phần **IN4211 · Phát triển phần mềm hướng đối tượng***

[![CI](https://github.com/PhucThinhDev2006/IN421104_Object-oriented_software_development/actions/workflows/ci.yml/badge.svg)](https://github.com/PhucThinhDev2006/IN421104_Object-oriented_software_development/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Multi--stage%20Alpine-2496ED?logo=docker&logoColor=white)
![Tests](https://img.shields.io/badge/Tests-40%2F40%20Passed-2EA44F)
![Coverage](https://img.shields.io/badge/Coverage-77.2%25-brightgreen)

[Tổng quan](#thông-tin-học-phần--sinh-viên) · [Kiến trúc](#kiến-trúc-hệ-thống) · [API Endpoints](#api-endpoints) · [Chạy dự án](#hướng-dẫn-cài-đặt--chạy) · [Kiểm thử](#kiểm-thử--độ-bao-phủ) · [CI/CD](#cicd-pipeline) · [Hành trình](#hành-trình-thực-hành-ch01--ch06)

</div>

---

## Thông tin học phần & sinh viên

| Mục | Chi tiết |
|---|---|
| **Học phần** | IN4211 · Phát triển phần mềm hướng đối tượng |
| **Sinh viên** | Nguyễn Huỳnh Phúc Thịnh |
| **MSSV** | `0024417329` |
| **GitHub** | [@PhucThinhDev2006](https://github.com/PhucThinhDev2006) |
| **Repository** | `IN421104_Object-oriented_software_development` |
| **Công nghệ chính** | .NET 10 (`net10.0`), ASP.NET Core Web API, EF Core, PostgreSQL 16, Identity, Argon2id, JWT, xUnit, Moq, Coverlet, Docker, GitHub Actions |

---

## Kiến trúc hệ thống

Solution `EduHub.sln` tuân theo **Clean Architecture** gồm 4 tầng tách biệt rõ trách nhiệm (hướng phụ thuộc đi vào trong — tầng lõi `Domain` không phụ thuộc framework hay cơ sở dữ liệu):

```mermaid
flowchart LR
    Client["Client / Swagger / Web"] --> API["EduHub.API\n(Controllers, Policies, JWT, Swagger)"]
    API --> App["EduHub.Application\n(Use Cases, Commands, Queries, Abstractions)"]
    API --> Infra["EduHub.Infrastructure\n(EF Core, Identity, Argon2id, JWT, QR)"]
    App --> Domain["EduHub.Domain\n(Entities, Roles, Repository Interfaces)"]
    Infra --> App
    Infra --> Domain
    Infra --> DB[("PostgreSQL 16\n(hoặc InMemory khi dev/test)")]
```

| Layer | Trách nhiệm chính |
|---|---|
| `EduHub.Domain` | 5 entity & luật nghiệp vụ lõi (`Club`, `Event`, `Registration`, `CheckIn`, `RefreshToken`), hằng số `Roles` / `AppClaims` và interface repository |
| `EduHub.Application` | Các use case theo hướng Command/Query (`CreateClub`, `GetClubs`, `GetClubById`, `CreateEvent`, `RegisterForEvent`, `Login`, `Refresh`, `CheckInService`) và abstractions |
| `EduHub.Infrastructure` | `EduHubDbContext`, `DbSeeder`, triển khai repository, `Argon2PasswordHasher`, `IdentityArgon2Hasher`, `JwtTokenService`, `QrTokenService` |
| `EduHub.API` | REST Controllers (`Auth`, `Clubs`, `Events`), Authorization Policies (`AdminOnly`, `CanIssueQr`), CORS, Rate Limiting, HSTS/HTTPS, Swagger Bearer Auth và `/healthz` |
| `EduHub.Tests` | Unit test (xUnit + Moq) và Integration test (`WebApplicationFactory<Program>`) |

---

## API Endpoints

Tài liệu tương tác đầy đủ có sẵn tại **`/swagger`** (hỗ trợ nút **Authorize** dán JWT access token).

### Authentication (`/api/auth`)

| Method | Endpoint | Phân quyền | Mô tả |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Đăng ký tài khoản mới (hash mật khẩu bằng Argon2id) |
| `POST` | `/api/auth/login` | Public | Đăng nhập, cấp cặp JWT access token + refresh token |
| `POST` | `/api/auth/refresh` | Public | Xoay vòng refresh token, cấp token mới |
| `POST` | `/api/auth/logout` | Public | Thu hồi refresh token |
| `GET` | `/api/auth/me` | Authenticated | Xem thông tin tài khoản hiện tại từ claim JWT |

### Clubs (`/api/clubs`)

| Method | Endpoint | Phân quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/clubs` | Authenticated | Lấy danh sách câu lạc bộ |
| `GET` | `/api/clubs/{id:guid}` | Authenticated | Xem chi tiết câu lạc bộ theo ID |
| `POST` | `/api/clubs` | `AdminOnly` | Tạo câu lạc bộ mới (`201 Created` / `400 Bad Request`) |
| `DELETE` | `/api/clubs/{id:guid}` | `AdminOnly` | Xoá câu lạc bộ (`Member` nhận `403 Forbidden`) |

### Events & Check-in (`/api/events`)

| Method | Endpoint | Phân quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/events` | Authenticated | Lấy danh sách sự kiện |
| `DELETE` | `/api/events/{id:guid}` | `AdminOnly` | Xoá sự kiện |
| `POST` | `/api/events/{id:guid}/register` | Authenticated | Đăng ký tham gia sự kiện |
| `POST` | `/api/events/{id:guid}/generate-qr` | `CanIssueQr` | Phát hành mã QR có chữ ký HMAC (Admin hoặc claim `permission=qr.issue`) |
| `POST` | `/api/events/{id:guid}/checkin` | Authenticated | Điểm danh sự kiện bằng mã QR |

### System Health

| Method | Endpoint | Phân quyền | Mô tả |
|---|---|---|---|
| `GET` | `/healthz` | Public | Endpoint kiểm tra trạng thái cho Docker healthcheck (`{"status":"Healthy"}`) |

> **Bảo mật tích hợp:** Argon2id (thay thế PBKDF2 mặc định của Identity), `ClockSkew = Zero`, refresh token rotation, CORS policy `EduHubWeb`, Rate Limiting (`auth`: 10 req/phút/IP; `checkin`: 20 req/phút/người dùng), HSTS & HTTPS redirection ngoài môi trường Development.

---

## Hướng dẫn cài đặt & chạy

### Yêu cầu môi trường
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (nếu chạy bằng Compose)

### Cách 1: Chạy bằng Docker Compose (khuyến nghị)

```bash
# 1. Tạo file .env từ mẫu (đã nằm trong .gitignore — TUYỆT ĐỐI KHÔNG commit .env)
cp .env.example .env

# 2. Mở .env và cập nhật:
#    DB_PASSWORD=<mật-khẩu-postgres>
#    JwtSettings__Secret=<chuỗi-ngẫu-nhiên-tối-thiểu-32-ký-tự>
#    API_PORT=8081   # tuỳ chọn nếu cổng 8080 trên máy đang bị chiếm

# 3. Build và khởi chạy api + postgres
docker compose up -d --build

# 4. Kiểm tra trạng thái container (cả hai phải hiện "healthy")
docker compose ps

# 5. Kiểm tra endpoint (thay 8080 bằng API_PORT nếu đã đổi)
curl http://localhost:8080/healthz
# -> {"status":"Healthy"}
# Swagger UI: http://localhost:8080/swagger

# 6. Tắt dịch vụ khi hoàn tất
docker compose down
```

### Cách 2: Chạy local bằng .NET CLI (InMemory DB)

Khi không cấu hình `ConnectionStrings:DefaultConnection`, API tự dùng EF Core InMemory để tiện phát triển và thử nghiệm nhanh:

```bash
# Cấu hình JWT secret bằng User Secrets (không ghi vào appsettings.json)
dotnet user-secrets set "JwtSettings:Secret" "<chuỗi-ngẫu-nhiên-dài-ít-nhất-32-ký-tự>" --project EduHub.API

# Build và chạy API
dotnet build EduHub.sln
dotnet run --project EduHub.API
```

### Tối ưu Docker Image (Multi-stage Alpine)

[EduHub.API/Dockerfile](EduHub.API/Dockerfile) tách rõ giai đoạn build (`sdk:10.0-alpine`) và giai đoạn runtime (`aspnet:10.0-alpine`), chép riêng 4 file `.csproj` trước để tận dụng Docker layer cache cho `dotnet restore`, và tắt debug symbols (`-p:DebugType=None -p:DebugSymbols=false`):

| Phiên bản | Base image | Kích thước | Ghi chú |
|---|---|---|---|
| Starter (1 stage) | `sdk:10.0-alpine` | `1.33 GB` | Mang theo toàn bộ SDK & mã nguồn |
| **Tối ưu (multi-stage)** | `aspnet:10.0-alpine` | **`193 MiB`** (`202 MB` decimal) | **Giảm ~85%**, nhỏ gọn hơn và giảm bề mặt tấn công |

---

## Kiểm thử & độ bao phủ

```bash
# Build bản Release
dotnet build EduHub.sln -c Release

# Chạy toàn bộ 40 test và thu thập coverage bằng Coverlet
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# (Tuỳ chọn) Xuất báo cáo HTML trực quan
# Cài 1 lần: dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/html" -reporttypes:Html
```

### Kết quả kiểm thử

- **Tổng số test:** **`40/40 Passed`** (`35` unit test + `5` integration test · `0 Failed` · `0 Skipped`)
- **Độ bao phủ dòng mã (Coverlet):**

| Project | Line coverage | Đánh giá |
|---|---|---|
| `EduHub.Domain` | **`96.4%`** | Phủ gần như toàn bộ luật nghiệp vụ lõi |
| `EduHub.Application` | **`95.8%`** | Phủ đầy đủ các command/query handler chính |
| `EduHub.Infrastructure` | **`71.6%`** | Đã phủ các luồng persistence, auth & QR chính |
| `EduHub.API` | **`67.8%`** | Kiểm thử tích hợp qua `WebApplicationFactory` |
| **Tổng toàn solution** | **`77.2%`** | Vượt mục tiêu học phần (`≥ 50%`) |

> **Phạm vi chưa phủ:** một số nhánh khởi động trong `Program.cs`, các nhánh lỗi hiếm gặp trong `DbSeeder`/EF Core và luồng phụ của controller (`EventsController`, `AuthController`).

---

## CI/CD Pipeline

Workflow tự động được khai báo tại [`.github/workflows/ci.yml`](.github/workflows/ci.yml):

```mermaid
flowchart LR
    Trigger["push / PR → main"] --> Build["build-test\n(restore → build Release → test + coverage)"]
    Build --> Artifact["Upload artifact\ncoverage-report"]
    Build -->|"chỉ khi push vào main"| Push["push-image\n(GHCR: latest & sha)"]
```

1. **`build-test`:** chạy trên mọi `push` và `pull_request` vào `main` — `dotnet restore` → `dotnet build -c Release` → `dotnet test` kèm Coverlet → upload artifact `coverage-report`.
2. **`push-image`:** phụ thuộc `build-test` (`needs: build-test`), **chỉ chạy khi `push` lên `main`** (PR tự động bỏ qua) — đăng nhập `ghcr.io` bằng `secrets.GITHUB_TOKEN` và đẩy image:
   - `ghcr.io/phucthinhdev2006/eduhub-api:latest`
   - `ghcr.io/phucthinhdev2006/eduhub-api:<github.sha>`

---

## Hành trình thực hành (Ch01 → Ch06)

| Chương | Pull Request / Solution | Trọng tâm kỹ thuật & kết quả | Tài liệu |
|---|---|---|---|
| **Ch01** | PR #1 · `Ch01.Console.sln` | Domain modeling 5 entity, encapsulation, XML docs, console demo | [user-stories.md](docs/user-stories.md) · [class-diagram.md](docs/class-diagram.md) · [demo-ch01.png](docs/demo-ch01.png) |
| **Ch02** | PR #2 · `Ch02.Refactor.sln` | Phân tích & tái cấu trúc theo SOLID, 4 GoF Design Patterns, xUnit AAA | [solid-analysis.md](docs/solid-analysis.md) |
| **Ch03** | PR #3 · `feature/ch03-skeleton` | Clean Architecture 4 tầng, REST API InMemory, Swagger UI | — |
| **Ch04** | PR #4 · `feature/ch04-0024417329` | EF Core, PostgreSQL Docker, migration, Dapper report, DTO, phân trang, `ProblemDetails`, Serilog | — |
| **Ch05** | PR #5 · `ch05/0024417329` | Argon2id, ASP.NET Core Identity, JWT + refresh token rotation, policy phân quyền, QR check-in | — |
| **Ch06** | PR #6 · `feature/ch06-0024417329` | 40 unit/integration tests (`77.2%` coverage), Dockerfile multi-stage (`193 MiB`), Compose `.env` + healthcheck, CI/CD GHCR | [ci.yml](.github/workflows/ci.yml) |

---

## Cấu trúc thư mục

```text
eduhub/
├── .github/workflows/ci.yml     # GitHub Actions CI/CD (build-test + push-image GHCR)
├── Ch01.Console/                # Ứng dụng Console Chương 1
├── Ch02.Refactor/               # Mã nguồn SOLID & Design Patterns Chương 2
├── Ch02.Refactor.Tests/         # Unit test Chương 2
├── EduHub.Domain/               # Entity, hằng số, repository interfaces
├── EduHub.Application/          # Use cases (Commands / Queries / Services)
├── EduHub.Infrastructure/       # EF Core, Identity, Argon2id, JWT, QR
├── EduHub.API/                  # Web API, Controllers, Policies, Dockerfile
├── EduHub.Tests/                # 40 unit & integration tests (xUnit, Moq, WebApplicationFactory)
├── docs/                        # User stories, class diagram, phân tích SOLID, ảnh demo
├── docker-compose.yml           # Điều phối api + postgres kèm healthcheck và .env
├── .env.example                 # Mẫu biến môi trường (KHÔNG chứa secret thật)
├── EduHub.sln                   # Solution chính (Ch03–Ch06)
├── Ch01.Console.sln             # Solution Chương 1
├── Ch02.Refactor.sln            # Solution Chương 2
└── README.md
```

---

## Quy ước Git & bảo mật

- Không commit trực tiếp lên `main`; mọi thay đổi thực hiện trên nhánh riêng và hợp nhất qua **Pull Request** có mô tả `What / Why / How to test`.
- Commit message tuân theo **Conventional Commits** (`feat`, `fix`, `test`, `build`, `ci`, `docs`, `chore`, `refactor`).
- Không bao giờ commit file `.env`, mật khẩu, connection string thật hoặc `JwtSettings:Secret` lên repository; luôn sử dụng `.env` (local, đã nằm trong `.gitignore`), `dotnet user-secrets` hoặc GitHub Secrets.
