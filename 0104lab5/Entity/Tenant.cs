namespace _0104lab5.Entity;

public class Tenant
{
    public Tariff? Tariff { get; set; }
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int ResidentsCount { get; set; }
    public decimal LivingArea { get; set; }
    public string ApartmentType { get; set; } = string.Empty;
    public int TariffId { get; set; }

    public decimal CalculateUtilityBill() => Tariff?.UtilityCostPerPerson * ResidentsCount ?? 0m;
}