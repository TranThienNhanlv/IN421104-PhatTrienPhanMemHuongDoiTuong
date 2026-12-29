using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

// Composition root: nơi ráp các lớp cụ thể lại với nhau.
IAppLogger logger = new FileLogger("club-log.txt");
INotificationServiceFactory factory = new NotificationServiceFactory();
var email = factory.Create(NotificationChannel.Email);
var slack = factory.Create(NotificationChannel.Slack);

IClubRepository clubs = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository members = new InMemoryMemberRepository();
IEventRepository events = new InMemoryEventRepository();

IClubService clubService = new ClubService(clubs, members, email, slack, logger);
var eventService = new EventService(clubs, events);
eventService.Subscribe(new EmailNotifier(members, email));
eventService.Subscribe(new LogNotifier(logger));
IReportService reportService = new ReportService(clubs, members, logger);

var club = clubService.CreateClub("Tech Club", "Câu lạc bộ công nghệ", "president@gmail.com");
var member = clubService.AddMember(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");

var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));
eventService.Register(ev.Id, member.Id);
eventService.CheckIn(ev.Id, member.Id);

Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));
