using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Admin
{
    public class OrderManageForm : Form
    {
        private readonly OrderService _orderService = new();
        private readonly ReviewService _reviewService = new();
        private DataGridView dgvOrders = null!;
        private DataGridView dgvItems = null!;
        private DataGridView dgvReviews = null!;
        private ComboBox cmbStatus = null!;
        private TextBox txtReply = null!;

        public OrderManageForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Orders & Reviews Management";
            Size = new Size(Theme.Scale(1000, dpi), Theme.Scale(640, dpi));

            int btnHeight = Math.Max(Theme.Scale(38, dpi), TextRenderer.MeasureText("Update Order Status", Theme.BoldFont).Height + Theme.Scale(14, dpi));
            var ordersHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = btnHeight + Theme.Scale(10, dpi),
                Padding = new Padding(0, 0, 0, Theme.Scale(8, dpi))
            };
            var lblOrders = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Orders",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var topBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false
            };

            cmbStatus = new ComboBox
            {
                Size = new Size(Theme.Scale(150, dpi), Theme.Scale(30, dpi)),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, Theme.Scale(4, dpi), Theme.Scale(10, dpi), 0)
            };
            cmbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Delivered", "Cancelled" });
            cmbStatus.SelectedIndex = 1;

            var btnUpdateStatus = new Button
            {
                Name = "btnUpdateStatus",
                Tag = "primary",
                Text = "Update Order Status",
                Size = new Size(Theme.Scale(190, dpi), btnHeight),
                Margin = new Padding(0, 0, Theme.Scale(10, dpi), 0)
            };
            var btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(Theme.Scale(105, dpi), btnHeight),
                Margin = new Padding(0)
            };

            btnUpdateStatus.Click += (_, _) => UpdateOrderStatus();
            btnRefresh.Click += (_, _) => LoadData();

            topBar.Controls.AddRange(new Control[] { cmbStatus, btnUpdateStatus, btnRefresh });
            ordersHeader.Controls.Add(lblOrders);
            ordersHeader.Controls.Add(topBar);

            var mainSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            mainSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));

            var ordersSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            ordersSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            ordersSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            ordersSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dgvOrders = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, Theme.Scale(10, dpi), 0) };
            dgvOrders.SelectionChanged += (_, _) => LoadOrderItems();
            dgvItems = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(Theme.Scale(10, dpi), 0, 0, 0) };

            ordersSplit.Controls.Add(dgvOrders, 0, 0);
            ordersSplit.Controls.Add(dgvItems, 1, 0);

            var lblReviews = new Label
            {
                AutoSize = true,
                Text = "Customer Reviews (Moderation & Reply)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Padding = new Padding(0, Theme.Scale(10, dpi), 0, Theme.Scale(6, dpi))
            };

            dgvReviews = new DataGridView { Dock = DockStyle.Fill };

            mainSplit.Controls.Add(ordersSplit, 0, 0);
            mainSplit.Controls.Add(lblReviews, 0, 1);
            mainSplit.Controls.Add(dgvReviews, 0, 2);

            var bottomPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = btnHeight + Theme.Scale(16, dpi),
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, Theme.Scale(10, dpi), 0, 0)
            };
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            txtReply = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, Theme.Scale(4, dpi), Theme.Scale(12, dpi), Theme.Scale(4, dpi)),
                PlaceholderText = "Write an official reply to the selected review..."
            };

            var bottomActions = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(0)
            };

            var btnReply = new Button
            {
                Name = "btnReply",
                Tag = "primary",
                Text = "Post Reply",
                Size = new Size(Theme.Scale(135, dpi), btnHeight),
                Margin = new Padding(0, 0, Theme.Scale(10, dpi), 0)
            };
            var btnToggleVis = new Button
            {
                Text = "Hide / Show Review",
                Size = new Size(Theme.Scale(185, dpi), btnHeight),
                Margin = new Padding(0)
            };

            btnReply.Click += (_, _) =>
            {
                if (dgvReviews.CurrentRow == null) return;
                try
                {
                    int reviewId = Convert.ToInt32(dgvReviews.CurrentRow.Cells["ReviewId"].Value);
                    _reviewService.ReplyToReview(reviewId, txtReply.Text);
                    txtReply.Clear();
                    LoadReviews();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnToggleVis.Click += (_, _) =>
            {
                if (dgvReviews.CurrentRow == null) return;
                int reviewId = Convert.ToInt32(dgvReviews.CurrentRow.Cells["ReviewId"].Value);
                bool visible = Convert.ToBoolean(dgvReviews.CurrentRow.Cells["IsVisible"].Value);
                _reviewService.SetVisibility(reviewId, !visible);
                LoadReviews();
            };

            bottomActions.Controls.AddRange(new Control[] { btnReply, btnToggleVis });
            bottomPanel.Controls.Add(txtReply, 0, 0);
            bottomPanel.Controls.Add(bottomActions, 1, 0);

            Controls.Add(mainSplit);
            Controls.Add(bottomPanel);
            Controls.Add(ordersHeader);
        }

        private void LoadData()
        {
            dgvOrders.DataSource = _orderService.GetManageableOrders();
            LoadOrderItems();
            LoadReviews();
        }

        private void LoadOrderItems()
        {
            if (dgvOrders.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            dgvItems.DataSource = _orderService.GetOrderItems(orderId);
        }

        private void LoadReviews() => dgvReviews.DataSource = _reviewService.GetModerationReviews();

        private void UpdateOrderStatus()
        {
            if (dgvOrders.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderId"].Value);
            string newStatus = cmbStatus.SelectedItem?.ToString() ?? "Confirmed";
            _orderService.UpdateStatus(orderId, newStatus);
            MessageBox.Show($"Order #{orderId} updated to {newStatus}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
        }
    }
}
