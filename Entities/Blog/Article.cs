using EasyAdminBlazor;
using FreeSql.DataAnnotations;
using Newtonsoft.Json;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EasyAdminBlazorDemo.Blog
{
    /// <summary>
    /// 随笔
    /// </summary>
    [Table(Name = "blog_article")]
    public partial class Article : EntityModified
    {
        /// <summary>
        /// 随笔专栏
        /// </summary>
        [DisplayName("随笔专栏")]
        [Required]
        public long? ClassifyId { get; set; }

        public Classify Classify { get; set; } = default!;

        /// <summary>
        /// 标题
        /// </summary>
        [Column(StringLength = 200)]
        [DisplayName("标题")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 关键字
        /// </summary>
        [Column(StringLength = 400)]
        [DisplayName("关键字")]
        public string Keywords { get; set; } = string.Empty;

        /// <summary>
        /// 来源
        /// </summary>
        [Column(StringLength = 400)]
        [DisplayName("来源")]
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// 摘要
        /// </summary>
        [Column(StringLength = 500)]
        [DisplayName("摘要")]
        public string Excerpt { get; set; } = string.Empty;

        /// <summary>
        /// 正文
        /// </summary>
        [Column(StringLength = -2)]
        [DisplayName("正文")]
        [Required]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// 浏览量
        /// </summary>
        [DisplayName("浏览量")]
        public int ViewHits { get; set; }

        /// <summary>
        /// 评论数量
        /// </summary>
        [DisplayName("评论数量")]
        public int CommentQuantity { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        [Column(StringLength = 400)]
        [DisplayName("缩略图")]
        public string Thumbnail { get; set; } = string.Empty;

        /// <summary>
        /// 是否审核
        /// </summary>
        [DisplayName("是否审核")]
        public bool IsAudit { get; set; }

        /// <summary>
        /// 是否推荐
        /// </summary>
        [DisplayName("是否推荐")]
        public bool Recommend { get; set; }

        /// <summary>
        /// 是否置顶
        /// </summary>
        [DisplayName("是否置顶")]
        public bool IsStickie { get; set; }

        /// <summary>
        /// 随笔类型
        /// </summary>
        [DisplayName("随笔类型")]
        [Column(Name ="article_type")]
        public ArticleType ArticleType { get; set; }

        /// <summary>
        /// 字数
        /// </summary>
        [DisplayName("字数")]
        public long WordNumber { get; set; }

        /// <summary>
        /// 阅读时长
        /// </summary>
        [DisplayName("阅读时长")]
        public long ReadingTime { get; set; }

        /// <summary>
        /// 开启评论
        /// </summary>
        [DisplayName("开启评论")]
        public bool Commentable { get; set; } = true;

        public DateTime? PublishTime { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// 随笔类型
    /// </summary>
    [Flags]
    public enum ArticleType
    {
        原创= 1,
        转载 = 2,
        翻译 = 4,
    }
}
