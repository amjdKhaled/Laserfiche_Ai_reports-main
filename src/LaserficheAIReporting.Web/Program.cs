using LaserficheAIReporting.AI;
using LaserficheAIReporting.Infrastructure;
using LaserficheAIReporting.Laserfiche;
using LaserficheAIReporting.Reporting;

var builder = WebApplication.CreateBuilder(args);

// ── Services ─────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddSession(opts =>
{
    opts.IdleTimeout = TimeSpan.FromMinutes(60);
    opts.Cookie.HttpOnly = true;
    opts.Cookie.IsEssential = true;
});

// Infrastructure (database + config)
builder.Services.AddInfrastructure(builder.Configuration);

// Laserfiche — use mock providers in Phase 1
builder.Services.AddLaserficheMockProviders();

// Reporting engine + analytics
builder.Services.AddReporting();

// AI — use mock provider in Phase 1
builder.Services.AddAIMockProvider();

// ── Pipeline ─────────────────────────────────────────────────────────────────
var app = builder.Build();

// Ensure application database exists
await app.Services.InitializeDatabaseAsync();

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
    pattern: "{controller=ReportStudio}/{action=Index}/{id?}");

app.Run();
