namespace pryVillagraSP3
{
    partial class Repuestos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            gboDatos = new GroupBox();
            txtDescripcion = new TextBox();
            nudPrecio = new NumericUpDown();
            mtbNumero = new MaskedTextBox();
            btnCancelar = new Button();
            btnRegistrar = new Button();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            lblNumero = new Label();
            cmbMarca = new ComboBox();
            cmbOrigenFiltro = new ComboBox();
            lblOrigen = new Label();
            lblMarca = new Label();
            tabPage2 = new TabPage();
            gboConsulta = new GroupBox();
            lblMarcaFiltro = new Label();
            lblOrigenFiltro = new Label();
            cboOrigen = new ComboBox();
            cboMarcaFiltro = new ComboBox();
            dgvDatos = new DataGridView();
            colMarca = new DataGridViewTextBoxColumn();
            colOrigen = new DataGridViewTextBoxColumn();
            colNumero = new DataGridViewTextBoxColumn();
            colDescripcion = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            gboDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            tabPage2.SuspendLayout();
            gboConsulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(17, 6);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(558, 432);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(gboDatos);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(550, 404);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // gboDatos
            // 
            gboDatos.Controls.Add(txtDescripcion);
            gboDatos.Controls.Add(nudPrecio);
            gboDatos.Controls.Add(mtbNumero);
            gboDatos.Controls.Add(btnCancelar);
            gboDatos.Controls.Add(btnRegistrar);
            gboDatos.Controls.Add(lblPrecio);
            gboDatos.Controls.Add(lblDescripcion);
            gboDatos.Controls.Add(lblNumero);
            gboDatos.Controls.Add(cmbMarca);
            gboDatos.Controls.Add(cmbOrigenFiltro);
            gboDatos.Controls.Add(lblOrigen);
            gboDatos.Controls.Add(lblMarca);
            gboDatos.Location = new Point(6, 18);
            gboDatos.Name = "gboDatos";
            gboDatos.Size = new Size(430, 365);
            gboDatos.TabIndex = 0;
            gboDatos.TabStop = false;
            gboDatos.Text = "Datos Repuesto";
            gboDatos.Enter += gboDatos_Enter;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(125, 179);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(100, 23);
            txtDescripcion.TabIndex = 11;
            // 
            // nudPrecio
            // 
            nudPrecio.Location = new Point(125, 241);
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(62, 23);
            nudPrecio.TabIndex = 10;
            nudPrecio.ValueChanged += nudPrecio_ValueChanged;
            // 
            // mtbNumero
            // 
            mtbNumero.Location = new Point(125, 122);
            mtbNumero.Mask = "99999";
            mtbNumero.Name = "mtbNumero";
            mtbNumero.Size = new Size(100, 23);
            mtbNumero.TabIndex = 9;
            mtbNumero.ValidatingType = typeof(int);
            mtbNumero.MaskInputRejected += mtbNumero_MaskInputRejected;
            mtbNumero.KeyPress += mtbNumero_KeyPress;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(276, 307);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(101, 33);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(276, 243);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(101, 33);
            btnRegistrar.TabIndex = 7;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(25, 243);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 6;
            lblPrecio.Text = "Precio";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(25, 182);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 5;
            lblDescripcion.Text = "Descripción";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(25, 122);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 4;
            lblNumero.Text = "Número";
            // 
            // cmbMarca
            // 
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Location = new Point(25, 65);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(121, 23);
            cmbMarca.TabIndex = 3;
            cmbMarca.SelectedIndexChanged += cmbMarca_SelectedIndexChanged;
            // 
            // cmbOrigenFiltro
            // 
            cmbOrigenFiltro.FormattingEnabled = true;
            cmbOrigenFiltro.Items.AddRange(new object[] { "(N) Nacional", "(I) Importado" });
            cmbOrigenFiltro.Location = new Point(205, 65);
            cmbOrigenFiltro.Name = "cmbOrigenFiltro";
            cmbOrigenFiltro.Size = new Size(121, 23);
            cmbOrigenFiltro.TabIndex = 2;
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(205, 34);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(38, 34);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(gboConsulta);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(550, 404);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // gboConsulta
            // 
            gboConsulta.Controls.Add(lblMarcaFiltro);
            gboConsulta.Controls.Add(lblOrigenFiltro);
            gboConsulta.Controls.Add(cboOrigen);
            gboConsulta.Controls.Add(cboMarcaFiltro);
            gboConsulta.Controls.Add(dgvDatos);
            gboConsulta.Location = new Point(6, 6);
            gboConsulta.Name = "gboConsulta";
            gboConsulta.Size = new Size(539, 392);
            gboConsulta.TabIndex = 1;
            gboConsulta.TabStop = false;
            gboConsulta.Text = "Consulta";
            // 
            // lblMarcaFiltro
            // 
            lblMarcaFiltro.AutoSize = true;
            lblMarcaFiltro.Location = new Point(28, 31);
            lblMarcaFiltro.Name = "lblMarcaFiltro";
            lblMarcaFiltro.Size = new Size(70, 15);
            lblMarcaFiltro.TabIndex = 4;
            lblMarcaFiltro.Text = "Marca Filtro";
            // 
            // lblOrigenFiltro
            // 
            lblOrigenFiltro.AutoSize = true;
            lblOrigenFiltro.Location = new Point(245, 31);
            lblOrigenFiltro.Name = "lblOrigenFiltro";
            lblOrigenFiltro.Size = new Size(73, 15);
            lblOrigenFiltro.TabIndex = 3;
            lblOrigenFiltro.Text = "Origen Filtro";
            // 
            // cboOrigen
            // 
            cboOrigen.FormattingEnabled = true;
            cboOrigen.Location = new Point(245, 63);
            cboOrigen.Name = "cboOrigen";
            cboOrigen.Size = new Size(121, 23);
            cboOrigen.TabIndex = 2;
            // 
            // cboMarcaFiltro
            // 
            cboMarcaFiltro.FormattingEnabled = true;
            cboMarcaFiltro.Location = new Point(28, 63);
            cboMarcaFiltro.Name = "cboMarcaFiltro";
            cboMarcaFiltro.Size = new Size(121, 23);
            cboMarcaFiltro.TabIndex = 1;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Columns.AddRange(new DataGridViewColumn[] { colMarca, colOrigen, colNumero, colDescripcion, colPrecio });
            dgvDatos.Location = new Point(6, 114);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(527, 259);
            dgvDatos.TabIndex = 0;
            // 
            // colMarca
            // 
            colMarca.HeaderText = "Marca";
            colMarca.Name = "colMarca";
            // 
            // colOrigen
            // 
            colOrigen.HeaderText = "Origen";
            colOrigen.Name = "colOrigen";
            // 
            // colNumero
            // 
            colNumero.HeaderText = "Número";
            colNumero.Name = "colNumero";
            // 
            // colDescripcion
            // 
            colDescripcion.HeaderText = "Descripción";
            colDescripcion.Name = "colDescripcion";
            // 
            // colPrecio
            // 
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            // 
            // Repuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(578, 450);
            Controls.Add(tabControl1);
            Name = "Repuestos";
            Text = "Repuestos";
            Load += Repuestos_Load_1;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            gboDatos.ResumeLayout(false);
            gboDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            tabPage2.ResumeLayout(false);
            gboConsulta.ResumeLayout(false);
            gboConsulta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox gboDatos;
        private ComboBox cmbMarca;
        private ComboBox cmbOrigenFiltro;
        private Label lblOrigen;
        private Label lblMarca;
        private TextBox txtDescripcion;
        private NumericUpDown nudPrecio;
        private MaskedTextBox mtbNumero;
        private Button btnCancelar;
        private Button btnRegistrar;
        private Label lblPrecio;
        private Label lblDescripcion;
        private Label lblNumero;
        private GroupBox gboConsulta;
        private DataGridView dgvDatos;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colOrigen;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colDescripcion;
        private DataGridViewTextBoxColumn colPrecio;
        private ComboBox cboOrigen;
        private ComboBox cboMarcaFiltro;
        private Label lblMarcaFiltro;
        private Label lblOrigenFiltro;
    }
}
