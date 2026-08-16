// 服务详情页 PageModel（corporate 模板）。 ADAPT: 实体类型、查询条件。
using EasyAdminBlazorDemo.Services;
using FreeSql;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EasyAdminBlazorDemo.Pages;

public class ServiceDetailModel(IBaseRepository<Service> serviceRepository) : PageModel
{
    public Service? Service { get; set; }

    public async Task OnGet(long id)
    {
        Service = await serviceRepository.Select
            .Where(x => x.Id == id && x.IsEnable)
            .FirstAsync();
    }
}
