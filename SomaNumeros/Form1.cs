using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SomaNumeros
{
    public partial class frmSoma : Form
    {
        public frmSoma()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            int num1 = int.Parse(txtNum1.Text);
            int num2 = int.Parse(txtNum2.Text);
            int soma = num1 + num2;
            MessageBox.Show("o resultado é " + soma);
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            float num1 = int.Parse(txtNum1.Text);
            float num2 = int.Parse(txtNum2.Text);
            float sub = num1 - num2;
            MessageBox.Show("o resultado é " + sub);
        }

        private void bntMultiplicacao_Click(object sender, EventArgs e)
        {
            float num1 = int.Parse(txtNum1.Text);
            float num2 = int.Parse(txtNum2.Text);
            float mult = num1 * num2;
            MessageBox.Show("O resulrado é " + mult);
        }

        private void bntDivisao_Click(object sender, EventArgs e)
        {
            float num1 = int.Parse(txtNum1.Text);
            float num2 = int.Parse(txtNum2.Text);
            float divs = num1 / num2;
            MessageBox.Show("O resulrado é " + divs);
        }

        private void txtNum1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    
    