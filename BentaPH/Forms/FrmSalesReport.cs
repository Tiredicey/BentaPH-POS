using System;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmSalesReport : Form
{
    public FrmSalesReport()
    {
        InitializeComponent();
    }

    private void FrmSalesReport_Load(object? sender, EventArgs e)
    {
        LoadMockSalesData();
    }

    private void LoadMockSalesData()
    {
        dgvSalesReport.Rows.Clear();
        var mockData = new[]
        {
            new object[] { "TXN-20261127-001", "139.00", "150.00", "11.00", "2026-11-27 10:30:45 AM" },
            new object[] { "TXN-20261127-002", "85.00", "100.00", "15.00", "2026-11-27 11:15:22 AM" },
            new object[] { "TXN-20261127-003", "220.00", "250.00", "30.00", "2026-11-27 12:05:10 PM" },
            new object[] { "TXN-20261127-004", "57.00", "60.00", "3.00", "2026-11-27 01:22:33 PM" },
            new object[] { "TXN-20261127-005", "312.50", "350.00", "37.50", "2026-11-27 02:45:18 PM" }
        };
        foreach (var row in mockData)
        {
            dgvSalesReport.Rows.Add(row);
        }
    }
}