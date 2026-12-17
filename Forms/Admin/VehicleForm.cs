using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;
using Car___Bike_Reselling.Models;

namespace Car___Bike_Reselling.Forms.Admin
{
    public class VehicleForm : Form
    {
        private readonly VehicleService _vehicleService = new();
        private readonly BrandService _brandService = new();
        private DataGridView dgv = null!;
        private ComboBox cmbType = null!, cmbBrand = null!, cmbFuel = null!, cmbTrans = null!, cmbCond = null!, cmbStatus = null!;
        private TextBox txtModel = null!, txtColor = null!, txtRegNo = null!, txtDesc = null!, txtImageUrl = null!;
        private NumericUpDown numYear = null!, numPrice = null!, numMileage = null!;
        private int _selectedId = 0;

        public VehicleForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadBrands();
            LoadVehicles();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Manage Franchise Vehicles";
            Size = new Size(Theme.Scale(1020, dpi), Theme.Scale(640, dpi));

            int titleHeight = TextRenderer.MeasureText("Vehicle Inventory (Own Franchise)", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "Vehicle Inventory (Own Franchise)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var formCard = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = Theme.ScalePadding(new Padding(12, 10, 12, 8), dpi),
                Tag = "white"
            };

            cmbType = CreateCombo(new[] { "Car", "Bike" });
            cmbType.SelectedIndexChanged += (_, _) => LoadBrands();
            cmbBrand = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            txtModel = new TextBox();
            numYear = new NumericUpDown { Minimum = 1990, Maximum = 2100, Value = 2020 };
            numPrice = new NumericUpDown { Minimum = 1000, Maximum = 100000000, Value = 500000 };
            numMileage = new NumericUpDown { Minimum = 0, Maximum = 1000000, Value = 15000 };
            cmbFuel = CreateCombo(new[] { "Petrol", "Octane", "Diesel", "Hybrid", "Electric", "CNG" });
            cmbTrans = CreateCombo(new[] { "Automatic", "Manual", "CVT", "Semi-Automatic" });
            txtColor = new TextBox();
            cmbCond = CreateCombo(new[] { "Like New", "Good", "Used", "New", "Fair" });
            txtRegNo = new TextBox();
            cmbStatus = CreateCombo(new[] { "Available", "Reserved", "Sold" });
            txtImageUrl = new TextBox();
            txtDesc = new TextBox();

            formCard.Controls.Add(Theme.CreateFieldBlock("Type", cmbType, 95));
            formCard.Controls.Add(Theme.CreateFieldBlock("Brand", cmbBrand, 130));
            formCard.Controls.Add(Theme.CreateFieldBlock("Model", txtModel, 145));
            formCard.Controls.Add(Theme.CreateFieldBlock("Year", numYear, 85));
            formCard.Controls.Add(Theme.CreateFieldBlock("Price (BDT)", numPrice, 125));
            formCard.Controls.Add(Theme.CreateFieldBlock("Mileage (km)", numMileage, 110));
            formCard.Controls.Add(Theme.CreateFieldBlock("Fuel", cmbFuel, 105));
            formCard.Controls.Add(Theme.CreateFieldBlock("Transmission", cmbTrans, 125));
            formCard.Controls.Add(Theme.CreateFieldBlock("Color", txtColor, 105));
            formCard.Controls.Add(Theme.CreateFieldBlock("Condition", cmbCond, 110));
            formCard.Controls.Add(Theme.CreateFieldBlock("Registration No", txtRegNo, 170));
            formCard.Controls.Add(Theme.CreateFieldBlock("Status", cmbStatus, 110));
            formCard.Controls.Add(Theme.CreateFieldBlock("Image Path", txtImageUrl, 200));

            int btnTop = TextRenderer.MeasureText("Ag", Theme.FieldLabelFont).Height + Theme.Scale(2, dpi);
            var btnBrowse = new Button
            {
                Text = "Browse...",
                Size = new Size(Theme.Scale(105, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(12, dpi), Theme.Scale(6, dpi))
            };
            btnBrowse.Click += (_, _) =>
            {
                using var ofd = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" };
                if (ofd.ShowDialog() == DialogResult.OK)
                    txtImageUrl.Text = ofd.FileName;
            };
            formCard.Controls.Add(btnBrowse);

            formCard.Controls.Add(Theme.CreateFieldBlock("Description", txtDesc, 410));

            var btnSave = new Button
            {
                Name = "btnSave",
                Tag = "primary",
                Text = "Save Vehicle",
                Size = new Size(Theme.Scale(140, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(10, dpi), Theme.Scale(6, dpi))
            };
            var btnDelete = new Button
            {
                Text = "Delete (Soft)",
                Size = new Size(Theme.Scale(140, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(10, dpi), Theme.Scale(6, dpi))
            };
            var btnClear = new Button
            {
                Text = "New / Clear",
                Size = new Size(Theme.Scale(125, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, 0, Theme.Scale(6, dpi))
            };

            btnSave.Click += (_, _) => Save();
            btnDelete.Click += (_, _) => SoftDelete();
            btnClear.Click += (_, _) => ClearForm();
            formCard.Controls.Add(btnSave);
            formCard.Controls.Add(btnDelete);
            formCard.Controls.Add(btnClear);

            var spacer = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(12, dpi) };

            dgv = new DataGridView { Dock = DockStyle.Fill };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgv.Rows[e.RowIndex];
                _selectedId = Convert.ToInt32(r.Cells["VehicleId"].Value);
                cmbType.SelectedItem = r.Cells["VehicleType"].Value?.ToString();
                LoadBrands();
                cmbBrand.SelectedValue = Convert.ToInt32(r.Cells["BrandId"].Value);
                txtModel.Text = r.Cells["Model"].Value?.ToString() ?? "";
                numYear.Value = Convert.ToDecimal(r.Cells["ManufactureYear"].Value);
                numPrice.Value = Convert.ToDecimal(r.Cells["Price"].Value);
                numMileage.Value = Convert.ToDecimal(r.Cells["Mileage"].Value);
                cmbFuel.SelectedItem = r.Cells["FuelType"].Value?.ToString();
                cmbTrans.SelectedItem = r.Cells["Transmission"].Value?.ToString();
                txtColor.Text = r.Cells["Color"].Value?.ToString() ?? "";
                cmbCond.SelectedItem = r.Cells["Condition"].Value?.ToString();
                txtRegNo.Text = r.Cells["RegistrationNo"].Value?.ToString() ?? "";
                cmbStatus.SelectedItem = r.Cells["Status"].Value?.ToString();
                txtImageUrl.Text = r.Cells["ImageUrl"].Value?.ToString() ?? "";
                txtDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
            };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(formCard);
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
            string type = cmbType.SelectedItem?.ToString() ?? "Car";
            cmbBrand.DataSource = _brandService.GetAll(type);
            cmbBrand.DisplayMember = "BrandName";
            cmbBrand.ValueMember = "BrandId";
        }

        private void LoadVehicles() => dgv.DataSource = _vehicleService.GetManageableVehicles();

        private void Save()
        {
            try
            {
                if (cmbBrand.SelectedValue == null)
                {
                    MessageBox.Show("Please select a brand.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _vehicleService.SaveVehicle(new Vehicle
                {
                    VehicleId = _selectedId,
                    BrandId = Convert.ToInt32(cmbBrand.SelectedValue),
                    VehicleType = cmbType.SelectedItem?.ToString() ?? "Car",
                    Model = txtModel.Text,
                    ManufactureYear = (int)numYear.Value,
                    Price = numPrice.Value,
                    Mileage = (int)numMileage.Value,
                    FuelType = cmbFuel.SelectedItem?.ToString() ?? "Petrol",
                    Transmission = cmbTrans.SelectedItem?.ToString() ?? "Manual",
                    Color = txtColor.Text,
                    Condition = cmbCond.SelectedItem?.ToString() ?? "Good",
                    RegistrationNo = txtRegNo.Text,
                    Status = cmbStatus.SelectedItem?.ToString() ?? "Available",
                    ImageUrl = string.IsNullOrWhiteSpace(txtImageUrl.Text) ? null : txtImageUrl.Text.Trim(),
                    Description = string.IsNullOrWhiteSpace(txtDesc.Text) ? null : txtDesc.Text.Trim()
                });

                MessageBox.Show("Vehicle saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadVehicles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SoftDelete()
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show("Soft-delete selected vehicle?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _vehicleService.DeleteVehicle(_selectedId);
                ClearForm();
                LoadVehicles();
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtModel.Clear();
            txtColor.Clear();
            txtRegNo.Clear();
            txtDesc.Clear();
            txtImageUrl.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
