using _0104lab5.Data;
using _0104lab5.DataAccess;
using _0104lab5.Entity;
using HotChocolate;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    "Server=(localdb)\\mssqllocaldb;Database=JournalGraphQLDB;Trusted_Connection=true;MultipleActiveResultSets=true";
builder.Services.AddDbContext<JournalDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<TariffRepository>();
builder.Services.AddScoped<TenantRepository>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddProjections()
    .AddFiltering()
    .AddSorting();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapGraphQL("/graphql");

using var scope = app.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
context.Database.EnsureCreated();

app.Run();