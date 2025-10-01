using System.Runtime.InteropServices.Swift;
using Microsoft.VisualBasic.ApplicationServices;

namespace banco
{
    public partial class Form1 : Form
    {
        StreamWriter swe = new StreamWriter("C:\\Users\\Aluno\\Downloads\\extrato.csv");
        double saldo = 0;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                saldo = double.Parse(txbValor.Text) + double.Parse(lblSaldo.Text);

                swe.WriteLine("Credito - Descrição: " + txbMotivo.Text + "\n" + "Valor:" + txbValor.Text + "\n" + "Data:" + txbData.Text + "\n");
                MessageBox.Show("Valor creditado com sucesso!");

                txbMotivo.Text = "";
                txbValor.Text = "";
                txbData.Text = "";

                lblSaldo.Text = saldo.ToString();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            try
            {
                saldo = double.Parse(lblSaldo.Text) - double.Parse(txbValor.Text);

                swe.WriteLine("Debito - Descrição: " + txbMotivo.Text + "\n" + "Valor:" + txbValor.Text + "\n" + "Data:" + txbData.Text + "\n");
                MessageBox.Show("Valor debitado com sucesso!");

                lblSaldo.Text = saldo.ToString();

                txbMotivo.Text = "";
                txbValor.Text = "";
                txbData.Text = "";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnExtrato_Click(object sender, EventArgs e)
        {
            swe.Close();
            MessageBox.Show("Extrato criado!");
        }
    }
}
