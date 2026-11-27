using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmLogin : Form
{
    public FrmLogin()
    {
        InitializeComponent();
    }

    private void FrmLogin_Load(object? sender, EventArgs e)
    {
        try
        {
            string logoPath = Path.Combine(Application.StartupPath, "Resources", "bentaph_logo.png");
            if (File.Exists(logoPath))
            {
                picLogo.Image = Image.FromFile(logoPath);
            }
        }
        catch
        {
            // Fallback gracefully if logo file is unavailable
        }
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Please enter both username and password.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        // Pure UI mock transition to FrmMain
        FrmMain mainForm = new FrmMain(this);
        this.Hide();
        txtPassword.Clear();
        mainForm.Show();
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
