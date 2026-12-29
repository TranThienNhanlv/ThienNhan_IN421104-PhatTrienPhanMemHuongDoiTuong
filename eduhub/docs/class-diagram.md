# Sơ đồ lớp EduHub

```mermaid
classDiagram
    class Member {
        +Guid Id «PK»
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        +MemberStatus Status
        +Create()$ Member
        +IsActive() bool
        +Deactivate()
    }
    class Club {
        +Guid Id «PK»
        +string Name
        +string Description
        +DateTime CreatedAt
        +IReadOnlyList~Member~ Members
        +Create()$ Club
        +AddMember(Member)
        +MemberCount() int
    }
    class Event {
        +Guid Id «PK»
        +Guid ClubId «FK»
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        +Create()$ Event
        +HasCapacity(int) bool
    }
    class Registration {
        +Guid Id «PK»
        +Guid MemberId «FK»
        +Guid EventId «FK»
        +DateTime RegisteredAt
        +RegistrationStatus Status
        +bool IsCheckedIn
        +Create()$ Registration
        +Confirm()
        +Cancel()
    }
    class CheckIn {
        +Guid Id «PK»
        +Guid RegistrationId «FK»
        +DateTime CheckedInAt
        +CheckInMethod Method
        +Create()$ CheckIn
        +Summary() string
    }

    Club "*" -- "*" Member : tham gia
    Club "1" -- "*" Event : tổ chức
    Member "1" -- "*" Registration : đăng ký
    Event "1" -- "*" Registration : nhận
    Registration "1" -- "0..1" CheckIn : điểm danh
```

Quan hệ nhiều - nhiều giữa Club và Member sẽ dùng bảng trung gian ClubMember (làm ở Chương 4).
