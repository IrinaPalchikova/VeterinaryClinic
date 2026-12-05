using System.Collections.Generic;

namespace VeterinaryClinic.Entities;

public class Appointment : BaseEntity
{
    public Guid PetId { get; set; }
    public Guid VeterinarianId { get; set; }

    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public string Status { get; set; } = null!;
    public string? Comment { get; set; }

    public Pet Pet { get; set; } = null!;
    public User Veterinarian { get; set; } = null!;

    public MedicalRecord? MedicalRecord { get; set; }
    public ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();
}