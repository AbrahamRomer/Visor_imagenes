using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace VisorImagenes
{
    public partial class Form1 : Form
    {
        private string carpetaImagenes = @"C:\imagenes";
        private readonly string[] EXT = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        private List<string> rutas = new List<string>();
        private int indiceActual = -1;
        private bool modoGrises = false;
        private int rotacionActual = 0;

        private Bitmap original = null;
        private Bitmap renderizada = null;

        public Form1()
        {
            InitializeComponent();
            InicializarEventos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarImagenes();
        }

        private void InicializarEventos()
        {
            // ---------------- Menu
            miVisionNormal.Click += (s, ev) => CambiarVision(false);
            miVisionGrises.Click += (s, ev) => CambiarVision(true);
            miTamCentrada.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.CenterImage, rbCentrada);
            miTamAjustar.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.StretchImage, rbAjustar);
            miTamZoom.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.Zoom, rbZoom);
            miGuardar.Click += (s, ev) => GuardarActual();
            miSalir.Click += (s, ev) => Close();

            // ---------------- ToolStrip
            TbNormal.Click += (s, ev) => CambiarVision(false);
            TbGrises.Click += (s, ev) => CambiarVision(true);
            TbCentrada.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.CenterImage, rbCentrada);
            TbAjustar.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.StretchImage, rbAjustar);
            TbZoom.Click += (s, ev) => CambiarTamano(PictureBoxSizeMode.Zoom, rbZoom);

            // ---------------- ContextMenu
            ctxRotIzq.Click += (s, ev) => Rotar(-90);
            ctxRotDer.Click += (s, ev) => Rotar(90);
            ctxCopiar.Click += (s, ev) => CopiarActual();
            pictureBox1.ContextMenuStrip = contextMenuStrip;

            // ---------------- Botones
            btnPrimero.Click += (s, ev) => MostrarImagen(0);
            btnAnterior.Click += (s, ev) => MostrarImagen(indiceActual - 1);
            btnSiguiente.Click += (s, ev) => MostrarImagen(indiceActual + 1);
            btnUltimo.Click += (s, ev) => MostrarImagen(rutas.Count - 1);

            // ---------------- ComboBox
            comboBox1.SelectedIndexChanged += (s, ev) =>
            {
                if (comboBox1.SelectedIndex >= 0)
                    MostrarImagen(comboBox1.SelectedIndex);
            };

            // ---------------- RadioButtons
            rbNormal.CheckedChanged += (s, ev) => { if (rbNormal.Checked) CambiarVision(false); };
            rbGrises.CheckedChanged += (s, ev) => { if (rbGrises.Checked) CambiarVision(true); };
            rbCentrada.CheckedChanged += (s, ev) => { if (rbCentrada.Checked) CambiarTamano(PictureBoxSizeMode.CenterImage, rbCentrada); };
            rbAjustar.CheckedChanged += (s, ev) => { if (rbAjustar.Checked) CambiarTamano(PictureBoxSizeMode.StretchImage, rbAjustar); };
            rbZoom.CheckedChanged += (s, ev) => { if (rbZoom.Checked) CambiarTamano(PictureBoxSizeMode.Zoom, rbZoom); };
        }

        private void CargarImagenes()
        {
            if (!Directory.Exists(carpetaImagenes))
            {
                MessageBox.Show($"No existe la carpeta: {carpetaImagenes}");
                return;
            }

            rutas = Directory.GetFiles(carpetaImagenes)
                             .Where(f => EXT.Contains(Path.GetExtension(f).ToLower()))
                             .OrderBy(f => f)
                             .ToList();

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(rutas.Select(Path.GetFileName).ToArray());

            if (rutas.Count > 0) MostrarImagen(0);
        }

        private void MostrarImagen(int indice)
        {
            if (indice < 0 || indice >= rutas.Count) return;

            renderizada?.Dispose();
            original?.Dispose();

            original = new Bitmap(rutas[indice]);
            indiceActual = indice;
            comboBox1.SelectedIndex = indiceActual;

            RefrescarImagen();

            stRuta.Text = rutas[indiceActual];
            stIndice.Text = $"{indiceActual + 1} de {rutas.Count}";
            lblContador.Text = (indiceActual + 1).ToString();
        }

        private void RefrescarImagen()
        {
            if (original == null) return;

            renderizada?.Dispose();
            renderizada = (Bitmap)original.Clone();

            // Rotación
            int r = ((rotacionActual % 360) + 360) % 360;
            if (r == 90) renderizada.RotateFlip(RotateFlipType.Rotate90FlipNone);
            else if (r == 180) renderizada.RotateFlip(RotateFlipType.Rotate180FlipNone);
            else if (r == 270) renderizada.RotateFlip(RotateFlipType.Rotate270FlipNone);

            // Escala de grises
            if (modoGrises)
            {
                renderizada = AGrises(renderizada);
            }

            pictureBox1.Image = renderizada;
        }

        private Bitmap AGrises(Bitmap bmp)
        {
            Bitmap b = new Bitmap(bmp.Width, bmp.Height);
            using (Graphics g = Graphics.FromImage(b))
            {
                var cm = new ColorMatrix(new float[][]
                {
                    new float[] {0.3f,0.3f,0.3f,0,0},
                    new float[] {0.59f,0.59f,0.59f,0,0},
                    new float[] {0.11f,0.11f,0.11f,0,0},
                    new float[] {0,0,0,1,0},
                    new float[] {0,0,0,0,1}
                });
                using (var ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm);
                    g.DrawImage(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height),
                        0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, ia);
                }
            }
            bmp.Dispose();
            return b;
        }

        private void CambiarVision(bool gris)
        {
            modoGrises = gris;
            rbNormal.Checked = !gris;
            rbGrises.Checked = gris;
            miVisionNormal.Checked = !gris;
            miVisionGrises.Checked = gris;
            TbNormal.Checked = !gris;
            TbGrises.Checked = gris;
            RefrescarImagen();
        }

        private void CambiarTamano(PictureBoxSizeMode modo, RadioButton rb)
        {
            pictureBox1.SizeMode = modo;

            rbCentrada.Checked = rb == rbCentrada;
            rbAjustar.Checked = rb == rbAjustar;
            rbZoom.Checked = rb == rbZoom;

            miTamCentrada.Checked = rb == rbCentrada;
            miTamAjustar.Checked = rb == rbAjustar;
            miTamZoom.Checked = rb == rbZoom;

            TbCentrada.Checked = rb == rbCentrada;
            TbAjustar.Checked = rb == rbAjustar;
            TbZoom.Checked = rb == rbZoom;
        }

        private void Rotar(int grados)
        {
            rotacionActual = (rotacionActual + grados) % 360;
            RefrescarImagen();
        }

        private void GuardarActual()
        {
            if (renderizada == null) return;
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG|*.png|JPEG|*.jpg|BMP|*.bmp";
                dlg.FileName = Path.GetFileNameWithoutExtension(rutas[indiceActual]) + "_editada";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat fmt = ImageFormat.Png;
                    switch (Path.GetExtension(dlg.FileName).ToLower())
                    {
                        case ".jpg": fmt = ImageFormat.Jpeg; break;
                        case ".bmp": fmt = ImageFormat.Bmp; break;
                    }
                    renderizada.Save(dlg.FileName, fmt);
                }
            }
        }

        private void CopiarActual()
        {
            if (renderizada != null)
                Clipboard.SetImage(renderizada);
        }

        // Métodos vacíos requeridos por el designer
        private void miGuardar_Click(object sender, EventArgs e) { }
        private void miSalir_Click(object sender, EventArgs e) { }
        private void rbNormal_CheckedChanged(object sender, EventArgs e) { }
        private void rbGrises_CheckedChanged(object sender, EventArgs e) { }
        private void rbCentrada_CheckedChanged(object sender, EventArgs e) { }
        private void rbAjustar_CheckedChanged(object sender, EventArgs e) { }
        private void rbZoom_CheckedChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void btnPrimero_Click(object sender, EventArgs e) { }
        private void btnAnterior_Click(object sender, EventArgs e) { }
        private void btnSiguiente_Click(object sender, EventArgs e) { }
        private void btnUltimo_Click(object sender, EventArgs e) { }

        
    }
}
