using ProjetoFinal.Infrastructure;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.StaticFiles;
using System.IO;

namespace ProjetoFinal.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuração de limites para permitir imagens grandes (Base64 do Desktop)
            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                serverOptions.Limits.MaxRequestBodySize = 100 * 1024 * 1024; // 100MB
            });

            builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100MB
            });

            // Adiciona serviços da camada Infrastructure
            builder.Services.AddInfrastructure(builder.Configuration);

            // Controllers com limite de JSON aumentado
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    // Em .NET Core, o limite de profundidade de JSON ou tamanho de string 
                    // raramente é o problema, mas o corpo da requisição sim.
                });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // CORS
            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("AllowAll", p =>
                    p.AllowAnyOrigin()
                     .AllowAnyMethod()
                     .AllowAnyHeader());
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Sem redirecionamento para HTTPS (local)
            // app.UseHttpsRedirection();

            app.UseCors("AllowAll");
            
            // Centralização de Imagens: Deve vir ANTES da autorização para garantir acesso público
            string root = app.Environment.ContentRootPath;
            string webRoot = "";
            var dir = new DirectoryInfo(root);
            while (dir != null && string.IsNullOrEmpty(webRoot))
            {
                var target = Path.Combine(dir.FullName, "ProjetoFinal.Web", "wwwroot");
                if (Directory.Exists(target)) webRoot = target;
                dir = dir.Parent;
            }

            if (!string.IsNullOrEmpty(webRoot))
            {
                var provider = new FileExtensionContentTypeProvider();
                provider.Mappings[".webp"] = "image/webp";
                app.UseStaticFiles(new StaticFileOptions { FileProvider = new PhysicalFileProvider(webRoot), RequestPath = "", ContentTypeProvider = provider });
            }

            app.UseAuthorization();

            // Controllers
            app.MapControllers();

            // Rota raiz para evitar 404
            // Endpoint de health-check atualizado com a sua porta correta
            app.MapGet("/", () => Results.Ok(new
            {
                name = "ProjetoFinal.Api",
                status = "ok",
                urls = app.Urls
            }));


            app.Run();
        }
    }
}
