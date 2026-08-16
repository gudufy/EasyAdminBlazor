// 企业站首页 PageModel（corporate 模板）。
// ADAPT: 实体类型（产品/服务/新闻）、取数数量、筛选条件。
using EasyAdminBlazorDemo.Blog;
using EasyAdminBlazorDemo.Products;
using EasyAdminBlazorDemo.Services;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

public class IndexModel(
    IBaseRepository<Product> productRepository,
    IBaseRepository<Service> serviceRepository,
    IBaseRepository<Article> articleRepository) : PageModel
{
    public List<Service> Services { get; set; } = [];
    public List<Product> Products { get; set; } = [];
    public List<Article> News { get; set; } = [];

    public async Task OnGet()
    {
        Services = await serviceRepository.Select
            .Where(x => x.IsEnable)
            .OrderBy(x => x.Sort).OrderByDescending(x => x.CreatedTime)
            .Take(3)
            .ToListAsync();

        Products = await productRepository.Select
            .Where(x => x.IsOnSale)
            .OrderByDescending(x => x.CreatedTime)
            .Take(6)
            .ToListAsync();

        News = await articleRepository.Select
            .Where(x => x.IsAudit)
            .OrderByDescending(x => x.CreatedTime)
            .Take(5)
            .ToListAsync();
    }
}
