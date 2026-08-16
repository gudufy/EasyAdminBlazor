// 前台详情页 PageModel（corporate 模板）。
// ADAPT: 命名空间、实体类型、查询条件。
using EasyAdminBlazorDemo.Products;
using FreeSql;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

public class ProductDetailModel(IBaseRepository<Product> productRepository) : PageModel
{
    public Product? Product { get; set; }

    public async Task OnGet(long id)
    {
        Product = await productRepository.Select
            .Where(x => x.Id == id && x.IsOnSale)
            .FirstAsync();
    }
}
