# Sơ đồ lớp sơ bộ — EduHub

Khoá chính (`PK`) của cả 5 entity đều là `Guid Id`. Các thuộc tính chỉ cho phép chỉnh sửa bên trong class (`private set`) thông qua các phương thức nghiệp vụ và static factory `Create()`.

```mermaid
classDiagram
    class Member {
        +Guid Id
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +MemberStatus Status
        -Member(name, email, studentCode)
        +Create(name, email, studentCode)$ Member
        +IsActive() bool
        +Deactivate() void
        +ToString() string
    }

    class Club {
        +Guid Id
        +string Name
        +string Description
        +DateTime CreatedAt
        -List~Member~ _members
        +IReadOnlyList~Member~ Members
        -Club(name, description)
        +Create(name, description)$ Club
        +AddMember(member) void
        +MemberCount() int
    }

    class Event {
        +Guid Id
        +Guid ClubId
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        -Event(clubId, title, date, capacity, isOnline)
        +Create(clubId, title, date, capacity, isOnline)$ Event
        +HasCapacity(registeredCount) bool
    }

    class Registration {
        +Guid Id
        +Guid MemberId
        +Guid EventId
        +DateTime RegisteredAt
        +string Status
        -Registration(memberId, eventId)
        +Create(memberId, eventId)$ Registration
        +Confirm() void
        +Cancel() void
    }

    class CheckIn {
        +Guid Id
        +Guid RegistrationId
        +DateTime CheckedInAt
        +string Method
        -CheckIn(registrationId, method)
        +Create(registration, method)$ CheckIn
        +Summary() string
    }

    Member "*" -- "*" Club : tham gia
    Club "1" --> "*" Event : tổ chức
    Member "1" --> "*" Registration : đăng ký
    Event "1" --> "*" Registration : có phiếu
    Registration "1" --> "0..1" CheckIn : điểm danh
```

> *Lưu ý:* Ký hiệu `$` ở cuối `Create(...)$` trong Mermaid nghĩa là phương thức `static`.

## Bảng quan hệ và khoá ngoại (FK)

| Quan hệ | Loại | Khoá ngoại (FK) | Ghi chú |
|---|---|---|---|
| `Member` — `Club` | `*` — `*` | Bảng trung gian `ClubMember` | Tạm giữ danh sách trong `Club`; sang Ch04 sẽ tách bảng nối với EF Core |
| `Club` — `Event` | `1` — `*` | `Event.ClubId` | Một CLB tổ chức nhiều sự kiện |
| `Member` — `Registration` | `1` — `*` | `Registration.MemberId` | Một thành viên có nhiều phiếu đăng ký |
| `Event` — `Registration` | `1` — `*` | `Registration.EventId` | Một sự kiện có nhiều phiếu đăng ký |
| `Registration` — `CheckIn` | `1` — `0..1` | `CheckIn.RegistrationId` | Mỗi phiếu tối đa 1 lần check-in (chỉ khi `Confirmed`) |

> **Quy tắc thiết kế:** Trong quan hệ `1` — `*`, luôn đặt khoá ngoại (FK) ở phía **"nhiều"**. Trong quan hệ `1` — `0..1`, đặt FK ở phía **tùy chọn** (`CheckIn`).