using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VeterinaryClinic.Data;

namespace VeterinaryClinic.Data;

public class VeterinaryClinicContextFactory
    : IDesignTimeDbContextFactory<VeterinaryClinicContext>
{
    public VeterinaryClinicContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<VeterinaryClinicContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=vet_clinic;Username=irinapalcikova")
            .Options;

        return new VeterinaryClinicContext(options);
    }
}