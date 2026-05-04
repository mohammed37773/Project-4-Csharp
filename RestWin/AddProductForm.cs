using RestaurantOS.Models;
using RestaurantOS.Services.Interfaces;

namespace RestWin.Forms;

public partial class AddProductForm : Form
{
    // ── الألوان ──────────────────────────────────────────────────────
    private static readonly Color PRIMARY = ColorTranslator.FromHtml("#0E9F68");
    private static readonly Color LIGHT_BG = ColorTranslator.FromHtml("#E7F8F3");
    private static readonly Color WHITE = Color.White;
    private static readonly Color TEXT_DARK = Color.FromArgb(30, 40, 35);
    private static readonly Color TEXT_GRAY = Color.FromArgb(120, 140, 130);
    private static readonly Color BORDER = Color.FromArgb(200, 230, 218);
    private static readonly Color BTN_CANCEL = Color.FromArgb(240, 240, 240);
    private static readonly Color BTN_CANCEL_T = Color.FromArgb(80, 90, 85);

    // ── السيرفيسيز ───────────────────────────────────────────────────
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    // ── المنتج اللي اتضاف (بيترجع للداشبورد بعد الحفظ) ─────────────
    public Product? AddedProduct { get; private set; }

    // ── Controls ─────────────────────────────────────────────────────
    private TextBox txtName = null!;
    private ComboBox cmbCategory = null!;
    private TextBox txtPrice = null!;
    private TextBox txtDescription = null!;
    private CheckBox chkAvailable = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private Label lblError = null!;

    // ── Constructor ──────────────────────────────────────────────────
    public AddProductForm(IProductService productService,
                          ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;

        InitializeComponent();
        _ = LoadCategoriesAsync();
    }

    // ── تحميل الكاتيجوريز ────────────────────────────────────────────
    private async Task LoadCategoriesAsync()
    {
        try
        {
            var categories = await _categoryService.GetAllAsync();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
        }
        catch (Exception ex)
        {
            ShowError($"خطأ في تحميل الكاتيجوريز: {ex.Message}");
        }
    }

    // ── حفظ المنتج الجديد ────────────────────────────────────────────
    private async void btnSave_Click(object sender, EventArgs e)
    {
        HideError();

        // Validation
        if (string.IsNullOrWhiteSpace(txtName.Text))
        { ShowError("اسم المنتج مطلوب."); return; }

        if (cmbCategory.SelectedValue is not int categoryId)
        { ShowError("اختار الكاتيجوري."); return; }

        if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
        { ShowError("السعر يجب أن يكون رقم موجب."); return; }

        // تأكد مفيش منتج بنفس الاسم في نفس الكاتيجوري
        bool exists = await _productService.NameExistsAsync(txtName.Text.Trim(), categoryId);
        if (exists)
        { ShowError("يوجد منتج بنفس الاسم في هذه الكاتيجوري."); return; }

        // بناء الـ Product object
        var newProduct = new Product
        {
            Name = txtName.Text.Trim(),
            CategoryId = categoryId,
            Price = price,
            Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                              ? null
                              : txtDescription.Text.Trim(),
            IsAvailable = chkAvailable.Checked,
            CreatedAt = DateTime.Now
        };

        try
        {
            SetSavingState(true);
            AddedProduct = await _productService.AddAsync(newProduct);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            ShowError($"فشل الحفظ: {ex.Message}");
            SetSavingState(false);
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── Helpers ──────────────────────────────────────────────────────
    private void ShowError(string msg)
    {
        lblError.Text = "⚠  " + msg;
        lblError.Visible = true;
    }

    private void HideError() => lblError.Visible = false;

    private void SetSavingState(bool saving)
    {
        btnSave.Enabled = !saving;
        btnSave.Text = saving ? "جارٍ الحفظ…" : "Add Product";
    }
}
