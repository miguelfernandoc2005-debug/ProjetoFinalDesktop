using ProjetoFinal.Application.DTOs;
using System.Drawing.Drawing2D;
using ProjetoFinal.Application.Filters;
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
using System.Net.Http;
using System.IO;

namespace ProjetoFinal.Desktop
{
    public partial class FrmCrudGenerico : Form
    {
        private readonly object apiClient;
        private readonly bool _isReadOnly;
        private IEnumerable<object>? listaOriginal;
        private Guna.UI2.WinForms.Guna2Panel? pnlGridContainer;

        public FrmCrudGenerico(object apiClient, bool isReadOnly = false)
        {
            InitializeComponent();
            this.apiClient = apiClient;
            this._isReadOnly = isReadOnly;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Bloqueio total de movimentação ou redimensionamento
            guna2BorderlessForm1.DragForm = false;
            guna2BorderlessForm1.ResizeForm = false;
            guna2BorderlessForm1.BorderRadius = 15;

            ConfigurarGrade();
            AtivarDoubleBuffer(DataGridGenerico);
            EncapsularGridEmPainel();

            if (_isReadOnly)
            {
                // Modo DOCENTE: Espaçoso e "respirável" conforme solicitado (800 de altura)
                this.Size = new Size(1405, 800);
                ConfigurarLayoutDocente();
            }
            else
            {
                // Modo ADMINISTRADOR: Dimensões fixas exatas conforme instrução (583 de altura)
                this.Size = new Size(1405, 583);

                // Sidebar
                guna2Panel1.Location = new Point(9, 20);
                guna2Panel1.Size = new Size(230, 538);

                // Largura calculada para respiro uniforme de 20px à direita (igual ao topo)
                int contentWidth = this.ClientSize.Width - 245 - 20;

                // Oculta o header vazio para o grid ocupar todo o espaço
                guna2Panel2.Visible = false;

                // Grid Container - começa no mesmo Y da sidebar (20) com mesma altura (538)
                // Respiro uniforme: 20px em cima, 20px à direita, alinhado com a sidebar
                pnlGridContainer.Location = new Point(245, 20);
                pnlGridContainer.Size = new Size(contentWidth, 538);
            }

            // Configuração simples de cursores
            btnNovo.Cursor = Cursors.Hand;
            btnEditar.Cursor = Cursors.Hand;
            btnExcluir.Cursor = Cursors.Hand;
            btnAtualizar.Text = "Visualizar";
            btnAtualizar.Cursor = Cursors.Hand;
            btnHome.Cursor = Cursors.Hand;
        }

        private void ConfigurarLayoutDocente()
        {
            // Oculta barra lateral e botões de escrita
            guna2Panel1.Visible = false;
            btnNovo.Visible = false;
            btnEditar.Visible = false;
            btnExcluir.Visible = false;

            // No modo docente, o painel superior fica transparente ou integrado ao fundo
            guna2Panel2.BackColor = Color.Transparent;
            guna2Panel2.Width = this.Width;
            guna2Panel2.Location = new Point(0, 0);

            // Re-adiciona controles para garantir que fiquem no topo
            guna2Panel2.Controls.Add(btnHome);
            guna2Panel2.Controls.Add(btnAtualizar);

            btnHome.Location = new Point(30, 30);
            btnAtualizar.Location = new Point(240, 30);
            btnHome.Size = new Size(190, 50);
            btnAtualizar.Size = new Size(190, 50);
            btnHome.BringToFront();
            btnAtualizar.BringToFront();

            // Expande o container da grade para usar o máximo de espaço sem encostar nas bordas
            // Margens laterais de 30px e inferior de 30px para o "respiro" solicitado
            pnlGridContainer.Location = new Point(30, guna2Panel2.Bottom + 10);
            pnlGridContainer.Width = this.Width - 60;
            pnlGridContainer.Height = this.Height - pnlGridContainer.Top - 30;
        }

        private void EncapsularGridEmPainel()
        {
            pnlGridContainer = new Guna.UI2.WinForms.Guna2Panel
            {
                BorderRadius = 20,
                FillColor = Color.FromArgb(18, 18, 18),
                BackColor = Color.Transparent,
                Size = DataGridGenerico.Size,
                Location = DataGridGenerico.Location,
                BorderThickness = 1,
                BorderColor = Color.FromArgb(60, 60, 60),
                Padding = new Padding(1)
            };

            // Clipping robusto: Aplica a região arredondada diretamente na Grid e no Container
            void AplicarArredondamento()
            {
                if (DataGridGenerico.Width <= 0 || DataGridGenerico.Height <= 0) return;

                GraphicsPath path = new GraphicsPath();
                int d = 40; // Diâmetro para Radius 20
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(DataGridGenerico.Width - d, 0, d, d, 270, 90);
                path.AddArc(DataGridGenerico.Width - d, DataGridGenerico.Height - d, d, d, 0, 90);
                path.AddArc(0, DataGridGenerico.Height - d, d, d, 90, 90);
                path.CloseFigure();

                DataGridGenerico.Region = new Region(path);
                pnlGridContainer.Region = new Region(path);
            }

            DataGridGenerico.SizeChanged += (s, e) => AplicarArredondamento();
            pnlGridContainer.SizeChanged += (s, e) => AplicarArredondamento();

            if (this.Controls.Contains(DataGridGenerico))
                this.Controls.Remove(DataGridGenerico);

            this.Controls.Add(pnlGridContainer);
            pnlGridContainer.Controls.Add(DataGridGenerico);

            DataGridGenerico.Dock = DockStyle.Fill;
            DataGridGenerico.BorderStyle = BorderStyle.None;
            DataGridGenerico.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            DataGridGenerico.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Força aplicação inicial
            this.HandleCreated += (s, e) => AplicarArredondamento();
        }

        private static readonly HttpClient _httpClient = new HttpClient();

        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, Image> _imageCache = new();

        private async Task<Image> BaixarImagemAsync(string url)
        {
            if (string.IsNullOrEmpty(url)) return Properties.Resources.courseIcon;

            // 1. Processa Base64 (sempre funciona)
            if (url.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string base64Data = url.Substring(url.IndexOf(",") + 1);
                    var bytes = Convert.FromBase64String(base64Data);
                    using var ms = new MemoryStream(bytes);
                    return new Bitmap(Image.FromStream(ms));
                }
                catch { return Properties.Resources.courseIcon; }
            }

            // 2. Resolve URL absoluta através da API centralizada (Porta 5083)
            string urlFinal = url;
            if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                // Usa o endereço base oficial da API registrado no Programa
                var http = Program.ServiceProvider.GetRequiredService<HttpClient>();
                string apiBase = http.BaseAddress?.ToString().TrimEnd('/') ?? "http://localhost:5083";

                string path = url.TrimStart('~').TrimStart('/');
                urlFinal = apiBase + "/" + path;
            }

            // 3. Cache por URL absoluta para evitar downloads repetidos
            if (_imageCache.TryGetValue(urlFinal, out var imgCache)) return imgCache;

            try
            {
                // 4. Download com bypass de cache (timestamp) para garantir a foto atualizada
                string dlUrl = urlFinal + (urlFinal.Contains("?") ? "&" : "?") + "v=" + DateTime.Now.Ticks;

                using (var req = new HttpRequestMessage(HttpMethod.Get, dlUrl))
                {
                    req.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) KasperDesktop/1.0");

                    var sp = ProjetoFinal.Desktop.Program.ServiceProvider;
                    var httpClient = sp.GetRequiredService<HttpClient>();

                    var res = await httpClient.SendAsync(req);
                    if (res.IsSuccessStatusCode)
                    {
                        var data = await res.Content.ReadAsByteArrayAsync();
                        using (var ms = new MemoryStream(data))
                        {
                            var bmp = new Bitmap(Image.FromStream(ms));
                            _imageCache.TryAdd(urlFinal, bmp);
                            return bmp;
                        }
                    }
                }
            }
            catch { /* Retorna placeholder em caso de erro */ }

            return Properties.Resources.courseIcon;
        }

        private void AtivarDoubleBuffer(Control dgv)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(dgv, true, null);
        }

        private void ConfigurarGrade()
        {
            DataGridGenerico.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            DataGridGenerico.ReadOnly = true;
            DataGridGenerico.AllowUserToAddRows = false;
            DataGridGenerico.AllowUserToDeleteRows = false;
            DataGridGenerico.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DataGridGenerico.MultiSelect = false;
            DataGridGenerico.BackgroundColor = Color.FromArgb(18, 18, 18);
            DataGridGenerico.GridColor = Color.FromArgb(40, 40, 40);

            // Cabeçalho Cinza Escuro (Tema anterior)
            DataGridGenerico.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            DataGridGenerico.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DataGridGenerico.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11);
            DataGridGenerico.ColumnHeadersHeight = 50;

            // Linhas mais altas para ocupar o espaço ("buraco")
            DataGridGenerico.RowTemplate.Height = 60;
            DataGridGenerico.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 25);
            DataGridGenerico.DefaultCellStyle.ForeColor = Color.Gainsboro;
            DataGridGenerico.DefaultCellStyle.SelectionBackColor = Color.FromArgb(196, 18, 18);
            DataGridGenerico.DefaultCellStyle.SelectionForeColor = Color.White;
            DataGridGenerico.DefaultCellStyle.Font = new Font("Segoe UI", 11.5F);
            DataGridGenerico.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Tema Guna Style
            DataGridGenerico.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(30, 30, 30);
            DataGridGenerico.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(196, 18, 18);
            DataGridGenerico.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            DataGridGenerico.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(22, 22, 22);

            DataGridGenerico.RowHeadersVisible = false;
            DataGridGenerico.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            DataGridGenerico.BorderStyle = BorderStyle.None;
            DataGridGenerico.ScrollBars = ScrollBars.Vertical;

            // Ocupar todo o espaço
            DataGridGenerico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void AdjustGridHeight()
        {
            if (DataGridGenerico.Rows.Count > 0)
            {
                int headerHeight = DataGridGenerico.ColumnHeadersHeight;
                int clientHeight = DataGridGenerico.ClientRectangle.Height;
                int rowCount = DataGridGenerico.Rows.Count;

                int availableHeight = clientHeight - headerHeight;
                int calculatedRowHeight = availableHeight / rowCount;

                // Aumentamos o limite para 150 para permitir que poucos registros ocupem todo o espaço
                int finalRowHeight = Math.Max(60, Math.Min(calculatedRowHeight, 150));

                DataGridGenerico.RowTemplate.Height = finalRowHeight;
                foreach (DataGridViewRow row in DataGridGenerico.Rows)
                {
                    row.Height = finalRowHeight;
                }
            }

            AjustarColunas();
        }

        private async void FrmCrudGenerico_Load(object sender, EventArgs e)
        {
            await CarregarDados();
        }

        private async Task CarregarDados()
        {
            _imageCache.Clear(); // Limpa imagens antigas para garantir sincronia com a Web

            // Resolvemos o ICursoApiClient do DI para pegar a contagem total para as outras abas se necessário
            var cursoApiClient = Program.ServiceProvider.GetRequiredService<ICursoApiClient>();

            var filterCursos = new ProjetoFinal.Application.Filters.CursoFilter { Page = 1, PageSize = 1000 };
            var resultCursos = await cursoApiClient.SearchAsync(filterCursos);
            IEnumerable<CursoDto> todosCursos = resultCursos?.Items ?? Enumerable.Empty<CursoDto>();

            if (apiClient is ICursoApiClient cursoClient)
            {
                var filter = new ProjetoFinal.Application.Filters.CursoFilter { Page = 1, PageSize = 100 };
                var result = await cursoClient.SearchAsync(filter);
                if (result?.Items != null)
                {
                    listaOriginal = result.Items;

                    // Carregamento paralelo direto: a grade já vem "correta"
                    var tasks = result.Items.Select(async c => (object)new
                    {
                        Capa = await BaixarImagemAsync(c.ImagemCapaUrl),
                        c.Id,
                        c.Nome,
                        CargaHoraria = $"{c.CargaHoraria}h",
                        Materia = c.NomeMateria ?? "N/A",
                        Tipo = c.NomeTipoCurso ?? "N/A",
                        c.Descricao
                    });

                    var listaComImagens = await Task.WhenAll(tasks);
                    DataGridGenerico.DataSource = listaComImagens.ToList();

                    if (DataGridGenerico.Columns["Capa"] is DataGridViewImageColumn imgCol)
                    {
                        imgCol.HeaderText = "Capa";
                        imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        imgCol.Width = 120;
                        imgCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        imgCol.DisplayIndex = 0;
                    }

                    // Larguras fixas para caber sem scroll horizontal
                    void FixCol(string name, int width)
                    {
                        if (DataGridGenerico.Columns[name] != null)
                        {
                            DataGridGenerico.Columns[name].Width = width;
                            DataGridGenerico.Columns[name].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        }
                    }
                    FixCol("Nome", 200);
                    FixCol("CargaHoraria", 120);
                    if (DataGridGenerico.Columns["CargaHoraria"] != null) DataGridGenerico.Columns["CargaHoraria"].HeaderText = "Carga Horária";

                    FixCol("Materia", 140);
                    if (DataGridGenerico.Columns["Materia"] != null) DataGridGenerico.Columns["Materia"].HeaderText = "Matéria";

                    FixCol("Tipo", 140);
                    if (DataGridGenerico.Columns["Tipo"] != null) DataGridGenerico.Columns["Tipo"].HeaderText = "Tipo de Curso";

                    if (DataGridGenerico.Columns["Descricao"] != null)
                    {
                        DataGridGenerico.Columns["Descricao"].HeaderText = "Descrição";
                        DataGridGenerico.Columns["Descricao"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        DataGridGenerico.Columns["Descricao"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        // Respiro sutil na direita da descrição
                        DataGridGenerico.Columns["Descricao"].DefaultCellStyle.Padding = new Padding(4, 4, 14, 4);
                    }

                    if (DataGridGenerico.Columns["Id"] != null) DataGridGenerico.Columns["Id"].Visible = false;
                }
            }
            else if (apiClient is IMateriaApiClient materiaClient)
            {
                var materias = await materiaClient.GetAllAsync();
                if (materias != null)
                {
                    listaOriginal = materias;
                    var dados = materias.Select(m => new
                    {
                        m.Id,
                        m.Nome,
                        QuantidadeCursos = todosCursos.Count(c => c.IdMateria == m.Id)
                    }).ToList();

                    DataGridGenerico.DataSource = dados;
                    if (DataGridGenerico.Columns["QuantidadeCursos"] != null)
                        DataGridGenerico.Columns["QuantidadeCursos"].HeaderText = "Qtd. Cursos";
                    if (DataGridGenerico.Columns["Id"] != null) DataGridGenerico.Columns["Id"].Visible = false;

                    // Colunas preenchem todo o DataGrid
                    if (DataGridGenerico.Columns["Nome"] != null)
                        DataGridGenerico.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    if (DataGridGenerico.Columns["Id"] != null) DataGridGenerico.Columns["Id"].Visible = false;
                }
            }
            else if (apiClient is ITipoDeCursosApiClient tipoClient)
            {
                var tipos = await tipoClient.GetAllAsync();
                if (tipos != null)
                {
                    listaOriginal = tipos;
                    var dados = tipos.Select(t => new
                    {
                        t.Id,
                        t.Nome,
                        QuantidadeCursos = todosCursos.Count(c => c.IdTipoCurso == t.Id)
                    }).ToList();

                    DataGridGenerico.DataSource = dados;
                    if (DataGridGenerico.Columns["QuantidadeCursos"] != null)
                        DataGridGenerico.Columns["QuantidadeCursos"].HeaderText = "Qtd. Cursos";
                    if (DataGridGenerico.Columns["Id"] != null) DataGridGenerico.Columns["Id"].Visible = false;

                    // Colunas preenchem todo o DataGrid
                    if (DataGridGenerico.Columns["Nome"] != null)
                        DataGridGenerico.Columns["Nome"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    if (DataGridGenerico.Columns["QuantidadeCursos"] != null)
                    {
                        DataGridGenerico.Columns["QuantidadeCursos"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        DataGridGenerico.Columns["QuantidadeCursos"].FillWeight = 50;
                    }

                }
            }

            AdjustGridHeight();
            AjustarColunas();
        }

        private void AjustarColunas()
        {
            if (DataGridGenerico.Columns.Count == 0) return;
            DataGridGenerico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            if (DataGridGenerico.SelectedRows.Count == 0) return;

            var id = (int)DataGridGenerico.SelectedRows[0].Cells["Id"].Value;
            if (listaOriginal == null) return;
            var itemOriginal = listaOriginal.Cast<dynamic>().FirstOrDefault(x => x.Id == id);

            if (itemOriginal == null) return;

            IEnumerable<CursoDto>? cursosRelacionados = null;
            string title = "Detalhes";

            if (apiClient is ICursoApiClient)
            {
                title = "Curso: " + itemOriginal.Nome;
            }
            else
            {
                var cursoApi = Program.ServiceProvider.GetRequiredService<ICursoApiClient>();
                var filter = new ProjetoFinal.Application.Filters.CursoFilter { Page = 1, PageSize = 1000 };
                var result = await cursoApi.SearchAsync(filter);
                var todosCursos = result?.Items ?? Enumerable.Empty<CursoDto>();

                if (apiClient is IMateriaApiClient)
                {
                    title = "Matéria: " + itemOriginal.Nome;
                    cursosRelacionados = todosCursos.Where(c => c.IdMateria == id).ToList();
                }
                else if (apiClient is ITipoDeCursosApiClient)
                {
                    title = "Tipo: " + itemOriginal.Nome;
                    cursosRelacionados = todosCursos.Where(c => c.IdTipoCurso == id).ToList();
                }
            }

            var frm = new FrmDetalhes(itemOriginal, title, cursosRelacionados);
            frm.ShowDialog();
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (DataGridGenerico.CurrentRow == null) return;
            dynamic itemSelecionado = DataGridGenerico.CurrentRow.DataBoundItem;
            if (itemSelecionado == null) return;

            try
            {
                int id = itemSelecionado.Id;
                string nome = itemSelecionado.Nome;

                if (apiClient is ICursoApiClient cursoClient)
                {
                    if (FrmDetalhes.ShowConfirm($"Deseja realmente excluir '{nome}'?"))
                    {
                        await cursoClient.DeleteAsync(id);
                        await CarregarDados();
                    }
                }
                else if (apiClient is IMateriaApiClient materiaClient)
                {
                    if (itemSelecionado.QuantidadeCursos > 0)
                    {
                        FrmDetalhes.ShowMessage("Existem cursos vinculados.", "Aviso");
                        return;
                    }
                    if (FrmDetalhes.ShowConfirm($"Deseja realmente excluir '{nome}'?"))
                    {
                        await materiaClient.DeleteAsync(id);
                        await CarregarDados();
                    }
                }
                else if (apiClient is ITipoDeCursosApiClient tipoClient)
                {
                    if (itemSelecionado.QuantidadeCursos > 0)
                    {
                        FrmDetalhes.ShowMessage("Existem cursos vinculados.", "Aviso");
                        return;
                    }
                    if (FrmDetalhes.ShowConfirm($"Deseja realmente excluir '{nome}'?"))
                    {
                        await tipoClient.DeleteAsync(id);
                        await CarregarDados();
                    }
                }
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage(ex.Message, "Erro");
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            var frm = new FrmCadastroGenerico(apiClient);
            frm.Show();
            this.Close();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (DataGridGenerico.CurrentRow == null) return;
            dynamic? itemSelecionado = DataGridGenerico.CurrentRow.DataBoundItem;
            if (itemSelecionado == null || listaOriginal == null) return;
            var entidadeReal = listaOriginal.Cast<dynamic>().FirstOrDefault(x => x.Id == itemSelecionado.Id);
            if (entidadeReal == null) return;

            var frm = new FrmEdicaoGenerica(apiClient, (object)entidadeReal);
            frm.Show();
            this.Close();
        }


        private void btnHome_Click(object sender, EventArgs e)
        {
            var frm = Program.ServiceProvider.GetRequiredService<FrmDashboard>();
            // Passa o Tag atual (que contém Email e Roles) de volta para o Dashboard
            frm.Tag = this.Tag;
            frm.Show();
            this.Close();
        }

        // Métodos exigidos pelo Designer para evitar erro de compilação
        private void DataGridGenerico_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
