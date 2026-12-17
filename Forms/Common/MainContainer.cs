using Car___Bike_Reselling.Forms.Admin;
using Car___Bike_Reselling.Forms.Customer;
using Car___Bike_Reselling.Forms.Reports;
using Car___Bike_Reselling.Forms.SuperAdmin;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public class MainContainer : Form
    {
        private Panel sidebar = null!;
        private FlowLayoutPanel menuStack = null!;
        private Panel contentPanel = null!;
        private Form? _activeForm;
        private readonly List<(Panel Row, Button Button, Panel Indicator)> _navItems = new();

        public MainContainer()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            AdjustDpiLayout();
            LoadDefaultHome();
        }

        private Panel topBar = null!;
        private Button btnProfile = null!;
        private Button btnLogout = null!;
        private Label lblHeaderTitle = null!;

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            var user = Session.CurrentUser!;
            Text = $"Car & Bike Reselling Franchise Management System - {user.Role}";
            Size = new Size(Theme.Scale(1280, dpi), Theme.Scale(760, dpi));
            MinimumSize = new Size(Theme.Scale(1024, dpi), Theme.Scale(650, dpi));
            StartPosition = FormStartPosition.CenterScreen;

            topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.Scale(62, dpi),
                Padding = Theme.ScalePadding(new Padding(16, 10, 16, 10), dpi),
                Tag = "header"
            };

            var rightActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Tag = "header"
            };

            btnProfile = new Button { Name = "btnProfile", Text = "Profile", Size = new Size(Theme.Scale(100, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, 0, Theme.Scale(10, dpi), 0) };
            btnLogout = new Button { Name = "btnLogout", Tag = "primary", Text = "Logout", Size = new Size(Theme.Scale(100, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0) };
            btnProfile.Click += (_, _) => { using var pf = new ProfileForm(); pf.ShowDialog(this); };
            btnLogout.Click += (_, _) => Close();
            rightActions.Controls.AddRange(new Control[] { btnProfile, btnLogout });

            lblHeaderTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Car & Bike Reselling  |  {user.FullName} ({user.Role})",
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            topBar.Controls.Add(lblHeaderTitle);
            topBar.Controls.Add(rightActions);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = Theme.Scale(240, dpi),
                Padding = Theme.ScalePadding(new Padding(12, 16, 12, 16), dpi),
                AutoScroll = true,
                Tag = "white"
            };

            menuStack = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Tag = "white"
            };
            sidebar.Controls.Add(menuStack);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = Theme.ScalePadding(new Padding(16), dpi)
            };

            BuildRoleMenu(user.Role);

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
            Controls.Add(topBar);
        }

        private void AdjustDpiLayout()
        {
            float dpi = Theme.GetDpiScale(this);
            int headerTextHeight = TextRenderer.MeasureText(lblHeaderTitle.Text, lblHeaderTitle.Font).Height;
            topBar.Height = Math.Max(Theme.Scale(62, dpi), Math.Max(headerTextHeight, btnLogout.Height) + Theme.Scale(24, dpi));

            int maxNavTextWidth = 0;
            int maxNavTextHeight = 0;
            foreach (var (_, button, _) in _navItems)
            {
                Size sz = TextRenderer.MeasureText(button.Text, Theme.BoldFont);
                if (sz.Width > maxNavTextWidth) maxNavTextWidth = sz.Width;
                if (sz.Height > maxNavTextHeight) maxNavTextHeight = sz.Height;
            }

            int indicatorWidth = Theme.Scale(4, dpi);
            int buttonPadding = Theme.Scale(28, dpi);
            int rowWidth = Math.Max(Theme.Scale(210, dpi), maxNavTextWidth + indicatorWidth + buttonPadding);
            int rowHeight = Math.Max(Theme.Scale(42, dpi), maxNavTextHeight + Theme.Scale(18, dpi));

            sidebar.Width = rowWidth + sidebar.Padding.Horizontal + Theme.Scale(6, dpi);
            foreach (var (row, _, indicator) in _navItems)
            {
                indicator.Width = indicatorWidth;
                row.Size = new Size(rowWidth, rowHeight);
                row.Margin = new Padding(0, 0, 0, Theme.Scale(6, dpi));
            }
        }

        private void BuildRoleMenu(string role)
        {
            if (role == "SuperAdmin")
            {
                AddMenuButton("Dashboard", () => OpenChild(new SADashboardForm()));
                AddMenuButton("Franchises", () => OpenChild(new FranchiseForm()));
                AddMenuButton("Franchise Admins", () => OpenChild(new AdminUserForm()));
                AddMenuButton("Vehicle Brands", () => OpenChild(new BrandForm()));
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("Orders & Reviews", () => OpenChild(new OrderManageForm()));
                AddMenuButton("Reports (CSV)", () => OpenChild(new ReportViewerForm()));
            }
            else if (role == "Admin")
            {
                AddMenuButton("Dashboard", () => OpenChild(new AdminDashboard()));
                AddMenuButton("Manage Vehicles", () => OpenChild(new VehicleForm()));
                AddMenuButton("Orders & Reviews", () => OpenChild(new OrderManageForm()));
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("Reports (CSV)", () => OpenChild(new ReportViewerForm()));
            }
            else
            {
                AddMenuButton("Browse Vehicles", () => OpenChild(new BrowseForm()));
                AddMenuButton("My Cart", () => OpenChild(new CartForm()));
                AddMenuButton("My Orders", () => OpenChild(new MyOrdersForm()));
            }
        }

        private void AddMenuButton(string text, Action onClick)
        {
            var row = new Panel
            {
                Size = new Size(214, 42),
                Margin = new Padding(0, 0, 0, 6),
                Tag = "white"
            };

            var indicator = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                Tag = "white"
            };

            var btn = new Button
            {
                Text = text,
                Tag = "sidebar",
                Dock = DockStyle.Fill
            };

            btn.Click += (_, _) =>
            {
                SetActiveMenuButton(btn);
                onClick();
            };

            row.Controls.Add(btn);
            row.Controls.Add(indicator);
            menuStack.Controls.Add(row);
            _navItems.Add((row, btn, indicator));
        }

        private void SetActiveMenuButton(Button activeButton)
        {
            foreach (var (_, button, indicator) in _navItems)
            {
                bool isActive = button == activeButton;
                Theme.StyleSidebarButton(button, isActive);
                indicator.BackColor = isActive ? Theme.Accent : Theme.White;
            }
        }

        private void LoadDefaultHome()
        {
            if (_navItems.Count > 0)
                SetActiveMenuButton(_navItems[0].Button);

            string role = Session.CurrentUser?.Role ?? "Customer";
            if (role == "SuperAdmin")
                OpenChild(new SADashboardForm());
            else if (role == "Admin")
                OpenChild(new AdminDashboard());
            else
                OpenChild(new BrowseForm());
        }

        private void OpenChild(Form child)
        {
            _activeForm?.Close();
            _activeForm?.Dispose();
            _activeForm = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(child);
            child.Show();
        }
    }
}
