namespace Ejercicio_Clase_abstractas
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
            comboVehiculos = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            txtKm = new TextBox();
            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtAño = new TextBox();
            label4 = new Label();
            label6 = new Label();
            txtCarga = new TextBox();
            btnRegistro = new Button();
            btnCalcular = new Button();
            SuspendLayout();
            // 
            // comboVehiculos
            // 
            comboVehiculos.FormattingEnabled = true;
            comboVehiculos.Location = new Point(29, 43);
            comboVehiculos.Name = "comboVehiculos";
            comboVehiculos.Size = new Size(151, 28);
            comboVehiculos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 163);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 1;
            label1.Text = "Marca: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 206);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 2;
            label2.Text = "Modelo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 252);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 3;
            label3.Text = "Año: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(442, 253);
            label5.Name = "label5";
            label5.Size = new Size(215, 20);
            label5.TabIndex = 5;
            label5.Text = "Ingrese Kilometros Recorridos: ";
            // 
            // txtKm
            // 
            txtKm.Location = new Point(663, 246);
            txtKm.Name = "txtKm";
            txtKm.Size = new Size(125, 27);
            txtKm.TabIndex = 6;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(92, 160);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(125, 27);
            txtMarca.TabIndex = 7;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(92, 203);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(125, 27);
            txtModelo.TabIndex = 8;
            // 
            // txtAño
            // 
            txtAño.Location = new Point(78, 249);
            txtAño.Name = "txtAño";
            txtAño.Size = new Size(70, 27);
            txtAño.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 9);
            label4.Name = "label4";
            label4.Size = new Size(205, 20);
            label4.TabIndex = 10;
            label4.Text = "Ingrese los datos del vehiculo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(510, 293);
            label6.Name = "label6";
            label6.Size = new Size(147, 20);
            label6.TabIndex = 11;
            label6.Text = "Capacidad de Carga:";
            // 
            // txtCarga
            // 
            txtCarga.Location = new Point(663, 290);
            txtCarga.Name = "txtCarga";
            txtCarga.Size = new Size(125, 27);
            txtCarga.TabIndex = 12;
            // 
            // btnRegistro
            // 
            btnRegistro.Location = new Point(78, 295);
            btnRegistro.Name = "btnRegistro";
            btnRegistro.Size = new Size(94, 29);
            btnRegistro.TabIndex = 13;
            btnRegistro.Text = "Registrar";
            btnRegistro.UseVisualStyleBackColor = true;
            btnRegistro.Click += btnRegistro_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(600, 370);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(94, 29);
            btnCalcular.TabIndex = 14;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalcular);
            Controls.Add(btnRegistro);
            Controls.Add(txtCarga);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(txtAño);
            Controls.Add(txtModelo);
            Controls.Add(txtMarca);
            Controls.Add(txtKm);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboVehiculos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboVehiculos;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private TextBox txtKm;
        private TextBox txtMarca;
        private TextBox txtModelo;
        private TextBox txtAño;
        private Label label4;
        private Label label6;
        private TextBox txtCarga;
        private Button btnRegistro;
        private Button btnCalcular;
    }
}
