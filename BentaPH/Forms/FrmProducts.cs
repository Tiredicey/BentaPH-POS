using System;
using System.Linq;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmProducts : Form
{
    private int _selectedId = 0;

    public FrmProducts()
    {
        InitializeComponent();
    }

    private void FrmProducts_Load(object? sender, EventArgs e)
    {
        cboCategory.Items.AddRange(new object[] { "Beverages", "Snacks", "Canned Goods", "Dairy", "Personal Care", "Household" });
        if (cboCategory.Items.Count > 0)
        {
            cboCategory.SelectedIndex = 0;
        }
        LoadMockProducts();
    }

    private void LoadMockProducts()
    {
        dgvProducts.Rows.Clear();
        var mockData = new[]
        {
            new object[] { 1, "Gatorade", "Beverages", "Sports drink 500ml", "18.00", "35.00", 50, 10 },
            new object[] { 2, "Piattos", "Snacks", "Cheese flavored chips 50g", "12.00", "20.00", 80, 20 },
            new object[] { 3, "Tic Tac", "Personal Care", "Mint breath mints", "15.00", "37.00", 100, 15 },
            new object[] { 4, "Nescafe", "Beverages", "Coffee sachet", "5.00", "12.00", 120, 30 },
            new object[] { 5, "Chippy", "Snacks", "Barbecue flavored chips", "10.00", "18.00", 60, 10 }
        };
        foreach (var row in mockData)
        {
            dgvProducts.Rows.Add(row);
        }
    }

    private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["colID"].Value);
        txtProductName.Text = row.Cells["colName"].Value?.ToString() ?? string.Empty;
        cboCategory.SelectedItem = row.Cells["colCategory"].Value?.ToString();
        txtDescription.Text = row.Cells["colDescription"].Value?.ToString() ?? string.Empty;
        nudUnitCost.Value = ParseDecimal(row.Cells["colUnitCost"].Value);
        nudPrice.Value = ParseDecimal(row.Cells["colPrice"].Value);
        nudQuantity.Value = Convert.ToDecimal(row.Cells["colQuantity"].Value);
        nudROP.Value = Convert.ToDecimal(row.Cells["colROP"].Value);
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtProductName.Text))
        {
            MessageBox.Show("Product Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int newRow = dgvProducts.Rows.Add(
            dgvProducts.Rows.Count + 1,
            txtProductName.Text,
            cboCategory.Text,
            txtDescription.Text,
            nudUnitCost.Value.ToString("F2"),
            nudPrice.Value.ToString("F2"),
            nudQuantity.Value,
            nudROP.Value
        );
        dgvProducts.FirstDisplayedScrollingRowIndex = newRow;
        MessageBox.Show("Product saved successfully (mock).", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearInputs();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Please select a product row first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (DataGridViewRow row in dgvProducts.Rows)
        {
            if (Convert.ToInt32(row.Cells["colID"].Value) == _selectedId)
            {
                row.Cells["colName"].Value = txtProductName.Text;
                row.Cells["colCategory"].Value = cboCategory.Text;
                row.Cells["colDescription"].Value = txtDescription.Text;
                row.Cells["colUnitCost"].Value = nudUnitCost.Value.ToString("F2");
                row.Cells["colPrice"].Value = nudPrice.Value.ToString("F2");
                row.Cells["colQuantity"].Value = nudQuantity.Value;
                row.Cells["colROP"].Value = nudROP.Value;
                break;
            }
        }
        MessageBox.Show("Product updated successfully (mock).", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearInputs();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Please select a product row first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            DataGridViewRow? rowToRemove = null;
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (Convert.ToInt32(row.Cells["colID"].Value) == _selectedId)
                {
                    rowToRemove = row;
                    break;
                }
            }
            if (rowToRemove != null)
            {
                dgvProducts.Rows.Remove(rowToRemove);
                MessageBox.Show("Product deleted successfully (mock).", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }
    }

    private void ClearInputs()
    {
        txtProductName.Clear();
        txtDescription.Clear();
        cboCategory.SelectedIndex = 0;
        nudUnitCost.Value = 0;
        nudPrice.Value = 0;
        nudQuantity.Value = 0;
        nudROP.Value = 0;
        _selectedId = 0;
    }

    private static decimal ParseDecimal(object? value)
    {
        return decimal.TryParse(value?.ToString(), out decimal result) ? result : 0m;
    }
}
