namespace EduHub.Domain;

public enum RegistrationStatus { Pending, Confirmed, Cancelled }

public class Registration
{
    public Guid Id { get; private set; }
    public Guid MemberId { get; private set; }   // khoá ngoại tới Member
    public Guid EventId { get; private set; }    // khoá ngoại tới Event
    public DateTime RegisteredAt { get; private set; }
    public RegistrationStatus Status { get; private set; }
    public bool IsCheckedIn { get; private set; }

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.Now;
        Status = RegistrationStatus.Pending;
    }

    // existing: các phiếu đã có, dùng để chặn đăng ký trùng và kiểm tra chỗ
    public static Registration Create(Member member, Event ev, IEnumerable<Registration> existing)
    {
        ArgumentNullException.ThrowIfNull(member);
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(existing);

        if (!member.IsActive())
            throw new InvalidOperationException("Thành viên đã ngừng hoạt động, không thể đăng ký.");

        var active = existing
            .Where(r => r.EventId == ev.Id && r.Status != RegistrationStatus.Cancelled)
            .ToList();

        if (active.Any(r => r.MemberId == member.Id))
            throw new InvalidOperationException($"{member.Name} đã đăng ký sự kiện này.");
        if (!ev.HasCapacity(active.Count))
            throw new InvalidOperationException("Sự kiện đã hết chỗ.");

        return new Registration(member.Id, ev.Id);
    }

    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
            throw new InvalidOperationException($"Không thể xác nhận phiếu ở trạng thái {Status}.");
        Status = RegistrationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
            throw new InvalidOperationException("Phiếu đã được huỷ trước đó.");
        if (IsCheckedIn)
            throw new InvalidOperationException("Đã điểm danh, không thể huỷ phiếu.");
        Status = RegistrationStatus.Cancelled;
    }

    // internal: được CheckIn.Create() gọi để mỗi phiếu chỉ điểm danh một lần
    internal void MarkCheckedIn()
    {
        if (Status != RegistrationStatus.Confirmed)
            throw new InvalidOperationException("Chỉ phiếu Confirmed mới được check-in.");
        if (IsCheckedIn)
            throw new InvalidOperationException("Phiếu này đã check-in rồi.");
        IsCheckedIn = true;
    }
}
