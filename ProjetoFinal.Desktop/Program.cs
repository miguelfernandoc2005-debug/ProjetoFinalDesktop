using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjetoFinal.Application.Services;
using ProjetoFinal.Infrastructure.Services;

namespace ProjetoFinal.Desktop
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        public static string WebBaseUrl { get; private set; }

        [STAThread]
        static void Main()
        {
            // Lê o appsettings.json
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var baseUrl = config["ApiSettings:BaseUrl"];
            WebBaseUrl = config["WebBaseUrl"] ?? "";

            // Configuração do contêiner de DI
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection, baseUrl);
            ServiceProvider = serviceCollection.BuildServiceProvider();

            // Continua com a aplicação normal
            ApplicationConfiguration.Initialize();
            
            // Forçamos o Run em uma thread STA síncrona real
            System.Windows.Forms.Application.Run(ServiceProvider.GetRequiredService<FrmLogin>());
        }

        private static void ConfigureServices(IServiceCollection services, string baseUrl)
        {
            // Registro do HttpClient
            services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseUrl) });

            // Registro dos ApiClients (Interfaces -> Implementações)
            services.AddScoped<ICursoApiClient, CursoApiClient>();
            services.AddScoped<IMateriaApiClient, MateriaApiClient>();
            services.AddScoped<ITipoDeCursosApiClient, TipoDeCursosApiClient>();

            // Registro dos Formulários para participar do DI
            services.AddTransient<FrmLogin>();
            services.AddTransient<FrmDashboard>();
            services.AddTransient<FrmNovoUsuario>();
        }
    }
}
