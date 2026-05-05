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


    // ── Controls ─────────────────────────────────────────────────────
    //private TextBox txtName = null!;
    //private ComboBox cmbCategory = null!;
    //private TextBox txtPrice = null!;
    //private TextBox txtDescription = null!;
    //private CheckBox chkAvailable = null!;
    //private Button btnSave = null!;
    //private Button btnCancel = null!;
    //private Label lblError = null!;

   
   
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

       
        private readonly Product? _editProduct; 

        public Product? SavedProduct { get; private set; }


        public AddProductForm(IProductService productService, ICategoryService categoryService)
            : this(productService, categoryService, null) { }

     
        public AddProductForm(IProductService productService,
                              ICategoryService categoryService,
                              Product? editProduct)
        {
            _productService = productService;
            _categoryService = categoryService;
            _editProduct = editProduct;

            InitializeComponent();
            _ = LoadCategoriesAsync();
        }


    private async Task LoadCategoriesAsync()
    {
        var categories = await _categoryService.GetAllAsync();
        cmbCategory.DataSource = categories;
        cmbCategory.DisplayMember = "Name";
        cmbCategory.ValueMember = "Id";

       
        if (_editProduct != null)
        {
            txtName.Text = _editProduct.Name;
            txtPrice.Text = _editProduct.Price.ToString();
            txtDescription.Text = _editProduct.Description ?? "";
            chkAvailable.Checked = _editProduct.IsAvailable;
            cmbCategory.SelectedValue = _editProduct.CategoryId;

     
            lblTitle.Text = " Edit Product";
            btnSave.Text = "Save Changes";
            this.Text = "Edit Product";
        }
        else
        {
            lblTitle.Text = " Add Product";
            btnSave.Text = "Add Product";
        }
    }

   
private async void btnSave_Click(object sender, EventArgs e)
{
    HideError();
    
    if (string.IsNullOrWhiteSpace(txtName.Text)) { ShowError("اسم المنتج مطلوب."); return; }
    if (cmbCategory.SelectedValue is not int categoryId) { ShowError("اختار الكاتيجوري."); return; }
    if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0) { ShowError("السعر يجب أن يكون رقم موجب."); return; }

 
    int? excludeId = _editProduct?.Id;
    bool exists = await _productService.NameExistsAsync(txtName.Text.Trim(), categoryId, excludeId);
    if (exists) { ShowError("يوجد منتج بنفس الاسم في هذه الكاتيجوري."); return; }

    try
    {
        SetSavingState(true);

        if (_editProduct == null)
        {
            //  ADD  
            var newProduct = new Product
            {
                Name = txtName.Text.Trim(),
                CategoryId = categoryId,
                Price = price,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
                IsAvailable = chkAvailable.Checked,
                CreatedAt = DateTime.Now
            };
            SavedProduct = await _productService.AddAsync(newProduct);
        }
        else
        {
            //  EDIT MODE 
            _editProduct.Name = txtName.Text.Trim();
            _editProduct.CategoryId = categoryId;
            _editProduct.Price = price;
            _editProduct.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
            _editProduct.IsAvailable = chkAvailable.Checked;

            SavedProduct = await _productService.UpdateAsync(_editProduct);
        }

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

    private void AddProductForm_Load(object sender, EventArgs e)
    {

    }

    private void lblTitle_Click(object sender, EventArgs e)
    {

    }

    private void btnSave_Click_1(object sender, EventArgs e)
    {

    }

 

}
