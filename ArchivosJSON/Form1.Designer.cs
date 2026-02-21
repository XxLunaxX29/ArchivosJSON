namespace ArchivosJSON
{
    partial class Form1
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
            btnBuscar = new Button();
            btnCrearArchivo = new Button();
            EliminarInfo = new Button();
            btnAbrirArchivo = new Button();
            btnCambios = new Button();
            btnAgregarInfo = new Button();
            dataGridView1 = new DataGridView();
            dataGridView2 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtBuscar = new TextBox();
            txtCalle = new TextBox();
            txtNumero = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(330, 30);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnCrearArchivo
            // 
            btnCrearArchivo.Location = new Point(441, 12);
            btnCrearArchivo.Name = "btnCrearArchivo";
            btnCrearArchivo.Size = new Size(121, 29);
            btnCrearArchivo.TabIndex = 1;
            btnCrearArchivo.Text = "Crear Archivo";
            btnCrearArchivo.UseVisualStyleBackColor = true;
            btnCrearArchivo.Click += btnCrearArchivo_Click;
            // 
            // EliminarInfo
            // 
            EliminarInfo.Location = new Point(585, 47);
            EliminarInfo.Name = "EliminarInfo";
            EliminarInfo.Size = new Size(139, 29);
            EliminarInfo.TabIndex = 2;
            EliminarInfo.Text = "Eliminar Info";
            EliminarInfo.UseVisualStyleBackColor = true;
            EliminarInfo.Click += EliminarInfo_Click;
            // 
            // btnAbrirArchivo
            // 
            btnAbrirArchivo.Location = new Point(441, 47);
            btnAbrirArchivo.Name = "btnAbrirArchivo";
            btnAbrirArchivo.Size = new Size(121, 29);
            btnAbrirArchivo.TabIndex = 3;
            btnAbrirArchivo.Text = "Abrir Archivo";
            btnAbrirArchivo.UseVisualStyleBackColor = true;
            btnAbrirArchivo.Click += btnAbrirArchivo_Click;
            // 
            // btnCambios
            // 
            btnCambios.Location = new Point(585, 82);
            btnCambios.Name = "btnCambios";
            btnCambios.Size = new Size(139, 29);
            btnCambios.TabIndex = 4;
            btnCambios.Text = "Guardar Cambios";
            btnCambios.UseVisualStyleBackColor = true;
            btnCambios.Click += btnCambios_Click;
            // 
            // btnAgregarInfo
            // 
            btnAgregarInfo.Location = new Point(585, 12);
            btnAgregarInfo.Name = "btnAgregarInfo";
            btnAgregarInfo.Size = new Size(139, 29);
            btnAgregarInfo.TabIndex = 5;
            btnAgregarInfo.Text = "Agregar Info";
            btnAgregarInfo.UseVisualStyleBackColor = true;
            btnAgregarInfo.Click += btnAgregarInfo_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 166);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(580, 188);
            dataGridView1.TabIndex = 6;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(0, 360);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(580, 88);
            dataGridView2.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 30);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 8;
            label1.Text = "Buscar";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 70);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 9;
            label2.Text = "Calle";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 105);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 10;
            label3.Text = "# Domicilio";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(107, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(202, 27);
            txtBuscar.TabIndex = 11;
            // 
            // txtCalle
            // 
            txtCalle.Location = new Point(107, 67);
            txtCalle.Name = "txtCalle";
            txtCalle.Size = new Size(202, 27);
            txtCalle.TabIndex = 12;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(107, 102);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(202, 27);
            txtNumero.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtNumero);
            Controls.Add(txtCalle);
            Controls.Add(txtBuscar);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(btnAgregarInfo);
            Controls.Add(btnCambios);
            Controls.Add(btnAbrirArchivo);
            Controls.Add(EliminarInfo);
            Controls.Add(btnCrearArchivo);
            Controls.Add(btnBuscar);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscar;
        private Button btnCrearArchivo;
        private Button EliminarInfo;
        private Button btnAbrirArchivo;
        private Button btnCambios;
        private Button btnAgregarInfo;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBuscar;
        private TextBox txtCalle;
        private TextBox txtNumero;
    }
}
