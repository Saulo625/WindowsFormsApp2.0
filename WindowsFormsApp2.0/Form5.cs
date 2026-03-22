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
using WindowsFormsApp5;

namespace WindowsFormsApp5
{
    public partial class Form5 : Form
    {
        private string connectionString = "Server=DESKTOP-83792OF\\SQLEXPRESS04;Database=MeuBanco;Integrated Security=True;";
        public Form5()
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

                SqlCommand cmd = new SqlCommand("SELECT Nome, Email FROM Usuarios", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listBox1.Items.Add(reader["Nome"] + " - " + reader["Email"]);
                }
            }
        }

        
        private void limparCampos()
        {
            txtNome.Clear();
            txtEmail.Clear();
            listBox1.ClearSelected();
        }
       
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            limparCampos();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (txtNome.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Usuarios (Nome, Email) VALUES (@Nome, @Email)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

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
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            string nomeSelecionado = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Usuarios SET Nome=@Nome, Email=@Email WHERE Nome=@NomeAntigo";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@NomeAntigo", nomeSelecionado);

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
                MessageBox.Show("Selecione um usuário.");
                return;
            }

            string nomeSelecionado = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Usuarios WHERE Nome=@Nome";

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
            listBox1.Items.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Nome, Email FROM Usuarios WHERE Nome LIKE @Nome";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", "%" + txtNome.Text + "%");

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        listBox1.Items.Add(reader["Nome"] + " - " + reader["Email"]);
                    }
                }
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}

