namespace BentaPH.Forms;

partial class FrmROP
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
        dgvROP = new DataGridView();
        colID = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        colUnitCost = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colQuantity = new DataGridViewTextBoxColumn();
        colRemarks = new DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvROP).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(900, 48);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(360, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Reorder Point Stock Status Report";
        // 
        // dgvROP
        // 
        dgvROP.AllowUserToAddRows = false;
        dgvROP.AllowUserToDeleteRows = false;
        dgvROP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvROP.BackgroundColor = Color.White;
        dgvROP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvROP.Columns.AddRange(new DataGridViewColumn[] {
            colID,
            colName,
            colCategory,
            colDescription,
            colUnitCost,
            colPrice,
            colQuantity,
            colRemarks
        });
        dgvROP.Location = new Point(16, 56);
        dgvROP.MultiSelect = false;
        dgvROP.Name = "dgvROP";
        dgvROP.ReadOnly = true;
        dgvROP.RowHeadersVisible = false;
        dgvROP.RowHeadersWidth = 51;
        dgvROP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvROP.Size = new Size(868, 460);
        dgvROP.TabIndex = 1;
        dgvROP.CellFormatting += dgvROP_CellFormatting;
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
        colName.Width = 120;
        // 
        // colCategory
        // 
        colCategory.HeaderText = "Category";
        colCategory.MinimumWidth = 6;
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 110;
        // 
        // colDescription
        // 
        colDescription.HeaderText = "Description";
        colDescription.MinimumWidth = 6;
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        colDescription.Width = 190;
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
        colQuantity.HeaderText = "Quantity";
        colQuantity.MinimumWidth = 6;
        colQuantity.Name = "colQuantity";
        colQuantity.ReadOnly = true;
        colQuantity.Width = 80;
        // 
        // colRemarks
        // 
        colRemarks.HeaderText = "Remarks";
        colRemarks.MinimumWidth = 6;
        colRemarks.Name = "colRemarks";
        colRemarks.ReadOnly = true;
        colRemarks.Width = 140;
        // 
        // FrmROP
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(900, 535);
        Controls.Add(dgvROP);
        Controls.Add(pnlHeader);
        Name = "FrmROP";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Reorder Point Report";
        Load += FrmROP_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvROP).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private DataGridView dgvROP;
    private DataGridViewTextBoxColumn colID;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colDescription;
    private DataGridViewTextBoxColumn colUnitCost;
    private DataGridViewTextBoxColumn colPrice;
    private DataGridViewTextBoxColumn colQuantity;
    private DataGridViewTextBoxColumn colRemarks;
}