using EasyAdminBlazor.Cms;

namespace EasyAdminBlazorDemo.Pages;

public static class DemoCmsContentTypes
{
    public const string Home = "home";
    public const string Contact = "contact";
    public const string Services = "services";
    public const string Products = "products";
    public const string News = "news";
    public const string NewsComments = "newsComments";
    public const string Privacy = "privacy";

    /// <summary>
    /// 旧站点 /Product/{id}、/Service/{id}、/News/{id} 迁移到 CMS 时使用的 Slug 前缀。
    /// </summary>
    public static string? LegacySlug(string contentType, long id)
    {
        return contentType switch
        {
            Services => $"service-{id}",
            Products => $"product-{id}",
            News => $"news-{id}",
            _ => null
        };
    }
}


/// <summary>
/// 读取 CMS 自定义字段；CMS 管理员可能把布尔字段保存为 true/false 或 1/0。
/// </summary>
public static class DemoCmsValueExtensions
{
    public static bool GetFlag(this CmsItemView item, string key)
    {
        return item.GetBool(key) || (int.TryParse(item.Get(key), out var value) && value != 0);
    }
}
