using RestaurantOS.Data;
using RestaurantOS.Services.Implementations;
using RestWin.Forms;

namespace RestWin;

internal static class Program
{
    [STAThread]
    static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        var db = new RestaurantDbContext();
        var productService = new ProductService(db);
        var categoryService = new CategoryService(db);

        //        var product = (await productService.GetAllAsync()).FirstOrDefault();
        //var product = await productService.GetByIdAsync(1);


        //// Test Add Mode
        //var addForm = new AddProductForm(productService, categoryService);
        //Application.Run(addForm);

        // Test Edit Mode
        var product = await productService.GetByIdAsync(1);
        if (product != null)
        {
            var editForm = new AddProductForm(productService, categoryService, product);
            Application.Run(editForm);
        }
        // var form = new EditProductForm(product, productService, categoryService);
        //var addForm = new AddProductForm(productService, categoryService);
        //Application.Run(addForm);
    }
}
