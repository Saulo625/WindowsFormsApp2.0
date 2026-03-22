using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 telaUsuarios = new Form5();
            telaUsuarios.ShowDialog();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 telaprodutos = new Form2();
            telaprodutos.ShowDialog();
        }

        private void fornecedorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 telafornecedor = new Form4();
            telafornecedor.ShowDialog();
        }


        private void ServiçosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 telaserviços = new Form3();
            telaserviços.ShowDialog();
        }

     
    }
}
