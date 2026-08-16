using EasyAdminBlazor;
using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace EasyAdminBlazorDemo.Products;

/// <summary>
/// 产品
/// </summary>
[Table(Name = "product")]
public partial class Product : EntityFull
{
    /// <summary>
    /// 产品名称
    /// </summary>
    [DisplayName("产品名称")]
    [Column(StringLength = 100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 产品图片
    /// </summary>
    [DisplayName("产品图片")]
    [Column(StringLength = 400)]
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// 价格
    /// </summary>
    [DisplayName("价格")]
    [Column(Precision = 10, Scale = 2)]
    public decimal Price { get; set; }

    /// <summary>
    /// 库存
    /// </summary>
    [DisplayName("库存")]
    public int Stock { get; set; }

    /// <summary>
    /// 摘要
    /// </summary>
    [DisplayName("摘要")]
    [Column(StringLength = 500)]
    public string Excerpt { get; set; } = string.Empty;

    /// <summary>
    /// 产品详情
    /// </summary>
    [DisplayName("产品详情")]
    [Column(StringLength = -2)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 是否上架
    /// </summary>
    [DisplayName("是否上架")]
    public bool IsOnSale { get; set; } = true;
}
