using System;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class frmCalculadora : Form
    {
        // Variáveis de controle da calculadora
        double valorAtual = 0;
        string operador = "";
        bool novoNumero = true;

        public frmCalculadora()
        {
            InitializeComponent();
            txtVisor.Text = "0";
        }

        // ======================
        // EVENTO DOS NÚMEROS 0–9
        // ======================
        private void Numero_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (novoNumero)
            {
                txtVisor.Text = btn.Text;
                novoNumero = false;
            }
            else
            {
                txtVisor.Text += btn.Text;
            }
        }

        // ======================
        // EVENTO DOS OPERADORES
        // ======================
        private void Operador_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            valorAtual = double.Parse(txtVisor.Text);
            operador = btn.Text;
            txtVisor.Text = operador;
            novoNumero = true;
        }

        // ======================
        // BOTÃO =
        // ======================
        private void btnResultado_Click(object sender, EventArgs e)
        {
            double valorDigitado = double.Parse(txtVisor.Text);
            double resultado = 0;

            switch (operador)
            {
                case "+":
                    resultado = valorAtual + valorDigitado;
                    break;

                case "-":
                    resultado = valorAtual - valorDigitado;
                    break;

                case "*":
                    resultado = valorAtual * valorDigitado;
                    break;

                case "/":
                    if (valorDigitado == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero");
                        return;
                    }
                    resultado = valorAtual / valorDigitado;
                    break;
            }

            txtVisor.Text = resultado.ToString();
            novoNumero = true;
        }

        // ======================
        // BOTÃO C (LIMPAR TUDO)
        // ======================
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtVisor.Text = "0";
            valorAtual = 0;
            operador = "";
            novoNumero = true;
        }

        // ======================
        // BOTÃO DEL
        // ======================
        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (!novoNumero && txtVisor.Text.Length > 1)
            {
                txtVisor.Text = txtVisor.Text.Substring(0, txtVisor.Text.Length - 1);
            }
            else
            {
                txtVisor.Text = "0";
                novoNumero = true;
            }
        }

        // ======================
        // EVENTO PADRÃO DO GROUPBOX
        // (pode ficar vazio)
        // ======================
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
    }
}