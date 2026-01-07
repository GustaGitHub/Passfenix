using System.Windows.Forms;
using Dapper;
using Npgsql;
using Passfenix.Models;

namespace Passfenix
{
    public partial class PassFenixForm : Form
    {
        private char[] alpha { get; set; } = "abcdefghijklmnopqrstuvqwxyz".ToCharArray();
        private char[] numbers { get; set; } = "1234567890".ToCharArray();
        private char[] specialChars { get; set; } = "@!$%&*_".ToCharArray();
        private string connectionString { get; set; } = "Host=localhost;Port=5432;Username=postgres;Password=fei3g98;Database=projetos";

        public PassFenixForm()
        {
            InitializeComponent();
        }

        private async void loadPasswordLists()
        {
            try
            {
                btnGeneratePassword.Enabled = false;
                sizePassword.Enabled = false;
                descriptionPassword.Enabled = false;

                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    string sql = "select ID, description, password from passfenix.passowrdlist";
                    var query = await connection.QueryAsync<Password>(sql);

                    if (query != null && query.Count() > 0) listGrid.DataSource = query.ToList();
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Falha ao carregar senhas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGeneratePassword.Enabled = true;
                sizePassword.Enabled = true;
                descriptionPassword.Enabled = true;
            }
        }

        private async void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                string password = Utils.GeneratePassword(alpha, numbers, specialChars, int.Parse(sizePassword.Text));
                GeneratedPasswordTxt.Text = password;

                string description = String.IsNullOrEmpty(descriptionPassword.Text) ? "Senha Secreta" : descriptionPassword.Text;

                string insert = $@"INSERT INTO passfenix.passowrdList (description, password) 
                                    VALUES ('{description}', '{password}') ";

                bool insertOperation = await connection.ExecuteAsync(insert) > 0;

                if (insertOperation)
                {
                    MessageBox.Show("Senha gerada com sucesso", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadPasswordLists();
                    return;
                }

                MessageBox.Show("Falha desconhecida ao gerar senha", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GeneratedPasswordTxt_DoubleClick(object sender, EventArgs e)
        {
            if (GeneratedPasswordTxt.Text is not null && GeneratedPasswordTxt.Text.Length > 0)
            {
                Clipboard.SetText(GeneratedPasswordTxt.Text);
                MessageBox.Show("Senha Copiada para a área de Transferência", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void PassFenixForm_Load(object sender, EventArgs e)
        {
            loadPasswordLists();

            listGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            listGrid.AllowUserToResizeColumns = true;
        }
    }
}
