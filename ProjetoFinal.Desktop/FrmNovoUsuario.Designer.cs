namespace ProjetoFinal.Desktop
{
    partial class FrmNovoUsuario
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            
            guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            pnlHeader = new Panel();
            lblTitulo = new Label();
            btnFechar = new Guna.UI2.WinForms.Guna2CircleButton();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            txtSenha = new Guna.UI2.WinForms.Guna2TextBox();
            txtConfirmarSenha = new Guna.UI2.WinForms.Guna2TextBox();
            btnCadastrar = new Guna.UI2.WinForms.Guna2Button();
            btnVoltar = new Guna.UI2.WinForms.Guna2Button();
            cmbRole = new Guna.UI2.WinForms.Guna2ComboBox();
            
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // guna2BorderlessForm1
            guna2BorderlessForm1.BorderRadius = 20;
            guna2BorderlessForm1.ContainerControl = this;
            guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            guna2BorderlessForm1.TransparentWhileDrag = true;

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(196, 18, 18);
            pnlHeader.Controls.Add(lblTitulo);
            pnlHeader.Controls.Add(btnFechar);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(450, 80);
            pnlHeader.TabIndex = 0;

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(25, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(244, 32);
            lblTitulo.Text = "Novo Administrador";

            // btnFechar
            btnFechar.Animated = true;
            btnFechar.BackColor = Color.Transparent;
            btnFechar.FillColor = Color.FromArgb(150, 0, 0);
            btnFechar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFechar.ForeColor = Color.White;
            btnFechar.Location = new Point(395, 23);
            btnFechar.Name = "btnFechar";
            btnFechar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnFechar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            btnFechar.Size = new Size(35, 35);
            btnFechar.TabIndex = 0;
            btnFechar.Text = "X";
            btnFechar.Click += new EventHandler(btnFechar_Click);

            // txtEmail
            txtEmail.BackColor = Color.Transparent;
            txtEmail.BorderColor = Color.FromArgb(196, 18, 18);
            txtEmail.BorderRadius = 8;
            txtEmail.CustomizableEdges = customizableEdges3;
            txtEmail.DefaultText = "";
            txtEmail.FillColor = Color.FromArgb(30, 30, 30);
            txtEmail.FocusedState.BorderColor = Color.White;
            txtEmail.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtEmail.ForeColor = Color.White;
            txtEmail.Location = new Point(45, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.PasswordChar = '\0';
            txtEmail.PlaceholderForeColor = Color.Gray;
            txtEmail.PlaceholderText = "E-mail";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtEmail.Size = new Size(360, 45);
            txtEmail.TabIndex = 1;

            // txtSenha
            txtSenha.BackColor = Color.Transparent;
            txtSenha.BorderColor = Color.FromArgb(196, 18, 18);
            txtSenha.BorderRadius = 8;
            txtSenha.CustomizableEdges = customizableEdges5;
            txtSenha.DefaultText = "";
            txtSenha.FillColor = Color.FromArgb(30, 30, 30);
            txtSenha.FocusedState.BorderColor = Color.White;
            txtSenha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtSenha.ForeColor = Color.White;
            txtSenha.Location = new Point(45, 185);
            txtSenha.Name = "txtSenha";
            txtSenha.PasswordChar = '●';
            txtSenha.PlaceholderForeColor = Color.Gray;
            txtSenha.PlaceholderText = "Senha";
            txtSenha.SelectedText = "";
            txtSenha.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtSenha.Size = new Size(360, 45);
            txtSenha.TabIndex = 2;

            // txtConfirmarSenha
            txtConfirmarSenha.BackColor = Color.Transparent;
            txtConfirmarSenha.BorderColor = Color.FromArgb(196, 18, 18);
            txtConfirmarSenha.BorderRadius = 8;
            txtConfirmarSenha.CustomizableEdges = customizableEdges7;
            txtConfirmarSenha.DefaultText = "";
            txtConfirmarSenha.FillColor = Color.FromArgb(30, 30, 30);
            txtConfirmarSenha.FocusedState.BorderColor = Color.White;
            txtConfirmarSenha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            txtConfirmarSenha.ForeColor = Color.White;
            txtConfirmarSenha.Location = new Point(45, 250);
            txtConfirmarSenha.Name = "txtConfirmarSenha";
            txtConfirmarSenha.PasswordChar = '●';
            txtConfirmarSenha.PlaceholderForeColor = Color.Gray;
            txtConfirmarSenha.PlaceholderText = "Confirmar Senha";
            txtConfirmarSenha.SelectedText = "";
            txtConfirmarSenha.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtConfirmarSenha.Size = new Size(360, 45);
            txtConfirmarSenha.TabIndex = 3;

            // cmbRole
            cmbRole.BackColor = Color.Transparent;
            cmbRole.BorderColor = Color.FromArgb(196, 18, 18);
            cmbRole.BorderRadius = 8;
            cmbRole.DrawMode = DrawMode.OwnerDrawFixed;
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FillColor = Color.FromArgb(30, 30, 30);
            cmbRole.FocusedColor = Color.White;
            cmbRole.FocusedState.BorderColor = Color.White;
            cmbRole.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            cmbRole.ForeColor = Color.White;
            cmbRole.ItemHeight = 39;
            cmbRole.Items.AddRange(new object[] { "Admin", "Docente" });
            cmbRole.Location = new Point(45, 315);
            cmbRole.Name = "cmbRole";
            cmbRole.ShadowDecoration.CustomizableEdges = customizableEdges12;
            cmbRole.Size = new Size(360, 45);
            cmbRole.StartIndex = 0;
            cmbRole.TabIndex = 4;

            // btnCadastrar
            btnCadastrar.Animated = true;
            btnCadastrar.BackColor = Color.Transparent;
            btnCadastrar.BorderRadius = 8;
            btnCadastrar.CustomizableEdges = customizableEdges9;
            btnCadastrar.FillColor = Color.FromArgb(196, 18, 18);
            btnCadastrar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.HoverState.FillColor = Color.FromArgb(220, 20, 20);
            btnCadastrar.Location = new Point(45, 385);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnCadastrar.Size = new Size(360, 50);
            btnCadastrar.TabIndex = 5;
            btnCadastrar.Text = "CADASTRAR";
            btnCadastrar.Click += new EventHandler(btnCadastrar_Click);

            // btnVoltar
            btnVoltar.Animated = true;
            btnVoltar.BackColor = Color.Transparent;
            btnVoltar.BorderColor = Color.FromArgb(196, 18, 18);
            btnVoltar.BorderRadius = 8;
            btnVoltar.BorderThickness = 1;
            btnVoltar.CustomizableEdges = customizableEdges11;
            btnVoltar.FillColor = Color.Transparent;
            btnVoltar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.Location = new Point(175, 445);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnVoltar.Size = new Size(100, 30);
            btnVoltar.TabIndex = 6;
            btnVoltar.Text = "VOLTAR";
            btnVoltar.Click += new EventHandler(btnVoltar_Click);

            // FrmNovoUsuario
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 18);
            ClientSize = new Size(450, 500);
            Controls.Add(cmbRole);
            Controls.Add(pnlHeader);
            Controls.Add(btnVoltar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtConfirmarSenha);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmNovoUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro Kasper";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtSenha;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmarSenha;
        private Guna.UI2.WinForms.Guna2Button btnCadastrar;
        private Guna.UI2.WinForms.Guna2Button btnVoltar;
        private Label lblTitulo;
        private Guna.UI2.WinForms.Guna2CircleButton btnFechar;
        private Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRole;
    }
}
