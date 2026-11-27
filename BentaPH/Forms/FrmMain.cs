using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmMain : Form
{
    private readonly Form? _loginForm;

    public FrmMain()
    {
        InitializeComponent();
    }

    public FrmMain(Form loginForm) : this()
    {
        _loginForm = loginForm;
    }

    private void FrmMain_Load(object? sender, EventArgs e)
    {
        try
        {
            string wallpaperPath = Path.Combine(Application.StartupPath, "Resources", "bentaph_wallpaper.png");
            if (File.Exists(wallpaperPath))
            {
                this.BackgroundImage = Image.FromFile(wallpaperPath);
            }
        }
        catch
        {
            // Fallback gracefully
        }
    }

    public void ShowChildForm<T>() where T : Form, new()
    {
        Form? existing = this.MdiChildren.FirstOrDefault(f => f is T);
        if (existing != null)
        {
            existing.BringToFront();
            existing.Focus();
        }
        else
        {
            T child = new T
            {
                MdiParent = this
            };
            child.Show();
        }
    }

    private void menuProducts_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmProducts>();
    }

    private void menuCategories_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmCategories>();
    }

    private void menuSales_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmSales>();
    }

    private void menuROP_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmROP>();
    }

    private void menuSalesReport_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmSalesReport>();
    }

    private void menuPassword_Click(object? sender, EventArgs e)
    {
        ShowChildForm<FrmPassword>();
    }

    private void menuLogout_Click(object? sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Logout Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            this.Hide();
            if (_loginForm != null)
            {
                _loginForm.Show();
            }
            else
            {
                Application.Exit();
            }
        }
    }

    private void FrmMain_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_loginForm != null && !_loginForm.Visible)
        {
            Application.Exit();
        }
    }
}
