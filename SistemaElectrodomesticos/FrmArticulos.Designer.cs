namespace SistemaElectrodomesticos
{
    partial class FrmArticulos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtTipo = new System.Windows.Forms.TextBox();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.dgvElectrodomesticos = new System.Windows.Forms.DataGridView();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnBajaLogica = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnMostrarStock = new System.Windows.Forms.Button();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtCaracteristicas = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblCaracteristicas = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gvbSeleccionarAccion = new System.Windows.Forms.GroupBox();
            this.rdb_AgregarRegistro = new System.Windows.Forms.RadioButton();
            this.rdb_ModificarRegistro = new System.Windows.Forms.RadioButton();
            this.rdb_EliminarRegistro = new System.Windows.Forms.RadioButton();
            this.rdbBajaLogica = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvElectrodomesticos)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.gvbSeleccionarAccion.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(3, 22);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(59, 20);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Codigo";
            this.lblCodigo.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(230, 22);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(39, 20);
            this.lblTipo.TabIndex = 1;
            this.lblTipo.Text = "Tipo";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(3, 72);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(53, 20);
            this.lblMarca.TabIndex = 2;
            this.lblMarca.Text = "Marca";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(230, 72);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(53, 20);
            this.lblPrecio.TabIndex = 3;
            this.lblPrecio.Text = "Precio";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(474, 72);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(50, 20);
            this.lblStock.TabIndex = 4;
            this.lblStock.Text = "Stock";
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Location = new System.Drawing.Point(474, 22);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(110, 20);
            this.lblIngreso.TabIndex = 5;
            this.lblIngreso.Text = "Fecha ingreso";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(7, 45);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(212, 26);
            this.txtCodigo.TabIndex = 7;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(234, 95);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(229, 26);
            this.txtPrecio.TabIndex = 8;
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(7, 95);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(212, 26);
            this.txtMarca.TabIndex = 9;
            // 
            // txtTipo
            // 
            this.txtTipo.Location = new System.Drawing.Point(234, 45);
            this.txtTipo.Name = "txtTipo";
            this.txtTipo.Size = new System.Drawing.Size(229, 26);
            this.txtTipo.TabIndex = 10;
            // 
            // dtpFechaIngreso
            // 
            this.dtpFechaIngreso.Location = new System.Drawing.Point(478, 45);
            this.dtpFechaIngreso.MaxDate = new System.DateTime(2026, 12, 31, 0, 0, 0, 0);
            this.dtpFechaIngreso.MinDate = new System.DateTime(2026, 7, 2, 0, 0, 0, 0);
            this.dtpFechaIngreso.Name = "dtpFechaIngreso";
            this.dtpFechaIngreso.Size = new System.Drawing.Size(230, 26);
            this.dtpFechaIngreso.TabIndex = 12;
            this.dtpFechaIngreso.Value = new System.DateTime(2026, 7, 2, 0, 0, 0, 0);
            this.dtpFechaIngreso.ValueChanged += new System.EventHandler(this.dtpFechaIngreso_ValueChanged);
            // 
            // dgvElectrodomesticos
            // 
            this.dgvElectrodomesticos.AllowUserToResizeRows = false;
            this.dgvElectrodomesticos.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvElectrodomesticos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvElectrodomesticos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvElectrodomesticos.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvElectrodomesticos.Location = new System.Drawing.Point(15, 327);
            this.dgvElectrodomesticos.MultiSelect = false;
            this.dgvElectrodomesticos.Name = "dgvElectrodomesticos";
            this.dgvElectrodomesticos.ReadOnly = true;
            this.dgvElectrodomesticos.RowTemplate.Height = 28;
            this.dgvElectrodomesticos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvElectrodomesticos.Size = new System.Drawing.Size(973, 200);
            this.dgvElectrodomesticos.TabIndex = 13;
            this.dgvElectrodomesticos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvElectrodomesticos_CellClick);
            this.dgvElectrodomesticos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvElectrodomesticos_CellContentClick_1);
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(478, 95);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(230, 26);
            this.txtStock.TabIndex = 14;
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnAgregar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnAgregar.Location = new System.Drawing.Point(35, 172);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(92, 34);
            this.btnAgregar.TabIndex = 15;
            this.btnAgregar.Text = "Agregar ";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnModificar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnModificar.Location = new System.Drawing.Point(133, 172);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(94, 34);
            this.btnModificar.TabIndex = 16;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnBajaLogica
            // 
            this.btnBajaLogica.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnBajaLogica.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBajaLogica.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnBajaLogica.Location = new System.Drawing.Point(230, 172);
            this.btnBajaLogica.Name = "btnBajaLogica";
            this.btnBajaLogica.Size = new System.Drawing.Size(94, 34);
            this.btnBajaLogica.TabIndex = 17;
            this.btnBajaLogica.Text = "Baja Logica ";
            this.btnBajaLogica.UseVisualStyleBackColor = false;
            this.btnBajaLogica.Click += new System.EventHandler(this.btnBajaLogica_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnEliminar.Location = new System.Drawing.Point(330, 172);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(85, 34);
            this.btnEliminar.TabIndex = 18;
            this.btnEliminar.Text = "Eliminar ";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnMostrarStock
            // 
            this.btnMostrarStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarStock.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnMostrarStock.Location = new System.Drawing.Point(39, 260);
            this.btnMostrarStock.Name = "btnMostrarStock";
            this.btnMostrarStock.Size = new System.Drawing.Size(126, 38);
            this.btnMostrarStock.TabIndex = 19;
            this.btnMostrarStock.Text = "Mostrar stock";
            this.btnMostrarStock.UseVisualStyleBackColor = true;
            this.btnMostrarStock.Click += new System.EventHandler(this.btnMostrarStock_Click);
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMostrarTodos.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnMostrarTodos.Location = new System.Drawing.Point(171, 260);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(126, 38);
            this.btnMostrarTodos.TabIndex = 20;
            this.btnMostrarTodos.Text = "Mostrar todos";
            this.btnMostrarTodos.UseVisualStyleBackColor = true;
            this.btnMostrarTodos.Click += new System.EventHandler(this.btnMostrarTodos_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(303, 260);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(96, 38);
            this.btnLimpiar.TabIndex = 21;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(908, 533);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(80, 30);
            this.btnSalir.TabIndex = 22;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.txtCaracteristicas);
            this.groupBox1.Controls.Add(this.txtModelo);
            this.groupBox1.Controls.Add(this.lblCaracteristicas);
            this.groupBox1.Controls.Add(this.lblCodigo);
            this.groupBox1.Controls.Add(this.lblModelo);
            this.groupBox1.Controls.Add(this.lblTipo);
            this.groupBox1.Controls.Add(this.lblMarca);
            this.groupBox1.Controls.Add(this.lblPrecio);
            this.groupBox1.Controls.Add(this.lblStock);
            this.groupBox1.Controls.Add(this.lblIngreso);
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.txtPrecio);
            this.groupBox1.Controls.Add(this.txtMarca);
            this.groupBox1.Controls.Add(this.txtTipo);
            this.groupBox1.Controls.Add(this.txtStock);
            this.groupBox1.Controls.Add(this.dtpFechaIngreso);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.Desktop;
            this.groupBox1.Location = new System.Drawing.Point(28, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(973, 136);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Identificación";
            // 
            // txtCaracteristicas
            // 
            this.txtCaracteristicas.Location = new System.Drawing.Point(730, 95);
            this.txtCaracteristicas.Name = "txtCaracteristicas";
            this.txtCaracteristicas.Size = new System.Drawing.Size(230, 26);
            this.txtCaracteristicas.TabIndex = 30;
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(730, 45);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(230, 26);
            this.txtModelo.TabIndex = 29;
            // 
            // lblCaracteristicas
            // 
            this.lblCaracteristicas.AutoSize = true;
            this.lblCaracteristicas.Location = new System.Drawing.Point(726, 72);
            this.lblCaracteristicas.Name = "lblCaracteristicas";
            this.lblCaracteristicas.Size = new System.Drawing.Size(114, 20);
            this.lblCaracteristicas.TabIndex = 28;
            this.lblCaracteristicas.Text = "Caracteristicas";
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(733, 22);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(61, 20);
            this.lblModelo.TabIndex = 27;
            this.lblModelo.Text = "Modelo";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(22, -3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 33);
            this.label1.TabIndex = 26;
            this.label1.Text = "Gestión de Artículos";
            // 
            // gvbSeleccionarAccion
            // 
            this.gvbSeleccionarAccion.BackColor = System.Drawing.Color.White;
            this.gvbSeleccionarAccion.Controls.Add(this.rdbBajaLogica);
            this.gvbSeleccionarAccion.Controls.Add(this.rdb_EliminarRegistro);
            this.gvbSeleccionarAccion.Controls.Add(this.rdb_ModificarRegistro);
            this.gvbSeleccionarAccion.Controls.Add(this.rdb_AgregarRegistro);
            this.gvbSeleccionarAccion.Location = new System.Drawing.Point(786, 184);
            this.gvbSeleccionarAccion.Name = "gvbSeleccionarAccion";
            this.gvbSeleccionarAccion.Size = new System.Drawing.Size(215, 128);
            this.gvbSeleccionarAccion.TabIndex = 31;
            this.gvbSeleccionarAccion.TabStop = false;
            this.gvbSeleccionarAccion.Text = "Seleccionar accion";
            this.gvbSeleccionarAccion.Enter += new System.EventHandler(this.gvbSeleccionarAccion_Enter);
            // 
            // rdb_AgregarRegistro
            // 
            this.rdb_AgregarRegistro.AutoSize = true;
            this.rdb_AgregarRegistro.Location = new System.Drawing.Point(35, 25);
            this.rdb_AgregarRegistro.Name = "rdb_AgregarRegistro";
            this.rdb_AgregarRegistro.Size = new System.Drawing.Size(159, 24);
            this.rdb_AgregarRegistro.TabIndex = 0;
            this.rdb_AgregarRegistro.TabStop = true;
            this.rdb_AgregarRegistro.Text = "Agregar Registro ";
            this.rdb_AgregarRegistro.UseVisualStyleBackColor = true;
            this.rdb_AgregarRegistro.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdb_ModificarRegistro
            // 
            this.rdb_ModificarRegistro.AutoSize = true;
            this.rdb_ModificarRegistro.Location = new System.Drawing.Point(36, 49);
            this.rdb_ModificarRegistro.Name = "rdb_ModificarRegistro";
            this.rdb_ModificarRegistro.Size = new System.Drawing.Size(166, 24);
            this.rdb_ModificarRegistro.TabIndex = 1;
            this.rdb_ModificarRegistro.TabStop = true;
            this.rdb_ModificarRegistro.Text = "Modificar Registro ";
            this.rdb_ModificarRegistro.UseVisualStyleBackColor = true;
            this.rdb_ModificarRegistro.CheckedChanged += new System.EventHandler(this.rdb_ModificarRegistro_CheckedChanged);
            // 
            // rdb_EliminarRegistro
            // 
            this.rdb_EliminarRegistro.AutoSize = true;
            this.rdb_EliminarRegistro.Location = new System.Drawing.Point(36, 76);
            this.rdb_EliminarRegistro.Name = "rdb_EliminarRegistro";
            this.rdb_EliminarRegistro.Size = new System.Drawing.Size(158, 24);
            this.rdb_EliminarRegistro.TabIndex = 2;
            this.rdb_EliminarRegistro.TabStop = true;
            this.rdb_EliminarRegistro.Text = "Eliminar Registro ";
            this.rdb_EliminarRegistro.UseVisualStyleBackColor = true;
            this.rdb_EliminarRegistro.CheckedChanged += new System.EventHandler(this.rdb_EliminarRegistro_CheckedChanged);
            // 
            // rdbBajaLogica
            // 
            this.rdbBajaLogica.AutoSize = true;
            this.rdbBajaLogica.Location = new System.Drawing.Point(35, 104);
            this.rdbBajaLogica.Name = "rdbBajaLogica";
            this.rdbBajaLogica.Size = new System.Drawing.Size(117, 24);
            this.rdbBajaLogica.TabIndex = 3;
            this.rdbBajaLogica.TabStop = true;
            this.rdbBajaLogica.Text = "Baja Logica";
            this.rdbBajaLogica.UseVisualStyleBackColor = true;
            this.rdbBajaLogica.CheckedChanged += new System.EventHandler(this.rdbBajaLogica_CheckedChanged);
            // 
            // FrmArticulos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1030, 561);
            this.Controls.Add(this.gvbSeleccionarAccion);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvElectrodomesticos);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnMostrarTodos);
            this.Controls.Add(this.btnMostrarStock);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnBajaLogica);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnAgregar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "FrmArticulos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Artículos.";
            this.Load += new System.EventHandler(this.FrmArticulos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvElectrodomesticos)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gvbSeleccionarAccion.ResumeLayout(false);
            this.gvbSeleccionarAccion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtTipo;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.DataGridView dgvElectrodomesticos;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnBajaLogica;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnMostrarStock;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCaracteristicas;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label lblCaracteristicas;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.GroupBox gvbSeleccionarAccion;
        private System.Windows.Forms.RadioButton rdb_EliminarRegistro;
        private System.Windows.Forms.RadioButton rdb_ModificarRegistro;
        private System.Windows.Forms.RadioButton rdb_AgregarRegistro;
        private System.Windows.Forms.RadioButton rdbBajaLogica;
    }
}