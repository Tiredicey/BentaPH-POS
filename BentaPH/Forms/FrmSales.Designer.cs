namespace BentaPH.Forms;

partial class FrmSales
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
        grpProducts = new GroupBox();
        dgvProductList = new DataGridView();
        colProdID = new DataGridViewTextBoxColumn();
        colProdName = new DataGridViewTextBoxColumn();
        colProdCategory = new DataGridViewTextBoxColumn();
        colProdPrice = new DataGridViewTextBoxColumn();
        colProdStock = new DataGridViewTextBoxColumn();
        txtSearch = new TextBox();
        lblSearch = new Label();
        grpItemDetails = new GroupBox();
        btnAddToCart = new Button();
        nudQuantity = new NumericUpDown();
        lblQty = new Label();
        lblSelectedPrice = new Label();
        lblSelectedName = new Label();
        lblSelectedID = new Label();
        grpCart = new GroupBox();
        btnClearCart = new Button();
        btnRemove = new Button();
        lvCart = new ListView();
        colCartID = new ColumnHeader();
        colCartName = new ColumnHeader();
        colCartPrice = new ColumnHeader();
        colCartQty = new ColumnHeader();
        colCartSubtotal = new ColumnHeader();
        grpSummary = new GroupBox();
        btnSubmit = new Button();
        lblChange = new Label();
        lblChangeTitle = new Label();
        nudAmountTendered = new NumericUpDown();
        lblTendered = new Label();
        lblTotalAmount = new Label();
        lblTotalTitle = new Label();
        pnlHeader.SuspendLayout();
        grpProducts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProductList).BeginInit();
        grpItemDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
        grpCart.SuspendLayout();
        grpSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudAmountTendered).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1032, 48);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(244, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Point of Sale (POS) - BentaPH";
        // 
        // grpProducts
        // 
        grpProducts.Controls.Add(dgvProductList);
        grpProducts.Controls.Add(txtSearch);
        grpProducts.Controls.Add(lblSearch);
        grpProducts.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpProducts.Location = new Point(16, 56);
        grpProducts.Name = "grpProducts";
        grpProducts.Size = new Size(460, 360);
        grpProducts.TabIndex = 1;
        grpProducts.TabStop = false;
        grpProducts.Text = "Product Catalog";
        // 
        // dgvProductList
        // 
        dgvProductList.AllowUserToAddRows = false;
        dgvProductList.AllowUserToDeleteRows = false;
        dgvProductList.BackgroundColor = Color.White;
        dgvProductList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProductList.Columns.AddRange(new DataGridViewColumn[] {
            colProdID,
            colProdName,
            colProdCategory,
            colProdPrice,
            colProdStock
        });
        dgvProductList.Location = new Point(12, 70);
        dgvProductList.MultiSelect = false;
        dgvProductList.Name = "dgvProductList";
        dgvProductList.ReadOnly = true;
        dgvProductList.RowHeadersVisible = false;
        dgvProductList.RowHeadersWidth = 51;
        dgvProductList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProductList.Size = new Size(436, 276);
        dgvProductList.TabIndex = 2;
        dgvProductList.CellClick += dgvProductList_CellClick;
        // 
        // colProdID
        // 
        colProdID.HeaderText = "ID";
        colProdID.MinimumWidth = 6;
        colProdID.Name = "colProdID";
        colProdID.ReadOnly = true;
        colProdID.Width = 45;
        // 
        // colProdName
        // 
        colProdName.HeaderText = "Product";
        colProdName.MinimumWidth = 6;
        colProdName.Name = "colProdName";
        colProdName.ReadOnly = true;
        colProdName.Width = 130;
        // 
        // colProdCategory
        // 
        colProdCategory.HeaderText = "Category";
        colProdCategory.MinimumWidth = 6;
        colProdCategory.Name = "colProdCategory";
        colProdCategory.ReadOnly = true;
        colProdCategory.Width = 100;
        // 
        // colProdPrice
        // 
        colProdPrice.HeaderText = "Price";
        colProdPrice.MinimumWidth = 6;
        colProdPrice.Name = "colProdPrice";
        colProdPrice.ReadOnly = true;
        colProdPrice.Width = 80;
        // 
        // colProdStock
        // 
        colProdStock.HeaderText = "Stock";
        colProdStock.MinimumWidth = 6;
        colProdStock.Name = "colProdStock";
        colProdStock.ReadOnly = true;
        colProdStock.Width = 60;
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 9F);
        txtSearch.Location = new Point(130, 30);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Type product name...";
        txtSearch.Size = new Size(318, 27);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F);
        lblSearch.Location = new Point(12, 33);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(110, 20);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search Product:";
        // 
        // grpItemDetails
        // 
        grpItemDetails.Controls.Add(btnAddToCart);
        grpItemDetails.Controls.Add(nudQuantity);
        grpItemDetails.Controls.Add(lblQty);
        grpItemDetails.Controls.Add(lblSelectedPrice);
        grpItemDetails.Controls.Add(lblSelectedName);
        grpItemDetails.Controls.Add(lblSelectedID);
        grpItemDetails.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpItemDetails.Location = new Point(16, 424);
        grpItemDetails.Name = "grpItemDetails";
        grpItemDetails.Size = new Size(460, 210);
        grpItemDetails.TabIndex = 2;
        grpItemDetails.TabStop = false;
        grpItemDetails.Text = "Selected Item Details";
        // 
        // btnAddToCart
        // 
        btnAddToCart.BackColor = Color.FromArgb(46, 125, 50);
        btnAddToCart.FlatStyle = FlatStyle.Flat;
        btnAddToCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnAddToCart.ForeColor = Color.White;
        btnAddToCart.Location = new Point(230, 145);
        btnAddToCart.Name = "btnAddToCart";
        btnAddToCart.Size = new Size(218, 42);
        btnAddToCart.TabIndex = 5;
        btnAddToCart.Text = "Add to Cart";
        btnAddToCart.UseVisualStyleBackColor = false;
        btnAddToCart.Click += btnAddToCart_Click;
        // 
        // nudQuantity
        // 
        nudQuantity.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        nudQuantity.Location = new Point(95, 152);
        nudQuantity.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
        nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudQuantity.Name = "nudQuantity";
        nudQuantity.Size = new Size(115, 30);
        nudQuantity.TabIndex = 4;
        nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblQty
        // 
        lblQty.AutoSize = true;
        lblQty.Font = new Font("Segoe UI", 9.5F);
        lblQty.Location = new Point(16, 155);
        lblQty.Name = "lblQty";
        lblQty.Size = new Size(73, 21);
        lblQty.TabIndex = 3;
        lblQty.Text = "Quantity:";
        // 
        // lblSelectedPrice
        // 
        lblSelectedPrice.AutoSize = true;
        lblSelectedPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSelectedPrice.ForeColor = Color.FromArgb(46, 125, 50);
        lblSelectedPrice.Location = new Point(16, 110);
        lblSelectedPrice.Name = "lblSelectedPrice";
        lblSelectedPrice.Size = new Size(97, 23);
        lblSelectedPrice.TabIndex = 2;
        lblSelectedPrice.Text = "Price: ₱0.00";
        // 
        // lblSelectedName
        // 
        lblSelectedName.AutoSize = true;
        lblSelectedName.Font = new Font("Segoe UI", 9.5F);
        lblSelectedName.Location = new Point(16, 72);
        lblSelectedName.Name = "lblSelectedName";
        lblSelectedName.Size = new Size(130, 21);
        lblSelectedName.TabIndex = 1;
        lblSelectedName.Text = "Product: (None)";
        // 
        // lblSelectedID
        // 
        lblSelectedID.AutoSize = true;
        lblSelectedID.Font = new Font("Segoe UI", 9.5F);
        lblSelectedID.Location = new Point(16, 36);
        lblSelectedID.Name = "lblSelectedID";
        lblSelectedID.Size = new Size(90, 21);
        lblSelectedID.TabIndex = 0;
        lblSelectedID.Text = "Item ID: -";
        // 
        // grpCart
        // 
        grpCart.Controls.Add(btnClearCart);
        grpCart.Controls.Add(btnRemove);
        grpCart.Controls.Add(lvCart);
        grpCart.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpCart.Location = new Point(492, 56);
        grpCart.Name = "grpCart";
        grpCart.Size = new Size(524, 360);
        grpCart.TabIndex = 3;
        grpCart.TabStop = false;
        grpCart.Text = "Current Cart";
        // 
        // btnClearCart
        // 
        btnClearCart.BackColor = Color.FromArgb(108, 117, 125);
        btnClearCart.FlatStyle = FlatStyle.Flat;
        btnClearCart.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClearCart.ForeColor = Color.White;
        btnClearCart.Location = new Point(152, 315);
        btnClearCart.Name = "btnClearCart";
        btnClearCart.Size = new Size(130, 35);
        btnClearCart.TabIndex = 2;
        btnClearCart.Text = "Clear Cart";
        btnClearCart.UseVisualStyleBackColor = false;
        btnClearCart.Click += btnClearCart_Click;
        // 
        // btnRemove
        // 
        btnRemove.BackColor = Color.FromArgb(198, 40, 40);
        btnRemove.FlatStyle = FlatStyle.Flat;
        btnRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnRemove.ForeColor = Color.White;
        btnRemove.Location = new Point(12, 315);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(130, 35);
        btnRemove.TabIndex = 1;
        btnRemove.Text = "Remove Item";
        btnRemove.UseVisualStyleBackColor = false;
        btnRemove.Click += btnRemove_Click;
        // 
        // lvCart
        // 
        lvCart.Columns.AddRange(new ColumnHeader[] {
            colCartID,
            colCartName,
            colCartPrice,
            colCartQty,
            colCartSubtotal
        });
        lvCart.FullRowSelect = true;
        lvCart.GridLines = true;
        lvCart.Location = new Point(12, 28);
        lvCart.MultiSelect = false;
        lvCart.Name = "lvCart";
        lvCart.Size = new Size(500, 276);
        lvCart.TabIndex = 0;
        lvCart.UseCompatibleStateImageBehavior = false;
        lvCart.View = View.Details;
        // 
        // colCartID
        // 
        colCartID.Text = "ID";
        colCartID.Width = 45;
        // 
        // colCartName
        // 
        colCartName.Text = "Product";
        colCartName.Width = 160;
        // 
        // colCartPrice
        // 
        colCartPrice.Text = "Price";
        colCartPrice.Width = 85;
        // 
        // colCartQty
        // 
        colCartQty.Text = "Qty";
        colCartQty.Width = 65;
        // 
        // colCartSubtotal
        // 
        colCartSubtotal.Text = "Subtotal";
        colCartSubtotal.Width = 110;
        // 
        // grpSummary
        // 
        grpSummary.Controls.Add(btnSubmit);
        grpSummary.Controls.Add(lblChange);
        grpSummary.Controls.Add(lblChangeTitle);
        grpSummary.Controls.Add(nudAmountTendered);
        grpSummary.Controls.Add(lblTendered);
        grpSummary.Controls.Add(lblTotalAmount);
        grpSummary.Controls.Add(lblTotalTitle);
        grpSummary.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpSummary.Location = new Point(492, 424);
        grpSummary.Name = "grpSummary";
        grpSummary.Size = new Size(524, 210);
        grpSummary.TabIndex = 4;
        grpSummary.TabStop = false;
        grpSummary.Text = "Transaction Summary";
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.FromArgb(46, 125, 50);
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(292, 140);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(220, 50);
        btnSubmit.TabIndex = 6;
        btnSubmit.Text = "Submit Transaction";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // lblChange
        // 
        lblChange.AutoSize = true;
        lblChange.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblChange.ForeColor = Color.FromArgb(33, 37, 41);
        lblChange.Location = new Point(145, 148);
        lblChange.Name = "lblChange";
        lblChange.Size = new Size(72, 31);
        lblChange.TabIndex = 5;
        lblChange.Text = "₱0.00";
        // 
        // lblChangeTitle
        // 
        lblChangeTitle.AutoSize = true;
        lblChangeTitle.Font = new Font("Segoe UI", 10.5F);
        lblChangeTitle.Location = new Point(16, 152);
        lblChangeTitle.Name = "lblChangeTitle";
        lblChangeTitle.Size = new Size(77, 25);
        lblChangeTitle.TabIndex = 4;
        lblChangeTitle.Text = "Change:";
        // 
        // nudAmountTendered
        // 
        nudAmountTendered.DecimalPlaces = 2;
        nudAmountTendered.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        nudAmountTendered.Location = new Point(180, 88);
        nudAmountTendered.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudAmountTendered.Name = "nudAmountTendered";
        nudAmountTendered.Size = new Size(200, 34);
        nudAmountTendered.TabIndex = 3;
        nudAmountTendered.ValueChanged += nudAmountTendered_ValueChanged;
        // 
        // lblTendered
        // 
        lblTendered.AutoSize = true;
        lblTendered.Font = new Font("Segoe UI", 10.5F);
        lblTendered.Location = new Point(16, 94);
        lblTendered.Name = "lblTendered";
        lblTendered.Size = new Size(157, 25);
        lblTendered.TabIndex = 2;
        lblTendered.Text = "Amount Tendered:";
        // 
        // lblTotalAmount
        // 
        lblTotalAmount.AutoSize = true;
        lblTotalAmount.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTotalAmount.ForeColor = Color.FromArgb(46, 125, 50);
        lblTotalAmount.Location = new Point(180, 32);
        lblTotalAmount.Name = "lblTotalAmount";
        lblTotalAmount.Size = new Size(89, 38);
        lblTotalAmount.TabIndex = 1;
        lblTotalAmount.Text = "₱0.00";
        // 
        // lblTotalTitle
        // 
        lblTotalTitle.AutoSize = true;
        lblTotalTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTotalTitle.Location = new Point(16, 38);
        lblTotalTitle.Name = "lblTotalTitle";
        lblTotalTitle.Size = new Size(149, 28);
        lblTotalTitle.TabIndex = 0;
        lblTotalTitle.Text = "Total Amount:";
        // 
        // FrmSales
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(1032, 650);
        Controls.Add(grpSummary);
        Controls.Add(grpCart);
        Controls.Add(grpItemDetails);
        Controls.Add(grpProducts);
        Controls.Add(pnlHeader);
        Name = "FrmSales";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sales";
        Load += FrmSales_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpProducts.ResumeLayout(false);
        grpProducts.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProductList).EndInit();
        grpItemDetails.ResumeLayout(false);
        grpItemDetails.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
        grpCart.ResumeLayout(false);
        grpSummary.ResumeLayout(false);
        grpSummary.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudAmountTendered).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private GroupBox grpProducts;
    private Label lblSearch;
    private TextBox txtSearch;
    private DataGridView dgvProductList;
    private DataGridViewTextBoxColumn colProdID;
    private DataGridViewTextBoxColumn colProdName;
    private DataGridViewTextBoxColumn colProdCategory;
    private DataGridViewTextBoxColumn colProdPrice;
    private DataGridViewTextBoxColumn colProdStock;
    private GroupBox grpItemDetails;
    private Label lblSelectedID;
    private Label lblSelectedName;
    private Label lblSelectedPrice;
    private Label lblQty;
    private NumericUpDown nudQuantity;
    private Button btnAddToCart;
    private GroupBox grpCart;
    private ListView lvCart;
    private ColumnHeader colCartID;
    private ColumnHeader colCartName;
    private ColumnHeader colCartPrice;
    private ColumnHeader colCartQty;
    private ColumnHeader colCartSubtotal;
    private Button btnRemove;
    private Button btnClearCart;
    private GroupBox grpSummary;
    private Label lblTotalTitle;
    private Label lblTotalAmount;
    private Label lblTendered;
    private NumericUpDown nudAmountTendered;
    private Label lblChangeTitle;
    private Label lblChange;
    private Button btnSubmit;
}
