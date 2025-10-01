using System.Drawing;
using System.Runtime.InteropServices.Swift;

namespace Simulador_de_caixa
{
    public partial class Form1 : Form
    {
        StreamWriter swe = null;
        public Form1()
        {
            InitializeComponent();
            swe = new StreamWriter("C:\\Users\\Aluno\\Downloads\\lancamentos.csv");
        }


        private void btnDebito_Click(object sender, EventArgs e)
        {
            try
            {

                float valor = float.Parse(txbValor.Text);
                string descricao = txbDescricao.Text;
                string data = txbData.Text;

                float saldoAtual = -valor;
                lblSaldo.Text = "R$ " + saldoAtual.ToString("F2");
                swe.WriteLine(data + ";" + descricao + ";" + "Debito"+ ";" + valor + ";" + "Saldo atual"+  ";"+ saldoAtual);

                MessageBox.Show("Lançamento de débito salvo com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            try
            {
                float valor = float.Parse(txbValor.Text);
                string descricao = txbDescricao.Text;
                string data = txbData.Text;

                float saldoAtual = +valor;


                lblSaldo.Text = "R$ " + saldoAtual.ToString("F2");
                swe.WriteLine(data + ";" + descricao + ";" + "Creditor" + ";" + valor + ";" + "Saldo atual" + ";" + saldoAtual);


                MessageBox.Show("Lançamento de crédito salvo com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Exportação concluída com sucesso!");
            swe.Close();
        }
    }
}
