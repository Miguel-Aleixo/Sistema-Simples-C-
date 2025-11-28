using System.Data;

namespace ProjetoSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string GetConnectionString()
        {
            return "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=sistema_simples";
        }

        private void ListarClientes()
        {
            string sql = "SELECT * FROM clientes ORDER BY id";

            using var conn = new Npgsql.NpgsqlConnection(GetConnectionString());
            using var cmd = new Npgsql.NpgsqlCommand(sql, conn);

            conn.Open();
            using var reader = cmd.ExecuteReader();

            var tabela = new DataTable();
            tabela.Load(reader);

            gridClientes.DataSource = tabela;
        }

        private void gridClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNome.Text = gridClientes.SelectedRows[0].Cells["nome"].Value.ToString();
                txtEmail.Text = gridClientes.SelectedRows[0].Cells["email"].Value.ToString();

                btnSalvar.Enabled = false;
            }

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            string sql = "INSERT INTO clientes (nome, email) VALUES (@nome, @email)";

            using var conn = new Npgsql.NpgsqlConnection(GetConnectionString());
            using var cmd = new Npgsql.NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("nome", txtNome.Text);
            cmd.Parameters.AddWithValue("email", txtEmail.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente salvo com sucesso!");

            txtNome.Clear();
            txtEmail.Clear();
            txtNome.Focus();

            ListarClientes();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            ListarClientes();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtEmail.Clear();
            txtNome.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListarClientes();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (gridClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para excluir.");
                return;
            }

            int id = Convert.ToInt32(gridClientes.SelectedRows[0].Cells["id"].Value);

            var confirm = MessageBox.Show(
            $"Tem certeza que quer excluir o cliente {id}?",
            "Confirmar exclusão",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            string sql = "DELETE FROM clientes WHERE id = @id";

            using var conn = new Npgsql.NpgsqlConnection(GetConnectionString());
            using var cmd = new Npgsql.NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("id", id);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente excluído!");

            ListarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (gridClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um cliente para editar.");
                return;
            }

            int id = Convert.ToInt32(gridClientes.SelectedRows[0].Cells["id"].Value);

            string sql = "UPDATE clientes SET nome = @nome, email = @email WHERE id = @id";

            using var conn = new Npgsql.NpgsqlConnection(GetConnectionString());
            using var cmd = new Npgsql.NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("id", id);
            cmd.Parameters.AddWithValue("nome", txtNome.Text);
            cmd.Parameters.AddWithValue("email", txtEmail.Text);

            conn.Open();
            cmd.ExecuteNonQuery();

            MessageBox.Show("Cliente editado com sucesso!");

            txtNome.Clear();
            txtEmail.Clear();
            txtNome.Focus();

            ListarClientes();
        }
    }
}