using System;
using System.Drawing;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmROP : Form
{
    public FrmROP()
    {
        InitializeComponent();
    }

    private void FrmROP_Load(object? sender, EventArgs e)
    {
        LoadMockROPData();
    }

    private void LoadMockROPData()
    {
        dgvROP.Rows.Clear();
        var mockData = new[]
        {
            new object[] { 1, "Gatorade", "Beverages", "Sports drink 500ml", "18.00", "35.00", 8, 10 },
            new object[] { 2, "Piattos", "Snacks", "Cheese flavored chips 50g", "12.00", "20.00", 85, 20 },
            new object[] { 3, "Tic Tac", "Personal Care", "Mint breath mints", "15.00", "37.00", 12, 15 },
            new object[] { 4, "Nescafe", "Beverages", "Coffee sachet", "5.00", "12.00", 120, 30 },
            new object[] { 5, "Chippy", "Snacks", "Barbecue flavored chips", "10.00", "18.00", 5, 10 },
            new object[] { 6, "C2 Green Tea", "Beverages", "Green tea 230ml", "12.00", "25.00", 2, 5 },
            new object[] { 7, "Nova Multigrain", "Snacks", "Multigrain crackers", "14.00", "22.00", 80, 10 }
        };
        foreach (var row in mockData)
        {
            int dgvRow = dgvROP.Rows.Add(row);
            int qty = Convert.ToInt32(row[6] ?? 0);
            int rop = Convert.ToInt32(row[7] ?? 0);
            if (qty <= rop)
            {
                dgvROP.Rows[dgvRow].Cells["colRemarks"].Value = "Needs restock";
            }
            else
            {
                dgvROP.Rows[dgvRow].Cells["colRemarks"].Value = "OK";
            }
        }
    }

    private void dgvROP_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == dgvROP.Columns["colRemarks"].Index && e.Value != null && e.CellStyle != null)
        {
            string remark = e.Value.ToString() ?? string.Empty;
            if (remark == "Needs restock")
            {
                e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);
                e.CellStyle.Font = new Font(dgvROP.Font, FontStyle.Bold);
            }
            else if (remark == "OK")
            {
                e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);
            }
        }
    }
}