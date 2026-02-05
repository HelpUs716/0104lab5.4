namespace _0104lab5.Entity;
public class Tariff
{
    public int Id { get; set; }
    public string ApartmentType { get; set; } = string.Empty;
    public decimal CostPerSquareMeter { get; set; }
    public decimal UtilityCostPerPerson { get; set; }
}