namespace VeterinaryClinic.Entities;

public class Review : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid VeterinarianId { get; set; }
    public Guid? ModeratorId { get; set; }

    public int Rating { get; set; }
    public string? ReviewText { get; set; }
    public DateTime ReviewDate { get; set; }
    public string Status { get; set; } = null!;

    public User Client { get; set; } = null!;
    public User Veterinarian { get; set; } = null!;
    public User? Moderator { get; set; }
}