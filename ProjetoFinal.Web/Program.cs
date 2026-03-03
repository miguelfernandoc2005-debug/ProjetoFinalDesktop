using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProjetoFinal.Infrastructure.Persistence;
using ProjetoFinal.Infrastructure.Entities;
using ProjetoFinal.Infrastructure.Services;
using ProjetoFinal.Application.Services;
using ProjetoFinal.Web.Areas.Admin.Services;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------
// 1. Servicos MVC + cache
// -----------------------------------------------------------
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNameCaseInsensitive = true;
    o.SerializerOptions.ReadCommentHandling = JsonCommentHandling.Skip;
});

// -----------------------------------------------------------
// 2. DbContext (EF Core)
// -----------------------------------------------------------
var conn = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection nao configurada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(conn));

// -----------------------------------------------------------
// 3. Autenticação via Cookies (Simples, para consumir API)
// -----------------------------------------------------------
builder.Services.AddAuthentication(Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Login";
        options.LogoutPath = "/Home/Logout";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.Cookie.Name = "KasperAuth";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });

// -----------------------------------------------------------
// 4. Politicas de Autorizacao
// -----------------------------------------------------------
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("ManagerOrAdmin", policy =>
        policy.RequireRole("Admin", "Docente"));
});

// -----------------------------------------------------------
// 5. Servicos do projeto (Centralizados na API)
// -----------------------------------------------------------

// Dashboard
builder.Services.AddScoped<DashboardService>();

// Registro do HttpClient para falar com a API
var apiUrl = builder.Configuration["ApiBaseUrl"] 
    ?? throw new InvalidOperationException("ApiBaseUrl nao configurada.");

builder.Services.AddHttpClient(Microsoft.Extensions.Options.Options.DefaultName, client => 
{
    client.BaseAddress = new Uri(apiUrl);
});
builder.Services.AddHttpClient<ICursoApiClient, CursoApiClient>(client => client.BaseAddress = new Uri(apiUrl));
builder.Services.AddHttpClient<IMateriaApiClient, MateriaApiClient>(client => client.BaseAddress = new Uri(apiUrl));
builder.Services.AddHttpClient<ITipoDeCursosApiClient, TipoDeCursosApiClient>(client => client.BaseAddress = new Uri(apiUrl));


// -----------------------------------------------------------
// 6. Construcao do app
// -----------------------------------------------------------
var app = builder.Build();

// -----------------------------------------------------------
// 7. Middleware / pipeline HTTP
// -----------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// -----------------------------------------------------------
// 8. Rotas
// -----------------------------------------------------------
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// -----------------------------------------------------------
// 9. Execucao
// -----------------------------------------------------------
app.Run();
