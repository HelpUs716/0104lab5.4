using _0104lab5.Entity;


namespace _0104lab5.Data;

public static class DataSeeder
{
    public static void SeedDatabase(JournalDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Tariffs.Any()) return;

        var tariffs = new List<Tariff>
        {
            new() { ApartmentType = "Студия", CostPerSquareMeter = 120_000, UtilityCostPerPerson = 3_500 },
            new() { ApartmentType = "1-комнатная", CostPerSquareMeter = 130_000, UtilityCostPerPerson = 4_000 },
            new() { ApartmentType = "2-комнатная", CostPerSquareMeter = 140_000, UtilityCostPerPerson = 4_500 }
        };

        context.Tariffs.AddRange(tariffs);
        context.SaveChanges();

        if (context.Tenants.Any()) return;

        var tenants = new List<Tenant>
        {
            new() { FullName = "Иванов И.И.", ResidentsCount = 2, LivingArea = 35, ApartmentType = "Студия", TariffId = 1 },
            new() { FullName = "Петров П.П.", ResidentsCount = 3, LivingArea = 45, ApartmentType = "1-комнатная", TariffId = 2 }
        };

        context.Tenants.AddRange(tenants);
        context.SaveChanges();
    }
}