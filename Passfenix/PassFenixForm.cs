using System.Windows.Forms;

namespace Passfenix
{
    public partial class PassFenixForm : Form
    {
        private char[] alpha { get; set; } = "abcdefghijklmnopqrstuvqwxyz".ToCharArray();
        private char[] numbers { get; set; } = "1234567890".ToCharArray();
        private char[] specialChars { get; set; } = "@!$%&*_".ToCharArray();


        public PassFenixForm()
        {
            InitializeComponent();
        }

        private void btnGeneratePassword_Click(object sender, EventArgs e)
        {
            string password = Utils.GeneratePassword(alpha, numbers, specialChars, int.Parse(sizePassword.Text));
            passwordsList.Items.Add(password);
            GeneratedPasswordTxt.Text = password;
        }

        private void passwordsList_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (passwordsList.SelectedItem != null)
            {
                Clipboard.SetText(passwordsList.SelectedItem.ToString());
                MessageBox.Show("Copiado para a área de Transferência", "Área de Transferência", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
