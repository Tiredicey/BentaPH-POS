namespace BentaPH.Forms;

partial class FrmSalesReport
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
        dgvSalesReport = new DataGridView();
        colTransID = new DataGridViewTextBoxColumn();
        colTotalAmount = new DataGridViewTextBoxColumn();
        colTendered = new DataGridViewTextBoxColumn();
        colChange = new DataGridViewTextBoxColumn();
        colTransDate = new DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSalesReport).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(880, 48);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(310, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Sales Transaction History Log";
        // 
        // dgvSalesReport
        // 
        dgvSalesReport.AllowUserToAddRows = false;
        dgvSalesReport.AllowUserToDeleteRows = false;
        dgvSalesReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSalesReport.BackgroundColor = Color.White;
        dgvSalesReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSalesReport.Columns.AddRange(new DataGridViewColumn[] {
            colTransID,
            colTotalAmount,
            colTendered,
            colChange,
            colTransDate
        });
        dgvSalesReport.Location = new Point(16, 56);
        dgvSalesReport.MultiSelect = false;
        dgvSalesReport.Name = "dgvSalesReport";
        dgvSalesReport.ReadOnly = true;
        dgvSalesReport.RowHeadersVisible = false;
        dgvSalesReport.RowHeadersWidth = 51;
        dgvSalesReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSalesReport.Size = new Size(848, 460);
        dgvSalesReport.TabIndex = 1;
        // 
        // colTransID
        // 
        colTransID.HeaderText = "Transaction ID";
        colTransID.MinimumWidth = 6;
        colTransID.Name = "colTransID";
        colTransID.ReadOnly = true;
        colTransID.Width = 120;
        // 
        // colTotalAmount
        // 
        colTotalAmount.HeaderText = "Total Amount";
        colTotalAmount.MinimumWidth = 6;
        colTotalAmount.Name = "colTotalAmount";
        colTotalAmount.ReadOnly = true;
        colTotalAmount.Width = 130;
        // 
        // colTendered
        // 
        colTendered.HeaderText = "Tendered";
        colTendered.MinimumWidth = 6;
        colTendered.Name = "colTendered";
        colTendered.ReadOnly = true;
        colTendered.Width = 130;
        // 
        // colChange
        // 
        colChange.HeaderText = "Change";
        colChange.MinimumWidth = 6;
        colChange.Name = "colChange";
        colChange.ReadOnly = true;
        colChange.Width = 130;
        // 
        // colTransDate
        // 
        colTransDate.HeaderText = "Transaction Date";
        colTransDate.MinimumWidth = 6;
        colTransDate.Name = "colTransDate";
        colTransDate.ReadOnly = true;
        colTransDate.Width = 220;
        // 
        // FrmSalesReport
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(880, 535);
        Controls.Add(dgvSalesReport);
        Controls.Add(pnlHeader);
        Name = "FrmSalesReport";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sales Report";
        Load += FrmSalesReport_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSalesReport).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private DataGridView dgvSalesReport;
    private DataGridViewTextBoxColumn colTransID;
    private DataGridViewTextBoxColumn colTotalAmount;
    private DataGridViewTextBoxColumn colTendered;
    private DataGridViewTextBoxColumn colChange;
    private DataGridViewTextBoxColumn colTransDate;
}