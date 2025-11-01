namespace CapaPresentacion
{
    partial class FrClientes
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
            Id = new Label();
            Nombre = new Label();
            Apellido = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            Foto = new Label();
            txtId = new NumericUpDown();
            lnkFoto = new LinkLabel();
            ofdFoto = new OpenFileDialog();
            picFoto = new PictureBox();
            btnNuevo = new Button();
            btnEliminar = new Button();
            btnGuardar = new Button();
            gridDatos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)txtId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridDatos).BeginInit();
            SuspendLayout();
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Location = new Point(52, 26);
            Id.Name = "Id";
            Id.Size = new Size(17, 15);
            Id.TabIndex = 0;
            Id.Text = "Id";
            // 
            // Nombre
            // 
            Nombre.AutoSize = true;
            Nombre.Location = new Point(52, 71);
            Nombre.Name = "Nombre";
            Nombre.Size = new Size(51, 15);
            Nombre.TabIndex = 1;
            Nombre.Text = "Nombre";
            // 
            // Apellido
            // 
            Apellido.AutoSize = true;
            Apellido.Location = new Point(52, 124);
            Apellido.Name = "Apellido";
            Apellido.Size = new Size(51, 15);
            Apellido.TabIndex = 2;
            Apellido.Text = "Apellido";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(136, 63);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(120, 23);
            txtNombre.TabIndex = 3;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(136, 116);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(120, 23);
            txtApellido.TabIndex = 4;
            // 
            // Foto
            // 
            Foto.AutoSize = true;
            Foto.Location = new Point(52, 187);
            Foto.Name = "Foto";
            Foto.Size = new Size(31, 15);
            Foto.TabIndex = 5;
            Foto.Text = "Foto";
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new Point(136, 24);
            txtId.Name = "txtId";
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 6;
            // 
            // lnkFoto
            // 
            lnkFoto.AutoSize = true;
            lnkFoto.Location = new Point(52, 206);
            lnkFoto.Name = "lnkFoto";
            lnkFoto.Size = new Size(67, 15);
            lnkFoto.TabIndex = 7;
            lnkFoto.TabStop = true;
            lnkFoto.Text = "Seleccionar";
            lnkFoto.LinkClicked += lnkFoto_LinkClicked_2;
            // 
            // ofdFoto
            // 
            ofdFoto.FileName = "openFileDialog1";
            // 
            // picFoto
            // 
            picFoto.BackColor = SystemColors.ButtonShadow;
            picFoto.Location = new Point(136, 171);
            picFoto.Name = "picFoto";
            picFoto.Size = new Size(129, 108);
            picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
            picFoto.TabIndex = 8;
            picFoto.TabStop = false;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(8, 302);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 9;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(136, 302);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(217, 302);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // gridDatos
            // 
            gridDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridDatos.Location = new Point(333, 8);
            gridDatos.Name = "gridDatos";
            gridDatos.Size = new Size(510, 317);
            gridDatos.TabIndex = 12;
            gridDatos.CellDoubleClick += gridDatos_CellDoubleClick;
            // 
            // FrClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 359);
            Controls.Add(gridDatos);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminar);
            Controls.Add(btnNuevo);
            Controls.Add(picFoto);
            Controls.Add(lnkFoto);
            Controls.Add(txtId);
            Controls.Add(Foto);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(Apellido);
            Controls.Add(Nombre);
            Controls.Add(Id);
            Name = "FrClientes";
            Text = "Clientes";
            Load += FrClientes_Load;
            ((System.ComponentModel.ISupportInitialize)txtId).EndInit();
            ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Id;
        private Label Nombre;
        private Label Apellido;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private Label Foto;
        private NumericUpDown txtId;
        private LinkLabel lnkFoto;
        private OpenFileDialog ofdFoto;
        private PictureBox picFoto;
        private Button btnNuevo;
        private Button btnEliminar;
        private Button btnGuardar;
        private DataGridView gridDatos;
    }
}
