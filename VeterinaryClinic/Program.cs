using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Data;

var options = new DbContextOptionsBuilder<VeterinaryClinicContext>()
    .UseNpgsql("Host=localhost;Port=5432;Database=vet_clinic;Username=irinapalcikova")
    .Options;

using var db = new VeterinaryClinicContext(options);

Console.WriteLine("Подключение к базе данных...");
Console.WriteLine($"Статус подключения: {db.Database.CanConnect()}");