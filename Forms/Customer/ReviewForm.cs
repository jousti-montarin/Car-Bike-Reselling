using System.Data;
using Car___Bike_Reselling.BLL.Services;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Customer
{
    public class ReviewForm : Form
    {
        private readonly ReviewService _service = new();
        private readonly int _vehicleId;
        private readonly string _vehicleName;
        private NumericUpDown numRating = null!;
        private TextBox txtComment = null!;
        private int? _existingReviewId;

        public ReviewForm(int vehicleId, string vehicleName)
        {
            _vehicleId = vehicleId;
            _vehicleName = vehicleName;
            BuildUi();
            Theme.ApplyTheme(this);
            LoadExisting();
        }

        private void BuildUi()
        {
            float dpi = Theme.GetDpiScale(this);
            Text = "Vehicle Review";
            ClientSize = new Size(Theme.Scale(520, dpi), Theme.Scale(400, dpi));
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = Theme.Scale(58, dpi), Padding = Theme.ScalePadding(new Padding(22, 12, 22, 12), dpi), Tag = "header" };
            header.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = $"Review: {_vehicleName}",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            });

            var accentStripe = new Panel { Dock = DockStyle.Top, Height = Math.Max(3, Theme.Scale(3, dpi)), Tag = "accent" };

            var body = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = Theme.ScalePadding(new Padding(22, 18, 22, 14), dpi)
            };

            numRating = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 5 };
            body.Controls.Add(Theme.CreateFieldBlock("Rating (1 to 5 Stars)", numRating, 180, "bg"));

            var lblComm = new Label { Text = "Comment (optional, max 500 chars)", AutoSize = true, Font = Theme.FieldLabelFont, Margin = new Padding(0, Theme.Scale(6, dpi), 0, Theme.Scale(6, dpi)) };
            txtComment = new TextBox { Size = new Size(Theme.Scale(462, dpi), Theme.Scale(110, dpi)), Multiline = true, MaxLength = 500 };
            body.Controls.Add(lblComm);
            body.Controls.Add(txtComment);

            var bottomBar = new Panel { Dock = DockStyle.Bottom, Height = Theme.Scale(68, dpi), Padding = Theme.ScalePadding(new Padding(22, 14, 22, 14), dpi), Tag = "white" };
            var actionBar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Tag = "white"
            };

            var btnSubmit = new Button { Name = "btnSubmit", Tag = "primary", Text = "Submit Review", Size = new Size(Theme.Scale(160, dpi), Theme.Scale(40, dpi)), Margin = new Padding(0, 0, Theme.Scale(12, dpi), 0) };
            var btnDelete = new Button { Text = "Delete Review", Size = new Size(Theme.Scale(155, dpi), Theme.Scale(40, dpi)), Margin = new Padding(0, 0, Theme.Scale(12, dpi), 0) };
            var btnClose = new Button { Text = "Close", Size = new Size(Theme.Scale(115, dpi), Theme.Scale(40, dpi)), Margin = new Padding(0) };

            btnSubmit.Click += (_, _) =>
            {
                try
                {
                    _service.SaveReview(_vehicleId, (byte)numRating.Value, txtComment.Text);
                    MessageBox.Show("Review saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnDelete.Click += (_, _) =>
            {
                if (!_existingReviewId.HasValue) return;
                _service.DeleteMyReview(_existingReviewId.Value);
                MessageBox.Show("Review deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            };

            btnClose.Click += (_, _) => Close();

            actionBar.Controls.AddRange(new Control[] { btnSubmit, btnDelete, btnClose });
            bottomBar.Controls.Add(actionBar);

            Controls.Add(body);
            Controls.Add(bottomBar);
            Controls.Add(accentStripe);
            Controls.Add(header);
        }

        private void LoadExisting()
        {
            DataRow? r = _service.GetMyReview(_vehicleId);
            if (r == null) return;
            _existingReviewId = Convert.ToInt32(r["ReviewId"]);
            numRating.Value = Convert.ToByte(r["Rating"]);
            txtComment.Text = r["Comment"] == DBNull.Value ? "" : r["Comment"].ToString();
        }
    }
}
