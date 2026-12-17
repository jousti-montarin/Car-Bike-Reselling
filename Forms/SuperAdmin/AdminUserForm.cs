using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class AdminUserForm : Form
    {
        private readonly AuthService _authService = new();
        private readonly FranchiseService _franchiseService = new();
        private DataGridView dgv = null!;
        private TextBox txtName = null!, txtEmail = null!, txtPhone = null!, txtPassword = null!;
        private ComboBox cmbFranchise = null!;

        public AdminUserForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Manage Franchise Admins";
            Size = new Size(Theme.Scale(960, dpi), Theme.Scale(580, dpi));

            int titleHeight = TextRenderer.MeasureText("Franchise Admin Accounts", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "Franchise Admin Accounts",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var formCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = Theme.ScalePadding(new Padding(14, 12, 14, 8), dpi),
                Tag = "white"
            };

            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtPassword = new TextBox { UseSystemPasswordChar = true };
            cmbFranchise = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            formCard.Controls.Add(Theme.CreateFieldBlock("Full Name", txtName, 175));
            formCard.Controls.Add(Theme.CreateFieldBlock("Email", txtEmail, 195));
            formCard.Controls.Add(Theme.CreateFieldBlock("Phone", txtPhone, 140));
            formCard.Controls.Add(Theme.CreateFieldBlock("Password", txtPassword, 150));
            formCard.Controls.Add(Theme.CreateFieldBlock("Assign Franchise", cmbFranchise, 210));

            int btnTop = TextRenderer.MeasureText("Ag", Theme.FieldLabelFont).Height + Theme.Scale(2, dpi);
            var btnCreate = new Button
            {
                Name = "btnCreate",
                Tag = "primary",
                Text = "Create Admin",
                Size = new Size(Theme.Scale(155, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(10, dpi), Theme.Scale(6, dpi))
            };
            var btnToggle = new Button
            {
                Text = "Activate / Deactivate Selected",
                Size = new Size(Theme.Scale(255, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, 0, Theme.Scale(6, dpi))
            };
            btnCreate.Click += (_, _) => CreateAdmin();
            btnToggle.Click += (_, _) => ToggleSelected();
            formCard.Controls.Add(btnCreate);
            formCard.Controls.Add(btnToggle);

            var spacer = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(12, dpi) };

            dgv = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(formCard);
            Controls.Add(lblTitle);
        }

        private void LoadData()
        {
            cmbFranchise.DataSource = _franchiseService.GetAll(activeOnly: true);
            cmbFranchise.DisplayMember = "Name";
            cmbFranchise.ValueMember = "FranchiseId";
            dgv.DataSource = _authService.GetAllAdmins();
        }

        private void CreateAdmin()
        {
            if (cmbFranchise.SelectedValue == null)
            {
                MessageBox.Show("Please select an active franchise.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int franchiseId = Convert.ToInt32(cmbFranchise.SelectedValue);
            bool ok = _authService.CreateFranchiseAdmin(txtName.Text, txtEmail.Text, txtPhone.Text, txtPassword.Text, franchiseId, out string msg);
            MessageBox.Show(msg, ok ? "Success" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok)
            {
                txtName.Clear();
                txtEmail.Clear();
                txtPhone.Clear();
                txtPassword.Clear();
                LoadData();
            }
        }

        private void ToggleSelected()
        {
            if (dgv.CurrentRow == null) return;
            int userId = Convert.ToInt32(dgv.CurrentRow.Cells["UserId"].Value);
            bool active = Convert.ToBoolean(dgv.CurrentRow.Cells["IsActive"].Value);
            _authService.SetAdminActive(userId, !active);
            LoadData();
        }
    }
}
