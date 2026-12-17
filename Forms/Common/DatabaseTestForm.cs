using Car___Bike_Reselling.DAL;
using Car___Bike_Reselling.Helpers;

namespace Car___Bike_Reselling.Forms.Common
{
    public partial class DatabaseTestForm : Form
    {
        public DatabaseTestForm()
        {
            InitializeComponent();
            Theme.ApplyTheme(this);
            lblTarget.Text = DbHelper.GetConnectionTargetSummary();
        }

        private void btnTestConnection_Click(object? sender, EventArgs e)
        {
            btnTestConnection.Enabled = false;
            lblStatus.ForeColor = Theme.TextDark;
            lblStatus.Text = "Status: Testing connection...";
            txtDetails.Text = string.Empty;
            Application.DoEvents();

            try
            {
                bool success = DbHelper.TestConnection(out string dbName, out string message);

                if (success)
                {
                    lblStatus.ForeColor = Theme.Primary;
                    lblStatus.Text = $"Status: CONNECTED ({dbName})";
                    txtDetails.Text = message;
                    MessageBox.Show(
                        message,
                        "Database Connection Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.ForeColor = Theme.Error;
                    lblStatus.Text = "Status: CONNECTION FAILED";
                    txtDetails.Text = message;
                    MessageBox.Show(
                        message,
                        "Database Connection Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            finally
            {
                lblTarget.Text = DbHelper.GetConnectionTargetSummary();
                btnTestConnection.Enabled = true;
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
