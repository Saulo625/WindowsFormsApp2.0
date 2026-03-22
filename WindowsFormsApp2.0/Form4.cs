using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form4 : Form
    {
        private string connectionString = "Server=DESKTOP-83792OF\\SQLEXPRESS04;Database=MeuBanco;Integrated Security=True;";
        public Form4()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            listBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT Nome, telefone, CNPJ FROM fornecedor", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listBox1.Items.Add(reader["Nome"] + " - " + reader["telefone"] + " - " + reader["CNPJ"]);
                }
            }
        }


        private void limparCampos()
        {
            txtNome.Clear();
            txtTelefone.Clear();
            txtCNPJ.Clear();
            listBox1.ClearSelected();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnLimpar_Click(object sender, EventArgs e)
        {
            limparCampos();
        }

       

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtTelefone.Text == "" || txtCNPJ.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO fornecedor (Nome, telefone, CNPJ) VALUES (@Nome, @telefone, @CNPJ)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@telefone", txtTelefone.Text);
                    cmd.Parameters.AddWithValue("@CNPJ", txtCNPJ.Text);

                    cmd.ExecuteNonQuery();

                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecione um fornecedor.");
                return;
            }

            string NomeSelecionado = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE fornecedor SET Nome=@Nome, telefone=@telefone, CNPJ=@CNPJ WHERE Nome=@NomeAntigo";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@telefone", txtTelefone.Text);
                    cmd.Parameters.AddWithValue("@CNPJ", txtCNPJ.Text);
                    cmd.Parameters.AddWithValue("@NomeAntigo", NomeSelecionado);

                    cmd.ExecuteNonQuery();
                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecione um fornecedor.");
                return;
            }

            string NomeSelecionado = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM fornecedor WHERE Nome=@Nome";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", NomeSelecionado);
                    cmd.ExecuteNonQuery();
                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Nome, telefone, CNPJ FROM fornecedor WHERE Nome LIKE @Nome";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", "%" + txtNome.Text + "%");

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        listBox1.Items.Add(reader["Nome"] + " - " + reader["telefone"] + " - " + reader["CNPJ"]);
                    }
                }
            }
        }

     
    }
}
