// 服务列表页 PageModel（corporate 模板）。 ADAPT: 实体类型、排序字段。
using EasyAdminBlazorDemo.Services;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

public class ServicesModel(IBaseRepository<Service> serviceRepository) : PageModel
{
    public List<Service> Services { get; set; } = [];

    public async Task OnGet()
    {
        Services = await serviceRepository.Select
            .Where(x => x.IsEnable)
            .OrderBy(x => x.Sort).OrderByDescending(x => x.CreatedTime)
            .ToListAsync();
    }
}
