using Microsoft.EntityFrameworkCore;

namespace _0104lab5.Entity;

public class JournalDbContext : DbContext
{
    public DbSet<Tariff> Tariffs { get; set; } = null!;
    public DbSet<Tenant> Tenants { get; set; } = null!;

    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options) { }
}