namespace VeterinaryClinic.Entities;

public class Pet : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Sex { get; set; } = null!;
    public string AnimalType { get; set; } = null!;
    public string? Breed { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Notes { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}