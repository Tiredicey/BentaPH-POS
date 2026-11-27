namespace BentaPH.Forms;

partial class FrmProducts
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
        grpProductDetails = new GroupBox();
        btnDelete = new Button();
        btnUpdate = new Button();
        btnSave = new Button();
        nudROP = new NumericUpDown();
        lblROP = new Label();
        nudQuantity = new NumericUpDown();
        lblQuantity = new Label();
        nudPrice = new NumericUpDown();
        lblPrice = new Label();
        nudUnitCost = new NumericUpDown();
        lblUnitCost = new Label();
        txtDescription = new TextBox();
        lblDescription = new Label();
        cboCategory = new ComboBox();
        lblCategory = new Label();
        txtProductName = new TextBox();
        lblProductName = new Label();
        dgvProducts = new DataGridView();
        colID = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        colUnitCost = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colQuantity = new DataGridViewTextBoxColumn();
        colROP = new DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        grpProductDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudROP).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudUnitCost).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(980, 48);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(213, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Product Maintenance";
        // 
        // grpProductDetails
        // 
        grpProductDetails.Controls.Add(btnDelete);
        grpProductDetails.Controls.Add(btnUpdate);
        grpProductDetails.Controls.Add(btnSave);
        grpProductDetails.Controls.Add(nudROP);
        grpProductDetails.Controls.Add(lblROP);
        grpProductDetails.Controls.Add(nudQuantity);
        grpProductDetails.Controls.Add(lblQuantity);
        grpProductDetails.Controls.Add(nudPrice);
        grpProductDetails.Controls.Add(lblPrice);
        grpProductDetails.Controls.Add(nudUnitCost);
        grpProductDetails.Controls.Add(lblUnitCost);
        grpProductDetails.Controls.Add(txtDescription);
        grpProductDetails.Controls.Add(lblDescription);
        grpProductDetails.Controls.Add(cboCategory);
        grpProductDetails.Controls.Add(lblCategory);
        grpProductDetails.Controls.Add(txtProductName);
        grpProductDetails.Controls.Add(lblProductName);
        grpProductDetails.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpProductDetails.Location = new Point(16, 58);
        grpProductDetails.Name = "grpProductDetails";
        grpProductDetails.Size = new Size(340, 520);
        grpProductDetails.TabIndex = 1;
        grpProductDetails.TabStop = false;
        grpProductDetails.Text = "Product Details";
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(198, 40, 40);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(228, 465);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(96, 38);
        btnDelete.TabIndex = 16;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(245, 124, 0);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(122, 465);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(96, 38);
        btnUpdate.TabIndex = 15;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(46, 125, 50);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(16, 465);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(96, 38);
        btnSave.TabIndex = 14;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // nudROP
        // 
        nudROP.Font = new Font("Segoe UI", 9F);
        nudROP.Location = new Point(126, 415);
        nudROP.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudROP.Name = "nudROP";
        nudROP.Size = new Size(198, 27);
        nudROP.TabIndex = 13;
        // 
        // lblROP
        // 
        lblROP.AutoSize = true;
        lblROP.Font = new Font("Segoe UI", 9F);
        lblROP.Location = new Point(16, 417);
        lblROP.Name = "lblROP";
        lblROP.Size = new Size(100, 20);
        lblROP.TabIndex = 12;
        lblROP.Text = "Reorder Point:";
        // 
        // nudQuantity
        // 
        nudQuantity.Font = new Font("Segoe UI", 9F);
        nudQuantity.Location = new Point(126, 375);
        nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudQuantity.Name = "nudQuantity";
        nudQuantity.Size = new Size(198, 27);
        nudQuantity.TabIndex = 11;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.Font = new Font("Segoe UI", 9F);
        lblQuantity.Location = new Point(16, 377);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(68, 20);
        lblQuantity.TabIndex = 10;
        lblQuantity.Text = "Quantity:";
        // 
        // nudPrice
        // 
        nudPrice.DecimalPlaces = 2;
        nudPrice.Font = new Font("Segoe UI", 9F);
        nudPrice.Location = new Point(126, 335);
        nudPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudPrice.Name = "nudPrice";
        nudPrice.Size = new Size(198, 27);
        nudPrice.TabIndex = 9;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Font = new Font("Segoe UI", 9F);
        lblPrice.Location = new Point(16, 337);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(44, 20);
        lblPrice.TabIndex = 8;
        lblPrice.Text = "Price:";
        // 
        // nudUnitCost
        // 
        nudUnitCost.DecimalPlaces = 2;
        nudUnitCost.Font = new Font("Segoe UI", 9F);
        nudUnitCost.Location = new Point(126, 295);
        nudUnitCost.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudUnitCost.Name = "nudUnitCost";
        nudUnitCost.Size = new Size(198, 27);
        nudUnitCost.TabIndex = 7;
        // 
        // lblUnitCost
        // 
        lblUnitCost.AutoSize = true;
        lblUnitCost.Font = new Font("Segoe UI", 9F);
        lblUnitCost.Location = new Point(16, 297);
        lblUnitCost.Name = "lblUnitCost";
        lblUnitCost.Size = new Size(71, 20);
        lblUnitCost.TabIndex = 6;
        lblUnitCost.Text = "Unit Cost:";
        // 
        // txtDescription
        // 
        txtDescription.Font = new Font("Segoe UI", 9F);
        txtDescription.Location = new Point(16, 200);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(308, 80);
        txtDescription.TabIndex = 5;
        // 
        // lblDescription
        // 
        lblDescription.AutoSize = true;
        lblDescription.Font = new Font("Segoe UI", 9F);
        lblDescription.Location = new Point(16, 175);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(88, 20);
        lblDescription.TabIndex = 4;
        lblDescription.Text = "Description:";
        // 
        // cboCategory
        // 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Font = new Font("Segoe UI", 9F);
        cboCategory.FormattingEnabled = true;
        cboCategory.Location = new Point(16, 135);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(308, 28);
        cboCategory.TabIndex = 3;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9F);
        lblCategory.Location = new Point(16, 110);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(72, 20);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category:";
        // 
        // txtProductName
        // 
        txtProductName.Font = new Font("Segoe UI", 9F);
        txtProductName.Location = new Point(16, 70);
        txtProductName.Name = "txtProductName";
        txtProductName.Size = new Size(308, 27);
        txtProductName.TabIndex = 1;
        // 
        // lblProductName
        // 
        lblProductName.AutoSize = true;
        lblProductName.Font = new Font("Segoe UI", 9F);
        lblProductName.Location = new Point(16, 45);
        lblProductName.Name = "lblProductName";
        lblProductName.Size = new Size(107, 20);
        lblProductName.TabIndex = 0;
        lblProductName.Text = "Product Name:";
        // 
        // dgvProducts
        // 
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProducts.BackgroundColor = Color.White;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.Columns.AddRange(new DataGridViewColumn[] {
            colID,
            colName,
            colCategory,
            colDescription,
            colUnitCost,
            colPrice,
            colQuantity,
            colROP
        });
        dgvProducts.Location = new Point(372, 68);
        dgvProducts.MultiSelect = false;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.ReadOnly = true;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.RowHeadersWidth = 51;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.Size = new Size(592, 510);
        dgvProducts.TabIndex = 2;
        dgvProducts.CellClick += dgvProducts_CellClick;
        // 
        // colID
        // 
        colID.HeaderText = "ID";
        colID.MinimumWidth = 6;
        colID.Name = "colID";
        colID.ReadOnly = true;
        colID.Width = 50;
        // 
        // colName
        // 
        colName.HeaderText = "Product Name";
        colName.MinimumWidth = 6;
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 140;
        // 
        // colCategory
        // 
        colCategory.HeaderText = "Category";
        colCategory.MinimumWidth = 6;
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 100;
        // 
        // colDescription
        // 
        colDescription.HeaderText = "Description";
        colDescription.MinimumWidth = 6;
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        colDescription.Width = 150;
        // 
        // colUnitCost
        // 
        colUnitCost.HeaderText = "Unit Cost";
        colUnitCost.MinimumWidth = 6;
        colUnitCost.Name = "colUnitCost";
        colUnitCost.ReadOnly = true;
        colUnitCost.Width = 80;
        // 
        // colPrice
        // 
        colPrice.HeaderText = "Price";
        colPrice.MinimumWidth = 6;
        colPrice.Name = "colPrice";
        colPrice.ReadOnly = true;
        colPrice.Width = 80;
        // 
        // colQuantity
        // 
        colQuantity.HeaderText = "Qty";
        colQuantity.MinimumWidth = 6;
        colQuantity.Name = "colQuantity";
        colQuantity.ReadOnly = true;
        colQuantity.Width = 60;
        // 
        // colROP
        // 
        colROP.HeaderText = "ROP";
        colROP.MinimumWidth = 6;
        colROP.Name = "colROP";
        colROP.ReadOnly = true;
        colROP.Width = 60;
        // 
        // FrmProducts
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(980, 595);
        Controls.Add(dgvProducts);
        Controls.Add(grpProductDetails);
        Controls.Add(pnlHeader);
        Name = "FrmProducts";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Products";
        Load += FrmProducts_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpProductDetails.ResumeLayout(false);
        grpProductDetails.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudROP).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudUnitCost).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private GroupBox grpProductDetails;
    private Label lblProductName;
    private TextBox txtProductName;
    private Label lblCategory;
    private ComboBox cboCategory;
    private Label lblDescription;
    private TextBox txtDescription;
    private Label lblUnitCost;
    private NumericUpDown nudUnitCost;
    private Label lblPrice;
    private NumericUpDown nudPrice;
    private Label lblQuantity;
    private NumericUpDown nudQuantity;
    private Label lblROP;
    private NumericUpDown nudROP;
    private Button btnSave;
    private Button btnUpdate;
    private Button btnDelete;
    private DataGridView dgvProducts;
    private DataGridViewTextBoxColumn colID;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colDescription;
    private DataGridViewTextBoxColumn colUnitCost;
    private DataGridViewTextBoxColumn colPrice;
    private DataGridViewTextBoxColumn colQuantity;
    private DataGridViewTextBoxColumn colROP;
}
