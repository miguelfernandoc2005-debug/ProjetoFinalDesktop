using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using ProjetoFinal.Application.DTOs;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;

namespace ProjetoFinal.Desktop
{
    public class FrmDetalhes : Form
    {
        public FrmDetalhes(object data, string title, IEnumerable<CursoDto> cursosRelacionados = null)
        {
            BuildLayout(data, title, cursosRelacionados);
        }

        private void BuildLayout(object data, string title, IEnumerable<CursoDto> cursosRelacionados)
        {
            this.Text = $"Detalhes - {title}";
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(15, 15, 15);
            this.FormBorderStyle = FormBorderStyle.None;

            var borderForm = new Guna2BorderlessForm();
            borderForm.ContainerControl = this;
            borderForm.BorderRadius = 25;
            borderForm.DragForm = false;
            borderForm.ResizeForm = false;

            // ─── Header ───────────────────────────────────────────────
            var pnlHeader = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                FillColor = Color.FromArgb(196, 18, 18),
                BorderRadius = 0
            };


            var btnClose = new Guna2Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                FillColor = Color.FromArgb(196, 18, 18),
                BorderColor = Color.Transparent,
                BorderThickness = 0,
                BackColor = Color.FromArgb(196, 18, 18),
                Size = new Size(40, 40),
                Location = new Point(945, 5),
                Cursor = Cursors.Hand,
                BorderRadius = 0,
                Animated = true
            };
            btnClose.Click += (s, e) => this.Close();

            // ─── Conteúdo com scroll apenas vertical ─────────────────
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 10, 20),
                BackColor = Color.FromArgb(15, 15, 15)
            };
            // Truque WinForms para forçar apenas scroll vertical (sem horizontal)
            scroll.AutoScroll = false;
            scroll.HorizontalScroll.Maximum = 0;
            scroll.HorizontalScroll.Enabled = false;
            scroll.HorizontalScroll.Visible = false;
            scroll.AutoScroll = true;

            // Scroll primeiro, depois header — WinForms dock processa do ÚLTIMO ao PRIMEIRO
            this.Controls.Add(scroll);

            pnlHeader.Controls.Add(btnClose);
            this.Controls.Add(pnlHeader); // adicionado por último → processado primeiro → fica no topo

            var flowContent = new FlowLayoutPanel
            {
                Location = new Point(20, 15),
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Width = 900, // Cabe dentro dos 1000px do form sem overflow
                BackColor = Color.Transparent
            };
            scroll.Controls.Add(flowContent);


            if (data is CursoDto curso)
                ExibirDetalhesCurso(flowContent, curso);
            else if (data is MateriaDto materia)
                ExibirDetalhesRelacionados(flowContent, "MATÉRIA", materia.Nome, cursosRelacionados);
            else if (data is TipoCursoDto tipo)
                ExibirDetalhesRelacionados(flowContent, "TIPO DE CURSO", tipo.Nome, cursosRelacionados, tipo.Descricao);

            // ─── Ajuste dinâmico de altura ───────────────
            flowContent.PerformLayout();
            int requiredHeight = pnlHeader.Height + flowContent.Bottom; 
            this.Height = Math.Min(Screen.PrimaryScreen.WorkingArea.Height - 50, requiredHeight);
            this.StartPosition = FormStartPosition.CenterScreen; 
        }

        private void ExibirDetalhesCurso(FlowLayoutPanel container, CursoDto curso)
        {
            // ─── Card banner (imagem + info) ──────────────────────────
            var cardBanner = new Guna2Panel
            {
                Width = 900,
                Height = 310,
                FillColor = Color.FromArgb(25, 25, 25),
                BorderRadius = 20,
                Margin = new Padding(0, 0, 0, 25)
            };

            var pic = new Guna2PictureBox
            {
                Size = new Size(440, 270),
                Location = new Point(20, 20),
                BorderRadius = 15,
                FillColor = Color.FromArgb(40, 40, 40),
                SizeMode = PictureBoxSizeMode.Zoom // Garante que imagens largas caibam sem esticar
            };
            // Placeholder como base absoluta
            pic.Image = Properties.Resources.courseIcon;
            pic.ErrorImage = Properties.Resources.courseIcon;
            pic.InitialImage = Properties.Resources.courseIcon;

            if (!string.IsNullOrEmpty(curso.ImagemCapaUrl))
            {
                string url = curso.ImagemCapaUrl;
                // Centralização Absoluta: Força toda URL (relativa ou da porta 5112) para a API porta 5083
                var sp = ProjetoFinal.Desktop.Program.ServiceProvider;
                var httpClient = sp.GetRequiredService<HttpClient>();
                string apiBase = httpClient.BaseAddress?.ToString().TrimEnd('/') ?? "http://localhost:5083";

                if (url.Contains(":5112")) 
                    url = url.Replace("http://localhost:5112", apiBase).Replace("https://localhost:5112", apiBase);
                else if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !url.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                    url = apiBase + "/" + url.TrimStart('~').TrimStart('/');

                if (url.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        string base64Data = url.Substring(url.IndexOf(",") + 1);
                        byte[] imageBytes = Convert.FromBase64String(base64Data);
                        using var ms = new MemoryStream(imageBytes);
                        pic.Image = new Bitmap(Image.FromStream(ms));
                    }
                    catch { /* Mantém placeholder */ }
                }
                else
                {
                    // Download manual com bypass de cache para garantir consistência com a Grid
                    Task.Run(async () => {
                        try {
                            string dlUrl = url + (url.Contains("?") ? "&" : "?") + "v=" + DateTime.Now.Ticks;
                            using var client = new HttpClient();
                            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) KasperDesktop/1.0");
                            
                            var bytes = await client.GetByteArrayAsync(dlUrl);
                            using var ms = new MemoryStream(bytes);
                            var img = new Bitmap(Image.FromStream(ms));
                            
                            if (pic.InvokeRequired)
                                pic.Invoke(new Action(() => pic.Image = img));
                            else
                                pic.Image = img;
                        } catch { /* Mantém placeholder em caso de erro */ }
                    });
                }
            }

            cardBanner.Controls.Add(pic);

            // Texto à direita da imagem
            int tx = 480;
            AddLabel(cardBanner, curso.Nome, "Segoe UI", 20, FontStyle.Bold, Color.White, new Point(tx, 20), new Size(400, 70));

            var tagCarga = new Guna2Button
            {
                Text = $"  {curso.CargaHoraria} Horas",
                FillColor = Color.FromArgb(196, 18, 18),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Size = new Size(130, 30),
                Location = new Point(tx, 100),
                BorderRadius = 8,
                Enabled = false
            };
            cardBanner.Controls.Add(tagCarga);

            AddLabel(cardBanner, "MATÉRIA",     "Segoe UI", 8,  FontStyle.Bold,   Color.Gray,     new Point(tx, 145));
            AddLabel(cardBanner, curso.NomeMateria ?? "Geral",  "Segoe UI", 12, FontStyle.Bold, Color.Gainsboro, new Point(tx, 160));
            AddLabel(cardBanner, "CATEGORIA",   "Segoe UI", 8,  FontStyle.Bold,   Color.Gray,     new Point(tx, 200));
            AddLabel(cardBanner, curso.NomeTipoCurso ?? "Livre","Segoe UI", 12, FontStyle.Bold, Color.Gainsboro, new Point(tx, 215));

            container.Controls.Add(cardBanner);

            // ─── Descrição ────────────────────────────────────────────
            AddSectionTitle(container, "DESCRIÇÃO DO CURSO");

            var pnlDesc = new Guna2Panel
            {
                Width = 900,
                AutoSize = true,
                FillColor = Color.FromArgb(22, 22, 22),
                BorderRadius = 15,
                Padding = new Padding(20),
                Margin = new Padding(0, 0, 0, 30)
            };
            var lblDesc = new Label
            {
                Text = curso.Descricao ?? "Nenhuma descrição disponível para este curso.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.Silver,
                AutoSize = true,
                MaximumSize = new Size(860, 0)
            };
            pnlDesc.Controls.Add(lblDesc);
            container.Controls.Add(pnlDesc);
        }

        private void ExibirDetalhesRelacionados(FlowLayoutPanel container, string label, string nome,
            IEnumerable<CursoDto> cursos, string descricao = null)
        {
            // ─── Card cabeçalho ───────────────────────────────────────
            var cardHeader = new Guna2Panel
            {
                Width = 900,
                Height = 110,
                FillColor = Color.FromArgb(25, 25, 25),
                BorderRadius = 20,
                Margin = new Padding(0, 0, 0, 20)
            };
            AddLabel(cardHeader, label, "Segoe UI", 9, FontStyle.Bold, Color.FromArgb(196, 18, 18), new Point(25, 20));
            AddLabel(cardHeader, nome.ToUpper(), "Segoe UI", 22, FontStyle.Bold, Color.White, new Point(22, 40), new Size(860, 55));
            container.Controls.Add(cardHeader);

            // ─── Descrição (se existir) ───────────────────────────────
            if (!string.IsNullOrEmpty(descricao))
            {
                var pnlD = new Guna2Panel
                {
                    Width = 900, AutoSize = true,
                    FillColor = Color.FromArgb(22, 22, 22),
                    BorderRadius = 15, Padding = new Padding(20),
                    Margin = new Padding(0, 0, 0, 20)
                };
                var lblD = new Label
                {
                    Text = descricao, Font = new Font("Segoe UI", 11),
                    ForeColor = Color.Silver, AutoSize = true,
                    MaximumSize = new Size(860, 0)
                };
                pnlD.Controls.Add(lblD);
                container.Controls.Add(pnlD);
            }

            // ─── Cursos vinculados ────────────────────────────────────
            AddSectionTitle(container, "CURSOS VINCULADOS");

            if (cursos == null || !cursos.Any())
            {
                var lblNone = new Label
                {
                    Text = "Nenhum curso associado a este item no momento.",
                    Font = new Font("Segoe UI", 11, FontStyle.Italic),
                    ForeColor = Color.Gray, AutoSize = true,
                    Margin = new Padding(5, 0, 0, 30)
                };
                container.Controls.Add(lblNone);
            }
            else
            {
                var flow = new FlowLayoutPanel
                {
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    MaximumSize = new Size(890, 0), // Trava largura → força WrapContents funcionar
                    WrapContents = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    Margin = new Padding(0, 0, 0, 30),
                    BackColor = Color.Transparent
                };
                foreach (var c in cursos)
                {
                    var card = new Guna2Panel
                    {
                        Width = 280, Height = 75,
                        FillColor = Color.FromArgb(30, 30, 30),
                        BorderRadius = 12,
                        Margin = new Padding(0, 0, 12, 12)
                    };
                    var dot = new Panel
                    {
                        Size = new Size(8, 8),
                        Location = new Point(15, 34),
                        BackColor = Color.FromArgb(196, 18, 18)
                    };
                    var l = new Label
                    {
                        Text = c.Nome,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.White,
                        AutoSize = false,
                        Size = new Size(240, 55),
                        Location = new Point(32, 10),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    card.Controls.Add(dot);
                    card.Controls.Add(l);
                    flow.Controls.Add(card);
                }
                container.Controls.Add(flow);
            }
        }

        // ─── Helpers ─────────────────────────────────────────────────────
        private void AddLabel(Control parent, string text, string fontName, float fontSize,
            FontStyle style, Color color, Point location, Size? size = null)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font(fontName, fontSize, style),
                ForeColor = color,
                Location = location,
                AutoSize = size == null
            };
            if (size.HasValue) lbl.Size = size.Value;
            parent.Controls.Add(lbl);
        }

        private void AddSectionTitle(FlowLayoutPanel container, string text)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 10),
                BackColor = Color.Transparent
            };
            container.Controls.Add(lbl);
        }
        public static void ShowMessage(string message, string title = "Aviso")
        {
            var frm = new Form
            {
                Size = new Size(400, 200),
                BackColor = Color.FromArgb(20, 20, 20),
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                TopMost = true
            };

            var border = new Guna2BorderlessForm { ContainerControl = frm, BorderRadius = 20 };
            
            var pnlHeader = new Guna2Panel { Dock = DockStyle.Top, Height = 40, FillColor = Color.Transparent };
            var lblT = new Label { Text = title.ToUpper(), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 15), AutoSize = true, BackColor = Color.Transparent };
            pnlHeader.Controls.Add(lblT);
            frm.Controls.Add(pnlHeader);

            var lblM = new Label { Text = message, ForeColor = Color.Silver, Font = new Font("Segoe UI", 11), Location = new Point(20, 70), Size = new Size(360, 60), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            frm.Controls.Add(lblM);

            var btnOk = new Guna2Button { Text = "OK", FillColor = Color.FromArgb(196, 18, 18), ForeColor = Color.White, BorderRadius = 10, Size = new Size(100, 35), Location = new Point(150, 145), Cursor = Cursors.Hand, Animated = true };
            btnOk.Click += (s, e) => frm.Close();
            frm.Controls.Add(btnOk);

            frm.ShowDialog();
        }

        public static bool ShowConfirm(string message)
        {
            bool result = false;
            var frm = new Form
            {
                Size = new Size(400, 220),
                BackColor = Color.FromArgb(20, 20, 20),
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                TopMost = true
            };

            var border = new Guna2BorderlessForm { ContainerControl = frm, BorderRadius = 20 };
            
            var pnlHeader = new Guna2Panel { Dock = DockStyle.Top, Height = 40, FillColor = Color.Transparent };
            var lblT = new Label { Text = "CONFIRMAÇÃO", ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(15, 15), AutoSize = true, BackColor = Color.Transparent };
            pnlHeader.Controls.Add(lblT);
            frm.Controls.Add(pnlHeader);

            var lblM = new Label { Text = message, ForeColor = Color.Silver, Font = new Font("Segoe UI", 11), Location = new Point(20, 70), Size = new Size(360, 60), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };
            frm.Controls.Add(lblM);

            var btnSim = new Guna2Button { Text = "Sim", FillColor = Color.FromArgb(196, 18, 18), ForeColor = Color.White, BorderRadius = 10, Size = new Size(100, 35), Location = new Point(80, 160), Cursor = Cursors.Hand, Animated = true };
            btnSim.Click += (s, e) => { result = true; frm.Close(); };
            
            var btnNao = new Guna2Button { Text = "Não", FillColor = Color.FromArgb(40, 40, 40), ForeColor = Color.White, BorderRadius = 10, Size = new Size(100, 35), Location = new Point(220, 160), Cursor = Cursors.Hand, Animated = true };
            btnNao.Click += (s, e) => { result = false; frm.Close(); };

            frm.Controls.Add(btnSim);
            frm.Controls.Add(btnNao);

            frm.ShowDialog();
            return result;
        }
    }
}
