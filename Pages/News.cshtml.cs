// 新闻列表页 PageModel（corporate 模板）：分类筛选 + 分页。 ADAPT: 实体类型、筛选条件、分页大小。
using EasyAdminBlazorDemo.Blog;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

public class NewsModel(
    IBaseRepository<Article> articleRepository,
    IBaseRepository<Classify> classifyRepository) : PageModel
{
    public List<Classify> Classifies { get; set; } = [];
    public List<Article> News { get; set; } = [];
    public int PageIndex { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public long? ClassifyId { get; set; }

    public async Task OnGet(long? classifyId = null, int pageIndex = 1, int pageSize = 10)
    {
        ClassifyId = classifyId;
        PageIndex = Math.Max(1, pageIndex);
        Classifies = await classifyRepository.Select
            .OrderBy(x => x.SortCode)
            .ToListAsync();

        var select = articleRepository.Select
            .Where(x => x.IsAudit)
            .OrderByDescending(x => x.CreatedTime);

        if (classifyId.HasValue)
        {
            select = select.Where(x => x.ClassifyId == classifyId);
        }

        var total = await select.CountAsync();
        TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        News = await select
            .Include(x => x.Classify)
            .Skip((PageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
