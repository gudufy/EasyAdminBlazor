using EasyAdminBlazor;
using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace EasyAdminBlazorDemo.Services;

/// <summary>
/// 服务项目
/// </summary>
[Table(Name = "service")]
public partial class Service : EntityFull
{
    /// <summary>
    /// 服务名称
    /// </summary>
    [DisplayName("服务名称")]
    [Column(StringLength = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 图标（FontAwesome 类名，如 fa-solid fa-gears）
    /// </summary>
    [DisplayName("图标")]
    [Column(StringLength = 100)]
    public string Icon { get; set; } = string.Empty;

    /// <summary>
    /// 图片
    /// </summary>
    [DisplayName("图片")]
    [Column(StringLength = 400)]
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// 摘要
    /// </summary>
    [DisplayName("摘要")]
    [Column(StringLength = 500)]
    public string Excerpt { get; set; } = string.Empty;

    /// <summary>
    /// 详情
    /// </summary>
    [DisplayName("详情")]
    [Column(StringLength = -2)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 排序
    /// </summary>
    [DisplayName("排序")]
    public int Sort { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    [DisplayName("是否启用")]
    public bool IsEnable { get; set; } = true;
}
