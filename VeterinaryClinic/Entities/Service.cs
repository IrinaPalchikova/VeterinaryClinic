using System.Collections.Generic;

namespace VeterinaryClinic.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public decimal Cost { get; set; }
    public string? Description { get; set; }

    public ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();
    public ICollection<Analysis> Analyses { get; set; } = new List<Analysis>();
}