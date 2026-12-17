using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class SADashboardForm : Form
    {
        private readonly ReportService _reportService = new();
        private Label lblFranchises = null!;
        private Label lblStock = null!;
        private Label lblOrders = null!;
        private Label lblRevenue = null!;
        private Label lblRating = null!;
        private DataGridView dgvFranchises = null!;
        private DataGridView dgvMonthly = null!;
        private DataGridView dgvTopBrands = null!;

        public SADashboardForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadDashboard();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Super Admin Dashboard";
            Size = new Size(Theme.Scale(980, dpi), Theme.Scale(640, dpi));

            int titleHeight = TextRenderer.MeasureText("Company-Wide Overview", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(50, dpi), titleHeight + Theme.Scale(18, dpi)),
                Padding = new Padding(0, 0, 0, Theme.Scale(8, dpi))
            };
            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Company-Wide Overview (Super Admin)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnRefresh = new Button { Text = "Refresh", Dock = DockStyle.Right, Width = Theme.Scale(115, dpi) };
            btnRefresh.Click += (_, _) => LoadDashboard();
            headerBar.Controls.Add(lblTitle);
            headerBar.Controls.Add(btnRefresh);

            int kpiLineHeight = TextRenderer.MeasureText("Total Revenue", Theme.BoldFont).Height;
            var kpiGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(98, dpi), kpiLineHeight * 2 + Theme.Scale(42, dpi)),
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, Theme.Scale(10, dpi))
            };
            for (int i = 0; i < 5; i++)
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblFranchises = CreateKpiBox("Active Franchises", dpi);
            lblStock = CreateKpiBox("Vehicles In Stock", dpi);
            lblOrders = CreateKpiBox("Total Orders", dpi);
            lblRevenue = CreateKpiBox("Total Revenue", dpi);
            lblRating = CreateKpiBox("Avg Rating", dpi);

            kpiGrid.Controls.Add(lblFranchises, 0, 0);
            kpiGrid.Controls.Add(lblStock, 1, 0);
            kpiGrid.Controls.Add(lblOrders, 2, 0);
            kpiGrid.Controls.Add(lblRevenue, 3, 0);
            kpiGrid.Controls.Add(lblRating, 4, 0);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

            var lblFrPerf = new Label
            {
                Text = "Franchise Performance & Royalty",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(4, dpi))
            };
            dgvFranchises = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, Theme.Scale(8, dpi)) };

            var lblMon = new Label
            {
                Text = "Monthly Sales",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(4, dpi))
            };
            dgvMonthly = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.Scale(8, dpi), 0) };

            var lblTop = new Label
            {
                Text = "Top 5 Brands",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(4, dpi)),
                Margin = new Padding(Theme.Scale(8, dpi), 0, 0, 0)
            };
            dgvTopBrands = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(Theme.Scale(8, dpi), 0, 0, 0) };

            mainLayout.Controls.Add(lblFrPerf, 0, 0);
            mainLayout.SetColumnSpan(lblFrPerf, 2);
            mainLayout.Controls.Add(dgvFranchises, 0, 1);
            mainLayout.SetColumnSpan(dgvFranchises, 2);
            mainLayout.Controls.Add(lblMon, 0, 2);
            mainLayout.Controls.Add(lblTop, 1, 2);
            mainLayout.Controls.Add(dgvMonthly, 0, 3);
            mainLayout.Controls.Add(dgvTopBrands, 1, 3);

            Controls.Add(mainLayout);
            Controls.Add(kpiGrid);
            Controls.Add(headerBar);
        }

        private static Label CreateKpiBox(string title, float dpi)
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

        private void LoadDashboard()
        {
            try
            {
                DataRow kpi = _reportService.GetDashboardKpis();
                lblFranchises.Text = $"Active Franchises\n{kpi["ActiveFranchises"]}";
                lblStock.Text = $"Vehicles In Stock\n{kpi["StockCount"]}";
                lblOrders.Text = $"Total Orders\n{kpi["TotalOrders"]}";
                lblRevenue.Text = $"Total Revenue\n{Convert.ToDecimal(kpi["Revenue"]):N0} BDT";
                lblRating.Text = $"Avg Rating\n{Convert.ToDouble(kpi["AvgRating"]):0.0} / 5";

                DateTime from = DateTime.Today.AddYears(-1);
                DateTime to = DateTime.Now;
                dgvFranchises.DataSource = _reportService.GetFranchisePerformance(from, to);
                dgvMonthly.DataSource = _reportService.GetMonthlySales(from, to);
                dgvTopBrands.DataSource = _reportService.GetTopBrands(from, to);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
