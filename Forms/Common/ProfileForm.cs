using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class ProfileForm : Form
    {
        private readonly AuthService _authService = new();
        private TextBox txtName = null!;
        private TextBox txtPhone = null!;
        private TextBox txtCurrentPwd = null!;
        private TextBox txtNewPwd = null!;

        public ProfileForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "My Profile & Password";
            ClientSize = new Size(Theme.Scale(490, dpi), Theme.Scale(640, dpi));
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(58, dpi), Padding = Theme.ScalePadding(new Padding(24, 12, 24, 12), dpi), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Profile & Change Password",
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

            var user = Session.CurrentUser!;
            var infoCard = new Panel
            {
                Size = new Size(Theme.Scale(426, dpi), Theme.Scale(46, dpi)),
                Padding = Theme.ScalePadding(new Padding(12, 10, 12, 10), dpi),
                Margin = new Padding(0, 0, 0, Theme.Scale(14, dpi)),
                Tag = "white"
            };
            infoCard.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Account: {user.Email}   |   Role: {user.Role}",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            txtName = new TextBox { Text = user.FullName };
            txtPhone = new TextBox { Text = user.Phone ?? string.Empty };
            var btnSaveProfile = new Button { Name = "btnSaveProfile", Tag = "primary", Text = "Save Profile", Size = new Size(Theme.Scale(165, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, Theme.Scale(2, dpi), 0, Theme.Scale(18, dpi)) };

            var divider = new Panel { Size = new Size(Theme.Scale(426, dpi), 1), Margin = new Padding(0, 0, 0, Theme.Scale(14, dpi)), Tag = "divider-accent" };

            txtCurrentPwd = new TextBox { UseSystemPasswordChar = true };
            txtNewPwd = new TextBox { UseSystemPasswordChar = true };
            var btnChangePwd = new Button { Name = "btnChangePwd", Tag = "primary", Text = "Change Password", Size = new Size(Theme.Scale(185, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, Theme.Scale(2, dpi), 0, 0) };

            btnSaveProfile.Click += (_, _) =>
            {
                bool ok = _authService.UpdateProfile(txtName.Text, txtPhone.Text, out string msg);
                MessageBox.Show(msg, ok ? "Success" : "Validation", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            };

            btnChangePwd.Click += (_, _) =>
            {
                bool ok = _authService.ChangePassword(txtCurrentPwd.Text, txtNewPwd.Text, out string msg);
                MessageBox.Show(msg, ok ? "Success" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok)
                {
                    txtCurrentPwd.Clear();
                    txtNewPwd.Clear();
                }
            };

            body.Controls.Add(infoCard);
            body.Controls.Add(Theme.CreateFieldBlock("Full Name", txtName, 426, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 426, "bg"));
            body.Controls.Add(btnSaveProfile);
            body.Controls.Add(divider);
            body.Controls.Add(Theme.CreateFieldBlock("Current Password", txtCurrentPwd, 426, "bg"));
            body.Controls.Add(Theme.CreateFieldBlock("New Password", txtNewPwd, 426, "bg"));
            body.Controls.Add(btnChangePwd);

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = Theme.Scale(64, dpi), Padding = Theme.ScalePadding(new Padding(24, 12, 24, 12), dpi), Tag = "white" };
            var btnClose = new Button { Text = "Close", Dock = DockStyle.Right, Width = Theme.Scale(120, dpi) };
            btnClose.Click += (_, _) => Close();
            bottomBar.Controls.Add(btnClose);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
        }
    }
}
