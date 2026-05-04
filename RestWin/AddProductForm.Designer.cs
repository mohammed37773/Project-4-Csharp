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
        this.Text            = "Add New Product";
        this.Size            = new Size(500, 620);
        this.MinimumSize     = new Size(500, 620);
        this.MaximumSize     = new Size(500, 620);
        this.StartPosition   = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox     = false;
        this.MinimizeBox     = false;
        this.BackColor       = WHITE;
        this.Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.RightToLeft     = RightToLeft.No;

        // ── Header ──────────────────────────────────────────────────
        var pnlHeader = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 60,
            BackColor = PRIMARY,
        };
        var lblTitle = new Label
        {
            Text      = "Add New Product",
            ForeColor = WHITE,
            Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
            AutoSize  = false,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(20, 0, 0, 0)
        };
        pnlHeader.Controls.Add(lblTitle);

        // ── Footer ──────────────────────────────────────────────────
        var pnlFooter = new Panel
        {
            Dock      = DockStyle.Bottom,
            Height    = 68,
            BackColor = LIGHT_BG,
        };

        btnSave = new Button
        {
            Text      = "Add Product",
            Size      = new Size(150, 42),
            Location  = new Point(20, 13),
            FlatStyle = FlatStyle.Flat,
            BackColor = PRIMARY,
            ForeColor = WHITE,
            Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize         = 0;
        btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(10, 140, 90);
        btnSave.Click += btnSave_Click;

        btnCancel = new Button
        {
            Text      = "Close",
            Size      = new Size(90, 42),
            Location  = new Point(178, 13),
            FlatStyle = FlatStyle.Flat,
            BackColor = BTN_CANCEL,
            ForeColor = BTN_CANCEL_T,
            Font      = new Font("Segoe UI", 10f),
            Cursor    = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize  = 1;
        btnCancel.FlatAppearance.BorderColor = BORDER;
        btnCancel.Click += btnCancel_Click;

        pnlFooter.Controls.AddRange(new Control[] { btnSave, btnCancel });

        // ── Body ────────────────────────────────────────────────────
        var pnlBody = new Panel
        {
            Location  = new Point(0, 60),
            Size      = new Size(484, 461),
            BackColor = WHITE,
        };

        int x         = 24;
        int y         = 20;
        const int GAP = 14;
        const int LH  = 18;
        const int CH  = 36;
        const int FW  = 436;

        // Product Name
        var lblName = MakeLabel("Product Name", x, y);   y += LH + 4;
        txtName     = MakeTextBox(x, y, FW);             y += CH + GAP;

        // Category
        var lblCat  = MakeLabel("Category", x, y);       y += LH + 4;
        cmbCategory = new ComboBox
        {
            Location      = new Point(x, y),
            Size          = new Size(FW, CH),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle     = FlatStyle.Flat,
            BackColor     = LIGHT_BG,
            ForeColor     = TEXT_DARK,
            Font          = new Font("Segoe UI", 10f),
        };
        y += CH + GAP;

        // Price
        var lblPrice = MakeLabel("Price ($)", x, y);     y += LH + 4;
        txtPrice     = MakeTextBox(x, y, 160);           y += CH + GAP;

        // Description
        var lblDesc    = MakeLabel("Description  (optional)", x, y); y += LH + 4;
        txtDescription = new TextBox
        {
            Location    = new Point(x, y),
            Size        = new Size(FW, 76),
            Multiline   = true,
            BackColor   = LIGHT_BG,
            ForeColor   = TEXT_DARK,
            Font        = new Font("Segoe UI", 10f),
            BorderStyle = BorderStyle.FixedSingle,
            ScrollBars  = ScrollBars.Vertical
        };
        y += 76 + GAP;

        // Available
        chkAvailable = new CheckBox
        {
            Text      = "Available",
            Location  = new Point(x, y),
            AutoSize  = true,
            Checked   = true,   // افتراضي: متاح
            Font      = new Font("Segoe UI", 10f),
            ForeColor = TEXT_DARK,
            FlatStyle = FlatStyle.Flat
        };
        chkAvailable.FlatAppearance.CheckedBackColor = PRIMARY;
        chkAvailable.FlatAppearance.BorderColor      = PRIMARY;
        y += 30 + GAP;

        // Error
        lblError = new Label
        {
            Location  = new Point(x, y),
            Size      = new Size(FW, 32),
            ForeColor = Color.FromArgb(200, 40, 40),
            Font      = new Font("Segoe UI", 9f),
            Visible   = false,
            AutoSize  = false
        };

        pnlBody.Controls.AddRange(new Control[]
        {
            lblName, txtName,
            lblCat,  cmbCategory,
            lblPrice, txtPrice,
            lblDesc,  txtDescription,
            chkAvailable,
            lblError
        });

        // ── ترتيب الإضافة للفورم (مهم) ──────────────────────────────
        this.Controls.Add(pnlFooter);
        this.Controls.Add(pnlHeader);
        this.Controls.Add(pnlBody);

        this.AcceptButton = btnSave;
        this.CancelButton = btnCancel;
    }

    private static Label MakeLabel(string text, int x, int y)
        => new Label
        {
            Text      = text,
            Location  = new Point(x, y),
            AutoSize  = true,
            Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = TEXT_GRAY
        };

    private static TextBox MakeTextBox(int x, int y, int width)
        => new TextBox
        {
            Location    = new Point(x, y),
            Size        = new Size(width, 36),
            BackColor   = LIGHT_BG,
            ForeColor   = TEXT_DARK,
            Font        = new Font("Segoe UI", 10f),
            BorderStyle = BorderStyle.FixedSingle
        };
}
