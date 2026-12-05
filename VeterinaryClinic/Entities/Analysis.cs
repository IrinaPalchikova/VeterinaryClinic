namespace VeterinaryClinic.Entities;

public class Analysis : BaseEntity
{
    public Guid MedicalRecordId { get; set; }
    public Guid ServiceId { get; set; }

    public DateTime AssignmentDate { get; set; }
    public DateTime? PerformanceDate { get; set; }

    public string Status { get; set; } = null!;
    public string? Result { get; set; }
    public string? Comment { get; set; }

    public MedicalRecord MedicalRecord { get; set; } = null!;
    public Service Service { get; set; } = null!;
}