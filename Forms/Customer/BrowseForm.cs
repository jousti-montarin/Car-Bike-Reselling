using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class BrowseForm : Form
    {
        private readonly VehicleService _vehicleService = new();
        private readonly BrandService _brandService = new();
        private readonly CartService _cartService = new();

        private ComboBox cmbType = null!, cmbBrand = null!, cmbFuel = null!, cmbTrans = null!, cmbCond = null!, cmbSort = null!;
        private TextBox txtKeyword = null!, txtCity = null!;
        private NumericUpDown numMinPrice = null!, numMaxPrice = null!, numMinYear = null!, numMinRating = null!;
        private Label lblCount = null!;
        private DataGridView dgv = null!;

        public BrowseForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadBrands();
            ApplyFilters();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Browse Vehicles";
            Size = new Size(Theme.Scale(1020, dpi), Theme.Scale(640, dpi));

            int titleHeight = TextRenderer.MeasureText("Browse Available Cars & Bikes", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "Browse Available Cars & Bikes",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var filterCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = Theme.ScalePadding(new Padding(12, 10, 12, 8), dpi),
                Tag = "white"
            };

            cmbType = CreateCombo(new[] { "All", "Car", "Bike" });
            cmbType.SelectedIndexChanged += (_, _) => LoadBrands();
            cmbBrand = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            txtKeyword = new TextBox();
            txtCity = new TextBox();
            cmbFuel = CreateCombo(new[] { "All", "Petrol", "Octane", "Diesel", "Hybrid", "Electric", "CNG" });
            cmbTrans = CreateCombo(new[] { "All", "Automatic", "Manual", "CVT", "Semi-Automatic" });
            cmbCond = CreateCombo(new[] { "All", "New", "Like New", "Good", "Used", "Fair" });
            cmbSort = CreateCombo(new[]
            {
                "Newest", "Price: Low to High", "Price: High to Low", "Year: Newest", "Mileage: Lowest", "Rating: Highest"
            });

            numMinPrice = new NumericUpDown { Minimum = 0, Maximum = 100000000, Value = 0 };
            numMaxPrice = new NumericUpDown { Minimum = 0, Maximum = 100000000, Value = 0 };
            numMinYear = new NumericUpDown { Minimum = 0, Maximum = 2100, Value = 0 };
            numMinRating = new NumericUpDown { Minimum = 0, Maximum = 5, Value = 0 };

            filterCard.Controls.Add(Theme.CreateFieldBlock("Type", cmbType, 85));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Brand", cmbBrand, 120));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Keyword", txtKeyword, 125));
            filterCard.Controls.Add(Theme.CreateFieldBlock("City", txtCity, 100));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Fuel", cmbFuel, 95));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Transmission", cmbTrans, 120));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Condition", cmbCond, 95));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Sort By", cmbSort, 155));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Price", numMinPrice, 110));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Max Price", numMaxPrice, 110));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Year", numMinYear, 85));
            filterCard.Controls.Add(Theme.CreateFieldBlock("Min Rating (0-5)", numMinRating, 115));

            int btnTop = TextRenderer.MeasureText("Ag", Theme.FieldLabelFont).Height + Theme.Scale(2, dpi);
            var btnSearch = new Button { Name = "btnSearch", Tag = "primary", Text = "Apply Filters", Size = new Size(Theme.Scale(135, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, btnTop, Theme.Scale(8, dpi), Theme.Scale(6, dpi)) };
            var btnReset = new Button { Text = "Reset", Size = new Size(Theme.Scale(90, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, btnTop, Theme.Scale(8, dpi), Theme.Scale(6, dpi)) };
            var btnDetails = new Button { Text = "View Details", Size = new Size(Theme.Scale(130, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, btnTop, Theme.Scale(8, dpi), Theme.Scale(6, dpi)) };
            var btnAddCart = new Button { Name = "btnAddCart", Tag = "primary", Text = "Add to Cart", Size = new Size(Theme.Scale(135, dpi), Theme.Scale(38, dpi)), Margin = new Padding(0, btnTop, 0, Theme.Scale(6, dpi)) };

            if (Session.CurrentUser?.Role != "Customer")
                btnAddCart.Visible = false;

            btnSearch.Click += (_, _) => ApplyFilters();
            btnReset.Click += (_, _) => ResetFilters();
            btnDetails.Click += (_, _) => ViewSelectedDetails();
            btnAddCart.Click += (_, _) => AddSelectedToCart();

            filterCard.Controls.AddRange(new Control[] { btnSearch, btnReset, btnDetails, btnAddCart });

            int countHeight = TextRenderer.MeasureText("0 vehicle(s) found", Theme.BoldFont).Height;
            lblCount = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(32, dpi), countHeight + Theme.Scale(12, dpi)),
                Text = "0 vehicles found",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgv = new DataGridView { Dock = DockStyle.Fill };
            dgv.CellDoubleClick += (_, _) => ViewSelectedDetails();

            Controls.Add(dgv);
            Controls.Add(lblCount);
            Controls.Add(filterCard);
            Controls.Add(lblTitle);
        }

        private static ComboBox CreateCombo(string[] items)
        {
            var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            return cb;
        }

        private void LoadBrands()
        {
            string? type = cmbType.SelectedItem?.ToString();
            if (type == "All") type = null;
            DataTable dt = _brandService.GetAll(type);
            DataTable withAll = dt.Clone();
            withAll.Rows.Add(0, "All", "");
            foreach (DataRow r in dt.Rows)
                withAll.ImportRow(r);

            cmbBrand.DataSource = withAll;
            cmbBrand.DisplayMember = "BrandName";
            cmbBrand.ValueMember = "BrandId";
        }

        private void ApplyFilters()
        {
            string? type = cmbType.SelectedItem?.ToString() == "All" ? null : cmbType.SelectedItem?.ToString();
            int? brandId = cmbBrand.SelectedValue != null && Convert.ToInt32(cmbBrand.SelectedValue) > 0
                ? Convert.ToInt32(cmbBrand.SelectedValue)
                : null;
            decimal? minPrice = numMinPrice.Value > 0 ? numMinPrice.Value : null;
            decimal? maxPrice = numMaxPrice.Value > 0 ? numMaxPrice.Value : null;
            int? minYear = numMinYear.Value > 0 ? (int)numMinYear.Value : null;
            string? fuel = cmbFuel.SelectedItem?.ToString() == "All" ? null : cmbFuel.SelectedItem?.ToString();
            string? trans = cmbTrans.SelectedItem?.ToString() == "All" ? null : cmbTrans.SelectedItem?.ToString();
            string? cond = cmbCond.SelectedItem?.ToString() == "All" ? null : cmbCond.SelectedItem?.ToString();
            string? city = string.IsNullOrWhiteSpace(txtCity.Text) ? null : txtCity.Text.Trim();
            decimal? minRating = numMinRating.Value > 0 ? numMinRating.Value : null;
            string sort = cmbSort.SelectedItem?.ToString() ?? "Newest";

            DataTable result = _vehicleService.SearchAvailable(
                type, brandId, minPrice, maxPrice, minYear, fuel, trans, cond, city, minRating, txtKeyword.Text, sort);

            dgv.DataSource = result;
            lblCount.Text = $"{result.Rows.Count} vehicle(s) found";
        }

        private void ResetFilters()
        {
            cmbType.SelectedIndex = 0;
            LoadBrands();
            txtKeyword.Clear();
            txtCity.Clear();
            cmbFuel.SelectedIndex = 0;
            cmbTrans.SelectedIndex = 0;
            cmbCond.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            numMinPrice.Value = 0;
            numMaxPrice.Value = 0;
            numMinYear.Value = 0;
            numMinRating.Value = 0;
            ApplyFilters();
        }

        private void ViewSelectedDetails()
        {
            if (dgv.CurrentRow == null) return;
            int vehicleId = Convert.ToInt32(dgv.CurrentRow.Cells["VehicleId"].Value);
            using var details = new VehicleDetailForm(vehicleId);
            details.ShowDialog(this);
            ApplyFilters();
        }

        private void AddSelectedToCart()
        {
            if (dgv.CurrentRow == null) return;
            int vehicleId = Convert.ToInt32(dgv.CurrentRow.Cells["VehicleId"].Value);
            bool ok = _cartService.AddToCart(vehicleId, out string msg);
            MessageBox.Show(msg, ok ? "Cart" : "Notice", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
