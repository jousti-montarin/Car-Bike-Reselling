namespace Car___Bike_Reselling
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelLeft = new Panel();
            leftStack = new FlowLayoutPanel();
            panelAccent = new Panel();
            lblBrand = new Label();
            lblTagline = new Label();
            panelRight = new Panel();
            rightStack = new FlowLayoutPanel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            panelEmailLine = new Panel();
            lblPassword = new Label();
            txtPassword = new TextBox();
            panelPasswordLine = new Panel();
            btnLogin = new Button();
            btnClear = new Button();
            linksPanel = new Panel();
            lnkRegister = new LinkLabel();
            lnkTestDb = new LinkLabel();
            panelLeft.SuspendLayout();
            leftStack.SuspendLayout();
            panelRight.SuspendLayout();
            rightStack.SuspendLayout();
            linksPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.Controls.Add(leftStack);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(6, 6, 6, 6);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(71, 352, 59, 85);
            panelLeft.Size = new Size(631, 1195);
            panelLeft.TabIndex = 0;
            panelLeft.Tag = "primary";
            // 
            // leftStack
            // 
            leftStack.Controls.Add(panelAccent);
            leftStack.Controls.Add(lblBrand);
            leftStack.Controls.Add(lblTagline);
            leftStack.Dock = DockStyle.Fill;
            leftStack.FlowDirection = FlowDirection.TopDown;
            leftStack.Location = new Point(71, 352);
            leftStack.Margin = new Padding(6, 6, 6, 6);
            leftStack.Name = "leftStack";
            leftStack.Size = new Size(501, 758);
            leftStack.TabIndex = 0;
            leftStack.Tag = "primary";
            leftStack.WrapContents = false;
            // 
            // panelAccent
            // 
            panelAccent.Location = new Point(0, 0);
            panelAccent.Margin = new Padding(0, 0, 0, 38);
            panelAccent.Name = "panelAccent";
            panelAccent.Size = new Size(104, 9);
            panelAccent.TabIndex = 0;
            panelAccent.Tag = "accent";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBrand.Location = new Point(0, 47);
            lblBrand.Margin = new Padding(0, 0, 0, 26);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(355, 172);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "Car & Bike\r\nReselling";
            lblBrand.UseMnemonic = false;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 10.5F);
            lblTagline.Location = new Point(0, 245);
            lblTagline.Margin = new Padding(0);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(402, 76);
            lblTagline.TabIndex = 2;
            lblTagline.Text = "Franchise Management System\r\nBuy & sell vehicles safely.";
            lblTagline.UseMnemonic = false;
            // 
            // panelRight
            // 
            panelRight.Controls.Add(rightStack);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(631, 0);
            panelRight.Margin = new Padding(6, 6, 6, 6);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(108, 90, 108, 64);
            panelRight.Size = new Size(1078, 1195);
            panelRight.TabIndex = 1;
            panelRight.Tag = "white";
            // 
            // rightStack
            // 
            rightStack.Controls.Add(lblTitle);
            rightStack.Controls.Add(lblSubtitle);
            rightStack.Controls.Add(lblEmail);
            rightStack.Controls.Add(txtEmail);
            rightStack.Controls.Add(panelEmailLine);
            rightStack.Controls.Add(lblPassword);
            rightStack.Controls.Add(txtPassword);
            rightStack.Controls.Add(panelPasswordLine);
            rightStack.Controls.Add(btnLogin);
            rightStack.Controls.Add(btnClear);
            rightStack.Controls.Add(linksPanel);
            rightStack.Dock = DockStyle.Fill;
            rightStack.FlowDirection = FlowDirection.TopDown;
            rightStack.Location = new Point(108, 90);
            rightStack.Margin = new Padding(6, 6, 6, 6);
            rightStack.Name = "rightStack";
            rightStack.Size = new Size(862, 1041);
            rightStack.TabIndex = 0;
            rightStack.Tag = "white";
            rightStack.WrapContents = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0, 0, 0, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(436, 78);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Welcome Back";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.Location = new Point(0, 87);
            lblSubtitle.Margin = new Padding(0, 0, 0, 64);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(494, 37);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Please login to continue to your account";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEmail.Location = new Point(0, 188);
            lblEmail.Margin = new Padding(0, 0, 0, 13);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(93, 36);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "EMAIL";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11.5F);
            txtEmail.Location = new Point(0, 237);
            txtEmail.Margin = new Padding(0, 0, 0, 9);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(814, 48);
            txtEmail.TabIndex = 3;
            txtEmail.Tag = "underline";
            // 
            // panelEmailLine
            // 
            panelEmailLine.Location = new Point(0, 294);
            panelEmailLine.Margin = new Padding(0, 0, 0, 47);
            panelEmailLine.Name = "panelEmailLine";
            panelEmailLine.Size = new Size(817, 4);
            panelEmailLine.TabIndex = 4;
            panelEmailLine.Tag = "divider-accent";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPassword.Location = new Point(0, 345);
            lblPassword.Margin = new Padding(0, 0, 0, 13);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(159, 36);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "PASSWORD";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 11.5F);
            txtPassword.Location = new Point(0, 394);
            txtPassword.Margin = new Padding(0, 0, 0, 9);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(814, 48);
            txtPassword.TabIndex = 6;
            txtPassword.Tag = "underline";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // panelPasswordLine
            // 
            panelPasswordLine.Location = new Point(0, 451);
            panelPasswordLine.Margin = new Padding(0, 0, 0, 60);
            panelPasswordLine.Name = "panelPasswordLine";
            panelPasswordLine.Size = new Size(817, 4);
            panelPasswordLine.TabIndex = 7;
            panelPasswordLine.Tag = "divider-accent";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(0, 515);
            btnLogin.Margin = new Padding(0, 0, 0, 26);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(817, 98);
            btnLogin.TabIndex = 8;
            btnLogin.Tag = "primary";
            btnLogin.Text = "Login";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(0, 639);
            btnClear.Margin = new Padding(0, 0, 0, 43);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(817, 90);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            // 
            // linksPanel
            // 
            linksPanel.Controls.Add(lnkRegister);
            linksPanel.Controls.Add(lnkTestDb);
            linksPanel.Location = new Point(0, 772);
            linksPanel.Margin = new Padding(0);
            linksPanel.Name = "linksPanel";
            linksPanel.Size = new Size(817, 77);
            linksPanel.TabIndex = 10;
            linksPanel.Tag = "white";
            // 
            // lnkRegister
            // 
            lnkRegister.AutoSize = true;
            lnkRegister.Dock = DockStyle.Right;
            lnkRegister.Location = new Point(484, 0);
            lnkRegister.Margin = new Padding(6, 0, 6, 0);
            lnkRegister.Name = "lnkRegister";
            lnkRegister.Size = new Size(333, 32);
            lnkRegister.TabIndex = 1;
            lnkRegister.TabStop = true;
            lnkRegister.Text = "New Customer? Register Here";
            lnkRegister.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lnkTestDb
            // 
            lnkTestDb.AutoSize = true;
            lnkTestDb.Dock = DockStyle.Left;
            lnkTestDb.Location = new Point(0, 0);
            lnkTestDb.Margin = new Padding(6, 0, 6, 0);
            lnkTestDb.Name = "lnkTestDb";
            lnkTestDb.Size = new Size(291, 32);
            lnkTestDb.TabIndex = 0;
            lnkTestDb.TabStop = true;
            lnkTestDb.Text = "Test Database Connection";
            lnkTestDb.TextAlign = ContentAlignment.MiddleLeft;
            lnkTestDb.LinkClicked += lnkTestDb_LinkClicked;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1709, 1195);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6, 6, 6, 6);
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Car & Bike Reselling";
            Load += Login_Load;
            panelLeft.ResumeLayout(false);
            leftStack.ResumeLayout(false);
            leftStack.PerformLayout();
            panelRight.ResumeLayout(false);
            rightStack.ResumeLayout(false);
            rightStack.PerformLayout();
            linksPanel.ResumeLayout(false);
            linksPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private FlowLayoutPanel leftStack;
        private Panel panelAccent;
        private Label lblBrand;
        private Label lblTagline;
        private Panel panelRight;
        private FlowLayoutPanel rightStack;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private TextBox txtEmail;
        private Panel panelEmailLine;
        private Label lblPassword;
        private TextBox txtPassword;
        private Panel panelPasswordLine;
        private Button btnLogin;
        private Button btnClear;
        private Panel linksPanel;
        private LinkLabel lnkTestDb;
        private LinkLabel lnkRegister;
    }
}
