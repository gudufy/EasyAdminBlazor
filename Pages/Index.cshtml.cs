// 企业站首页 PageModel（corporate 模板）。
// ADAPT: 实体类型（产品/服务/新闻）、取数数量、筛选条件。
using EasyAdminBlazor.Cms;
using EasyAdminBlazorDemo.Blog;
using EasyAdminBlazorDemo.Products;
using EasyAdminBlazorDemo.Services;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

[CmsPage(
    PageName = "首页",
    Route = "/",
    Kind = CmsPageKind.OnlyElement,
    Sort = 10)]
public class IndexModel(ICmsContentService cms) : PageModel
{
    public List<CmsItemView> Services { get; set; } = [];
    public List<CmsItemView> Products { get; set; } = [];
    public List<CmsItemView> News { get; set; } = [];

    public async Task OnGet()
    {
        Services = await cms.GetItemsAsync(
            DemoCmsContentTypes.Services,
            take: 3,
            onlyAudit: true,
            orderBy: "sort desc,createdTime desc");

        Products = await cms.GetItemsAsync(
            DemoCmsContentTypes.Products,
            take: 6,
            onlyAudit: true,
            orderBy: "createdTime desc");

        News = await cms.GetItemsAsync(
            DemoCmsContentTypes.News,
            take: 5,
            onlyAudit: true,
            orderBy: "createdTime desc");
    }
}
