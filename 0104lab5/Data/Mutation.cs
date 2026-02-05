using _0104lab5.DataAccess;
using _0104lab5.Entity;

namespace _0104lab5.Data;

public class Mutation
{
    public async Task<Tariff> AddTariff(Tariff tariff, [Service] TariffRepository repository)
    {
        _context.Tariffs.Add(tariff);
        await _context.SaveChangesAsync();
        return tariff;
    }

    private readonly JournalDbContext _context;

    public Mutation(JournalDbContext context) => _context = context;
}