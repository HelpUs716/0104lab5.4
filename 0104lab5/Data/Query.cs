using _0104lab5.DataAccess;
using _0104lab5.Entity;



namespace _0104lab5.Data;

public class Query
{
    public async Task<List<Tariff>> GetTariffs([Service] TariffRepository repository) =>
        await repository.GetAllAsync();

    public async Task<List<Tenant>> GetTenants([Service] TenantRepository repository) =>
        await repository.GetAllAsync();
}