using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class RegisterForm : Form
    {
        private readonly AuthService _authService = new();
        private TextBox txtName = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPhone = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirm = null!;

        public RegisterForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Customer Registration";
            ClientSize = new Size(Theme.Scale(460, dpi), Theme.Scale(570, dpi));
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(58, dpi), Padding = Theme.ScalePadding(new Padding(24, 12, 24, 12), dpi), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Create Customer Account",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var accentStripe = new Panel { Dock = DockStyle.Top, Height = Math.Max(3, Theme.Scale(3, dpi)), Tag = "accent" };

            var body = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = Theme.ScalePadding(new Padding(24, 18, 24, 14), dpi)
            };

            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };
            txtConfirm = new TextBox { UseSystemPasswordChar = true };

            body.Controls.Add(Theme.CreateFieldBlock("Full Name", txtName, 396, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Email", txtEmail, 396, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 396, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Password (min 6 chars)", txtPassword, 396, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Confirm Password", txtConfirm, 396, "bg"));

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = Theme.Scale(68, dpi), Padding = Theme.ScalePadding(new Padding(24, 14, 24, 14), dpi), Tag = "white" };
            var btnRegister = new Button { Name = "btnRegister", Tag = "primary", Text = "Register", Dock = DockStyle.Left, Width = Theme.Scale(175, dpi) };
            var btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Right, Width = Theme.Scale(130, dpi) };

            btnRegister.Click += (_, _) =>
            {
                if (txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    if (_authService.RegisterCustomer(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text, out string msg))
                    {
                        MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(msg, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancel.Click += (_, _) => Close();

            bottomBar.Controls.Add(btnRegister);
            bottomBar.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
            AcceptButton = btnRegister;
        }
    }
}
