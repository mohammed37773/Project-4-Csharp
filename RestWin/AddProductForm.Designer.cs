namespace RestWin.Forms;

partial class AddProductForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panel1 = new Panel();
        lblTitle = new Label();
        pnlFooter = new Panel();
        btnCancel = new Button();
        btnSave = new Button();
        pnlBody = new Panel();
        lblError = new Label();
        chkAvailable = new CheckBox();
        txtDescription = new TextBox();
        lblDescription = new Label();
        txtPrice = new TextBox();
        lblPrice = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtName = new TextBox();
        lblName = new Label();
        panel1.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(14, 159, 104);
        panel1.Controls.Add(lblTitle);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(482, 60);
        panel1.TabIndex = 1;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(20, 0, 0, 0);
        lblTitle.Size = new Size(482, 60);
        lblTitle.TabIndex = 0;
        lblTitle.Text = " Product";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Click += lblTitle_Click;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(231, 248, 243);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 505);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(482, 68);
        pnlFooter.TabIndex = 2;
        // 
        // btnCancel
        // 
        // btnCancel
        btnCancel.BackColor = SystemColors.ButtonFace;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 230, 218);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F);
        btnCancel.ForeColor = Color.FromArgb(80, 90, 85);
        btnCancel.Location = new Point(178, 13);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 42);
        btnCancel.TabIndex = 2;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;


        // btnSave
        btnSave.BackColor = Color.FromArgb(14, 159, 104);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(280, 13);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(150, 42);
        btnSave.TabIndex = 1;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // pnlBody
        // 
        pnlBody.Controls.Add(lblError);
        pnlBody.Controls.Add(chkAvailable);
        pnlBody.Controls.Add(txtDescription);
        pnlBody.Controls.Add(lblDescription);
        pnlBody.Controls.Add(txtPrice);
        pnlBody.Controls.Add(lblPrice);
        pnlBody.Controls.Add(cmbCategory);
        pnlBody.Controls.Add(lblCategory);
        pnlBody.Controls.Add(txtName);
        pnlBody.Controls.Add(lblName);
        pnlBody.ForeColor = Color.White;
        pnlBody.Location = new Point(0, 60);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(484, 461);
        pnlBody.TabIndex = 3;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 9F);
        lblError.ForeColor = Color.FromArgb(200, 40, 40);
        lblError.Location = new Point(24, 408);
        lblError.Name = "lblError";
        lblError.Size = new Size(436, 32);
        lblError.TabIndex = 9;
        lblError.Visible = false;
        // 
        // chkAvailable
        // 
        chkAvailable.AutoSize = true;
        chkAvailable.Checked = true;
        chkAvailable.CheckState = CheckState.Checked;
        chkAvailable.FlatAppearance.BorderColor = Color.FromArgb(4, 159, 104);
        chkAvailable.FlatAppearance.CheckedBackColor = Color.FromArgb(14, 159, 104);
        chkAvailable.FlatStyle = FlatStyle.Flat;
        chkAvailable.Font = new Font("Segoe UI", 10F);
        chkAvailable.ForeColor = Color.FromArgb(30, 40, 35);
        chkAvailable.Location = new Point(24, 364);
        chkAvailable.Name = "chkAvailable";
        chkAvailable.Size = new Size(96, 27);
        chkAvailable.TabIndex = 8;
        chkAvailable.Text = "Available";
        chkAvailable.UseVisualStyleBackColor = true;
        // 
        // txtDescription
        // 
        txtDescription.BackColor = Color.FromArgb(231, 248, 243);
        txtDescription.BorderStyle = BorderStyle.FixedSingle;
        txtDescription.Font = new Font("Segoe UI", 10F);
        txtDescription.ForeColor = Color.FromArgb(30, 40, 35);
        txtDescription.Location = new Point(24, 270);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(436, 76);
        txtDescription.TabIndex = 7;
        // 
        // lblDescription
        // 
        lblDescription.AutoSize = true;
        lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDescription.ForeColor = Color.FromArgb(120, 140, 130);
        lblDescription.Location = new Point(24, 248);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(163, 20);
        lblDescription.TabIndex = 6;
        lblDescription.Text = "Description (optional)";
        // 
        // txtPrice
        // 
        txtPrice.BackColor = Color.FromArgb(231, 248, 243);
        txtPrice.BorderStyle = BorderStyle.FixedSingle;
        txtPrice.Font = new Font("Segoe UI", 10F);
        txtPrice.ForeColor = Color.FromArgb(30, 40, 35);
        txtPrice.Location = new Point(24, 194);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(160, 30);
        txtPrice.TabIndex = 5;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPrice.ForeColor = Color.FromArgb(120, 140, 130);
        lblPrice.Location = new Point(24, 172);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(78, 20);
        lblPrice.TabIndex = 4;
        lblPrice.Text = "Price (EG)";
        // 
        // cmbCategory
        // 
        cmbCategory.BackColor = Color.FromArgb(231, 248, 243);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FlatStyle = FlatStyle.Flat;
        cmbCategory.Font = new Font("Segoe UI", 10F);
        cmbCategory.ForeColor = Color.FromArgb(30, 40, 35);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(24, 118);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(436, 31);
        cmbCategory.TabIndex = 3;
        // 
        // lblCategory
        // 
        lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCategory.ForeColor = Color.FromArgb(120, 140, 130);
        lblCategory.Location = new Point(24, 96);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(110, 25);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category";
        // 
        // txtName
        // 
        txtName.BackColor = Color.FromArgb(231, 248, 243);
        txtName.BorderStyle = BorderStyle.FixedSingle;
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.ForeColor = Color.FromArgb(30, 40, 35);
        txtName.Location = new Point(24, 42);
        txtName.Name = "txtName";
        txtName.Size = new Size(436, 30);
        txtName.TabIndex = 1;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(120, 140, 130);
        lblName.Location = new Point(24, 20);
        lblName.Name = "lblName";
        lblName.Size = new Size(110, 20);
        lblName.TabIndex = 0;
        lblName.Text = "Product Name";
        // 
        // AddProductForm
        // 
        AcceptButton = btnSave;
        CancelButton = btnCancel;
        ClientSize = new Size(482, 573);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(panel1);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MaximumSize = new Size(500, 620);
        MinimizeBox = false;
        MinimumSize = new Size(500, 620);
        Name = "AddProductForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ProductForm";
        Load += AddProductForm_Load;
        panel1.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        ResumeLayout(false);


    }
    private Panel panel1;
    private Label lblTitle;
    private Panel pnlFooter;
    private Panel pnlBody;

    private Label lblName;
    private TextBox txtName;

    private Label lblCategory;
    private ComboBox cmbCategory;

    private Label lblPrice;
    private TextBox txtPrice;

    private Label lblDescription;
    private TextBox txtDescription;

    private CheckBox chkAvailable;
    private Label lblError;

    private Button btnSave;
    private Button btnCancel;
}
