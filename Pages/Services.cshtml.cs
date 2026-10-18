// 服务列表页 PageModel（corporate 模板）。 ADAPT: 实体类型、排序字段。
using EasyAdminBlazor.Cms;
using EasyAdminBlazorDemo.Services;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

[CmsPage(
    PageName = "服务",
    Route = "/Services",
    Kind = CmsPageKind.DataList,
    ContentType = DemoCmsContentTypes.Services,
    Sort = 20,
    HasSeo = true,
    Fields = new[]
    {
        "icon:图标:text"
    })]
public class ServicesModel(ICmsContentService cms) : PageModel
{
    public List<CmsItemView> Services { get; set; } = [];

    public async Task OnGet()
    {
        Services = await cms.GetItemsAsync(DemoCmsContentTypes.Services, take: 100, onlyAudit: true, orderBy: "sort desc,createdTime desc");
    }
}
