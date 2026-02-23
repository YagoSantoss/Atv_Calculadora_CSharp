namespace Calculadora
{
    partial class frmCalculadora
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnResultado = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnDeletar = new System.Windows.Forms.Button();
            this.btnSoma = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btnSubstração = new System.Windows.Forms.Button();
            this.btnMutiplicação = new System.Windows.Forms.Button();
            this.btnDivisão = new System.Windows.Forms.Button();
            this.txtVisor = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn3);
            this.groupBox1.Controls.Add(this.btnResultado);
            this.groupBox1.Controls.Add(this.btn2);
            this.groupBox1.Controls.Add(this.btnLimpar);
            this.groupBox1.Controls.Add(this.btnDeletar);
            this.groupBox1.Controls.Add(this.btnSoma);
            this.groupBox1.Controls.Add(this.btn1);
            this.groupBox1.Controls.Add(this.btn6);
            this.groupBox1.Controls.Add(this.btn5);
            this.groupBox1.Controls.Add(this.btn4);
            this.groupBox1.Controls.Add(this.btn9);
            this.groupBox1.Controls.Add(this.btn8);
            this.groupBox1.Controls.Add(this.btn7);
            this.groupBox1.Controls.Add(this.btnSubstração);
            this.groupBox1.Controls.Add(this.btnMutiplicação);
            this.groupBox1.Controls.Add(this.btnDivisão);
            this.groupBox1.Controls.Add(this.txtVisor);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(417, 408);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(146, 265);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(56, 44);
            this.btn3.TabIndex = 17;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btnResultado
            // 
            this.btnResultado.Location = new System.Drawing.Point(208, 265);
            this.btnResultado.Name = "btnResultado";
            this.btnResultado.Size = new System.Drawing.Size(56, 44);
            this.btnResultado.TabIndex = 16;
            this.btnResultado.Text = "=";
            this.btnResultado.UseVisualStyleBackColor = true;
            this.btnResultado.Click += new System.EventHandler(this.btnResultado_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(84, 265);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(56, 44);
            this.btn2.TabIndex = 15;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(208, 215);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(56, 44);
            this.btnLimpar.TabIndex = 14;
            this.btnLimpar.Text = "C";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnDeletar
            // 
            this.btnDeletar.Location = new System.Drawing.Point(208, 165);
            this.btnDeletar.Name = "btnDeletar";
            this.btnDeletar.Size = new System.Drawing.Size(56, 44);
            this.btnDeletar.TabIndex = 13;
            this.btnDeletar.Text = "Del";
            this.btnDeletar.UseVisualStyleBackColor = true;
            this.btnDeletar.Click += new System.EventHandler(this.btnDeletar_Click);
            // 
            // btnSoma
            // 
            this.btnSoma.Location = new System.Drawing.Point(208, 115);
            this.btnSoma.Name = "btnSoma";
            this.btnSoma.Size = new System.Drawing.Size(56, 44);
            this.btnSoma.TabIndex = 12;
            this.btnSoma.Text = "+";
            this.btnSoma.UseVisualStyleBackColor = true;
            this.btnSoma.Click += new System.EventHandler(this.Operador_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(22, 265);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(56, 44);
            this.btn1.TabIndex = 11;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(146, 215);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(56, 44);
            this.btn6.TabIndex = 10;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(84, 215);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(56, 44);
            this.btn5.TabIndex = 9;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(22, 215);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(56, 44);
            this.btn4.TabIndex = 8;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(146, 165);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(56, 44);
            this.btn9.TabIndex = 7;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(84, 165);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(56, 44);
            this.btn8.TabIndex = 6;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.Numero_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(22, 165);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(56, 44);
            this.btn7.TabIndex = 5;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.Numero_Click);            // 
            // btnSubstração
            // 
            this.btnSubstração.Location = new System.Drawing.Point(146, 115);
            this.btnSubstração.Name = "btnSubstração";
            this.btnSubstração.Size = new System.Drawing.Size(56, 44);
            this.btnSubstração.TabIndex = 4;
            this.btnSubstração.Text = "-";
            this.btnSubstração.UseVisualStyleBackColor = true;
            this.btnSubstração.Click += new System.EventHandler(this.Operador_Click);
            // 
            // btnMutiplicação
            // 
            this.btnMutiplicação.Location = new System.Drawing.Point(84, 115);
            this.btnMutiplicação.Name = "btnMutiplicação";
            this.btnMutiplicação.Size = new System.Drawing.Size(56, 44);
            this.btnMutiplicação.TabIndex = 3;
            this.btnMutiplicação.Text = "*";
            this.btnMutiplicação.UseVisualStyleBackColor = true;
            this.btnMutiplicação.Click += new System.EventHandler(this.Operador_Click);
            // 
            // btnDivisão
            // 
            this.btnDivisão.Location = new System.Drawing.Point(22, 115);
            this.btnDivisão.Name = "btnDivisão";
            this.btnDivisão.Size = new System.Drawing.Size(56, 44);
            this.btnDivisão.TabIndex = 2;
            this.btnDivisão.Text = "/";
            this.btnDivisão.UseVisualStyleBackColor = true;
            this.btnDivisão.Click += new System.EventHandler(this.Operador_Click);
            // 
            // txtVisor
            // 
            this.txtVisor.Font = new System.Drawing.Font("Microsoft Sans Serif", 50.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVisor.Location = new System.Drawing.Point(22, 26);
            this.txtVisor.Name = "txtVisor";
            this.txtVisor.Size = new System.Drawing.Size(242, 83);
            this.txtVisor.TabIndex = 1;
            // 
            // frmCalculadora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmCalculadora";
            this.Text = "Calculadora Simples";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtVisor;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btnSubstração;
        private System.Windows.Forms.Button btnMutiplicação;
        private System.Windows.Forms.Button btnDivisão;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnResultado;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnDeletar;
        private System.Windows.Forms.Button btnSoma;
    }
}

