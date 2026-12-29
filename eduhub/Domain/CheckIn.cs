namespace EduHub.Domain;

public enum CheckInMethod { Manual, Qr }

public class CheckIn
{
    public Guid Id { get; private set; }
    public Guid RegistrationId { get; private set; }   // khoá ngoại tới Registration
    public DateTime CheckedInAt { get; private set; }
    public CheckInMethod Method { get; private set; }

    private CheckIn(Guid registrationId, CheckInMethod method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.Now;
        Method = method;
    }

    public static CheckIn Create(Registration registration, CheckInMethod method = CheckInMethod.Manual)
    {
        ArgumentNullException.ThrowIfNull(registration);
        if (!Enum.IsDefined(method))
            throw new ArgumentException("Phương thức điểm danh không hợp lệ.");

        registration.MarkCheckedIn();
        return new CheckIn(registration.Id, method);
    }

    public string Summary() => $"Check-in lúc {CheckedInAt:HH:mm dd/MM/yyyy} ({Method})";
}
