using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.Extensions.DependencyInjection;
using ProjetoFinal.Application.Services;

namespace ProjetoFinal.Desktop
{
    public partial class FrmLogin : Form
    {
        private readonly IServiceProvider _serviceProvider;

        private Guna.UI2.WinForms.Guna2Button btnCadastrar;
        private Guna.UI2.WinForms.Guna2Button btnIrDashboard;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Label lblPerfil;

        public FrmLogin(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            
            // Bloqueio total de interface Kasper
            this.FormBorderStyle = FormBorderStyle.None;
            guna2BorderlessForm1.DragForm = false;
            guna2BorderlessForm1.ResizeForm = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeCadastrarButton();

            // Configuração simples de cursores
            btnEntrar.Cursor = Cursors.Hand;
            guna2CircleButton1.Cursor = Cursors.Hand;
            txtEmail.Cursor = Cursors.IBeam;
            txtSenha.Cursor = Cursors.IBeam;
            txtSenha.ShortcutsEnabled = false; // Impede copiar/colar
            btnCadastrar.Cursor = Cursors.Hand;
            btnCadastrar.Visible = false; // Só aparece após login admin

            // Hover: texto fica vermelho, mantém bordas originais e animação suave
            btnEntrar.Animated = true;
            btnEntrar.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnEntrar.HoverState.FillColor = Color.Black; // Fundo preto para destacar texto vermelho
            btnEntrar.HoverState.BorderColor = Color.FromArgb(196, 18, 18); // Borda vermelha obrigatória

            btnCadastrar.Animated = true;
            btnCadastrar.BorderThickness = 1;
            btnCadastrar.BorderColor = Color.Transparent; // Invisível no estado normal
            btnCadastrar.HoverState.ForeColor = Color.FromArgb(196, 18, 18); // Letra vermelha
            btnCadastrar.HoverState.FillColor = Color.White; // Fundo branco
            btnCadastrar.HoverState.BorderColor = Color.FromArgb(70, 70, 70); // Borda cinza original

            guna2CircleButton1.Animated = true;
            guna2CircleButton1.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            guna2CircleButton1.HoverState.FillColor = Color.Black;
        }

        private void InitializeCadastrarButton()
        {
            btnCadastrar = new Guna.UI2.WinForms.Guna2Button();
            btnCadastrar.BackColor = Color.Transparent;
            btnCadastrar.BorderRadius = 10;
            btnCadastrar.FillColor = Color.FromArgb(70, 70, 70); 
            btnCadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(548, 215); 
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(381, 53);
            btnCadastrar.Text = "CADASTRAR USUÁRIO";
            btnCadastrar.Click += (s, e) => {
                var frm = _serviceProvider.GetRequiredService<FrmNovoUsuario>();
                frm.Show();
                this.Hide(); 
            };
            this.Controls.Add(btnCadastrar);
            btnCadastrar.BringToFront();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private string[] _currentUserRoles;
        private string _currentUserEmail;

        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text;
            var senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                FrmDetalhes.ShowMessage("Informe email e senha.", "Aviso");
                return;
            }

            var http = _serviceProvider.GetRequiredService<HttpClient>();
            var loginDto = new ProjetoFinal.Application.DTOs.LoginDto(email, senha);

            try
            {
                var response = await http.PostAsJsonAsync("api/auth/login", loginDto);

                if (!response.IsSuccessStatusCode)
                {
                    FrmDetalhes.ShowMessage("Falha no login. Credenciais inválidas.", "Erro");
                    return;
                }

                var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var loginResult = await response.Content.ReadFromJsonAsync<LoginApiResponse>(options);
                
                if (loginResult == null)
                {
                    FrmDetalhes.ShowMessage("Login não retornou dados.", "Erro");
                    return;
                }

                _currentUserRoles = loginResult.Roles;
                _currentUserEmail = loginResult.User;

                // Limpa campos após sucesso para que não fiquem expostos se voltar ao login
                txtEmail.Text = "";
                txtSenha.Text = "";

                // Após login, exibe o menu pós-login para qualquer tipo de usuário
                ExibirMenuAdmin();
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro ao conectar com a API: {ex.Message}", "Erro");
            }
        }

        public void ExibirMenuAdmin()
        {
            // Oculta campos de login
            txtEmail.Visible = false;
            txtSenha.Visible = false;
            btnEntrar.Visible = false;

            // Exibe label de perfil
            if (lblPerfil == null)
            {
                lblPerfil = new Label();
                lblPerfil.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lblPerfil.ForeColor = Color.White;
                lblPerfil.BackColor = Color.Transparent;
                lblPerfil.AutoSize = true;
                this.Controls.Add(lblPerfil);
            }
            string perfil = _currentUserRoles != null && _currentUserRoles.Length > 0
                ? string.Join(", ", _currentUserRoles)
                : "Usuário";
            lblPerfil.Text = $"Perfil: {perfil}";
            lblPerfil.Location = new Point(548, 185);
            lblPerfil.Visible = true;
            lblPerfil.BringToFront();

            // Botão Cadastrar só aparece para Admin
            bool isAdmin = _currentUserRoles != null && _currentUserRoles.Contains("Admin");
            if (btnCadastrar == null) InitializeCadastrarButton();
            btnCadastrar.Visible = isAdmin;
            if (isAdmin) btnCadastrar.BringToFront();

            // Gerencia o botão do Dashboard
            if (btnIrDashboard == null)
            {
                btnIrDashboard = new Guna.UI2.WinForms.Guna2Button();
                btnIrDashboard.BorderRadius = 10;
                btnIrDashboard.FillColor = Color.FromArgb(196, 18, 18);
                btnIrDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                btnIrDashboard.ForeColor = Color.White;
                btnIrDashboard.Size = new Size(381, 60);
                btnIrDashboard.Text = "ENTRAR NO SISTEMA";
                btnIrDashboard.Click += (s, e) => AbrirDashboard();
                btnIrDashboard.Animated = true;
                btnIrDashboard.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
                btnIrDashboard.HoverState.FillColor = Color.Black;
                btnIrDashboard.HoverState.BorderColor = Color.FromArgb(196, 18, 18); 
                this.Controls.Add(btnIrDashboard);
            }
            // Ajusta posição: se Admin, Cadastrar fica acima
            int dashY = isAdmin ? 295 : 225;
            btnIrDashboard.Location = new Point(548, dashY);
            btnIrDashboard.Visible = true;
            btnIrDashboard.BringToFront();

            // Gerencia o botão de Logout
            if (btnLogout == null)
            {
                btnLogout = new Guna.UI2.WinForms.Guna2Button();
                btnLogout.BorderRadius = 10;
                btnLogout.FillColor = Color.Transparent;
                btnLogout.BorderThickness = 1;
                btnLogout.BorderColor = Color.FromArgb(196, 18, 18);
                btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                btnLogout.ForeColor = Color.Black;
                btnLogout.Size = new Size(381, 50);
                btnLogout.Text = "SAIR / LOGOUT";
                btnLogout.Click += (s, e) => RealizarLogout();
                btnLogout.Animated = true;
                btnLogout.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
                btnLogout.HoverState.FillColor = Color.Black;
                btnLogout.HoverState.BorderColor = Color.FromArgb(196, 18, 18);
                this.Controls.Add(btnLogout);
            }
            int logoutY = isAdmin ? 375 : 305;
            btnLogout.Location = new Point(548, logoutY);
            btnLogout.Visible = true;
            btnLogout.BringToFront();
            
            this.Show();
        }

        public void RealizarLogout()
        {
            _currentUserEmail = null;
            _currentUserRoles = null;
            txtEmail.Text = "";
            txtSenha.Text = "";
            
            // Restaura visibilidade original
            txtEmail.Visible = true;
            txtSenha.Visible = true;
            btnEntrar.Visible = true;

            if (btnCadastrar != null) btnCadastrar.Visible = false;
            if (btnIrDashboard != null) btnIrDashboard.Visible = false;
            if (btnLogout != null) btnLogout.Visible = false;
            if (lblPerfil != null) lblPerfil.Visible = false;

            this.Show();
        }

        private void AbrirDashboard()
        {
            var dashboard = _serviceProvider.GetRequiredService<FrmDashboard>();
            // Passar os dados do usuário para o Dashboard (precisamos ajustar o FrmDashboard)
            dashboard.Tag = new { Email = _currentUserEmail, Roles = _currentUserRoles };
            dashboard.Show();
            this.Hide();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            // Encerra a aplicação e todos os seus processos de forma definitiva
            System.Windows.Forms.Application.Exit();
            Environment.Exit(0);
        }

        public record LoginApiResponse(string Message, string User, string[] Roles);
    }
}
