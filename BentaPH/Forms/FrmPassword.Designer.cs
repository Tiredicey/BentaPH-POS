namespace BentaPH.Forms;

partial class FrmPassword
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
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        lblCurrentPassword = new Label();
        txtCurrentPassword = new TextBox();
        lblNewPassword = new Label();
        txtNewPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        btnUpdatePassword = new Button();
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
        pnlHeader.Size = new Size(420, 46);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 8);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(252, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Change User Password";
        // 
        // lblCurrentPassword
        // 
        lblCurrentPassword.AutoSize = true;
        lblCurrentPassword.Font = new Font("Segoe UI", 9.5F);
        lblCurrentPassword.Location = new Point(30, 70);
        lblCurrentPassword.Name = "lblCurrentPassword";
        lblCurrentPassword.Size = new Size(161, 21);
        lblCurrentPassword.TabIndex = 1;
        lblCurrentPassword.Text = "Current Password:";
        // 
        // txtCurrentPassword
        // 
        txtCurrentPassword.Font = new Font("Segoe UI", 9.5F);
        txtCurrentPassword.Location = new Point(30, 96);
        txtCurrentPassword.Name = "txtCurrentPassword";
        txtCurrentPassword.PasswordChar = '*';
        txtCurrentPassword.Size = new Size(360, 28);
        txtCurrentPassword.TabIndex = 2;
        // 
        // lblNewPassword
        // 
        lblNewPassword.AutoSize = true;
        lblNewPassword.Font = new Font("Segoe UI", 9.5F);
        lblNewPassword.Location = new Point(30, 138);
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Size = new Size(144, 21);
        lblNewPassword.TabIndex = 3;
        lblNewPassword.Text = "New Password:";
        // 
        // txtNewPassword
        // 
        txtNewPassword.Font = new Font("Segoe UI", 9.5F);
        txtNewPassword.Location = new Point(30, 164);
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.PasswordChar = '*';
        txtNewPassword.Size = new Size(360, 28);
        txtNewPassword.TabIndex = 4;
        // 
        // lblConfirmPassword
        // 
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Font = new Font("Segoe UI", 9.5F);
        lblConfirmPassword.Location = new Point(30, 206);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(163, 21);
        lblConfirmPassword.TabIndex = 5;
        lblConfirmPassword.Text = "Confirm Password:";
        // 
        // txtConfirmPassword
        // 
        txtConfirmPassword.Font = new Font("Segoe UI", 9.5F);
        txtConfirmPassword.Location = new Point(30, 232);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PasswordChar = '*';
        txtConfirmPassword.Size = new Size(360, 28);
        txtConfirmPassword.TabIndex = 6;
        // 
        // btnUpdatePassword
        // 
        btnUpdatePassword.BackColor = Color.FromArgb(46, 125, 50);
        btnUpdatePassword.FlatStyle = FlatStyle.Flat;
        btnUpdatePassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnUpdatePassword.ForeColor = Color.White;
        btnUpdatePassword.Location = new Point(30, 288);
        btnUpdatePassword.Name = "btnUpdatePassword";
        btnUpdatePassword.Size = new Size(360, 44);
        btnUpdatePassword.TabIndex = 7;
        btnUpdatePassword.Text = "Update Password";
        btnUpdatePassword.UseVisualStyleBackColor = false;
        btnUpdatePassword.Click += btnUpdatePassword_Click;
        // 
        // FrmPassword
        // 
        AcceptButton = btnUpdatePassword;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(420, 360);
        Controls.Add(btnUpdatePassword);
        Controls.Add(txtConfirmPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtNewPassword);
        Controls.Add(lblNewPassword);
        Controls.Add(txtCurrentPassword);
        Controls.Add(lblCurrentPassword);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmPassword";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Change Password";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private Label lblCurrentPassword;
    private TextBox txtCurrentPassword;
    private Label lblNewPassword;
    private TextBox txtNewPassword;
    private Label lblConfirmPassword;
    private TextBox txtConfirmPassword;
    private Button btnUpdatePassword;
}