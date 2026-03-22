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
    public partial class Form3 : Form
    {
        private string connectionString = "Server=DESKTOP-83792OF\\SQLEXPRESS04;Database=MeuBanco;Integrated Security=True;";
        public Form3()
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

                SqlCommand cmd = new SqlCommand("SELECT Categoria, preço, Duracao FROM serviços", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listBox1.Items.Add(reader["Categoria"] + " - " + reader["preço"] + " - " + reader["Duracao"]);
                }
            }
        }


        private void limparCampos()
        {
            txtCategoria.Clear();
            txtPreco.Clear();
            txtDuracao.Clear();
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
            if (txtCategoria.Text == "" || txtPreco.Text == "" || txtDuracao.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO serviços (Categoria, preço, Duracao) VALUES (@Categoria, @preço, @Duracao)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Categoria", txtCategoria.Text);
                    cmd.Parameters.AddWithValue("@preço", txtPreco.Text);
                    cmd.Parameters.AddWithValue("@Duracao", txtDuracao.Text);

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
                MessageBox.Show("Selecione um Serviço.");
                return;
            }

            string CategoriaSelecionada = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE serviços SET Categoria=@Categoria, preço=@preço, Duracao=@Duracao WHERE Categoria=@CategoriaAntiga";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Categoria", txtCategoria.Text);
                    cmd.Parameters.AddWithValue("@preço", txtPreco.Text);
                    cmd.Parameters.AddWithValue("@Duracao", txtDuracao.Text);
                    cmd.Parameters.AddWithValue("@CategoriaAntiga", CategoriaSelecionada);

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
                MessageBox.Show("Selecione um Serviço.");
                return;
            }

            string CategoriaSelecionada = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM serviços WHERE Categoria=@Categoria";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Categoria", CategoriaSelecionada);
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

                string query = "SELECT Categoria, preço, Duracao FROM serviços WHERE Categoria LIKE @Categoria";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Categoria", "%" + txtCategoria.Text + "%");

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        listBox1.Items.Add(reader["Categoria"] + " - " + reader["preço"] + " - " + reader["Duracao"]);
                    }
                }
            }
        }

      
    }
}
        

