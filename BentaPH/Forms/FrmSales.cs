using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BentaPH.Forms;

public partial class FrmSales : Form
{
    private class ProductItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    private readonly List<ProductItem> _catalog = new();
    private ProductItem? _selectedProduct;
    private decimal _totalAmount = 0m;

    public FrmSales()
    {
        InitializeComponent();
    }

    private void FrmSales_Load(object? sender, EventArgs e)
    {
        InitializeCatalog();
        RenderCatalog(_catalog);
    }

    private void InitializeCatalog()
    {
        _catalog.Clear();
        _catalog.AddRange(new[]
        {
            new ProductItem { Id = 1, Name = "Gatorade", Category = "Beverages", Price = 35.00m, Stock = 50 },
            new ProductItem { Id = 2, Name = "Piattos", Category = "Snacks", Price = 20.00m, Stock = 80 },
            new ProductItem { Id = 3, Name = "Tic Tac", Category = "Personal Care", Price = 37.00m, Stock = 100 },
            new ProductItem { Id = 4, Name = "Nescafe", Category = "Beverages", Price = 12.00m, Stock = 120 },
            new ProductItem { Id = 5, Name = "Chippy", Category = "Snacks", Price = 18.00m, Stock = 60 },
            new ProductItem { Id = 6, Name = "C2 Green Tea", Category = "Beverages", Price = 25.00m, Stock = 45 },
            new ProductItem { Id = 7, Name = "Nova Multigrain", Category = "Snacks", Price = 22.00m, Stock = 70 }
        });
    }

    private void RenderCatalog(IEnumerable<ProductItem> items)
    {
        dgvProductList.Rows.Clear();
        foreach (var p in items)
        {
            dgvProductList.Rows.Add(p.Id, p.Name, p.Category, p.Price.ToString("F2"), p.Stock);
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        string query = txtSearch.Text.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(query))
        {
            RenderCatalog(_catalog);
        }
        else
        {
            var filtered = _catalog.Where(p => p.Name.ToLowerInvariant().Contains(query) || p.Category.ToLowerInvariant().Contains(query));
            RenderCatalog(filtered);
        }
    }

    private void dgvProductList_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = dgvProductList.Rows[e.RowIndex];
        int id = Convert.ToInt32(row.Cells["colProdID"].Value);
        _selectedProduct = _catalog.FirstOrDefault(p => p.Id == id);

        if (_selectedProduct != null)
        {
            lblSelectedID.Text = $"Item ID: {_selectedProduct.Id}";
            lblSelectedName.Text = $"Product: {_selectedProduct.Name}";
            lblSelectedPrice.Text = $"Price: ₱{_selectedProduct.Price:F2}";
            nudQuantity.Value = 1;
        }
    }

    private void btnAddToCart_Click(object? sender, EventArgs e)
    {
        if (_selectedProduct == null)
        {
            MessageBox.Show("Please select a product from the catalog first.", "Select Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int qtyToAdd = (int)nudQuantity.Value;
        if (qtyToAdd <= 0)
        {
            MessageBox.Show("Quantity must be at least 1.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Check if already in cart
        ListViewItem? existing = null;
        foreach (ListViewItem item in lvCart.Items)
        {
            if (Convert.ToInt32(item.SubItems[0].Text) == _selectedProduct.Id)
            {
                existing = item;
                break;
            }
        }

        if (existing != null)
        {
            int currentQty = Convert.ToInt32(existing.SubItems[3].Text);
            int newQty = currentQty + qtyToAdd;
            decimal newSubtotal = newQty * _selectedProduct.Price;
            existing.SubItems[3].Text = newQty.ToString();
            existing.SubItems[4].Text = newSubtotal.ToString("F2");
        }
        else
        {
            decimal subtotal = qtyToAdd * _selectedProduct.Price;
            ListViewItem lvi = new ListViewItem(_selectedProduct.Id.ToString());
            lvi.SubItems.Add(_selectedProduct.Name);
            lvi.SubItems.Add(_selectedProduct.Price.ToString("F2"));
            lvi.SubItems.Add(qtyToAdd.ToString());
            lvi.SubItems.Add(subtotal.ToString("F2"));
            lvCart.Items.Add(lvi);
        }

        RecalculateTotals();
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lvCart.SelectedItems.Count == 0)
        {
            MessageBox.Show("Please select an item in the cart to remove.", "Remove Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        foreach (ListViewItem item in lvCart.SelectedItems)
        {
            lvCart.Items.Remove(item);
        }

        RecalculateTotals();
    }

    private void btnClearCart_Click(object? sender, EventArgs e)
    {
        if (lvCart.Items.Count == 0) return;

        DialogResult result = MessageBox.Show("Are you sure you want to clear the entire cart?", "Clear Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
            lvCart.Items.Clear();
            RecalculateTotals();
        }
    }

    private void RecalculateTotals()
    {
        _totalAmount = 0m;
        foreach (ListViewItem item in lvCart.Items)
        {
            if (decimal.TryParse(item.SubItems[4].Text, out decimal subtotal))
            {
                _totalAmount += subtotal;
            }
        }

        lblTotalAmount.Text = $"₱{_totalAmount:F2}";
        CalculateChange();
    }

    private void nudAmountTendered_ValueChanged(object? sender, EventArgs e)
    {
        CalculateChange();
    }

    private void CalculateChange()
    {
        decimal tendered = nudAmountTendered.Value;
        if (tendered >= _totalAmount && _totalAmount > 0)
        {
            decimal change = tendered - _totalAmount;
            lblChange.Text = $"₱{change:F2}";
            lblChange.ForeColor = Color.FromArgb(46, 125, 50);
        }
        else
        {
            lblChange.Text = "₱0.00";
            lblChange.ForeColor = Color.FromArgb(108, 117, 125);
        }
    }

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (lvCart.Items.Count == 0)
        {
            MessageBox.Show("Cart is empty. Please add items to checkout.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal tendered = nudAmountTendered.Value;
        if (tendered < _totalAmount)
        {
            MessageBox.Show("Amount tendered is less than total amount.", "Insufficient Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            nudAmountTendered.Focus();
            return;
        }

        decimal change = tendered - _totalAmount;
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("====================================");
        receipt.AppendLine("           B E N T A P H            ");
        receipt.AppendLine("         Official Receipt           ");
        receipt.AppendLine($"      {timestamp}       ");
        receipt.AppendLine("====================================");

        foreach (ListViewItem item in lvCart.Items)
        {
            string name = item.SubItems[1].Text;
            string price = item.SubItems[2].Text;
            string qty = item.SubItems[3].Text;
            string subtotal = item.SubItems[4].Text;

            receipt.AppendLine(name);
            receipt.AppendLine($"[{qty} x {price}]{subtotal.PadLeft(36 - 4 - qty.Length - price.Length)}");
        }

        receipt.AppendLine("------------------------------------");
        receipt.AppendLine($"TOTAL AMOUNT:               {_totalAmount,8:F2}");
        receipt.AppendLine($"AMOUNT TENDERED:            {tendered,8:F2}");
        receipt.AppendLine($"CHANGE:                     {change,8:F2}");
        receipt.AppendLine("====================================");
        receipt.AppendLine("    Thank you for shopping!         ");
        receipt.AppendLine("====================================");

        // Optionally write receipt text file
        try
        {
            string receiptsDir = Path.Combine(Application.StartupPath, "Receipts");
            if (!Directory.Exists(receiptsDir))
            {
                Directory.CreateDirectory(receiptsDir);
            }
            string filename = $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt";
            File.WriteAllText(Path.Combine(receiptsDir, filename), receipt.ToString());
        }
        catch
        {
            // Ignore file write exceptions in restricted environments
        }

        MessageBox.Show(receipt.ToString(), "Official Receipt - BentaPH", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Reset cart and transaction
        lvCart.Items.Clear();
        nudAmountTendered.Value = 0m;
        RecalculateTotals();
        _selectedProduct = null;
        lblSelectedID.Text = "Item ID: -";
        lblSelectedName.Text = "Product: (None)";
        lblSelectedPrice.Text = "Price: ₱0.00";
        nudQuantity.Value = 1;
    }
}
