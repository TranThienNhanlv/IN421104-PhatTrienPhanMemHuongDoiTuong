# Phân tích vi phạm SOLID trong ClubManager

Số dòng tính theo file `ClubManager.cs` của starter.

| # | Dòng | Nguyên lý | Vi phạm | Hậu quả | Cách sửa |
|---|------|-----------|---------|---------|----------|
| 1 | 28–116 | SRP | Một class quản lý CLB, thành viên, sự kiện, thông báo, log và báo cáo | Sửa một việc dễ làm hỏng việc khác | ClubService, EventService, ReportService |
| 2 | 35–64 | SRP | `CreateClub` vừa kiểm tra, lưu, ghi log, gửi thông báo | Method có nhiều lý do để thay đổi | `Club.Create`, repository, IAppLogger, INotificationService |
| 3 | 52–63 | OCP | if/else chọn thông báo theo Gmail, Yahoo | Thêm kiểu thông báo phải sửa method cũ | INotificationService + Factory |
| 4 | 103–113 | OCP | `PrintClubReport` chỉ in được một định dạng | Muốn xuất CSV phải sửa class | IReportStrategy |
| 5 | 48, 79, 94, 111 | DIP | Gọi thẳng `File.AppendAllText` | Không thay được nơi ghi log, test phải đụng file thật | IAppLogger |
| 6 | 30–31 | DIP | Phụ thuộc trực tiếp `List<T>` để lưu dữ liệu | Đổi sang cơ sở dữ liệu phải sửa nghiệp vụ | IClubRepository, IMemberRepository |
| 7 | 82–83, 96–97 | DIP, OCP | Gửi email, Slack bằng `Console.WriteLine` | Không thêm/bớt được người nhận tin | INotificationService, IEventObserver |

LSP và ISP: starter không có kế thừa hay interface nên không có vi phạm trực tiếp.
Khi refactor, interface được tách nhỏ (Reader/Repository, IEventService/IEventAttendance) để giữ ISP.
