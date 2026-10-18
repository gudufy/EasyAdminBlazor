// 前台产品列表页 PageModel（corporate 模板）。
// ADAPT: 命名空间、实体类型、筛选条件、排序字段。
using EasyAdminBlazor.Cms;
using EasyAdminBlazorDemo.Products;
using FreeSql;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

[CmsPage(
    PageName = "产品",
    Kind = CmsPageKind.DataList,
    ContentType = DemoCmsContentTypes.Products,
    Sort = 30,
    HasSeo = true,
    Fields = new[]
    {
        "price:价格:number",
        "stock:库存:number"
    })]
public class ProductsModel(ICmsContentService cms) : PageModel
{
    public List<CmsItemView> Products { get; set; } = [];
    public long TotalCount { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

    public async Task OnGet(int pageIndex = 1, int pageSize = 12)
    {
        PageSize = pageSize < 1 ? 12 : pageSize;
        var page = await cms.GetItemsPageAsync(
            DemoCmsContentTypes.Products,
            pageIndex: pageIndex,
            pageSize: PageSize,
            onlyAudit: true,
            orderBy: "sort desc,id desc");

        Products = page.Items;
        TotalCount = page.TotalCount;
        PageIndex = page.PageIndex;
    }
}
