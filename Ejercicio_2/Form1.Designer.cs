namespace Ejercicio_2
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
            label2 = new Label();
            boxIngreso1 = new TextBox();
            boxIngreso2 = new TextBox();
            buttonSuma = new Button();
            buttonResta = new Button();
            buttonMultiplicar = new Button();
            buttonDividir = new Button();
            buttonPotencia = new Button();
            label3 = new Label();
            labelResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 14F);
            label1.Location = new Point(39, 24);
            label1.Name = "label1";
            label1.Size = new Size(156, 25);
            label1.TabIndex = 0;
            label1.Text = "Primer Numero";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 14F);
            label2.Location = new Point(39, 102);
            label2.Name = "label2";
            label2.Size = new Size(175, 25);
            label2.TabIndex = 1;
            label2.Text = "Segundo Numero";
            // 
            // boxIngreso1
            // 
            boxIngreso1.Location = new Point(73, 52);
            boxIngreso1.Multiline = true;
            boxIngreso1.Name = "boxIngreso1";
            boxIngreso1.Size = new Size(81, 36);
            boxIngreso1.TabIndex = 2;
            // 
            // boxIngreso2
            // 
            boxIngreso2.Location = new Point(73, 130);
            boxIngreso2.Multiline = true;
            boxIngreso2.Name = "boxIngreso2";
            boxIngreso2.Size = new Size(81, 36);
            boxIngreso2.TabIndex = 3;
            // 
            // buttonSuma
            // 
            buttonSuma.BackColor = Color.DarkOrange;
            buttonSuma.FlatAppearance.BorderColor = Color.Indigo;
            buttonSuma.FlatAppearance.BorderSize = 3;
            buttonSuma.FlatStyle = FlatStyle.Flat;
            buttonSuma.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSuma.Location = new Point(21, 200);
            buttonSuma.Name = "buttonSuma";
            buttonSuma.Size = new Size(89, 51);
            buttonSuma.TabIndex = 4;
            buttonSuma.Text = "Suma";
            buttonSuma.UseVisualStyleBackColor = false;
            buttonSuma.Click += buttonSuma_Click;
            // 
            // buttonResta
            // 
            buttonResta.BackColor = Color.Crimson;
            buttonResta.FlatAppearance.BorderSize = 3;
            buttonResta.FlatStyle = FlatStyle.Flat;
            buttonResta.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonResta.Location = new Point(20, 257);
            buttonResta.Name = "buttonResta";
            buttonResta.Size = new Size(90, 51);
            buttonResta.TabIndex = 5;
            buttonResta.Text = "Resta";
            buttonResta.UseVisualStyleBackColor = false;
            buttonResta.Click += buttonResta_Click;
            // 
            // buttonMultiplicar
            // 
            buttonMultiplicar.BackColor = Color.DarkGreen;
            buttonMultiplicar.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
            buttonMultiplicar.FlatAppearance.BorderSize = 3;
            buttonMultiplicar.FlatStyle = FlatStyle.Flat;
            buttonMultiplicar.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonMultiplicar.Location = new Point(121, 200);
            buttonMultiplicar.Name = "buttonMultiplicar";
            buttonMultiplicar.Size = new Size(89, 51);
            buttonMultiplicar.TabIndex = 6;
            buttonMultiplicar.Text = "Multiplicar";
            buttonMultiplicar.UseVisualStyleBackColor = false;
            buttonMultiplicar.Click += buttonMultiplicar_Click;
            // 
            // buttonDividir
            // 
            buttonDividir.BackColor = Color.RoyalBlue;
            buttonDividir.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
            buttonDividir.FlatAppearance.BorderSize = 3;
            buttonDividir.FlatStyle = FlatStyle.Flat;
            buttonDividir.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDividir.Location = new Point(121, 257);
            buttonDividir.Name = "buttonDividir";
            buttonDividir.Size = new Size(88, 51);
            buttonDividir.TabIndex = 7;
            buttonDividir.Text = "Dividir";
            buttonDividir.UseVisualStyleBackColor = false;
            buttonDividir.Click += buttonDividir_Click;
            // 
            // buttonPotencia
            // 
            buttonPotencia.BackColor = Color.Gold;
            buttonPotencia.FlatAppearance.BorderColor = Color.FromArgb(64, 0, 64);
            buttonPotencia.FlatAppearance.BorderSize = 3;
            buttonPotencia.FlatStyle = FlatStyle.Flat;
            buttonPotencia.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonPotencia.Location = new Point(64, 314);
            buttonPotencia.Name = "buttonPotencia";
            buttonPotencia.Size = new Size(90, 51);
            buttonPotencia.TabIndex = 8;
            buttonPotencia.Text = "Potencia";
            buttonPotencia.UseVisualStyleBackColor = false;
            buttonPotencia.Click += buttonPotencia_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 392);
            label3.Name = "label3";
            label3.Size = new Size(105, 25);
            label3.TabIndex = 9;
            label3.Text = "Resultado:";
            // 
            // labelResultado
            // 
            labelResultado.AutoSize = true;
            labelResultado.BackColor = Color.White;
            labelResultado.Font = new Font("Segoe UI", 10F);
            labelResultado.ForeColor = Color.Firebrick;
            labelResultado.Location = new Point(136, 398);
            labelResultado.Name = "labelResultado";
            labelResultado.Size = new Size(0, 19);
            labelResultado.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BurlyWood;
            ClientSize = new Size(246, 441);
            Controls.Add(labelResultado);
            Controls.Add(label3);
            Controls.Add(buttonPotencia);
            Controls.Add(buttonDividir);
            Controls.Add(buttonMultiplicar);
            Controls.Add(buttonResta);
            Controls.Add(buttonSuma);
            Controls.Add(boxIngreso2);
            Controls.Add(boxIngreso1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox boxIngreso1;
        private TextBox boxIngreso2;
        private Button buttonSuma;
        private Button buttonResta;
        private Button buttonMultiplicar;
        private Button buttonDividir;
        private Button buttonPotencia;
        private Label label3;
        private Label labelResultado;
    }
}
