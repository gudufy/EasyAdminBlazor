using EasyAdminBlazor;
using EasyAdminBlazorDemo;
using EasyAdminBlazorDemo.Components;
using FreeSql;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.AddEasyAdminBlazor(new EasyAdminBlazorOptions
{
    CopyRight = "Copyright © 2025-2026 EasyAdminBlazor. All rights reserved.",    // 版权信息，显示在登录页和后台页脚
    EnableLoginCaptcha = true,
    EnableLocalization = true,
    EnableMessage = true,
    ShowHelp = false,
    AesKey = "AesKeyPlaceholder",    // AES加密密钥，长度32个字符
    AdminRouteSecret = "P0oVE6Di",   // 访问后台需带安全码，建议4-8个字符，如：P0oVE6Di，后台访问地址示例：/Admin/P0oVE6Di
    Assemblies = [typeof(Program).Assembly],
    FreeSqlBuilder = a => a
        .UseConnectionString(DataType.Sqlite, configuration["ConnectionStrings:default"])
        .UseMonitorCommand(cmd => System.Console.WriteLine($"[{DateTime.Now.ToString("HH:mm:ss")}] {cmd.CommandText}\r\n"))//监听SQL语句
        .UseAutoSyncStructure(true)
});
    //.AddEasyAdminBlazorMail() // 添加smtp邮件扩展
    //.AddEasyAdminBlazorTinyMCEEditor() // 编辑器扩展
    //.AddEasyAdminBlazorRedis(configuration["Redis:ConnectionString"]!)
    //.AddEasyAdminBlazorChat() // 聊天插件（依赖redis，没配置则不启用）
    //.AddEasyAdminBlazorWeChat() // 微信插件
    //.AddEasyAdminBlazorScheduler() // 计划任务扩展
    //.AddEasyAdminBlazorFusionCache()
    ////.AddEasyAdminBlazorMultiTenant()
    //.AddEasyAdminBlazorCaptcha(options =>
    //{
    //    options.Chars = "0123456789";
    //});  // 验证码

// Add services to the container.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

// 注册 Session 服务
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAntiforgery(o => o.HeaderName = "XSRF-TOKEN");

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazorTableExportService();

builder.Services.AddRazorPages();

builder.Services.Configure<HubOptions>(option => {
    option.MaximumReceiveMessageSize = null;
});

var app = builder.Build();

// 如果EnableLocalization=true，请取消注释以下
var option = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (option != null)
{
    app.UseRequestLocalization(option.Value);
}

app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });

app.UseStaticFiles();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(EasyAdminBlazor._Imports).Assembly)
    .AddInteractiveServerRenderMode();

app.MapRazorPages();

// 使用 Session
app.UseSession();

//app.UseChat();
app.UseEasyAdminBlazor();

#region 初始化演示数据
// 初始化演示数据需使用主库 ORM，IFreeSql 已注册为 Scoped，通过 MainOrmHandle 获取
var fsql = app.Services.GetRequiredService<MainOrmHandle>().Orm;
if (!fsql.Select<Classify>().Any() &&
    !fsql.Select<SysMenu>().Any(a => new[]
    {
        "Blog/Article",
        "Blog/Comment",
        "Blog/Classify"
    }.Contains(a.Path)))
{
    var adminUser = fsql.Select<SysUser>().Where(a => a.Roles.Any(b => b.IsAdministrator)).First();

    List<SysMenu> getCudButtons(params SysMenu[] btns) => new[]
    {
        new SysMenu { Label = "添加", Path = "add", Sort = 10011, Type = SysMenuType.Button, },
        new SysMenu { Label = "编辑", Path = "edit", Sort = 10012, Type = SysMenuType.Button, },
        new SysMenu { Label = "删除", Path = "remove", Sort = 10013, Type = SysMenuType.Button, }
    }.Concat(btns ?? new SysMenu[0]).ToList();
    var repo = fsql.GetAggregateRootRepository<SysMenu>();
    repo.Insert(new[]
    {
        new SysMenu
        {
            Label = "演示示例",
            Path = "",
            Sort = 998,
            Type = SysMenuType.Menu,
            Childs = new List<SysMenu>
            {
                new SysMenu { Label = "内容管理", Path = "Blog/Article", Sort = 10001, Type = SysMenuType.Menu, Childs = getCudButtons() },
                new SysMenu { Label = "评论", Path = "Blog/Comment", Sort = 10002, Type = SysMenuType.Menu, Childs = getCudButtons() },
                new SysMenu { Label = "文章专题", Path = "Blog/Classify", Sort = 10003, Type = SysMenuType.Menu, Childs = getCudButtons() },
            }
        },
    });

    fsql.Insert(new[]
    {
        new Classify { Id = 510337460719685, ClassifyName = "EasyAdminBlazor", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Classify { Id = 510337284071493, ClassifyName = "FreeSql", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
    }).ExecuteAffrows();

    // 重新输入正确的中文内容
    fsql.Insert(new[]
    {
    new Article {
        Id = 510359705468997,
        ClassifyId = 510337460719685,
        Title = "EasyAdminBlazor让开发变得更简单",
        Excerpt = "...",
        Content = @"EasyAdminBlazor基于 .NET 10 + Blazor 技术栈的企业级后台管理框架，由 BootstrapBlazor 组件库驱动 UI，FreeSql 提供数据访问能力。功能全面、开箱即用、扩展灵活，完美兼容 PC 端与移动端小屏设备，是个人开发者接私活、外包项目的利器。",
        IsAudit = true,
        CreatedUserId = adminUser.Id,
        CreatedUserName = adminUser.Username
    },
}).ExecuteAffrows();

    fsql.Insert(new[]
    {
    new Comment {
        Id = 510365667639365,
        ArticleId = 510359705468997,
        Text = "非常好用~~",
        IsAudit = true,
        CreatedUserId = adminUser.Id,
        CreatedUserName = adminUser.Username
    },
}).ExecuteAffrows();

}
#endregion

app.Run();
