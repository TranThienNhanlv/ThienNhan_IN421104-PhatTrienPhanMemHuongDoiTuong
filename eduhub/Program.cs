using System.Text;
using EduHub.Domain;

Console.OutputEncoding = Encoding.UTF8;

// 1. Tạo CLB
var club = Club.Create("CLB Lập trình", "Học và chia sẻ kỹ năng lập trình");
Console.WriteLine($"1. Đã tạo {club.Name}");

// 2. Thêm 3 thành viên
var an = Member.Create("Nguyễn Văn An", "an@example.com", "SV001");
var binh = Member.Create("Trần Thị Bình", "binh@example.com", "SV002");
var chi = Member.Create("Lê Minh Chí", "chi@example.com", "SV003");
var members = new List<Member> { an, binh, chi };
foreach (var m in members) club.AddMember(m);
Console.WriteLine($"2. CLB có {club.MemberCount()} thành viên");

// 3. Tạo sự kiện
var ev = Event.Create(club.Id, "Workshop Git và GitHub", DateTime.Now.AddDays(7), capacity: 3);
Console.WriteLine($"3. Đã tạo sự kiện: {ev.Title} ({ev.Date:dd/MM/yyyy}, {ev.Capacity} chỗ)");

// 4. Đăng ký (Pending)
var registrations = new List<Registration>();
foreach (var m in members)
    registrations.Add(Registration.Create(m, ev, registrations));
Console.WriteLine($"4. Đã tạo {registrations.Count} phiếu đăng ký (Pending)");

// 5. Xác nhận
foreach (var r in registrations) r.Confirm();
Console.WriteLine("5. Đã xác nhận các phiếu (Confirmed)");

// 6. Check-in qua QR (mô phỏng), An và Bình có mặt
var checkIns = new List<CheckIn>
{
    CheckIn.Create(registrations[0], CheckInMethod.Qr),
    CheckIn.Create(registrations[1], CheckInMethod.Qr)
};
Console.WriteLine($"6. Đã check-in {checkIns.Count} người");

// 7. Báo cáo tham dự
Console.WriteLine("7. BÁO CÁO THAM DỰ");
PrintReport();

// 8. Thử vi phạm luật nghiệp vụ
Console.WriteLine("8. THỬ VI PHẠM LUẬT");
var dung = Member.Create("Phạm Quốc Dũng", "dung@example.com", "SV004");
Try("Email sai", () => Member.Create("Test", "abc", "SV999"));
Try("Tham gia CLB hai lần", () => club.AddMember(an));
Try("Sức chứa bằng 0", () => Event.Create(club.Id, "Seminar", DateTime.Now, 0));
Try("Đăng ký trùng", () => Registration.Create(an, ev, registrations));
Try("Đăng ký khi hết chỗ", () => Registration.Create(dung, ev, registrations));
Try("Check-in hai lần", () => CheckIn.Create(registrations[0]));
Try("Huỷ sau khi check-in", () => registrations[0].Cancel());

registrations[2].Cancel();
Console.WriteLine($"   {chi.Name} huỷ phiếu, trống 1 chỗ");
Try("Check-in phiếu đã huỷ", () => CheckIn.Create(registrations[2]));
Try("Xác nhận phiếu đã huỷ", () => registrations[2].Confirm());

var dungRegistration = Registration.Create(dung, ev, registrations);
registrations.Add(dungRegistration);
Console.WriteLine($"   {dung.Name} đăng ký vào chỗ trống ({dungRegistration.Status})");
Try("Check-in phiếu chưa xác nhận", () => CheckIn.Create(dungRegistration));

chi.Deactivate();
Console.WriteLine($"   Admin ngừng {chi.Name}, còn hoạt động: {chi.IsActive()}");
Try("Người đã ngừng đăng ký lại", () => Registration.Create(chi, ev, registrations));
Console.WriteLine($"   Lịch sử của {chi.Name}: {registrations.Count(r => r.MemberId == chi.Id)} phiếu");

void PrintReport()
{
    var active = registrations
        .Where(r => r.EventId == ev.Id && r.Status != RegistrationStatus.Cancelled)
        .ToList();

    Console.WriteLine($"   Sự kiện : {ev.Title}");
    Console.WriteLine($"   Đăng ký : {active.Count}/{ev.Capacity}");
    Console.WriteLine($"   Có mặt  : {checkIns.Count}/{active.Count}");

    foreach (var r in active)
    {
        var member = members.Single(m => m.Id == r.MemberId);
        var checkIn = checkIns.SingleOrDefault(c => c.RegistrationId == r.Id);
        Console.WriteLine($"   - {member.StudentCode} {member.Name}: {checkIn?.Summary() ?? "Chưa check-in"}");
    }
}

void Try(string label, Action action)
{
    try
    {
        action();
        Console.WriteLine($"   [LỖI] {label}: không bị chặn");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"   [Đã chặn] {label}: {ex.Message}");
    }
}
