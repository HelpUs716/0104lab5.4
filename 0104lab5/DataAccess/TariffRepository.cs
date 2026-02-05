using _0104lab5.Entity;
using Microsoft.EntityFrameworkCore;

namespace _0104lab5.DataAccess;

public class TariffRepository
{
    private readonly JournalDbContext _context;

    public TariffRepository(JournalDbContext context) => _context = context;

    public async Task<List<Tariff>> GetAllAsync() => await _context.Tariffs.ToListAsync();
}