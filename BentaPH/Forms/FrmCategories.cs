using System;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmCategories : Form
{
    private int _selectedId = 0;

    public FrmCategories()
    {
        InitializeComponent();
    }

    private void FrmCategories_Load(object? sender, EventArgs e)
    {
        LoadMockCategories();
    }

    private void LoadMockCategories()
    {
        dgvCategories.Rows.Clear();
        var mockData = new[]
        {
            new object[] { 1, "Beverages" },
            new object[] { 2, "Snacks" },
            new object[] { 3, "Canned Goods" },
            new object[] { 4, "Dairy" },
            new object[] { 5, "Personal Care" },
            new object[] { 6, "Household" }
        };
        foreach (var row in mockData)
        {
            dgvCategories.Rows.Add(row);
        }
    }

    private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["colID"].Value);
        txtCategoryName.Text = row.Cells["colCategoryName"].Value?.ToString() ?? string.Empty;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
        {
            MessageBox.Show("Category Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int newRow = dgvCategories.Rows.Add(dgvCategories.Rows.Count + 1, txtCategoryName.Text.Trim());
        dgvCategories.FirstDisplayedScrollingRowIndex = newRow;
        MessageBox.Show("Category saved successfully (mock).", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearInputs();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Please select a category row first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (DataGridViewRow row in dgvCategories.Rows)
        {
            if (Convert.ToInt32(row.Cells["colID"].Value) == _selectedId)
            {
                row.Cells["colCategoryName"].Value = txtCategoryName.Text.Trim();
                break;
            }
        }
        MessageBox.Show("Category updated successfully (mock).", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearInputs();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Please select a category row first.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            DataGridViewRow? rowToRemove = null;
            foreach (DataGridViewRow row in dgvCategories.Rows)
            {
                if (Convert.ToInt32(row.Cells["colID"].Value) == _selectedId)
                {
                    rowToRemove = row;
                    break;
                }
            }
            if (rowToRemove != null)
            {
                dgvCategories.Rows.Remove(rowToRemove);
                MessageBox.Show("Category deleted successfully (mock).", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }
    }

    private void ClearInputs()
    {
        txtCategoryName.Clear();
        _selectedId = 0;
    }
}
