// 新闻详情页 PageModel（corporate 模板）：分类展示 + 评论区（验证码 + IBaseRepository 入库，审核后展示）。
// ADAPT: 实体类型、评论字段、CaptchaService 注入方式。
using EasyAdminBlazor;
using EasyAdminBlazorDemo.Blog;
using FreeSql;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EasyAdminBlazorDemo.Pages;

public class NewsDetailModel(
    IBaseRepository<Article> articleRepository,
    IBaseRepository<Comment> commentRepository,
    CaptchaService captchaService) : PageModel
{
    public Article? Article { get; set; }
    public List<Comment> Comments { get; set; } = [];

    [BindProperty]
    public CommentInput Input { get; set; } = new();

    public async Task OnGet(long id)
    {
        Article = await articleRepository.Select
            .Where(x => x.Id == id && x.IsAudit)
            .Include(x => x.Classify)
            .FirstAsync();

        if (Article != null)
        {
            await articleRepository.UpdateDiy
                .Set(x => x.ViewHits + 1)
                .Where(x => x.Id == id)
                .ExecuteAffrowsAsync();

            Comments = await commentRepository.Select
                .Where(x => x.ArticleId == id && x.IsAudit)
                .OrderByDescending(x => x.CreatedTime)
                .Take(100)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostAsync(long id)
    {
        if (!ModelState.IsValid)
        {
            await OnGet(id);
            return Page();
        }

        if (!captchaService.ValidateCaptcha(Input.CaptchaId, Input.CaptchaText))
        {
            ModelState.AddModelError("Input.CaptchaText", "验证码不正确，请刷新后重试");
            await OnGet(id);
            return Page();
        }

        var article = await articleRepository.Select
            .Where(x => x.Id == id && x.IsAudit)
            .FirstAsync();
        if (article == null)
        {
            return NotFound();
        }

        await commentRepository.InsertAsync(new Comment
        {
            ArticleId = id,
            Text = Input.Text,
            IsAudit = false,
            CreatedUserName = Input.Name
        });

        await articleRepository.UpdateDiy
            .Set(x => x.CommentQuantity + 1)
            .Where(x => x.Id == id)
            .ExecuteAffrowsAsync();

        TempData["CommentSuccess"] = "评论已提交，审核通过后会展示。";
        return RedirectToPage(new { id });
    }

    public class CommentInput
    {
        [Required(ErrorMessage = "请输入昵称")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入评论内容")]
        [StringLength(500, ErrorMessage = "评论内容不能超过 500 字")]
        public string Text { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入验证码")]
        [StringLength(4)]
        public string CaptchaText { get; set; } = string.Empty;

        public string CaptchaId { get; set; } = string.Empty;
    }
}
