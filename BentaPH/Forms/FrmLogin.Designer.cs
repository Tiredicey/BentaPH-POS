namespace BentaPH.Forms;

partial class FrmLogin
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

    private void InitializeComponent()
    {
        picLogo = new PictureBox();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnExit = new Button();
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        pnlHeader.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(380, 50);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(95, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(185, 31);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "BentaPH Login";
        // 
        // picLogo
        // 
        picLogo.Location = new Point(40, 65);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(300, 100);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 1;
        picLogo.TabStop = false;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblUsername.ForeColor = Color.FromArgb(33, 37, 41);
        lblUsername.Location = new Point(40, 180);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(91, 23);
        lblUsername.TabIndex = 2;
        lblUsername.Text = "Username:";
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtUsername.Location = new Point(40, 206);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(300, 31);
        txtUsername.TabIndex = 3;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblPassword.ForeColor = Color.FromArgb(33, 37, 41);
        lblPassword.Location = new Point(40, 248);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(84, 23);
        lblPassword.TabIndex = 4;
        lblPassword.Text = "Password:";
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtPassword.Location = new Point(40, 274);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(300, 31);
        txtPassword.TabIndex = 5;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(46, 125, 50);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(40, 330);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(140, 42);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Login";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(108, 117, 125);
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(200, 330);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(140, 42);
        btnExit.TabIndex = 7;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // FrmLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        CancelButton = btnExit;
        ClientSize = new Size(380, 410);
        Controls.Add(btnExit);
        Controls.Add(btnLogin);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(picLogo);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "FrmLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login";
        Load += FrmLogin_Load;
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private PictureBox picLogo;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnExit;
}
