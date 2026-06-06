// ============================================================
// Program.cs
// Punto de entrada de la aplicación ASP.NET Core.
// Configura servicios, middleware y pipeline HTTP.
// ============================================================

using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ────────────────────────────────────────────────

// MVC con vistas Razor (controladores + vistas)
builder.Services.AddControllersWithViews();

// EF Core con SQLite — la base de datos se crea en /Data/techhelp.db
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=Data/techhelp.db"));

// Sesiones HTTP para autenticación sin Identity (simple y directo)
// TimeoutIdle de 30 minutos; HttpOnly y SecurePolicy para seguridad
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// HttpClient para que SolicitudesController consuma la API interna
// La URL base apunta al mismo servidor (localhost con el puerto configurado)
builder.Services.AddHttpClient("ApiInterna", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]
        ?? "http://localhost:5000");
});

var app = builder.Build();

// ── Migraciones y Seed Data automáticos al iniciar ───────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Crea la BD si no existe y aplica seed data
}

// ── Pipeline HTTP ────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();       // Archivos en wwwroot/
app.UseRouting();
app.UseSession();           // Debe ir antes de los controladores
app.UseAuthorization();

// Ruta por defecto: redirige al login
app.MapControllerRoute(name: "solicitudes", pattern: "Solicitudes", defaults: new { controller = "Solicitudes", action = "Index" }); app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
