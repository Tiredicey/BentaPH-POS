using System;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmPassword : Form
{
    public FrmPassword()
    {
        InitializeComponent();
    }

    private void btnUpdatePassword_Click(object? sender, EventArgs e)
    {
        string current = txtCurrentPassword.Text;
        string newPassword = txtNewPassword.Text;
        string confirm = txtConfirmPassword.Text;

        if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirm))
        {
            MessageBox.Show("All password fields are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (newPassword.Length < 6)
        {
            MessageBox.Show("New password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (newPassword != confirm)
        {
            MessageBox.Show("New password and confirmation do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Password updated successfully (mock).", "Update Password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}