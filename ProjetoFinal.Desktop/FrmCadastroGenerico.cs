using ProjetoFinal.Application.DTOs;
using ProjetoFinal.Application.Services;
using System.IO;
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
using System.Drawing.Imaging;
using System.Net.Http;

namespace ProjetoFinal.Desktop
{
    public partial class FrmCadastroGenerico : Form
    {
        private readonly object apiClient;

        public FrmCadastroGenerico(object apiClient)
        {
            InitializeComponent();
            this.apiClient = apiClient;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Bloqueio total de interface Kasper (Telas fixas)
            this.FormBorderStyle = FormBorderStyle.None;
            guna2BorderlessForm1.DragForm = false;
            guna2BorderlessForm1.ResizeForm = false;
            btnSalvar.Cursor = Cursors.Hand;
            btnCancelar.Cursor = Cursors.Hand;
            txtNome.Cursor = Cursors.IBeam;
            txtDescricao.Cursor = Cursors.IBeam;
            txtImagem.Cursor = Cursors.IBeam;
            txtCargaHoraria.Cursor = Cursors.IBeam;
        }

        private void OcultarTodosCampos()
        {
            txtNome.Visible = false; txtNome.Enabled = false;
            txtDescricao.Visible = false; txtDescricao.Enabled = false;
            txtImagem.Visible = false; txtImagem.Enabled = false;
            txtCargaHoraria.Visible = false; txtCargaHoraria.Enabled = false;
            cboMaterias.Visible = false; cboMaterias.Enabled = false;
            cboTipoCurso.Visible = false; cboTipoCurso.Enabled = false;
            btnSalvar.Visible = false; btnSalvar.Enabled = false;
            btnCancelar.Visible = false; btnCancelar.Enabled = false;
            btnUpload.Visible = false; btnUpload.Enabled = false;
            picPreview.Visible = false;
            pnlStripe1.Visible = false; pnlStripe2.Visible = false;
            pnlStripe3.Visible = false; pnlStripe4.Visible = false;
            pnlStripe5.Visible = false; pnlStripe6.Visible = false;
            pnlStripe7.Visible = false; pnlStripe8.Visible = false;
            lblTitulo.Visible = false;
        }

        private async void FrmCadastroGenerico_Load(object sender, EventArgs e)
        {
            try
            {
                this.StartPosition = FormStartPosition.CenterScreen;
                OcultarTodosCampos();

                if (apiClient is ICursoApiClient)
                {
                    txtNome.Visible = true; txtNome.Enabled = true;
                    txtDescricao.Visible = true; txtDescricao.Enabled = true;
                    txtImagem.Visible = true; txtImagem.Enabled = true;
                    btnUpload.Visible = true; btnUpload.Enabled = true;
                    txtCargaHoraria.Visible = true; txtCargaHoraria.Enabled = true;
                    cboMaterias.Visible = true; cboMaterias.Enabled = true;
                    cboTipoCurso.Visible = true; cboTipoCurso.Enabled = true;
                    picPreview.Visible = true;

                    txtNome.MaxLength = 30;
                    txtDescricao.MaxLength = 100;
                    txtCargaHoraria.MaxLength = 4;

                    ConfigurarUploadImagem();
                    await CarregarComboboxes();
                }
                else if (apiClient is IMateriaApiClient)
                {
                    this.Size = new Size(1000, 420);
                    txtNome.Visible = true; txtNome.Enabled = true;
                    txtNome.Size = new Size(500, 50);
                    txtNome.Location = new Point(50, 100);
                    txtNome.MaxLength = 20;

                    btnSalvar.Location = new Point(120, 170);
                    btnCancelar.Location = new Point(300, 170);

                    void AddStripe(Panel p, int y, int w)
                    {
                        p.Visible = true; p.BackColor = Color.FromArgb(196, 18, 18);
                        p.Location = new Point(50, y); p.Size = new Size(w, 3);
                        if (!this.Controls.Contains(p)) this.Controls.Add(p);
                        p.BringToFront();
                    }

                    AddStripe(pnlStripe1, 260, 500);
                    AddStripe(pnlStripe2, 280, 450);
                    AddStripe(pnlStripe3, 300, 480);
                    AddStripe(pnlStripe4, 320, 420);
                    AddStripe(pnlStripe5, 340, 460);

                    picPreview.Visible = true;
                    picPreview.Size = new Size(350, 250);
                    picPreview.Location = new Point(600, 80);
                }
                else if (apiClient is ITipoDeCursosApiClient)
                {
                    this.Size = new Size(1000, 480);
                    txtNome.Visible = true; txtNome.Enabled = true;
                    txtNome.Size = new Size(500, 50);
                    txtNome.Location = new Point(50, 80);
                    txtNome.MaxLength = 15;

                    txtDescricao.Visible = true; txtDescricao.Enabled = true;
                    txtDescricao.Size = new Size(500, 50);
                    txtDescricao.Location = new Point(50, 150);
                    txtDescricao.MaxLength = 30;

                    btnSalvar.Location = new Point(120, 220);
                    btnCancelar.Location = new Point(300, 220);

                    void AddStripe(Panel p, int y, int w)
                    {
                        p.Visible = true; p.BackColor = Color.FromArgb(196, 18, 18);
                        p.Location = new Point(50, y); p.Size = new Size(w, 3);
                        if (!this.Controls.Contains(p)) this.Controls.Add(p);
                        p.BringToFront();
                    }

                    AddStripe(pnlStripe1, 300, 500);
                    AddStripe(pnlStripe2, 320, 450);
                    AddStripe(pnlStripe3, 340, 480);
                    AddStripe(pnlStripe4, 360, 420);
                    AddStripe(pnlStripe5, 380, 460);

                    picPreview.Visible = true;
                    picPreview.Size = new Size(350, 300);
                    picPreview.Location = new Point(600, 60);
                }

                btnSalvar.Visible = true; btnSalvar.Enabled = true;
                btnCancelar.Visible = true; btnCancelar.Enabled = true;
                btnSalvar.BringToFront();
                btnCancelar.BringToFront();

                this.BringToFront();
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro: {ex.Message}", "Erro");
            }
        }

        private async Task CarregarComboboxes()
        {
            try
            {
                var materiaApi = Program.ServiceProvider.GetRequiredService<IMateriaApiClient>();
                var tipoCursoApi = Program.ServiceProvider.GetRequiredService<ITipoDeCursosApiClient>();

                var materias = await materiaApi.GetAllAsync();
                cboMaterias.DataSource = materias?.ToList();
                cboMaterias.DisplayMember = "Nome";
                cboMaterias.ValueMember = "Id";

                var tipos = await tipoCursoApi.GetAllAsync();
                cboTipoCurso.DataSource = tipos?.ToList();
                cboTipoCurso.DisplayMember = "Nome";
                cboTipoCurso.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro ao carregar listas: {ex.Message}", "Erro");
            }
        }

        private bool ValidarCampos()
        {
            if (apiClient is IMateriaApiClient)
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text)) { FrmDetalhes.ShowMessage("O nome da matéria é obrigatório.", "Aviso"); return false; }
                if (txtNome.Text.Length > 20) { FrmDetalhes.ShowMessage("O nome da matéria não pode exceder 20 caracteres.", "Aviso"); return false; }
            }
            else if (apiClient is ICursoApiClient)
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text)) { FrmDetalhes.ShowMessage("O nome do curso é obrigatório.", "Aviso"); return false; }
                if (txtNome.Text.Length > 30) { FrmDetalhes.ShowMessage("O nome do curso não pode exceder 30 caracteres.", "Aviso"); return false; }
                
                if (string.IsNullOrWhiteSpace(txtDescricao.Text)) { FrmDetalhes.ShowMessage("A descrição é obrigatória.", "Aviso"); return false; }
                if (txtDescricao.Text.Length > 100) { FrmDetalhes.ShowMessage("A descrição não pode exceder 100 caracteres.", "Aviso"); return false; }
                
                if (string.IsNullOrWhiteSpace(txtImagem.Text)) { FrmDetalhes.ShowMessage("A imagem (URL ou arquivo) é obrigatória.", "Aviso"); return false; }
                
                if (!int.TryParse(txtCargaHoraria.Text, out int ch) || ch <= 0 || ch > 1000) 
                { 
                    FrmDetalhes.ShowMessage("A carga horária deve ser um número entre 1 e 1000.", "Aviso"); 
                    return false; 
                }

                if (cboMaterias.SelectedValue == null) { FrmDetalhes.ShowMessage("Selecione uma matéria.", "Aviso"); return false; }
                if (cboTipoCurso.SelectedValue == null) { FrmDetalhes.ShowMessage("Selecione um tipo de curso.", "Aviso"); return false; }
            }
            else if (apiClient is ITipoDeCursosApiClient)
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text)) { FrmDetalhes.ShowMessage("O nome do tipo de curso é obrigatório.", "Aviso"); return false; }
                if (txtNome.Text.Length > 15) { FrmDetalhes.ShowMessage("O nome não pode exceder 15 caracteres.", "Aviso"); return false; }
                
                if (string.IsNullOrWhiteSpace(txtDescricao.Text)) { FrmDetalhes.ShowMessage("A descrição é obrigatória.", "Aviso"); return false; }
                if (txtDescricao.Text.Length > 30) { FrmDetalhes.ShowMessage("A descrição não pode exceder 30 caracteres.", "Aviso"); return false; }
            }
            return true;
        }

        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                if (apiClient is ICursoApiClient cursoClient)
                {
                    var dto = new CursoCreateDto(txtNome.Text, txtDescricao.Text, txtImagem.Text, int.Parse(txtCargaHoraria.Text), (int)cboMaterias.SelectedValue, (int)cboTipoCurso.SelectedValue);
                    await cursoClient.CreateAsync(dto);
                }
                else if (apiClient is IMateriaApiClient materiaClient)
                {
                    var dto = new MateriaCreateDto(txtNome.Text);
                    await materiaClient.CreateAsync(dto);
                }
                else if (apiClient is ITipoDeCursosApiClient tipoClient)
                {
                    var dto = new TipoCursoCreateDto(txtNome.Text, txtDescricao.Text);
                    await tipoClient.CreateAsync(dto);
                }

                this.Close();
                var frm = new FrmCrudGenerico(apiClient);
                frm.Show();
            }
            catch (Exception ex)
            {
                FrmDetalhes.ShowMessage($"Erro ao salvar: {ex.Message}", "Erro");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            var frm = new FrmCrudGenerico(apiClient);
            frm.Show();
        }

        private void ConfigurarUploadImagem()
        {
            txtImagem.IconRightCursor = Cursors.Hand;
            txtImagem.IconRightClick += SelecionarImagem;
        }

        private void SelecionarImagem(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Removido .webp do filtro
                ofd.Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Validação extra por extensão
                    string ext = Path.GetExtension(ofd.FileName).ToLower();
                    if (ext == ".webp")
                    {
                        FrmDetalhes.ShowMessage("O formato WebP não é suportado pelo sistema Desktop. Por favor, utilize JPG ou PNG.", "Formato Inválido");
                        return;
                    }

                    try
                    {
                        using (var img = Image.FromFile(ofd.FileName))
                        {
                            // Aliviada a limitação: Aumentado para 1200px para melhor qualidade
                            int maxSide = 1200;
                            double ratio = (double)Math.Min(maxSide, Math.Max(img.Width, img.Height)) / Math.Max(img.Width, img.Height);
                            int newWidth = (int)(img.Width * ratio);
                            int newHeight = (int)(img.Height * ratio);

                            using (var bitmap = new Bitmap(newWidth, newHeight))
                            using (var g = Graphics.FromImage(bitmap))
                            {
                                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                g.DrawImage(img, 0, 0, newWidth, newHeight);

                                using (var ms = new MemoryStream())
                                {
                                    // Qualidade aumentada para 80% para evitar artefatos de compressão
                                    var encoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                                    var parameters = new EncoderParameters(1);
                                    parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 80L);
                                    
                                    bitmap.Save(ms, encoder, parameters);
                                    byte[] bytes = ms.ToArray();
                                    txtImagem.Text = $"data:image/jpeg;base64,{Convert.ToBase64String(bytes)}";
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        FrmDetalhes.ShowMessage("Erro ao processar imagem: " + ex.Message, "Erro");
                    }
                }
            }
        }
        private void txtImagem_TextChanged(object sender, EventArgs e) 
        { 
            string url = txtImagem.Text;
            if (string.IsNullOrEmpty(url))
            {
                picPreview.Image = Properties.Resources.courseIcon;
                return;
            }

            // Centralização Absoluta para API (5083)
            var sp = ProjetoFinal.Desktop.Program.ServiceProvider;
            var httpClient = sp.GetRequiredService<HttpClient>();
            string apiBase = httpClient.BaseAddress?.ToString().TrimEnd('/') ?? "http://localhost:5083";

            if (url.Contains(":5112")) 
                url = url.Replace("http://localhost:5112", apiBase).Replace("https://localhost:5112", apiBase);
            else if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("data:image"))
                url = apiBase + "/" + url.TrimStart('~').TrimStart('/');

            try 
            { 
                if (url.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                {
                    string base64Data = url.Substring(url.IndexOf(",") + 1);
                    byte[] imageBytes = Convert.FromBase64String(base64Data);
                    using var ms = new MemoryStream(imageBytes);
                    picPreview.Image = new Bitmap(Image.FromStream(ms));
                }
                else
                {
                    picPreview.ImageLocation = url;
                }
            } catch { 
                picPreview.Image = Properties.Resources.courseIcon;
            }

            // Reforça o placeholder para falhas de rede no Guna2PictureBox
            picPreview.ErrorImage = Properties.Resources.courseIcon;
            picPreview.InitialImage = Properties.Resources.courseIcon;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            SelecionarImagem(sender, e);
        }
    }
}
