using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Extensions.DependencyInjection;
using ProjetoFinal.Application.DTOs;

namespace ProjetoFinal.Desktop
{
    public partial class FrmNovoUsuario : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public FrmNovoUsuario(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;

            // Bloqueio total de interface Kasper
            this.FormBorderStyle = FormBorderStyle.None;
            guna2BorderlessForm1.DragForm = false;
            guna2BorderlessForm1.ResizeForm = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            btnCadastrar.Cursor = Cursors.Hand;
            btnVoltar.Cursor = Cursors.Hand;
            btnFechar.Cursor = Cursors.Hand;

            // Hover: texto fica vermelho, mantém bordas e animação suave (fundo sólido preto no hover)
            btnCadastrar.Animated = true;
            btnCadastrar.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnCadastrar.HoverState.FillColor = Color.Black;
            btnCadastrar.HoverState.BorderColor = Color.FromArgb(196, 18, 18);

            btnVoltar.Animated = true;
            btnVoltar.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnVoltar.HoverState.FillColor = Color.Black;
            btnVoltar.HoverState.BorderColor = Color.FromArgb(196, 18, 18);

            btnFechar.Animated = true;
            btnFechar.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnFechar.HoverState.FillColor = Color.Black;
            btnFechar.HoverState.BorderColor = Color.FromArgb(196, 18, 18);
        }

        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text;
            var senha = txtSenha.Text;
            var confirmar = txtConfirmarSenha.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                FrmDetalhes.ShowMessage("Por favor, preencha todos os campos.", "Aviso");
                return;
            }

            if (senha != confirmar)
            {
                FrmDetalhes.ShowMessage("As senhas não coincidem.", "Erro");
                return;
            }

            var role = cmbRole.SelectedItem?.ToString() ?? "Admin";

            var http = _serviceProvider.GetRequiredService<HttpClient>();
            var registerDto = new RegisterDto(email, senha, confirmar, role);

            try
            {
                var response = await http.PostAsJsonAsync("api/auth/register", registerDto);

                if (response.IsSuccessStatusCode)
                {
                    FrmDetalhes.ShowMessage($"{role} cadastrado com sucesso!", "Sucesso");
                    Voltar();
                }
                else
                {
                    // Tenta ler o conteúdo da resposta para identificar o erro específico
                    var error = await response.Content.ReadAsStringAsync();
                    
                    if (error.Contains("DuplicateUserName") || error.Contains("already taken") || error.Contains("já está em uso"))
                    {
                        FrmDetalhes.ShowMessage("Este e-mail já está cadastrado no sistema. Por favor, utilize um e-mail diferente.", "E-mail em Uso");
                    }
                    else if (error.Contains("PasswordTooShort"))
                    {
                        FrmDetalhes.ShowMessage("A senha deve ter pelo menos 6 caracteres.", "Senha Fraca");
                    }
                    else if (error.Contains("PasswordRequiresDigit"))
                    {
                        FrmDetalhes.ShowMessage("A senha deve conter pelo menos um número.", "Senha Fraca");
                    }
                    else
                    {
                        FrmDetalhes.ShowMessage($"Falha ao cadastrar: {error}", "Erro");
                    }
                }
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro de conexão: Certifique-se de que o servidor está online. ({ex.Message})", "Erro");
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Voltar();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void Voltar()
        {
            // Busca o formulário de login que já está aberto (escondido) para manter a sessão
            var login = System.Windows.Forms.Application.OpenForms.OfType<FrmLogin>().FirstOrDefault();
            if (login != null)
            {
                login.ExibirMenuAdmin();
            }
            else
            {
                // Fallback caso o formulário tenha sido fechado por algum motivo
                login = _serviceProvider.GetRequiredService<FrmLogin>();
                login.Show();
            }
            this.Close();
        }
    }
}
