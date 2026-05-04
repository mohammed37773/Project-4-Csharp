using RestaurantOS.Models;
using RestaurantOS.Services.Interfaces;

namespace RestWin.Forms;

public partial class EditProductForm : Form
{
  
    private static readonly Color PRIMARY = ColorTranslator.FromHtml("#0E9F68");
    private static readonly Color LIGHT_BG = ColorTranslator.FromHtml("#E7F8F3");
    private static readonly Color WHITE = Color.White;
    private static readonly Color TEXT_DARK = Color.FromArgb(30, 40, 35);
    private static readonly Color TEXT_GRAY = Color.FromArgb(120, 140, 130);
    private static readonly Color BORDER = Color.FromArgb(200, 230, 218);
    private static readonly Color BTN_CANCEL = Color.FromArgb(240, 240, 240);
    private static readonly Color BTN_CANCEL_T = Color.FromArgb(80, 90, 85);

 
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly Product _product;         

   
    private TextBox txtName = null!;
    private ComboBox cmbCategory = null!;
    private TextBox txtPrice = null!;
    private TextBox txtDescription = null!;
    private CheckBox chkAvailable = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private Label lblError = null!;

 
    public EditProductForm(Product product,
                           IProductService productService,
                           ICategoryService categoryService)
    {
        _product = product;
        _productService = productService;
        _categoryService = categoryService;

        InitializeComponent();
        _ = LoadFormAsync();          
    }

   
    private async Task LoadFormAsync()
    {
        try
        {
            var categories = await _categoryService.GetAllAsync();

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

      
            txtName.Text = _product.Name;
            txtPrice.Text = _product.Price.ToString("0.##");
            txtDescription.Text = _product.Description ?? string.Empty;
            chkAvailable.Checked = _product.IsAvailable;

         
            cmbCategory.SelectedValue = _product.CategoryId;
        }
        catch (Exception ex)
        {
            ShowError($" خطأ أثناء تحميل الداتا: {ex.Message}");
        }
    }

 
    private async void btnSave_Click(object sender, EventArgs e)
    {
        HideError();

        // Validate
        if (string.IsNullOrWhiteSpace(txtName.Text))
        { ShowError("اسم المنتج مطلوب"); return; }

        if (cmbCategory.SelectedValue is not int categoryId)
        { ShowError("اختار النوع"); return; }

        if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
        { ShowError("السعر يجب أن يكون رقم موجب"); return; }

      
        bool nameExists = await _productService.NameExistsAsync(
            txtName.Text.Trim(), categoryId, excludeId: _product.Id);
        if (nameExists)
        { ShowError("يوجد منتج بنفس الاسم في نفس النوع "); return; }

     
        _product.Name = txtName.Text.Trim();
        _product.CategoryId = categoryId;
        _product.Price = price;
        _product.Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                   ? null
                                   : txtDescription.Text.Trim();
        _product.IsAvailable = chkAvailable.Checked;

        try
        {
            SetSavingState(true);
            await _productService.UpdateAsync(_product);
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

 
    private void ShowError(string msg)
    {
        lblError.Text = "⚠  " + msg;
        lblError.Visible = true;
    }

    private void HideError() => lblError.Visible = false;

    private void SetSavingState(bool saving)
    {
        btnSave.Enabled = !saving;
        btnSave.Text = saving ? "جارٍ الحفظ…" : "Save Product";
    }
}
