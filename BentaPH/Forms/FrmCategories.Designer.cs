namespace BentaPH.Forms;

partial class FrmCategories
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
        grpCategoryDetails = new GroupBox();
        btnDelete = new Button();
        btnUpdate = new Button();
        btnSave = new Button();
        txtCategoryName = new TextBox();
        lblCategoryName = new Label();
        dgvCategories = new DataGridView();
        colID = new DataGridViewTextBoxColumn();
        colCategoryName = new DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        grpCategoryDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(46, 125, 50);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(680, 48);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(16, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(224, 28);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Category Maintenance";
        // 
        // grpCategoryDetails
        // 
        grpCategoryDetails.Controls.Add(btnDelete);
        grpCategoryDetails.Controls.Add(btnUpdate);
        grpCategoryDetails.Controls.Add(btnSave);
        grpCategoryDetails.Controls.Add(txtCategoryName);
        grpCategoryDetails.Controls.Add(lblCategoryName);
        grpCategoryDetails.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
        grpCategoryDetails.Location = new Point(16, 58);
        grpCategoryDetails.Name = "grpCategoryDetails";
        grpCategoryDetails.Size = new Size(280, 240);
        grpCategoryDetails.TabIndex = 1;
        grpCategoryDetails.TabStop = false;
        grpCategoryDetails.Text = "Category Details";
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(198, 40, 40);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(184, 160);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(80, 36);
        btnDelete.TabIndex = 4;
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
        btnUpdate.Location = new Point(100, 160);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(80, 36);
        btnUpdate.TabIndex = 3;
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
        btnSave.Location = new Point(16, 160);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(80, 36);
        btnSave.TabIndex = 2;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // txtCategoryName
        // 
        txtCategoryName.Font = new Font("Segoe UI", 9F);
        txtCategoryName.Location = new Point(16, 75);
        txtCategoryName.Name = "txtCategoryName";
        txtCategoryName.Size = new Size(248, 27);
        txtCategoryName.TabIndex = 1;
        // 
        // lblCategoryName
        // 
        lblCategoryName.AutoSize = true;
        lblCategoryName.Font = new Font("Segoe UI", 9F);
        lblCategoryName.Location = new Point(16, 45);
        lblCategoryName.Name = "lblCategoryName";
        lblCategoryName.Size = new Size(116, 20);
        lblCategoryName.TabIndex = 0;
        lblCategoryName.Text = "Category Name:";
        // 
        // dgvCategories
        // 
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategories.Columns.AddRange(new DataGridViewColumn[] {
            colID,
            colCategoryName
        });
        dgvCategories.Location = new Point(312, 68);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.RowHeadersWidth = 51;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(350, 320);
        dgvCategories.TabIndex = 2;
        dgvCategories.CellClick += dgvCategories_CellClick;
        // 
        // colID
        // 
        colID.HeaderText = "ID";
        colID.MinimumWidth = 6;
        colID.Name = "colID";
        colID.ReadOnly = true;
        colID.Width = 60;
        // 
        // colCategoryName
        // 
        colCategoryName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colCategoryName.HeaderText = "Category Name";
        colCategoryName.MinimumWidth = 6;
        colCategoryName.Name = "colCategoryName";
        colCategoryName.ReadOnly = true;
        // 
        // FrmCategories
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 249, 250);
        ClientSize = new Size(680, 410);
        Controls.Add(dgvCategories);
        Controls.Add(grpCategoryDetails);
        Controls.Add(pnlHeader);
        Name = "FrmCategories";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Categories";
        Load += FrmCategories_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpCategoryDetails.ResumeLayout(false);
        grpCategoryDetails.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlHeader;
    private Label lblHeaderTitle;
    private GroupBox grpCategoryDetails;
    private Label lblCategoryName;
    private TextBox txtCategoryName;
    private Button btnSave;
    private Button btnUpdate;
    private Button btnDelete;
    private DataGridView dgvCategories;
    private DataGridViewTextBoxColumn colID;
    private DataGridViewTextBoxColumn colCategoryName;
}
