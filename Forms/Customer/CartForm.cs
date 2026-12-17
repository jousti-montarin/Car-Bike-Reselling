using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class CartForm : Form
    {
        private readonly CartService _cartService = new();
        private DataGridView dgv = null!;
        private Label lblTotal = null!;

        public CartForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadCart();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "My Shopping Cart";
            Size = new Size(Theme.Scale(900, dpi), Theme.Scale(540, dpi));

            int titleHeight = TextRenderer.MeasureText("My Cart", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "My Cart",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            int btnHeight = Math.Max(Theme.Scale(38, dpi), TextRenderer.MeasureText("Proceed to Checkout", Theme.BoldFont).Height + Theme.Scale(14, dpi));
            var bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = btnHeight + Theme.Scale(20, dpi),
                Padding = Theme.ScalePadding(new Padding(14, 10, 14, 10), dpi),
                Tag = "white"
            };

            lblTotal = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Total: 0 BDT",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var actionBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Tag = "white"
            };

            var btnRemove = new Button { Text = "Remove Selected", Size = new Size(Theme.Scale(170, dpi), btnHeight), Margin = new Padding(0, 0, Theme.Scale(12, dpi), 0) };
            var btnCheckout = new Button { Name = "btnCheckout", Tag = "primary", Text = "Proceed to Checkout", Size = new Size(Theme.Scale(210, dpi), btnHeight), Margin = new Padding(0) };

            btnRemove.Click += (_, _) =>
            {
                if (dgv.CurrentRow == null) return;
                int cartItemId = Convert.ToInt32(dgv.CurrentRow.Cells["CartItemId"].Value);
                _cartService.RemoveItem(cartItemId);
                LoadCart();
            };

            btnCheckout.Click += (_, _) =>
            {
                if (dgv.Rows.Count == 0)
                {
                    MessageBox.Show("Your cart is empty.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var checkout = new CheckoutForm();
                checkout.ShowDialog(this);
                LoadCart();
            };

            actionBar.Controls.AddRange(new Control[] { btnRemove, btnCheckout });
            bottomBar.Controls.Add(lblTotal);
            bottomBar.Controls.Add(actionBar);

            var spacer = new Panel { Dock = DockStyle.Bottom, Height = Theme.Scale(10, dpi) };

            dgv = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(bottomBar);
            Controls.Add(lblTitle);
        }

        private void LoadCart()
        {
            DataTable dt = _cartService.GetMyCart();
            dgv.DataSource = dt;
            decimal total = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["Price"]));
            lblTotal.Text = $"Total ({dt.Rows.Count} item(s)): {total:N0} BDT";
        }
    }
}
