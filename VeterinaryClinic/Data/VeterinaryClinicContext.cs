
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Data;

public class VeterinaryClinicContext : DbContext
{
    public VeterinaryClinicContext(DbContextOptions<VeterinaryClinicContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<AppointmentService> AppointmentServices => Set<AppointmentService>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .Property(u => u.RegistrationDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Pet>()
            .Property(p => p.BirthDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Appointment>()
            .Property(a => a.AppointmentDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<MedicalRecord>()
            .Property(m => m.ExaminationDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Analysis>()
            .Property(a => a.AssignmentDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Analysis>()
            .Property(a => a.PerformanceDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Review>()
            .Property(r => r.ReviewDate)
            .HasColumnType("timestamp without time zone");

        modelBuilder.Entity<Pet>()
            .HasOne(p => p.User)
            .WithMany(u => u.Pets)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany(u => u.AppointmentsAsVeterinarian)
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MedicalRecord>()
            .HasOne(m => m.Appointment)
            .WithOne(a => a.MedicalRecord)
            .HasForeignKey<MedicalRecord>(m => m.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AppointmentService>()
            .HasOne(a => a.Appointment)
            .WithMany(a => a.AppointmentServices)
            .HasForeignKey(a => a.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AppointmentService>()
            .HasOne(a => a.Service)
            .WithMany(s => s.AppointmentServices)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AppointmentService>()
            .HasIndex(a => new { a.AppointmentId, a.ServiceId })
            .IsUnique();

        modelBuilder.Entity<Analysis>()
            .HasOne(a => a.MedicalRecord)
            .WithMany(m => m.Analyses)
            .HasForeignKey(a => a.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Analysis>()
            .HasOne(a => a.Service)
            .WithMany(s => s.Analyses)
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Client)
            .WithMany(u => u.ReviewsWritten)
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Veterinarian)
            .WithMany(u => u.ReviewsAbout)
            .HasForeignKey(r => r.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Moderator)
            .WithMany(u => u.ReviewsModerated)
            .HasForeignKey(r => r.ModeratorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Reviews_Rating",
                "\"Rating\" >= 1 AND \"Rating\" <= 5"));
    }
}
