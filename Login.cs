using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Forms.Common;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling
{
    public partial class Login : Form
    {
        private readonly AuthService _authService = new();

        public Login()
        {
            InitializeComponent();
            WireEvents();
            Theme.ApplyTheme(this);
        }

        private void WireEvents()
        {
            btnLogin.Click += btnLogin_Click;
            btnClear.Click += btnClear_Click;
            AcceptButton = btnLogin;

            lnkRegister.LinkClicked += (_, _) =>
            {
                using var reg = new RegisterForm();
                reg.ShowDialog(this);
            };
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_authService.Login(txtEmail.Text, txtPassword.Text, out string message))
                {
                    txtPassword.Clear();
                    Hide();
                    using var main = new MainContainer();
                    main.ShowDialog(this);
                    Session.Clear();
                    Show();
                }
                else
                {
                    MessageBox.Show(message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtEmail.Clear();
            txtPassword.Clear();
            txtEmail.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void lnkTestDb_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var testForm = new DatabaseTestForm();
            testForm.ShowDialog(this);
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
