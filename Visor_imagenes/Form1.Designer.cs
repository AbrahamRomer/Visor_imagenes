namespace VisorImagenes
{
    partial class Form1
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

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.miGuardar = new System.Windows.Forms.ToolStripMenuItem();
            this.miSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.mVision = new System.Windows.Forms.ToolStripMenuItem();
            this.miVisionNormal = new System.Windows.Forms.ToolStripMenuItem();
            this.miVisionGrises = new System.Windows.Forms.ToolStripMenuItem();
            this.mTamaño = new System.Windows.Forms.ToolStripMenuItem();
            this.miTamCentrada = new System.Windows.Forms.ToolStripMenuItem();
            this.miTamAjustar = new System.Windows.Forms.ToolStripMenuItem();
            this.miTamZoom = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stRuta = new System.Windows.Forms.ToolStripStatusLabel();
            this.stIndice = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnPrimero = new System.Windows.Forms.Button();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.btnUltimo = new System.Windows.Forms.Button();
            this.gbVision = new System.Windows.Forms.GroupBox();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.rbGrises = new System.Windows.Forms.RadioButton();
            this.gbTamaño = new System.Windows.Forms.GroupBox();
            this.rbCentrada = new System.Windows.Forms.RadioButton();
            this.rbAjustar = new System.Windows.Forms.RadioButton();
            this.rbZoom = new System.Windows.Forms.RadioButton();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxRotIzq = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxRotDer = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxCopiar = new System.Windows.Forms.ToolStripMenuItem();
            this.lblContador = new System.Windows.Forms.Label();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.TbNormal = new System.Windows.Forms.ToolStripButton();
            this.TbGrises = new System.Windows.Forms.ToolStripButton();
            this.TbCentrada = new System.Windows.Forms.ToolStripButton();
            this.TbAjustar = new System.Windows.Forms.ToolStripButton();
            this.TbZoom = new System.Windows.Forms.ToolStripButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.gbVision.SuspendLayout();
            this.gbTamaño.SuspendLayout();
            this.contextMenuStrip.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mArchivo,
            this.mVision,
            this.mTamaño});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(650, 24);
            this.menuStrip1.TabIndex = 1;
            // 
            // mArchivo
            // 
            this.mArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miGuardar,
            this.miSalir});
            this.mArchivo.Name = "mArchivo";
            this.mArchivo.Size = new System.Drawing.Size(60, 20);
            this.mArchivo.Text = "Archivo";
            // 
            // miGuardar
            // 
            this.miGuardar.Name = "miGuardar";
            this.miGuardar.Size = new System.Drawing.Size(116, 22);
            this.miGuardar.Text = "Guardar";
            this.miGuardar.Click += new System.EventHandler(this.miGuardar_Click);
            // 
            // miSalir
            // 
            this.miSalir.Name = "miSalir";
            this.miSalir.Size = new System.Drawing.Size(116, 22);
            this.miSalir.Text = "Salir";
            this.miSalir.Click += new System.EventHandler(this.miSalir_Click);
            // 
            // mVision
            // 
            this.mVision.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miVisionNormal,
            this.miVisionGrises});
            this.mVision.Name = "mVision";
            this.mVision.Size = new System.Drawing.Size(51, 20);
            this.mVision.Text = "Vision";
            // 
            // miVisionNormal
            // 
            this.miVisionNormal.Name = "miVisionNormal";
            this.miVisionNormal.Size = new System.Drawing.Size(156, 22);
            this.miVisionNormal.Text = "Normal";
            this.miVisionNormal.Click += new System.EventHandler(this.rbNormal_CheckedChanged);
            // 
            // miVisionGrises
            // 
            this.miVisionGrises.Name = "miVisionGrises";
            this.miVisionGrises.Size = new System.Drawing.Size(156, 22);
            this.miVisionGrises.Text = "Escala de Grises";
            this.miVisionGrises.Click += new System.EventHandler(this.rbGrises_CheckedChanged);
            // 
            // mTamaño
            // 
            this.mTamaño.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miTamCentrada,
            this.miTamAjustar,
            this.miTamZoom});
            this.mTamaño.Name = "mTamaño";
            this.mTamaño.Size = new System.Drawing.Size(61, 20);
            this.mTamaño.Text = "Tamaño";
            // 
            // miTamCentrada
            // 
            this.miTamCentrada.Name = "miTamCentrada";
            this.miTamCentrada.Size = new System.Drawing.Size(122, 22);
            this.miTamCentrada.Text = "Centrada";
            // 
            // miTamAjustar
            // 
            this.miTamAjustar.Name = "miTamAjustar";
            this.miTamAjustar.Size = new System.Drawing.Size(122, 22);
            this.miTamAjustar.Text = "Ajustar";
            // 
            // miTamZoom
            // 
            this.miTamZoom.Name = "miTamZoom";
            this.miTamZoom.Size = new System.Drawing.Size(122, 22);
            this.miTamZoom.Text = "Zoom";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.stRuta,
            this.stIndice});
            this.statusStrip1.Location = new System.Drawing.Point(0, 428);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(650, 22);
            this.statusStrip1.TabIndex = 3;
           
            // 
            // stRuta
            // 
            this.stRuta.Name = "stRuta";
            this.stRuta.Size = new System.Drawing.Size(0, 17);
            // 
            // stIndice
            // 
            this.stIndice.Name = "stIndice";
            this.stIndice.Size = new System.Drawing.Size(0, 17);
            // 
            // btnPrimero
            // 
            this.btnPrimero.Location = new System.Drawing.Point(38, 376);
            this.btnPrimero.Name = "btnPrimero";
            this.btnPrimero.Size = new System.Drawing.Size(75, 23);
            this.btnPrimero.TabIndex = 5;
            this.btnPrimero.Text = "<<";
            this.btnPrimero.Click += new System.EventHandler(this.btnPrimero_Click);
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(119, 376);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(75, 23);
            this.btnAnterior.TabIndex = 6;
            this.btnAnterior.Text = "<";
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.Location = new System.Drawing.Point(212, 376);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(75, 23);
            this.btnSiguiente.TabIndex = 7;
            this.btnSiguiente.Text = ">";
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // btnUltimo
            // 
            this.btnUltimo.Location = new System.Drawing.Point(294, 376);
            this.btnUltimo.Name = "btnUltimo";
            this.btnUltimo.Size = new System.Drawing.Size(75, 23);
            this.btnUltimo.TabIndex = 8;
            this.btnUltimo.Text = ">>";
            this.btnUltimo.Click += new System.EventHandler(this.btnUltimo_Click);
            // 
            // gbVision
            // 
            this.gbVision.Controls.Add(this.rbGrises);
            this.gbVision.Controls.Add(this.rbNormal);
            this.gbVision.Location = new System.Drawing.Point(411, 96);
            this.gbVision.Name = "gbVision";
            this.gbVision.Size = new System.Drawing.Size(200, 100);
            this.gbVision.TabIndex = 9;
            this.gbVision.TabStop = false;
            this.gbVision.Text = "Vision";
            // 
            // rbNormal
            // 
            this.rbNormal.Location = new System.Drawing.Point(47, 30);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(104, 24);
            this.rbNormal.TabIndex = 0;
            this.rbNormal.Text = "Normal";
            this.rbNormal.CheckedChanged += new System.EventHandler(this.rbNormal_CheckedChanged);
            // 
            // rbGrises
            // 
            this.rbGrises.Location = new System.Drawing.Point(47, 60);
            this.rbGrises.Name = "rbGrises";
            this.rbGrises.Size = new System.Drawing.Size(104, 24);
            this.rbGrises.TabIndex = 1;
            this.rbGrises.Text = "Escala de Grises";
            this.rbGrises.CheckedChanged += new System.EventHandler(this.rbGrises_CheckedChanged);
            // 
            // gbTamaño
            // 
            this.gbTamaño.Controls.Add(this.rbCentrada);
            this.gbTamaño.Controls.Add(this.rbAjustar);
            this.gbTamaño.Controls.Add(this.rbZoom);
            this.gbTamaño.Location = new System.Drawing.Point(411, 252);
            this.gbTamaño.Name = "gbTamaño";
            this.gbTamaño.Size = new System.Drawing.Size(200, 100);
            this.gbTamaño.TabIndex = 10;
            this.gbTamaño.TabStop = false;
            this.gbTamaño.Text = "Tamaño";
            // 
            // rbCentrada
            // 
            this.rbCentrada.Location = new System.Drawing.Point(60, 70);
            this.rbCentrada.Name = "rbCentrada";
            this.rbCentrada.Size = new System.Drawing.Size(104, 24);
            this.rbCentrada.TabIndex = 0;
            this.rbCentrada.Text = "Centrada";
            this.rbCentrada.CheckedChanged += new System.EventHandler(this.rbCentrada_CheckedChanged);
            // 
            // rbAjustar
            // 
            this.rbAjustar.Location = new System.Drawing.Point(60, 40);
            this.rbAjustar.Name = "rbAjustar";
            this.rbAjustar.Size = new System.Drawing.Size(104, 24);
            this.rbAjustar.TabIndex = 1;
            this.rbAjustar.Text = "Ajustar";
            this.rbAjustar.CheckedChanged += new System.EventHandler(this.rbAjustar_CheckedChanged);
            // 
            // rbZoom
            // 
            this.rbZoom.Location = new System.Drawing.Point(60, 10);
            this.rbZoom.Name = "rbZoom";
            this.rbZoom.Size = new System.Drawing.Size(104, 24);
            this.rbZoom.TabIndex = 2;
            this.rbZoom.Text = "Zoom";
            this.rbZoom.CheckedChanged += new System.EventHandler(this.rbZoom_CheckedChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.Location = new System.Drawing.Point(119, 64);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(250, 21);
            this.comboBox1.TabIndex = 12;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // contextMenuStrip
            // 
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctxRotIzq,
            this.ctxRotDer,
            this.ctxCopiar});
            this.contextMenuStrip.Name = "contextMenuStrip";
            this.contextMenuStrip.Size = new System.Drawing.Size(187, 70);
            // 
            // ctxRotIzq
            // 
            this.ctxRotIzq.Name = "ctxRotIzq";
            this.ctxRotIzq.Size = new System.Drawing.Size(186, 22);
            this.ctxRotIzq.Text = "Girar 90 a la izquierda";
            // 
            // ctxRotDer
            // 
            this.ctxRotDer.Name = "ctxRotDer";
            this.ctxRotDer.Size = new System.Drawing.Size(186, 22);
            this.ctxRotDer.Text = "Girar 90 a la derecha";
            // 
            // ctxCopiar
            // 
            this.ctxCopiar.Name = "ctxCopiar";
            this.ctxCopiar.Size = new System.Drawing.Size(186, 22);
            this.ctxCopiar.Text = "Copiar";
            // 
            // lblContador
            // 
            this.lblContador.Location = new System.Drawing.Point(239, 436);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(100, 23);
            this.lblContador.TabIndex = 13;
            this.lblContador.Text = "0";
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TbNormal,
            this.TbGrises,
            this.TbCentrada,
            this.TbAjustar,
            this.TbZoom});
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(650, 25);
            this.toolStrip1.TabIndex = 14;
            // 
            // TbNormal
            // 
            this.TbNormal.Image = global::Visor_imagenes.Properties.Resources.imagen;
            this.TbNormal.Name = "TbNormal";
            this.TbNormal.Size = new System.Drawing.Size(23, 22);
            // 
            // TbGrises
            // 
            this.TbGrises.Image = global::Visor_imagenes.Properties.Resources.escala_de_grises;
            this.TbGrises.Name = "TbGrises";
            this.TbGrises.Size = new System.Drawing.Size(23, 22);
            // 
            // TbCentrada
            // 
            this.TbCentrada.Image = global::Visor_imagenes.Properties.Resources.centro;
            this.TbCentrada.Name = "TbCentrada";
            this.TbCentrada.Size = new System.Drawing.Size(23, 22);
            // 
            // TbAjustar
            // 
            this.TbAjustar.Image = global::Visor_imagenes.Properties.Resources.ajuste_de_imagen;
            this.TbAjustar.Name = "TbAjustar";
            this.TbAjustar.Size = new System.Drawing.Size(23, 22);
            // 
            // TbZoom
            // 
            this.TbZoom.Image = global::Visor_imagenes.Properties.Resources.dar_un_golpe_de_zoom;
            this.TbZoom.Name = "TbZoom";
            this.TbZoom.Size = new System.Drawing.Size(23, 22);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(38, 96);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(331, 256);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "Imagen Actual:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(650, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnPrimero);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnUltimo);
            this.Controls.Add(this.gbVision);
            this.Controls.Add(this.gbTamaño);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblContador);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Visor de imágenes";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.gbVision.ResumeLayout(false);
            this.gbTamaño.ResumeLayout(false);
            this.contextMenuStrip.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mArchivo, miGuardar, miSalir;
        private System.Windows.Forms.ToolStripMenuItem mVision, miVisionNormal, miVisionGrises;
        private System.Windows.Forms.ToolStripMenuItem mTamaño, miTamCentrada, miTamAjustar, miTamZoom;

        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stRuta, stIndice;

        private System.Windows.Forms.PictureBox pictureBox1;

        private System.Windows.Forms.Button btnPrimero, btnAnterior, btnSiguiente, btnUltimo;

        private System.Windows.Forms.GroupBox gbVision;
        private System.Windows.Forms.RadioButton rbNormal, rbGrises;

        private System.Windows.Forms.GroupBox gbTamaño;
        private System.Windows.Forms.RadioButton rbCentrada, rbAjustar, rbZoom;
        private System.Windows.Forms.ComboBox comboBox1;

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem ctxRotIzq, ctxRotDer, ctxCopiar;

        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton TbNormal;
        private System.Windows.Forms.ToolStripButton TbGrises;
        private System.Windows.Forms.ToolStripButton TbCentrada;
        private System.Windows.Forms.ToolStripButton TbAjustar;
        private System.Windows.Forms.ToolStripButton TbZoom;
        private System.Windows.Forms.Label label1;
    }
}
