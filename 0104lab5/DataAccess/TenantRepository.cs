using _0104lab5.Entity;
using Microsoft.EntityFrameworkCore;

namespace _0104lab5.DataAccess;

public class TenantRepository
{
    private readonly JournalDbContext _context;

    public TenantRepository(JournalDbContext context) => _context = context;

    public async Task<List<Tenant>> GetAllAsync() => await _context.Tenants.ToListAsync();
}