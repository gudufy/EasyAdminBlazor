// 联系方式页 PageModel（corporate 模板）：验证码校验 + IBaseRepository 插入 Feedback。
// ADAPT: 实体类型、留言字段、CaptchaService 注入方式。
using EasyAdminBlazor;
using EasyAdminBlazor.Cms;
using EasyAdminBlazorDemo.Feedbacks;
using FreeSql;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EasyAdminBlazorDemo.Pages;

[CmsPage(
    PageName = "联系我们",
    Kind = CmsPageKind.OnlyElement,
    Sort = 40)]
public class ContactModel(IBaseRepository<Feedback> feedbackRepository, CaptchaService captchaService) : PageModel
{
    [BindProperty]
    public FeedbackInput Feedback { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!captchaService.ValidateCaptcha(Feedback.CaptchaId, Feedback.CaptchaText))
        {
            ModelState.AddModelError("Feedback.CaptchaText", "验证码不正确，请刷新后重试");
            return Page();
        }

        await feedbackRepository.InsertAsync(new Feedback
        {
            Name = Feedback.Name,
            Phone = Feedback.Phone ?? string.Empty,
            Email = Feedback.Email ?? string.Empty,
            Subject = Feedback.Subject ?? string.Empty,
            Content = Feedback.Content,
            IsRead = false
        });

        TempData["Success"] = "留言提交成功，我们会尽快与您联系！";
        return RedirectToPage();
    }

    public class FeedbackInput
    {
        [Required(ErrorMessage = "请输入姓名")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Phone { get; set; }

        [EmailAddress(ErrorMessage = "邮箱格式不正确")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "请输入留言内容")]
        [StringLength(2000, ErrorMessage = "留言内容不能超过 2000 字")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "请输入验证码")]
        [StringLength(4)]
        public string CaptchaText { get; set; } = string.Empty;

        public string CaptchaId { get; set; } = string.Empty;
    }
}
