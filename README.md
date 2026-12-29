# EduHub — Ch01: Phân tích yêu cầu và Domain Modeling

Bài tập Chương 1 học phần **IN4211 · Phát triển phần mềm hướng đối tượng** (HĐ1.3 — CLO1, CLO4, CLO5).

- **Sinh viên:** Nguyễn Huỳnh Phúc Thịnh
- **MSSV:** `0024417329`
- **Nhánh nộp bài:** `ch01/0024417329`
- **Nền tảng:** .NET 10 (`net10.0`), C#, Nullable enabled

## Thiết kế domain (5 class chính)

Tất cả entity đều tuân thủ **đóng gói (Encapsulation)**: thuộc tính dùng `private set`, constructor `private`, khởi tạo thông qua static factory `Create(...)` có kiểm tra dữ liệu, không dùng magic string (dùng hằng số `RegistrationStatus` và `CheckInMethod`).

| Class | Vai trò | Thuộc tính chính | Luật nghiệp vụ & hành vi |
|---|---|---|---|
| `Member` | Thành viên sinh viên | `Id`, `Name`, `Email`, `StudentCode`, `JoinedAt` | `Create()` kiểm tên/MSSV không trống, email chứa `'@'` (trim + chữ thường); `IsActive()`, `ToString()` |
| `Club` | Câu lạc bộ sinh viên | `Id`, `Name`, `Description`, `CreatedAt`, `Members` (`IReadOnlyList<Member>`) | `Create()` kiểm tên không trống; `AddMember()` chặn `null` và trùng `Id`; `MemberCount()` |
| `Event` | Sự kiện do CLB tổ chức | `Id`, `ClubId` (FK), `Title`, `Date`, `Capacity`, `IsOnline` | `Create()` kiểm tiêu đề không trống (`ArgumentException`), `capacity > 0` (`ArgumentOutOfRangeException`); `HasCapacity()` kiểm `< Capacity` |
| `Registration` | Phiếu đăng ký (bảng nối M:N) | `Id`, `MemberId` (FK), `EventId` (FK), `RegisteredAt`, `Status` | Dùng hằng số `RegistrationStatus` (`Pending`, `Confirmed`, `Cancelled`); `Confirm()` chỉ từ `Pending`; `Cancel()` chặn khi đã `Cancelled` |
| `CheckIn` | Điểm danh thực tế (1–1) | `Id`, `RegistrationId` (FK), `CheckedInAt`, `Method` | Dùng hằng số `CheckInMethod` (`Manual`, `QrCode`); `Create()` chỉ cho phép khi `Registration.Status == Confirmed` và chỉ lưu `registration.Id`; `Summary()` |

## Tài liệu phân tích & thiết kế

- [User Stories (7 story, 3 vai trò)](docs/user-stories.md)
- [Sơ đồ lớp sơ bộ (Mermaid)](docs/class-diagram.md)

## Cấu trúc dự án

```text
├── Ch01.Console.sln
├── Ch01.Console/
│   ├── Ch01.Console.csproj
│   ├── Program.cs
│   └── Domain/
│       ├── Member.cs
│       ├── Club.cs
│       ├── Event.cs
│       ├── Registration.cs
│       └── CheckIn.cs
├── docs/
│   ├── user-stories.md
│   └── class-diagram.md
└── README.md
```

## Cách build và chạy

```bash
dotnet build Ch01.Console.sln
dotnet run --project Ch01.Console
```

## Kết quả chạy demo

![Kết quả chạy demo Ch01](docs/demo-ch01.png)

> *Lưu ý:* Chụp màn hình kết quả lệnh `dotnet run --project Ch01.Console` và lưu thành `docs/demo-ch01.png` trước khi mở Pull Request.

Luồng demo trong `Program.cs` thực hiện đủ 7 bước:
1. Tạo CLB `Tech Club`.
2. Tạo 3 thành viên và thêm vào CLB.
3. Tạo sự kiện `Workshop AI` (sức chứa 50, trực tiếp).
4. 2 thành viên đăng ký (kiểm tra `HasCapacity`) và `Confirm()`.
5. 1 thành viên check-in bằng `CheckInMethod.QrCode`.
6. In báo cáo tham dự (số đăng ký / sức chứa, số check-in, trạng thái từng người).
7. Demo vi phạm luật nghiệp vụ (`Cancel()` rồi gọi lại `Confirm()`), bắt đúng `InvalidOperationException`.
