Tiêu đề: refactor: split ClubManager using SOLID and design patterns

## What
- Tách ClubManager thành ClubService, EventService, ReportService và các repository.
- Áp dụng Factory, Decorator, Strategy, Observer.
- Hoàn thiện Domain và thêm unit test xUnit.

## Why
ClubManager vi phạm SRP, OCP, DIP (xem docs/solid-analysis.md).

## How to test
    dotnet build Ch02.Refactor.sln
    dotnet test Ch02.Refactor.sln
    dotnet run --project Ch02.Refactor

## Nhận xét review (dán vào 2 dòng code tương ứng trên PR)
1. ClubService.cs, constructor: hai tham số cùng kiểu INotificationService (email, slack) dễ truyền nhầm thứ tự; về sau nên gom vào một lớp hoặc dùng factory.
2. EventService.cs, vòng lặp observer: nếu một observer ném lỗi thì các observer sau không được gọi; có thể bọc try/catch và ghi log.
