using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling
{
    public partial class AdminDashboard : Form
    {
        private readonly ReportService _reportService = new();
        private readonly FranchiseService _franchiseService = new();
        private Label lblFranchiseName = null!;
        private Label lblStock = null!;
        private Label lblPending = null!;
        private Label lblOrders = null!;
        private Label lblRevenue = null!;
        private Label lblRating = null!;
        private DataGridView dgvMonthly = null!;
        private DataGridView dgvTopBrands = null!;

        public AdminDashboard()
        {
            InitializeComponent();
            BuildDashboardUi();
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildDashboardUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Franchise Admin Dashboard";
            Size = new Size(Theme.Scale(960, dpi), Theme.Scale(600, dpi));

            int titleHeight = TextRenderer.MeasureText("Franchise Dashboard", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(50, dpi), titleHeight + Theme.Scale(18, dpi)),
                Padding = new Padding(0, 0, 0, Theme.Scale(8, dpi))
            };
            lblFranchiseName = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Franchise Dashboard",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            var btnRefresh = new Button { Text = "Refresh", Dock = DockStyle.Right, Width = Theme.Scale(115, dpi) };
            btnRefresh.Click += (_, _) => LoadData();
            headerBar.Controls.Add(lblFranchiseName);
            headerBar.Controls.Add(btnRefresh);

            int kpiLineHeight = TextRenderer.MeasureText("Vehicles In Stock", Theme.BoldFont).Height;
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(98, dpi), kpiLineHeight * 2 + Theme.Scale(42, dpi)),
                ColumnCount = 5,
                RowCount = 1
            };
            for (int i = 0; i < 5; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblStock = CreateKpi("Vehicles In Stock", dpi);
            lblPending = CreateKpi("Pending Orders", dpi);
            lblOrders = CreateKpi("Total Orders", dpi);
            lblRevenue = CreateKpi("Revenue", dpi);
            lblRating = CreateKpi("Avg Rating", dpi);

            kpiGrid.Controls.Add(lblStock, 0, 0);
            kpiGrid.Controls.Add(lblPending, 1, 0);
            kpiGrid.Controls.Add(lblOrders, 2, 0);
            kpiGrid.Controls.Add(lblRevenue, 3, 0);
            kpiGrid.Controls.Add(lblRating, 4, 0);

            var chartsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            chartsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            chartsGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            chartsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblM = new Label
            {
                Text = "Monthly Sales",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(4, dpi))
            };
            dgvMonthly = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.Scale(8, dpi), 0) };

            var lblB = new Label
            {
                Text = "Top Selling Brands (Own Franchise)",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(4, dpi)),
                Margin = new Padding(Theme.Scale(8, dpi), 0, 0, 0)
            };
            dgvTopBrands = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(Theme.Scale(8, dpi), 0, 0, 0) };

            chartsGrid.Controls.Add(lblM, 0, 0);
            chartsGrid.Controls.Add(lblB, 1, 0);
            chartsGrid.Controls.Add(dgvMonthly, 0, 1);
            chartsGrid.Controls.Add(dgvTopBrands, 1, 1);

            Controls.Add(chartsGrid);
            Controls.Add(kpiGrid);
            Controls.Add(headerBar);
        }

        private static Label CreateKpi(string title, float dpi)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, Theme.Scale(8, dpi), Theme.Scale(8, dpi)),
                Tag = "kpi",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = title + "\n0"
            };
        }

        private void LoadData()
        {
            try
            {
                var franchise = _franchiseService.GetOwnFranchise();
                if (franchise != null)
                    lblFranchiseName.Text = $"{franchise.Name} ({franchise.City}) - Dashboard";

                DataRow kpi = _reportService.GetDashboardKpis();
                lblStock.Text = $"Vehicles In Stock\n{kpi["StockCount"]}";
                lblPending.Text = $"Pending Orders\n{kpi["PendingOrders"]}";
                lblOrders.Text = $"Total Orders\n{kpi["TotalOrders"]}";
                lblRevenue.Text = $"Revenue\n{Convert.ToDecimal(kpi["Revenue"]):N0} BDT";
                lblRating.Text = $"Avg Rating\n{Convert.ToDouble(kpi["AvgRating"]):0.0} / 5";

                DateTime from = DateTime.Today.AddYears(-1);
                DateTime to = DateTime.Now;
                dgvMonthly.DataSource = _reportService.GetMonthlySales(from, to);
                dgvTopBrands.DataSource = _reportService.GetTopBrands(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
