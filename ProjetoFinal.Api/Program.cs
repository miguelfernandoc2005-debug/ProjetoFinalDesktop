using ProjetoFinal.Infrastructure;
using ProjetoFinal.Infrastructure.Persistence.Seed;

var builder = WebApplication.CreateBuilder(args);

// Infra (DbContext + Identity + Repos/Services)
builder.Services.AddInfrastructure(builder.Configuration);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS por configuração (dev: localhost do Web MVC)
var allowed = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? new[] { "https://localhost:5083", "http://localhost:5083" };

builder.Services.AddCors(o =>
    o.AddPolicy("Default", p => p.WithOrigins(allowed)
                                 .AllowAnyHeader()
                                 .AllowAnyMethod()));

// Constrói o app (pipeline HTTP + container DI final).
var app = builder.Build();

app.UseCors("Default");

// Ativa Swagger somente em Desenvolvimento (evita expor em produção).
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Health na raiz
app.MapGet("/", () => Results.Ok(new { name = "ProjetoFinal.Api", status = "ok" })); // Endpoint simples de health-check (200 OK).

app.MapControllers();                                             // Mapeia controllers baseados em atributos (rotas da API).

// Migrate + Seed
await DatabaseSeeder.EnsureSeededAsync(app.Services);             // Aplica migrações e faz seed de dados iniciais (idempotente).

app.Run();