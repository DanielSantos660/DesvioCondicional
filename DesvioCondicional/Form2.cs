using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesvioCondicional
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double dinheiro; //declaração de variáveis
            dinheiro = double.Parse(textBox1.Text);
            if (dinheiro > 100 ) {
                //MessageBox.show ("Você tem muito dinheiro")
                MessageBox.Show("Você tem muito dinheiro! R$" + dinheiro, "atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
