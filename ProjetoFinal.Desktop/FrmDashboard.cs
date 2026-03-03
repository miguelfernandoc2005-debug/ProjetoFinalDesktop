using ProjetoFinal.Application.Filters;
using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProjetoFinal.Desktop
{
    public partial class FrmDashboard : Form
    {
        private readonly ICursoApiClient _cursoApiClient;
        private readonly IMateriaApiClient _materiaApiClient;
        private readonly ITipoDeCursosApiClient _tipoDeCursosApiClient;
        private bool _isDocente = false;
        private Chart chartCursosPorMateria;

        public FrmDashboard(
            ICursoApiClient cursoApiClient,
            IMateriaApiClient materiaApiClient,
            ITipoDeCursosApiClient tipoDeCursosApiClient)
        {
            InitializeComponent();

            // Bloqueio total de interface Kasper
            this.FormBorderStyle = FormBorderStyle.None;
            guna2BorderlessForm1.DragForm = false;
            guna2BorderlessForm1.ResizeForm = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            _cursoApiClient = cursoApiClient;
            _materiaApiClient = materiaApiClient;
            _tipoDeCursosApiClient = tipoDeCursosApiClient;

            InitializeCharts();

            // Configuração simples de cursores
            btnCursos.Cursor = Cursors.Hand;
            btnMaterias.Cursor = Cursors.Hand;
            btnTipoCursos.Cursor = Cursors.Hand;
            btnSair.Cursor = Cursors.Hand;

            // Hover: texto fica vermelho, fundo permanece preto
            btnCursos.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnCursos.HoverState.FillColor = Color.Transparent;
            btnMaterias.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnMaterias.HoverState.FillColor = Color.Transparent;
            btnTipoCursos.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnTipoCursos.HoverState.FillColor = Color.Transparent;
            btnSair.HoverState.ForeColor = Color.FromArgb(196, 18, 18);
            btnSair.HoverState.FillColor = Color.Transparent;
        }

        private void ExibirDadosUsuario()
        {
            if (this.Tag != null)
            {
                try {
                    var type = this.Tag.GetType();
                    var roles = type.GetProperty("Roles")?.GetValue(this.Tag) as string[];

                    if (roles != null && roles.Contains("Docente") && !roles.Contains("Admin"))
                    {
                        _isDocente = true;
                        btnCursos.Text = "Visualizar Cursos";
                        btnMaterias.Text = "Visualizar Matérias";
                        btnTipoCursos.Text = "Visualizar Tipos";
                    }

                    // Limpa labels antigos para evitar duplicatas
                    var existing = this.Controls.Find("lblUserRoleDisplay", true).FirstOrDefault();
                    if (existing != null) this.Controls.Remove(existing);

                    // Cria o label com o tipo de usuário (sem CapsLock)
                    Label lblUserRole = new Label
                    {
                        Name = "lblUserRoleDisplay",
                        Text = string.Join(", ", roles ?? new[] { "Usuário" }),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        AutoSize = true,
                        BackColor = Color.Transparent
                    };
                    
                    // Adiciona direto no FORM no canto superior direito
                    this.Controls.Add(lblUserRole);
                    lblUserRole.Location = new Point(this.Width - lblUserRole.PreferredWidth - 25, 20);
                    lblUserRole.BringToFront();
                } catch { }
            }
        }

        private Label CreateRoleLabel(string[] roles)
        {
            return new Label
            {
                Name = "lblUserRoleDisplay",
                Text = string.Join(", ", roles ?? new[] { "Usuário" }),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Chart chartCursosPorTipo;

        private void InitializeCharts()
        {
            // --- GRÁFICO 1: CURSOS POR MATÉRIA (Esquerda) ---
            chartCursosPorMateria = new Chart();
            chartCursosPorMateria.Name = "chartCursosPorMateria";
            
            // Agora ocupa o painel inteiro
            chartCursosPorMateria.Dock = DockStyle.Fill;
            chartCursosPorMateria.BackColor = Color.Transparent; // Transparente para mostrar o fundo do painel
            
            chartCursosPorMateria.BorderlineColor = Color.Transparent; 
            chartCursosPorMateria.BorderlineWidth = 0;

            Title titleMat = new Title();
            titleMat.Text = "Cursos por Matéria";
            titleMat.Font = new Font("Segoe UI Semibold", 12);
            titleMat.ForeColor = Color.White;
            titleMat.Alignment = ContentAlignment.TopCenter;
            chartCursosPorMateria.Titles.Add(titleMat);

            ChartArea areaMat = new ChartArea("AreaMateria");
            areaMat.BackColor = Color.Transparent;
            
            areaMat.AxisX.MajorGrid.Enabled = false;
            areaMat.AxisX.MajorTickMark.Enabled = false;
            areaMat.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            areaMat.AxisX.LabelStyle.ForeColor = Color.Gainsboro;
            areaMat.AxisX.Interval = 1;
            
            areaMat.AxisY.MajorGrid.Enabled = false;
            areaMat.AxisY.MajorTickMark.Enabled = false;
            areaMat.AxisY.LabelStyle.Enabled = false;
            
            areaMat.AxisX.LineColor = Color.Transparent;
            areaMat.AxisY.LineColor = Color.Transparent;
            chartCursosPorMateria.ChartAreas.Add(areaMat);

            Series seriesMat = new Series("SerieMateria");
            seriesMat.ChartType = SeriesChartType.Bar; 
            seriesMat.Color = Color.FromArgb(196, 18, 18); 
            seriesMat.IsXValueIndexed = true;
            seriesMat["PointWidth"] = "0.7";
            seriesMat.IsValueShownAsLabel = true; // Mostrar números
            seriesMat.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            seriesMat.LabelForeColor = Color.White; // Números em branco
            chartCursosPorMateria.Series.Add(seriesMat);

            pnlChartMat.Controls.Add(chartCursosPorMateria); // Adicionar no painel arredondado


            // --- GRÁFICO 2: CURSOS POR TIPO (Direita) ---
            chartCursosPorTipo = new Chart();
            chartCursosPorTipo.Name = "chartCursosPorTipo";
            
            chartCursosPorTipo.Dock = DockStyle.Fill;
            chartCursosPorTipo.BackColor = Color.Transparent;

            chartCursosPorTipo.BorderlineColor = Color.Transparent;
            chartCursosPorTipo.BorderlineWidth = 0;

            Title titleTipo = new Title();
            titleTipo.Text = "Cursos por Tipo";
            titleTipo.Font = new Font("Segoe UI Semibold", 12);
            titleTipo.ForeColor = Color.White;
            titleTipo.Alignment = ContentAlignment.TopCenter;
            chartCursosPorTipo.Titles.Add(titleTipo);

            ChartArea areaTipo = new ChartArea("AreaTipo");
            areaTipo.BackColor = Color.Transparent;
            
            areaTipo.AxisX.MajorGrid.Enabled = false;
            areaTipo.AxisX.MajorTickMark.Enabled = false;
            areaTipo.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            areaTipo.AxisX.LabelStyle.ForeColor = Color.Gainsboro;
            areaTipo.AxisX.LabelStyle.Angle = 0; 
            areaTipo.AxisX.Interval = 1;
            
            areaTipo.AxisY.MajorGrid.Enabled = false;
            areaTipo.AxisY.MajorTickMark.Enabled = false;
            areaTipo.AxisY.LabelStyle.Enabled = false;
            
            areaTipo.AxisX.LineColor = Color.Transparent;
            areaTipo.AxisY.LineColor = Color.Transparent;
            chartCursosPorTipo.ChartAreas.Add(areaTipo);

            Series seriesTipo = new Series("SerieTipo");
            seriesTipo.ChartType = SeriesChartType.Bar; 
            seriesTipo.Color = Color.FromArgb(196, 18, 18); 
            seriesTipo.IsXValueIndexed = true;
            seriesTipo["PointWidth"] = "0.3"; 
            seriesTipo.IsValueShownAsLabel = true; // Mostrar números
            seriesTipo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            seriesTipo.LabelForeColor = Color.White; // Números em branco
            chartCursosPorTipo.Series.Add(seriesTipo);

            pnlChartTipo.Controls.Add(chartCursosPorTipo); // Adicionar no painel arredondado
        }

        private async Task CarregarQtdCursos()
        {
            var filter = new CursoFilter { Page = 1, PageSize = 1 };
            var result = await _cursoApiClient.SearchAsync(filter);
            int qtd = result?.Total ?? 0;
            qtdCursos.Text = qtd.ToString();
        }

        private async Task CarregarQtdMaterias()
        {
            var materias = await _materiaApiClient.GetAllAsync();
            int qtd = materias?.Count() ?? 0;
            qtdMaterias.Text = qtd.ToString();
        }

        private async Task CarregarQtdTipoCurso()
        {
            var tipos = await _tipoDeCursosApiClient.GetAllAsync();
            int qtd = tipos?.Count() ?? 0;
            qtdTipoCurso.Text = qtd.ToString();
        }

        private async void FrmDashboard_Load(object sender, EventArgs e)
        {
            ExibirDadosUsuario();
            await CarregarQtdCursos();
            await CarregarQtdMaterias();
            await CarregarQtdTipoCurso();
            await CarregarGraficos();
        }

        private async Task CarregarGraficos()
        {
            try
            {
                var filter = new CursoFilter { Page = 1, PageSize = 1000 };
                var resultCursos = await _cursoApiClient.SearchAsync(filter);
                IEnumerable<CursoDto> cursos = resultCursos?.Items ?? Enumerable.Empty<CursoDto>();

                var materias = await _materiaApiClient.GetAllAsync();
                if (materias != null)
                {
                    var dadosMat = materias
                        .Select(m => new { Nome = m.Nome, Qtd = cursos.Count(c => c.IdMateria == m.Id) })
                        .OrderBy(x => x.Qtd)
                        .ToList();

                    chartCursosPorMateria.Series[0].Points.Clear();
                    foreach (var item in dadosMat)
                    {
                         double val = (double)item.Qtd;
                         DataPoint p = new DataPoint();
                         p.SetValueXY(item.Nome, val);
                         p.Label = item.Qtd.ToString();
                         p.ToolTip = $"{item.Nome}: {item.Qtd}";
                         chartCursosPorMateria.Series[0].Points.Add(p);
                    }
                }

                var tipos = await _tipoDeCursosApiClient.GetAllAsync();
                if (tipos != null)
                {
                    var dadosTipo = tipos
                        .Select(t => new { Nome = t.Nome, Qtd = cursos.Count(c => c.IdTipoCurso == t.Id) })
                        .OrderByDescending(x => x.Qtd) 
                        .ToList();

                    chartCursosPorTipo.Series[0].Points.Clear();
                    foreach (var item in dadosTipo)
                    {
                         double val = (double)item.Qtd;
                         DataPoint p = new DataPoint();
                         p.SetValueXY(item.Nome, val);
                         p.Label = item.Qtd.ToString();
                         p.ToolTip = $"{item.Nome}: {item.Qtd}";
                         chartCursosPorTipo.Series[0].Points.Add(p);
                    }
                }

            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro carregar gráficos: {ex.Message}", "Erro");
            }
        }

        private void btnCursos_Click(object sender, EventArgs e)
        {
            var frm = new FrmCrudGenerico(_cursoApiClient, _isDocente);
            frm.Tag = this.Tag; // Passa os dados do usuário (E-mail e Roles)
            frm.Show();
            this.Close();
        }

        private void btnMaterias_Click(object sender, EventArgs e)
        {
            var frm = new FrmCrudGenerico(_materiaApiClient, _isDocente);
            frm.Tag = this.Tag;
            frm.Show();
            this.Close();
        }

        private void btnTipoCursos_Click(object sender, EventArgs e)
        {
            var frm = new FrmCrudGenerico(_tipoDeCursosApiClient, _isDocente);
            frm.Tag = this.Tag;
            frm.Show();
            this.Close();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            var login = System.Windows.Forms.Application.OpenForms.OfType<FrmLogin>().FirstOrDefault();
            if (login != null)
            {
                bool isAdmin = false;
                if (this.Tag != null)
                {
                    try {
                        var type = this.Tag.GetType();
                        var roles = type.GetProperty("Roles")?.GetValue(this.Tag) as string[];
                        isAdmin = roles != null && roles.Contains("Admin");
                    } catch { }
                }

                if (isAdmin)
                    login.ExibirMenuAdmin();
                else
                    login.RealizarLogout();
            }
            this.Close();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void panelTiposDeCursos_Paint(object sender, PaintEventArgs e) { }
        private void chartCursosPorMateria_Click(object sender, EventArgs e) { }
        private void qtdCursos_Click(object sender, EventArgs e) { }
        private void qtdMaterias_Click(object sender, EventArgs e) { }
        private void qtdTipoCurso_Click(object sender, EventArgs e) { }
    }
}
