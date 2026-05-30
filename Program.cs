using EasyAdminBlazor;
using EasyAdminBlazorDemo;
using EasyAdminBlazorDemo.Components;
using FreeSql;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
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
        new Classify { Id = 510337284071493, ClassifyName = "FreeSql", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Classify { Id = 510337332621381, ClassifyName = "FreeRedis", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Classify { Id = 510337373491269, ClassifyName = "FreeScheduler", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Classify { Id = 510337418735685, ClassifyName = "CSRedis", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Classify { Id = 510337460719685, ClassifyName = "AdminBlazor", CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
    }).ExecuteAffrows();

    // 重新输入正确的中文内容
    fsql.Insert(new[]
    {
    new Article {
        Id = 510359705468997,
        ClassifyId = 510337460719685,
        Title = "FreeSql 率先支持 AOT 编译的 ORM?",
        Excerpt = "...",
        Content = @"FreeSql
一款功能强大的对象关系映射（O/RM），支持 .NET Core 2.1+、.NET Framework 4.0+、Xamarin。率先支持 AOT 编译的 ORM?

详细文档 ?? 视频教程 ??

核心特性：
?? 以开发者为中心的设计理念，简单易用，功能强大

多场景实现
?? 支持 CodeFirst / DbFirst / DbContext / Repository / UnitOfWork / AOP / 支持 .NETCore 2.1+, .NETFramework 4.0+, AOT, Xamarin

多数据库支持
?? MySql、SqlServer、PostgreSQL、Oracle、Sqlite、Firebird、达梦、人大金仓、翰高、通用、华为云、浪潮、ClickHouse、QuestDB、Access 等数据库

丰富的表达式树
? 支持 丰富的表达式树函数以及自定义扩展

DbFirst
?? 支持 DbFirst 模式，支持从数据库导入实体类，也可使用实体类生成数据库实体类；

类型映射
? 支持 特殊类型映射，比如 Pgsql 数组类型等；

导航属性
?? 支持 导航属性一对多、多对多贪婪加载，以及延时加载；

读写分离
?? 支持 读写分离、分表分库、分布式事务等",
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
