namespace BentaPH.Forms;

partial class FrmMain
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
        menuStripMain = new MenuStrip();
        menuMaintenance = new ToolStripMenuItem();
        menuProducts = new ToolStripMenuItem();
        menuCategories = new ToolStripMenuItem();
        menuTransaction = new ToolStripMenuItem();
        menuSales = new ToolStripMenuItem();
        menuReport = new ToolStripMenuItem();
        menuROP = new ToolStripMenuItem();
        menuSalesReport = new ToolStripMenuItem();
        menuSettings = new ToolStripMenuItem();
        menuPassword = new ToolStripMenuItem();
        menuLogout = new ToolStripMenuItem();
        statusStripMain = new StatusStrip();
        lblStatusUser = new ToolStripStatusLabel();
        lblStatusSpring = new ToolStripStatusLabel();
        lblStatusSystem = new ToolStripStatusLabel();
        menuStripMain.SuspendLayout();
        statusStripMain.SuspendLayout();
        SuspendLayout();
        // 
        // menuStripMain
        // 
        menuStripMain.BackColor = Color.FromArgb(46, 125, 50);
        menuStripMain.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        menuStripMain.ImageScalingSize = new Size(20, 20);
        menuStripMain.Items.AddRange(new ToolStripItem[] {
            menuMaintenance,
            menuTransaction,
            menuReport,
            menuSettings,
            menuLogout
        });
        menuStripMain.Location = new Point(0, 0);
        menuStripMain.Name = "menuStripMain";
        menuStripMain.Size = new Size(1182, 31);
        menuStripMain.TabIndex = 1;
        menuStripMain.Text = "menuStripMain";
        // 
        // menuMaintenance
        // 
        menuMaintenance.DropDownItems.AddRange(new ToolStripItem[] {
            menuProducts,
            menuCategories
        });
        menuMaintenance.ForeColor = Color.White;
        menuMaintenance.Name = "menuMaintenance";
        menuMaintenance.Size = new Size(125, 27);
        menuMaintenance.Text = "Maintenance";
        // 
        // menuProducts
        // 
        menuProducts.Name = "menuProducts";
        menuProducts.Size = new Size(177, 28);
        menuProducts.Text = "Products";
        menuProducts.Click += menuProducts_Click;
        // 
        // menuCategories
        // 
        menuCategories.Name = "menuCategories";
        menuCategories.Size = new Size(177, 28);
        menuCategories.Text = "Categories";
        menuCategories.Click += menuCategories_Click;
        // 
        // menuTransaction
        // 
        menuTransaction.DropDownItems.AddRange(new ToolStripItem[] {
            menuSales
        });
        menuTransaction.ForeColor = Color.White;
        menuTransaction.Name = "menuTransaction";
        menuTransaction.Size = new Size(114, 27);
        menuTransaction.Text = "Transaction";
        // 
        // menuSales
        // 
        menuSales.Name = "menuSales";
        menuSales.Size = new Size(133, 28);
        menuSales.Text = "Sales";
        menuSales.Click += menuSales_Click;
        // 
        // menuReport
        // 
        menuReport.DropDownItems.AddRange(new ToolStripItem[] {
            menuROP,
            menuSalesReport
        });
        menuReport.ForeColor = Color.White;
        menuReport.Name = "menuReport";
        menuReport.Size = new Size(76, 27);
        menuReport.Text = "Report";
        // 
        // menuROP
        // 
        menuROP.Name = "menuROP";
        menuROP.Size = new Size(198, 28);
        menuROP.Text = "Reorder Point";
        menuROP.Click += menuROP_Click;
        // 
        // menuSalesReport
        // 
        menuSalesReport.Name = "menuSalesReport";
        menuSalesReport.Size = new Size(198, 28);
        menuSalesReport.Text = "Sales";
        menuSalesReport.Click += menuSalesReport_Click;
        // 
        // menuSettings
        // 
        menuSettings.DropDownItems.AddRange(new ToolStripItem[] {
            menuPassword
        });
        menuSettings.ForeColor = Color.White;
        menuSettings.Name = "menuSettings";
        menuSettings.Size = new Size(86, 27);
        menuSettings.Text = "Settings";
        // 
        // menuPassword
        // 
        menuPassword.Name = "menuPassword";
        menuPassword.Size = new Size(231, 28);
        menuPassword.Text = "Change Password";
        menuPassword.Click += menuPassword_Click;
        // 
        // menuLogout
        // 
        menuLogout.ForeColor = Color.White;
        menuLogout.Name = "menuLogout";
        menuLogout.Size = new Size(79, 27);
        menuLogout.Text = "Logout";
        menuLogout.Click += menuLogout_Click;
        // 
        // statusStripMain
        // 
        statusStripMain.BackColor = Color.FromArgb(238, 238, 238);
        statusStripMain.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        statusStripMain.ImageScalingSize = new Size(20, 20);
        statusStripMain.Items.AddRange(new ToolStripItem[] {
            lblStatusUser,
            lblStatusSpring,
            lblStatusSystem
        });
        statusStripMain.Location = new Point(0, 679);
        statusStripMain.Name = "statusStripMain";
        statusStripMain.Size = new Size(1182, 26);
        statusStripMain.TabIndex = 2;
        statusStripMain.Text = "statusStripMain";
        // 
        // lblStatusUser
        // 
        lblStatusUser.Name = "lblStatusUser";
        lblStatusUser.Size = new Size(169, 20);
        lblStatusUser.Text = "Current User: Cashier (Admin)";
        // 
        // lblStatusSpring
        // 
        lblStatusSpring.Name = "lblStatusSpring";
        lblStatusSpring.Size = new Size(814, 20);
        lblStatusSpring.Spring = true;
        // 
        // lblStatusSystem
        // 
        lblStatusSystem.ForeColor = Color.FromArgb(100, 100, 100);
        lblStatusSystem.Name = "lblStatusSystem";
        lblStatusSystem.Size = new Size(184, 20);
        lblStatusSystem.Text = "BentaPH POS System v1.0";
        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImageLayout = ImageLayout.Center;
        ClientSize = new Size(1182, 705);
        Controls.Add(statusStripMain);
        Controls.Add(menuStripMain);
        IsMdiContainer = true;
        MainMenuStrip = menuStripMain;
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BentaPH POS";
        WindowState = FormWindowState.Maximized;
        FormClosing += FrmMain_FormClosing;
        Load += FrmMain_Load;
        menuStripMain.ResumeLayout(false);
        menuStripMain.PerformLayout();
        statusStripMain.ResumeLayout(false);
        statusStripMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStripMain;
    private ToolStripMenuItem menuMaintenance;
    private ToolStripMenuItem menuProducts;
    private ToolStripMenuItem menuCategories;
    private ToolStripMenuItem menuTransaction;
    private ToolStripMenuItem menuSales;
    private ToolStripMenuItem menuReport;
    private ToolStripMenuItem menuROP;
    private ToolStripMenuItem menuSalesReport;
    private ToolStripMenuItem menuSettings;
    private ToolStripMenuItem menuPassword;
    private ToolStripMenuItem menuLogout;
    private StatusStrip statusStripMain;
    private ToolStripStatusLabel lblStatusUser;
    private ToolStripStatusLabel lblStatusSpring;
    private ToolStripStatusLabel lblStatusSystem;
}
