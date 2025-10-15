using Microsoft.AspNetCore.Mvc;
using MyProject.Controllers;
using MyProject.Products;
using System.Threading.Tasks;

namespace MyProject.Web.Controllers
{
    public class ProductController : MyProjectControllerBase
    {
        private readonly ProductAppService _productAppService;

        public ProductController(ProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _productAppService.getAllAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] string name, [FromForm] decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Json(new { success = false, message = "Tên sản phẩm không được để trống!" });

            await _productAppService.CreatAsync(name, price);
            return Json(new { success = true, message = "✅ Thêm sản phẩm thành công!" });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _productAppService.DeleteAsync(id);
            return Json(new { success = true, message = "🗑️ Đã xóa sản phẩm thành công!" });
        }
    }
}
