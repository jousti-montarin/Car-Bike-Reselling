using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class MyOrdersForm : Form
    {
        private readonly OrderService _orderService = new();
        private readonly ReviewService _reviewService = new();
        private DataGridView dgvOrders = null!;
        private DataGridView dgvItems = null!;

        public MyOrdersForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadOrders();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "My Orders";
            Size = new Size(Theme.Scale(940, dpi), Theme.Scale(580, dpi));

            int titleHeight = TextRenderer.MeasureText("My Order History", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(48, dpi), titleHeight + Theme.Scale(16, dpi)),
                Padding = new Padding(0, 0, 0, Theme.Scale(8, dpi))
            };
            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "My Order History",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnRefresh = new Button { Text = "Refresh", Dock = DockStyle.Right, Width = Theme.Scale(115, dpi) };
            btnRefresh.Click += (_, _) => LoadOrders();
            headerBar.Controls.Add(lblTitle);
            headerBar.Controls.Add(btnRefresh);

            int btnHeight = Math.Max(Theme.Scale(40, dpi), TextRenderer.MeasureText("Write / Edit Review for Selected Vehicle", Theme.BoldFont).Height + Theme.Scale(14, dpi));
            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = btnHeight + Theme.Scale(12, dpi), Padding = new Padding(0, Theme.Scale(10, dpi), 0, 0) };
            var btnReview = new Button
            {
                Name = "btnReview",
                Tag = "primary",
                Text = "Write / Edit Review for Selected Vehicle",
                Dock = DockStyle.Left,
                Width = Theme.Scale(360, dpi)
            };
            btnReview.Click += (_, _) => OpenReview();
            bottomBar.Controls.Add(btnReview);

            var splitGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            splitGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            splitGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            splitGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            splitGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            dgvOrders = new DataGridView { Dock = DockStyle.Fill };
            dgvOrders.SelectionChanged += (_, _) => LoadItems();

            var lblItems = new Label
            {
                AutoSize = true,
                Text = "Order Items (Select an item from a Delivered order to review)",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Padding = new Padding(0, Theme.Scale(10, dpi), 0, Theme.Scale(6, dpi))
            };

            dgvItems = new DataGridView { Dock = DockStyle.Fill };

            splitGrid.Controls.Add(dgvOrders, 0, 0);
            splitGrid.Controls.Add(lblItems, 0, 1);
            splitGrid.Controls.Add(dgvItems, 0, 2);

            Controls.Add(splitGrid);
            Controls.Add(bottomBar);
            Controls.Add(headerBar);
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = _orderService.GetMyOrders();
            LoadItems();
        }

        private void LoadItems()
        {
            if (dgvOrders.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            dgvItems.DataSource = _orderService.GetOrderItems(orderId);
        }

        private void OpenReview()
        {
            if (dgvItems.CurrentRow == null)
            {
                MessageBox.Show("Select a vehicle item first.", "Review", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int vehicleId = Convert.ToInt32(dgvItems.CurrentRow.Cells["VehicleId"].Value);
            if (!_reviewService.CanCustomerReview(vehicleId))
            {
                MessageBox.Show("You can only review a vehicle after the order status is Delivered.", "Review Gated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string vehicleName = $"{dgvItems.CurrentRow.Cells["BrandName"].Value} {dgvItems.CurrentRow.Cells["Model"].Value}";
            using var rf = new ReviewForm(vehicleId, vehicleName);
            rf.ShowDialog(this);
        }
    }
}
