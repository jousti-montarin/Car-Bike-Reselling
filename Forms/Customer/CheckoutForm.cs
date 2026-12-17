using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class CheckoutForm : Form
    {
        private readonly CartService _cartService = new();
        private readonly OrderService _orderService = new();
        private TextBox txtAddress = null!;
        private RadioButton rbCod = null!, rbBank = null!, rbCard = null!, rbBkash = null!, rbNagad = null!;

        public CheckoutForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Checkout";
            ClientSize = new Size(Theme.Scale(540, dpi), Theme.Scale(480, dpi));
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(58, dpi), Padding = Theme.ScalePadding(new Padding(22, 12, 22, 12), dpi), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = "Checkout & Payment",
                Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var accentStripe = new Panel { Dock = DockStyle.Top, Height = Math.Max(3, Theme.Scale(3, dpi)), Tag = "accent" };

            DataTable dt = _cartService.GetMyCart();
            decimal total = dt.AsEnumerable().Sum(r => Convert.ToDecimal(r["Price"]));

            var body = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = Theme.ScalePadding(new Padding(22, 18, 22, 14), dpi)
            };

            var summaryCard = new Panel
            {
                Size = new Size(Theme.Scale(482, dpi), Theme.Scale(46, dpi)),
                Padding = Theme.ScalePadding(new Padding(12, 10, 12, 10), dpi),
                Margin = new Padding(0, 0, 0, Theme.Scale(16, dpi)),
                Tag = "white"
            };
            summaryCard.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Items in Cart: {dt.Rows.Count}   |   Total Payable: {total:N0} BDT",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var lblAddr = new Label { Text = "Delivery / Shipping Address", AutoSize = true, Font = Theme.FieldLabelFont, Margin = new Padding(0, 0, 0, Theme.Scale(6, dpi)) };
            txtAddress = new TextBox { Size = new Size(Theme.Scale(482, dpi), Theme.Scale(72, dpi)), Multiline = true, Margin = new Padding(0, 0, 0, Theme.Scale(16, dpi)) };

            var lblPay = new Label { Text = "Payment Method", AutoSize = true, Font = Theme.FieldLabelFont, Margin = new Padding(0, 0, 0, Theme.Scale(8, dpi)) };

            var payCard = new Panel { Size = new Size(Theme.Scale(482, dpi), Theme.Scale(112, dpi)), Padding = Theme.ScalePadding(new Padding(14, 10, 14, 10), dpi), Tag = "white" };
            var payGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Tag = "white" };
            payGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            payGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            rbCod = new RadioButton { Text = "Cash on Delivery (COD)", AutoSize = true, Checked = true };
            rbBank = new RadioButton { Text = "Bank Transfer", AutoSize = true };
            rbCard = new RadioButton { Text = "Card (Simulated)", AutoSize = true };
            rbBkash = new RadioButton { Text = "bKash (Simulated)", AutoSize = true };
            rbNagad = new RadioButton { Text = "Nagad (Simulated)", AutoSize = true };

            payGrid.Controls.Add(rbCod, 0, 0);
            payGrid.Controls.Add(rbBank, 1, 0);
            payGrid.Controls.Add(rbCard, 0, 1);
            payGrid.Controls.Add(rbBkash, 1, 1);
            payGrid.Controls.Add(rbNagad, 0, 2);
            payCard.Controls.Add(payGrid);

            body.Controls.AddRange(new Control[] { summaryCard, lblAddr, txtAddress, lblPay, payCard });

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = Theme.Scale(68, dpi), Padding = Theme.ScalePadding(new Padding(22, 14, 22, 14), dpi), Tag = "white" };
            var btnPlace = new Button { Name = "btnPlace", Tag = "primary", Text = "Place Order", Dock = DockStyle.Left, Width = Theme.Scale(175, dpi) };
            var btnCancel = new Button { Text = "Cancel", Dock = DockStyle.Right, Width = Theme.Scale(125, dpi) };

            btnPlace.Click += (_, _) => PlaceOrder(total);
            btnCancel.Click += (_, _) => Close();
            bottomBar.Controls.Add(btnPlace);
            bottomBar.Controls.Add(btnCancel);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
        }

        private void PlaceOrder(decimal total)
        {
            string method = rbBank.Checked ? "BankTransfer"
                : rbCard.Checked ? "Card"
                : rbBkash.Checked ? "bKash"
                : rbNagad.Checked ? "Nagad"
                : "COD";

            try
            {
                List<int> orderIds = _orderService.CheckoutAllCartFranchises(txtAddress.Text, method);
                string invoice = $"Order(s) Confirmed: #{string.Join(", #", orderIds)}\n" +
                                 $"Customer: {Session.CurrentUser?.FullName}\n" +
                                 $"Payment Method: {method}\n" +
                                 $"Total Amount: {total:N0} BDT\n" +
                                 $"Shipping Address: {txtAddress.Text.Trim()}";

                MessageBox.Show(invoice, "Order Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Checkout Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
