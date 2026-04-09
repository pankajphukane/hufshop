using HufShop.Data;
using HufShop.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.HufShopItems.AnyAsync())
    {
        var seedItems = new List<HufShopItem>
        {
            new() { Title = "Brake Pad Set", Titel = "Bremsbelagsatz", Beschreibung = "Vorderachse Bremsbelag fur Kompaktklasse.", Description = "Front axle brake pad set for compact class.", Price = 49.90m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Wiper Blade 24in", Titel = "Wischerblatt 24 Zoll", Beschreibung = "Leises Premium Wischerblatt fur alle Jahreszeiten.", Description = "Low-noise premium all-season wiper blade.", Price = 18.50m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Engine Oil 5W-30", Titel = "Motorol 5W-30", Beschreibung = "Vollsynthetisches Motorol 1 Liter.", Description = "Fully synthetic engine oil, 1 liter.", Price = 14.99m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Cabin Air Filter", Titel = "Innenraumfilter", Beschreibung = "Aktivkohlefilter fur saubere Innenraumluft.", Description = "Activated carbon cabin air filter.", Price = 22.00m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Spark Plug", Titel = "Zundkerze", Beschreibung = "Hochleistungszundkerze fur Benzinmotoren.", Description = "High performance spark plug for petrol engines.", Price = 9.75m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Headlight Bulb H7", Titel = "Scheinwerferlampe H7", Beschreibung = "12V Halogenlampe fur Scheinwerfer.", Description = "12V halogen headlight bulb.", Price = 7.40m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Car Battery 60Ah", Titel = "Autobatterie 60Ah", Beschreibung = "Wartungsfreie Starterbatterie 12V.", Description = "Maintenance-free 12V starter battery.", Price = 119.00m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Coolant Concentrate", Titel = "Kuhlmittel Konzentrat", Beschreibung = "Langzeit Frostschutz, mischbar 1:1.", Description = "Long-life coolant concentrate, mix 1:1.", Price = 16.20m, CreatedBy = "seed-admin", IsActive = false },
            new() { Title = "Timing Belt Kit", Titel = "Zahnriemensatz", Beschreibung = "Komplettsatz inkl. Spannrolle.", Description = "Complete timing belt kit with tensioner.", Price = 89.90m, CreatedBy = "seed-admin", IsActive = true },
            new() { Title = "Fuel Filter", Titel = "Kraftstofffilter", Beschreibung = "Filtereinsatz fur hohe Durchflussrate.", Description = "Fuel filter insert with high flow rate.", Price = 27.35m, CreatedBy = "seed-admin", IsActive = true }
        };

        db.HufShopItems.AddRange(seedItems);
        await db.SaveChangesAsync();
    }
}

app.Run();
