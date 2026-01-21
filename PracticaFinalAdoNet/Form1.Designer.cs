namespace PracticaFinalAdoNet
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
            label1 = new Label();
            cmbDepartamentos = new ComboBox();
            txtId = new TextBox();
            btnInsert = new Button();
            lstEmpleados = new ListBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            label5 = new Label();
            txtLocalidad = new TextBox();
            label6 = new Label();
            txtSalario = new TextBox();
            label7 = new Label();
            txtOficio = new TextBox();
            label8 = new Label();
            btnUpdate = new Button();
            txtApellido = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 30);
            label1.Name = "label1";
            label1.Size = new Size(88, 15);
            label1.TabIndex = 0;
            label1.Text = "Departamentos";
            // 
            // cmbDepartamentos
            // 
            cmbDepartamentos.FormattingEnabled = true;
            cmbDepartamentos.Location = new Point(36, 48);
            cmbDepartamentos.Name = "cmbDepartamentos";
            cmbDepartamentos.Size = new Size(149, 23);
            cmbDepartamentos.TabIndex = 1;
            cmbDepartamentos.SelectedIndexChanged += cmbDepartamentos_SelectedIndexChanged;
            // 
            // txtId
            // 
            txtId.Location = new Point(36, 103);
            txtId.Name = "txtId";
            txtId.Size = new Size(115, 23);
            txtId.TabIndex = 2;
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(36, 237);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(100, 49);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insertar Departamento";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // lstEmpleados
            // 
            lstEmpleados.FormattingEnabled = true;
            lstEmpleados.Location = new Point(191, 48);
            lstEmpleados.Name = "lstEmpleados";
            lstEmpleados.Size = new Size(222, 229);
            lstEmpleados.TabIndex = 4;
            lstEmpleados.SelectedIndexChanged += lstEmpleados_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(191, 30);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 5;
            label2.Text = "Empleados";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 85);
            label3.Name = "label3";
            label3.Size = new Size(17, 15);
            label3.TabIndex = 6;
            label3.Text = "Id";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 132);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 8;
            label4.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(36, 150);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(115, 23);
            txtNombre.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 181);
            label5.Name = "label5";
            label5.Size = new Size(58, 15);
            label5.TabIndex = 10;
            label5.Text = "Localidad";
            // 
            // txtLocalidad
            // 
            txtLocalidad.Location = new Point(36, 199);
            txtLocalidad.Name = "txtLocalidad";
            txtLocalidad.Size = new Size(115, 23);
            txtLocalidad.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(439, 129);
            label6.Name = "label6";
            label6.Size = new Size(42, 15);
            label6.TabIndex = 17;
            label6.Text = "Salario";
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(439, 147);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(134, 23);
            txtSalario.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(439, 80);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 15;
            label7.Text = "Oficio";
            // 
            // txtOficio
            // 
            txtOficio.Location = new Point(439, 98);
            txtOficio.Name = "txtOficio";
            txtOficio.Size = new Size(134, 23);
            txtOficio.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(439, 33);
            label8.Name = "label8";
            label8.Size = new Size(51, 15);
            label8.TabIndex = 13;
            label8.Text = "Apellido";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(439, 185);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 37);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(439, 51);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(134, 23);
            txtApellido.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(txtSalario);
            Controls.Add(label7);
            Controls.Add(txtOficio);
            Controls.Add(label8);
            Controls.Add(btnUpdate);
            Controls.Add(txtApellido);
            Controls.Add(label5);
            Controls.Add(txtLocalidad);
            Controls.Add(label4);
            Controls.Add(txtNombre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lstEmpleados);
            Controls.Add(btnInsert);
            Controls.Add(txtId);
            Controls.Add(cmbDepartamentos);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbDepartamentos;
        private TextBox txtId;
        private Button btnInsert;
        private ListBox lstEmpleados;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private Label label5;
        private TextBox txtLocalidad;
        private Label label6;
        private TextBox txtSalario;
        private Label label7;
        private TextBox txtOficio;
        private Label label8;
        private Button btnUpdate;
        private TextBox txtApellido;
    }
}
