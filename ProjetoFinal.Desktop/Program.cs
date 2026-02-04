using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace ProjetoFinal.Desktop
{
    internal static class Program
    {
        [STAThread]
        static async Task Main()
        {
            // Lê o appsettings.json
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var baseUrl = config["ApiSettings:BaseUrl"];

            // Smoke-test: chama o endpoint raiz da API
            using var client = new HttpClient();
            try
            {
                // Remove o "/api" para chamar apenas a raiz
                var response = await client.GetStringAsync(baseUrl.Replace("/api", ""));
                MessageBox.Show($"Consegui conectar!\nResposta: {response}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao conectar: {ex.Message}");
            }

            // Continua com a aplicação normal
            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(new Form1());
        }
    }
}
