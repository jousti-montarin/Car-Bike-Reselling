using System.Data;
using System.Text;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Reports
{
    public class ReportViewerForm : Form
    {
        private readonly ReportService _service = new();
        private ComboBox cmbReport = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private DataGridView dgv = null!;

        public ReportViewerForm()
        {
            BuildUi();
            Theme.ApplyTheme(this);
            LoadReport();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Reports & CSV Export";
            Size = new Size(Theme.Scale(980, dpi), Theme.Scale(600, dpi));

            int titleHeight = TextRenderer.MeasureText("System Reports", new Font("Segoe UI", 14F, FontStyle.Bold)).Height;
            var lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = Math.Max(Theme.Scale(42, dpi), titleHeight + Theme.Scale(12, dpi)),
                Text = "System Reports",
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

            cmbReport = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReport.Items.AddRange(new object[]
            {
                "Sales Report",
                "Inventory Report",
                "Order Report",
                "Customer Report",
                "Review Report"
            });
            if (Session.CurrentUser?.Role == "SuperAdmin")
                cmbReport.Items.Add("Franchise Performance Report");
            cmbReport.SelectedIndex = 0;

            dtpFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-6) };
            dtpTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(1) };

            filterCard.Controls.Add(Theme.CreateFieldBlock("Report Type", cmbReport, 240));
            filterCard.Controls.Add(Theme.CreateFieldBlock("From Date", dtpFrom, 150));
            filterCard.Controls.Add(Theme.CreateFieldBlock("To Date", dtpTo, 150));

            int btnTop = TextRenderer.MeasureText("Ag", Theme.FieldLabelFont).Height + Theme.Scale(2, dpi);
            var btnGenerate = new Button
            {
                Name = "btnGenerate",
                Tag = "primary",
                Text = "Generate",
                Size = new Size(Theme.Scale(130, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, Theme.Scale(10, dpi), Theme.Scale(6, dpi))
            };
            var btnExport = new Button
            {
                Text = "Export CSV",
                Size = new Size(Theme.Scale(140, dpi), Theme.Scale(38, dpi)),
                Margin = new Padding(0, btnTop, 0, Theme.Scale(6, dpi))
            };

            btnGenerate.Click += (_, _) => LoadReport();
            btnExport.Click += (_, _) => ExportCsv();
            filterCard.Controls.Add(btnGenerate);
            filterCard.Controls.Add(btnExport);

            var spacer = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(12, dpi) };

            dgv = new DataGridView { Dock = DockStyle.Fill };

            Controls.Add(dgv);
            Controls.Add(spacer);
            Controls.Add(filterCard);
            Controls.Add(lblTitle);
        }

        private void LoadReport()
        {
            try
            {
                string reportType = cmbReport.SelectedItem?.ToString() ?? "Sales Report";
                dgv.DataSource = _service.GetReport(reportType, dtpFrom.Value.Date, dtpTo.Value.Date.AddDays(1).AddSeconds(-1));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExportCsv()
        {
            if (dgv.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"{cmbReport.SelectedItem}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName))));
            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray.Select(v => EscapeCsv(v?.ToString() ?? ""))));
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
