using System.Windows.Forms;

namespace _3O_LIDTS_MarcoCaballero_Practica_03_C_IA
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            lblC = new Label();
            lblF = new Label();
            lblK = new Label();
            tbCelsius = new TextBox();
            tbFahrenheit = new TextBox();
            tbKelvin = new TextBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblC
            // 
            lblC.AutoSize = true;
            lblC.Location = new Point(202, 73);
            lblC.Name = "lblC";
            lblC.Size = new Size(57, 20);
            lblC.TabIndex = 0;
            lblC.Text = "Celsius:";
            // 
            // lblF
            // 
            lblF.AutoSize = true;
            lblF.Location = new Point(179, 125);
            lblF.Name = "lblF";
            lblF.Size = new Size(80, 20);
            lblF.TabIndex = 1;
            lblF.Text = "Fahrenheit:";
            // 
            // lblK
            // 
            lblK.AutoSize = true;
            lblK.Location = new Point(207, 179);
            lblK.Name = "lblK";
            lblK.Size = new Size(52, 20);
            lblK.TabIndex = 2;
            lblK.Text = "Kelvin:";
            // 
            // tbCelsius
            // 
            tbCelsius.Location = new Point(265, 73);
            tbCelsius.Name = "tbCelsius";
            tbCelsius.Size = new Size(120, 27);
            tbCelsius.TabIndex = 3;
            // 
            // tbFahrenheit
            // 
            tbFahrenheit.Location = new Point(265, 125);
            tbFahrenheit.Name = "tbFahrenheit";
            tbFahrenheit.Size = new Size(120, 27);
            tbFahrenheit.TabIndex = 4;
            // 
            // tbKelvin
            // 
            tbKelvin.Location = new Point(265, 179);
            tbKelvin.Name = "tbKelvin";
            tbKelvin.Size = new Size(120, 27);
            tbKelvin.TabIndex = 5;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(227, 241);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(90, 25);
            btnCalcular.TabIndex = 6;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(338, 241);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(90, 25);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(218, 35);
            label1.Name = "label1";
            label1.Size = new Size(201, 20);
            label1.TabIndex = 8;
            label1.Text = "Calculadora de Temperatura ";
            // 
            // Form1
            // 
            ClientSize = new Size(656, 378);
            Controls.Add(label1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(tbKelvin);
            Controls.Add(tbFahrenheit);
            Controls.Add(tbCelsius);
            Controls.Add(lblK);
            Controls.Add(lblF);
            Controls.Add(lblC);
            Name = "Form1";
            Text = "Conversor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblF;
        private System.Windows.Forms.Label lblK;
        private System.Windows.Forms.TextBox tbCelsius;
        private System.Windows.Forms.TextBox tbFahrenheit;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private Label label1;
    }
}
