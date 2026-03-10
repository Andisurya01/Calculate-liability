using IMSFinanceWeb.Data;
using IMSFinanceWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Register services — gunakan kedua source data
builder.Services.AddScoped<IKreditService, KreditDbService>();
builder.Services.AddScoped<IKreditJsonService, KreditJsonService>();
builder.Services.AddSingleton<DatabaseHelper>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(name: "default", pattern: "{controller=Kontrak}/{action=Index}/{id?}");

app.Run();

// Ambil connection string dari environment variable Render
var connStr =
    Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Configuration["ConnectionStrings:DefaultConnection"] = connStr;
