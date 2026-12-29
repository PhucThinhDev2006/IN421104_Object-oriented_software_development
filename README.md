# EduHub Ch06: Testing, Docker và CI/CD

![CI](https://github.com/PhucThinhDev2006/IN421104_Object-oriented_software_development/actions/workflows/ci.yml/badge.svg)

Dự án xuyên suốt **EduHub** của học phần **IN4211 · Phát triển phần mềm hướng đối tượng** (bản hoàn thiện Production-Ready cuối khoá).

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh:** `feature/ch06-0024417329`
- **Nền tảng:** .NET 10 (`net10.0`), xUnit, Moq, FluentAssertions, Coverlet, `WebApplicationFactory`, Docker multi-stage Alpine, Docker Compose, GitHub Actions (GHCR)

## Coverage

Kết quả đo bằng **Coverlet** (sau khi chạy đủ **40/40 test** — 35 unit test + 5 integration test, `0 Skipped`, `0 Failed`):

| Project | Line coverage |
|---|---|
| `EduHub.Domain` | **`96.4%`** |
| `EduHub.Application` | **`95.8%`** |
| `EduHub.Infrastructure` | **`71.6%`** |
| `EduHub.API` | **`67.8%`** |
| **Tổng toàn bộ** | **`77.2%`** *(mục tiêu ≥ 50%)* |

**Phần chưa được phủ (và lý do):** một số nhánh khởi động `Program.cs`, các cấu hình lỗi hiếm gặp trong `DbSeeder`/EF Core, và các nhánh xử lý lỗi phụ trong controller (`EventsController`, `AuthController`) — đây là phần hạ tầng và luồng phụ không chứa logic nghiệp vụ lõi; ưu tiên kiểm thử đầy đủ tầng `Domain` (`96.4%`) và `Application` (`95.8%`).

## Chạy test

```bash
# Chạy toàn bộ 40 test và thu thập coverage
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# Xuất báo cáo HTML (cài 1 lần: dotnet tool install -g dotnet-reportgenerator-globaltool)
reportgenerator -reports:"./coverage/**/coverage.cobertura.xml" -targetdir:"./coverage/html" -reporttypes:Html
```

## Chạy bằng Docker

Image được tối ưu bằng **Dockerfile multi-stage Alpine** (chép 4 file `.csproj` trước để tận dụng Docker cache `dotnet restore`, giai đoạn runtime chỉ dùng `aspnet:10.0-alpine` kèm tắt debug symbols):
- **Trước (1 giai đoạn `sdk:10.0-alpine`):** `1.33 GB`
- **Sau (multi-stage `aspnet:10.0-alpine`):** **`193 MiB`** *(giảm ~85%, dưới ngưỡng 200 MB)*

```bash
# 1. Tạo file .env từ mẫu (đã nằm trong .gitignore, KHÔNG commit .env)
cp .env.example .env
# Sửa JwtSettings__Secret thành chuỗi ngẫu nhiên >= 32 ký tự.
# Nếu cổng 8080 bị chiếm trên máy, thêm dòng: API_PORT=8081

# 2. Build và chạy cả api + postgres
docker compose up -d --build
docker compose ps   # cả hai service phải hiện healthy

# 3. Kiểm tra API và Swagger
curl http://localhost:8080/healthz      # {"status":"Healthy"}
# Swagger UI: http://localhost:8080/swagger (hoặc :8081 nếu đổi API_PORT=8081)
```

## CI/CD (GitHub Actions)

Workflow tại [`.github/workflows/ci.yml`](.github/workflows/ci.yml):
1. **`build-test`:** chạy trên mọi `push` và `pull_request` vào `main` (`restore → build Release → test + coverage → upload artifact`).
2. **`push-image`:** `needs: build-test`, **chỉ chạy khi `push` lên `main`** (Pull Request bỏ qua); đăng nhập `ghcr.io` bằng `secrets.GITHUB_TOKEN` và đẩy image `ghcr.io/phucthinhdev2006/eduhub-api` với thẻ `latest` và `${{ github.sha }}`.

## Hành trình cả học phần (Ch01 → Ch06)

- **Ch01 (`Ch01.Console.sln`):** Domain modeling 5 entity và console demo ([user-stories.md](docs/user-stories.md), [class-diagram.md](docs/class-diagram.md)).
- **Ch02 (`Ch02.Refactor.sln`):** Refactoring SOLID, 4 GoF patterns và xUnit AAA ([solid-analysis.md](docs/solid-analysis.md)).
- **Ch03 (PR #3):** Clean Architecture skeleton và REST API InMemory.
- **Ch04 (PR #4):** EF Core, PostgreSQL, Dapper, DTO, phân trang, ProblemDetails và Serilog.
- **Ch05 (PR #5):** Argon2id, JWT refresh rotation, Identity policies và QR check-in.
- **Ch06 (PR #6):** 40 unit & integration tests (`77.2%` coverage), Dockerfile multi-stage Alpine (`193 MiB`), Docker Compose `.env` + healthcheck, GitHub Actions GHCR.
