using EasyAdminBlazor;
using FreeSql.DataAnnotations;
using System.ComponentModel;

namespace EasyAdminBlazorDemo.Feedbacks;

/// <summary>
/// 留言反馈
/// </summary>
[Table(Name = "feedback")]
public partial class Feedback : EntityFull
{
    /// <summary>
    /// 姓名
    /// </summary>
    [DisplayName("姓名")]
    [Column(StringLength = 50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 联系电话
    /// </summary>
    [DisplayName("联系电话")]
    [Column(StringLength = 30)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱
    /// </summary>
    [DisplayName("邮箱")]
    [Column(StringLength = 100)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 主题
    /// </summary>
    [DisplayName("主题")]
    [Column(StringLength = 100)]
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 留言内容
    /// </summary>
    [DisplayName("留言内容")]
    [Column(StringLength = 2000)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 是否已读
    /// </summary>
    [DisplayName("是否已读")]
    public bool IsRead { get; set; }
}
