using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form2 : Form
    {
        private string connectionString = "Server=DESKTOP-83792OF\\SQLEXPRESS04;Database=MeuBanco;Integrated Security=True;";
        public Form2()
        {
            InitializeComponent();
            CarregarDados();
        }

        private void CarregarDados()
        {
            ListBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT Nome, Codigo, Preço FROM Produtos", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListBox1.Items.Add(reader["Nome"] + " - " + reader["Codigo"] + " - " + reader["Preço"]);
                }
            }
        }


        private void limparCampos()
        {
            txtNome.Clear();
            txtCodigo.Clear();
            txtPreço.Clear();
            ListBox1.ClearSelected();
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
            if (txtNome.Text == "" || txtCodigo.Text == "" || txtPreço.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Produtos (Nome, Codigo, Preço) VALUES (@Nome, @Codigo, @Preço)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@preço", txtPreço.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (ListBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecione um Produto.");
                return;
            }

            string nomeSelecionado = ListBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Produtos SET Nome=@Nome, Codigo=@Codigo, Preço=@Preço WHERE Nome=@NomeAntigo";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Codigo", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@preço", txtPreço.Text);
                    cmd.Parameters.AddWithValue("@NomeAntigo", nomeSelecionado);

                    cmd.ExecuteNonQuery();
                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (ListBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            string nomeSelecionado = ListBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Produtos WHERE Nome=@Nome";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", nomeSelecionado);
                    cmd.ExecuteNonQuery();
                }
            }

            CarregarDados();
            limparCampos();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ListBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Nome, Codigo, Preço FROM Produtos WHERE Nome LIKE @Nome";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", "%" + txtNome.Text + "%");

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ListBox1.Items.Add(reader["Nome"] + " - " + reader["Codigo"] + " - " + reader["Preço"]);
                    }
                }
            }
        }

       
      
    }
    
}
