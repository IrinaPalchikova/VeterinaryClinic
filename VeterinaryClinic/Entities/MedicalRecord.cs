using System.Collections.Generic;

namespace VeterinaryClinic.Entities;

public class MedicalRecord : BaseEntity
{
    public Guid AppointmentId { get; set; }

    public DateTime ExaminationDate { get; set; }
    public string? Symptoms { get; set; }
    public string Diagnosis { get; set; } = null!;
    public string? PrescribedTreatment { get; set; }
    public string? Recommendations { get; set; }

    public Appointment Appointment { get; set; } = null!;
    public ICollection<Analysis> Analyses { get; set; } = new List<Analysis>();
}