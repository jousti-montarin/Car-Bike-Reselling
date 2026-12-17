namespace Car___Bike_Reselling.Forms.Common
{
    partial class DatabaseTestForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            panelAccent = new Panel();
            panelBody = new FlowLayoutPanel();
            lblTarget = new Label();
            lblStatus = new Label();
            txtDetails = new TextBox();
            panelFooter = new Panel();
            btnTestConnection = new Button();
            btnClose = new Button();
            panelHeader.SuspendLayout();
            panelBody.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(22, 12, 22, 12);
            panelHeader.Size = new Size(540, 58);
            panelHeader.TabIndex = 0;
            panelHeader.Tag = "header";
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(22, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(496, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SQL Server Connection Test";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelAccent
            // 
            panelAccent.Dock = DockStyle.Top;
            panelAccent.Location = new Point(0, 58);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(540, 3);
            panelAccent.TabIndex = 1;
            panelAccent.Tag = "accent";
            // 
            // panelBody
            // 
            panelBody.AutoScroll = true;
            panelBody.Controls.Add(lblTarget);
            panelBody.Controls.Add(lblStatus);
            panelBody.Controls.Add(txtDetails);
            panelBody.Dock = DockStyle.Fill;
            panelBody.FlowDirection = FlowDirection.TopDown;
            panelBody.Location = new Point(0, 61);
            panelBody.Name = "panelBody";
            panelBody.Padding = new Padding(22, 18, 22, 14);
            panelBody.Size = new Size(540, 251);
            panelBody.TabIndex = 2;
            panelBody.WrapContents = false;
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = false;
            lblTarget.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblTarget.Location = new Point(22, 18);
            lblTarget.Margin = new Padding(0, 0, 0, 12);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(492, 42);
            lblTarget.TabIndex = 0;
            lblTarget.Text = "Server: (loading...)";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblStatus.Location = new Point(22, 72);
            lblStatus.Margin = new Padding(0, 0, 0, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(140, 19);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status: Not tested";
            // 
            // txtDetails
            // 
            txtDetails.Location = new Point(22, 101);
            txtDetails.Margin = new Padding(0);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Vertical;
            txtDetails.Size = new Size(492, 118);
            txtDetails.TabIndex = 2;
            // 
            // panelFooter
            // 
            panelFooter.Controls.Add(btnTestConnection);
            panelFooter.Controls.Add(btnClose);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 312);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(22, 14, 22, 14);
            panelFooter.Size = new Size(540, 68);
            panelFooter.TabIndex = 3;
            panelFooter.Tag = "white";
            // 
            // btnTestConnection
            // 
            btnTestConnection.Dock = DockStyle.Left;
            btnTestConnection.Location = new Point(22, 14);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(195, 40);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Tag = "primary";
            btnTestConnection.Text = "Test Connection";
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Right;
            btnClose.Location = new Point(398, 14);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.Click += btnClose_Click;
            // 
            // DatabaseTestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 380);
            Controls.Add(panelBody);
            Controls.Add(panelFooter);
            Controls.Add(panelAccent);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DatabaseTestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Database Connection Test";
            panelHeader.ResumeLayout(false);
            panelBody.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelAccent;
        private FlowLayoutPanel panelBody;
        private Label lblTarget;
        private Label lblStatus;
        private TextBox txtDetails;
        private Panel panelFooter;
        private Button btnTestConnection;
        private Button btnClose;
    }
}
