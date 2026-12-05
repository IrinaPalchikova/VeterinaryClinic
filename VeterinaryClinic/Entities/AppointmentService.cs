namespace VeterinaryClinic.Entities;

public class AppointmentService : BaseEntity
{
    public Guid AppointmentId { get; set; }
    public Guid ServiceId { get; set; }

    public decimal CostAtTime { get; set; }
    public string? Comment { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public Service Service { get; set; } = null!;
}