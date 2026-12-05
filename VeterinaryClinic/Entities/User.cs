using System.Collections.Generic;

namespace VeterinaryClinic.Entities;

public class User : BaseEntity
{
    public string Surname { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? Patronymic { get; set; }

    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string PasswordHash { get; set; } = null!;

    public DateTime RegistrationDate { get; set; }
    public bool IsActive { get; set; }
    public string Role { get; set; } = null!;

    public string? Specialization { get; set; }
    public int? WorkExperience { get; set; }
    public string? Qualification { get; set; }

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    public ICollection<Appointment> AppointmentsAsVeterinarian { get; set; } = new List<Appointment>();

    public ICollection<Review> ReviewsWritten { get; set; } = new List<Review>();
    public ICollection<Review> ReviewsAbout { get; set; } = new List<Review>();
    public ICollection<Review> ReviewsModerated { get; set; } = new List<Review>();
}