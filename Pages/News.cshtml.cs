// 新闻列表页 PageModel（corporate 模板）：分类筛选 + 分页。 ADAPT: 实体类型、筛选条件、分页大小。
using EasyAdminBlazor.Cms;
using EasyAdminBlazorDemo.Blog;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

[CmsPage(
    PageName = "资讯",
    Kind = CmsPageKind.DataListWithCategory,
    ContentType = DemoCmsContentTypes.News,
    Sort = 50,
    HasSeo = true,
    Fields = new[]
    {
        "source:来源:text",
        "recommend:推荐:bool",
        "isStickie:置顶:bool",
        "commentable:允许评论:bool"
    })]
public class NewsModel(ICmsContentService cms, ICmsCommentService commentsService) : PageModel
{
    public List<CmsCategoryView> Categories { get; set; } = [];
    public List<CmsItemView> News { get; set; } = [];
    public Dictionary<long, int> CommentCounts { get; set; } = [];
    public int PageIndex { get; set; } = 1;
    public long? CategoryId { get; set; }
    public int PageSize { get; set; } = 10;
    public int TotalPages { get; set; }

    public async Task OnGet(long? categoryId = null, int pageIndex = 1)
    {
        CategoryId = categoryId;
        Categories = await cms.GetCategoriesAsync(DemoCmsContentTypes.News);
        var page = await cms.GetItemsPageAsync(
            DemoCmsContentTypes.News,
            categoryId,
            pageIndex: Math.Max(1, pageIndex),
            pageSize: PageSize,
            onlyAudit: true,
            orderBy: "createdTime desc");

        News = page.Items;
        PageIndex = page.PageIndex;
        TotalPages = page.TotalPages;
        CommentCounts = await commentsService.CountApprovedByContentIdsAsync(
            DemoCmsContentTypes.News,
            News.Select(a => a.Id));
    }
}
