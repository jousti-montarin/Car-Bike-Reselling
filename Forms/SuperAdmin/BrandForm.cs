using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.SuperAdmin
{
    public class BrandForm : Form
    {
        private readonly BrandService _service = new();
        private DataGridView dgv = null!;
        private TextBox txtBrandName = null!;
        private ComboBox cmbType = null!;
        private int _selectedId = 0;

        public BrandForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadData();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Manage Vehicle Brands";
            Size = new Size(Theme.Scale(760, dpi), Theme.Scale(520, dpi));

            int titleHeight = TextRenderer.MeasureText("Vehicle Brands", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "Vehicle Brands",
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

            txtBrandName = new TextBox();
            cmbType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Car", "Bike" });
            cmbType.SelectedIndex = 0;

            formCard.Controls.Add(Theme.CreateFieldBlock("Brand Name", txtBrandName, 220));
            formCard.Controls.Add(Theme.CreateFieldBlock("Vehicle Type", cmbType, 140));

            int btnTop = TextRenderer.MeasureText("Ag", Theme.FieldLabelFont).Height + Theme.Scale(2, dpi);
            var btnSave = new Button
            {
                Name = "btnSave",
                Tag = "primary",
                Text = "Save Brand",
                Size = new Size(Theme.Scale(135, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(10, dpi), Theme.Scale(6, dpi))
            };
            var btnClear = new Button
            {
                Text = "New",
                Size = new Size(Theme.Scale(100, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, 0, Theme.Scale(6, dpi))
            };

            btnSave.Click += (_, _) =>
            {
                try
                {
                    _service.SaveBrand(_selectedId, txtBrandName.Text, cmbType.SelectedItem?.ToString() ?? "Car");
                    _selectedId = 0;
                    txtBrandName.Clear();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            btnClear.Click += (_, _) => { _selectedId = 0; txtBrandName.Clear(); };

            formCard.Controls.Add(btnSave);
            formCard.Controls.Add(btnClear);

            var spacer = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(12, dpi) };

            dgv = new DataGridView { Dock = DockStyle.Fill };
            dgv.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                _selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["BrandId"].Value);
                txtBrandName.Text = dgv.Rows[e.RowIndex].Cells["BrandName"].Value?.ToString() ?? "";
                cmbType.SelectedItem = dgv.Rows[e.RowIndex].Cells["VehicleType"].Value?.ToString();
            };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(formCard);
            Controls.Add(lblTitle);
        }

        private void LoadData() => dgv.DataSource = _service.GetAll();
    }
}
