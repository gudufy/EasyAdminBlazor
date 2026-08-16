using EasyAdminBlazor;
using EasyAdminBlazorDemo;
using EasyAdminBlazorDemo.Blog;
using EasyAdminBlazorDemo.Feedbacks;
using EasyAdminBlazorDemo.Products;
using EasyAdminBlazorDemo.Services;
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
})
    //.AddEasyAdminBlazorMail() // 添加smtp邮件扩展
    //.AddEasyAdminBlazorTinyMCEEditor() // 编辑器扩展
    //.AddEasyAdminBlazorRedis(configuration["Redis:ConnectionString"]!)
    //.AddEasyAdminBlazorChat() // 聊天插件（依赖redis，没配置则不启用）
    //.AddEasyAdminBlazorWeChat() // 微信插件
    //.AddEasyAdminBlazorScheduler() // 计划任务扩展
    //.AddEasyAdminBlazorFusionCache()
    ////.AddEasyAdminBlazorMultiTenant()
    .AddEasyAdminBlazorCaptcha(options =>
    {
        options.Chars = "0123456789";
    });  // 验证码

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
app.MapControllers();

#region 初始化演示数据
// 初始化演示数据需使用主库 ORM，IFreeSql 已注册为 Scoped，通过 MainOrmHandle 获取
var fsql = app.Services.GetRequiredService<MainOrmHandle>().Orm;
var adminUser = fsql.Select<SysUser>().Where(a => a.Roles.Any(b => b.IsAdministrator)).First();
if (!fsql.Select<Classify>().Any() &&
    !fsql.Select<SysMenu>().Any(a => new[]
    {
        "Blog/Article",
        "Blog/Comment",
        "Blog/Classify"
    }.Contains(a.Path)))
{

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
                new SysMenu { Label = "新闻管理", Path = "Blog/Article", Sort = 10001, Type = SysMenuType.Menu, Childs = getCudButtons() },
                new SysMenu { Label = "评论", Path = "Blog/Comment", Sort = 10002, Type = SysMenuType.Menu, Childs = getCudButtons() },
                new SysMenu { Label = "新闻分类", Path = "Blog/Classify", Sort = 10003, Type = SysMenuType.Menu, Childs = getCudButtons() },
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
// 企业站后台菜单：服务/产品/留言反馈（挂在「演示示例」下，缺失时补种，幂等）
if (!fsql.Select<SysMenu>().Any(a => new[] { "Admin/Service", "Admin/Product", "Admin/Feedback" }.Contains(a.Path)))
{
    var demoRoot = fsql.Select<SysMenu>().Where(a => a.Label == "演示示例" && a.Path == "").First();
    List<SysMenu> cudButtons() => new[]
    {
        new SysMenu { Label = "添加", Path = "add", Sort = 10011, Type = SysMenuType.Button },
        new SysMenu { Label = "编辑", Path = "edit", Sort = 10012, Type = SysMenuType.Button },
        new SysMenu { Label = "删除", Path = "remove", Sort = 10013, Type = SysMenuType.Button }
    }.ToList();

    var repo = fsql.GetAggregateRootRepository<SysMenu>();
    repo.Insert(new[]
    {
        new SysMenu { Label = "服务", Path = "Admin/Service", ParentId = demoRoot.Id, Sort = 10004, Type = SysMenuType.Menu, Childs = new List<SysMenu>(cudButtons()) },
        new SysMenu { Label = "产品", Path = "Admin/Product", ParentId = demoRoot.Id, Sort = 10005, Type = SysMenuType.Menu, Childs = new List<SysMenu>(cudButtons()) },
        new SysMenu { Label = "留言反馈", Path = "Admin/Feedback", ParentId = demoRoot.Id, Sort = 10006, Type = SysMenuType.Menu }
    });
}

// 企业站示例数据：服务（表为空时补种，幂等；交付前替换为客户真实内容）
if (!fsql.Select<Service>().Any())
{
    fsql.Insert(new[]
    {
        new Service { Id = 510359705469101, Name = "企业官网建设", Icon = "fa-solid fa-display", Excerpt = "从策划、设计到开发上线，为企业打造高端品牌官网与营销活动页。", Content = "<h5>服务内容</h5><p>提供企业官网、产品展示站、营销活动页等全流程设计与开发服务。</p><ul><li>网站策划与信息架构梳理</li><li>UI/UX 视觉设计</li><li>前后台开发与数据对接</li><li>上线部署与售后维护</li></ul>", Sort = 1, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Service { Id = 510359705469102, Name = "小程序开发", Icon = "fa-solid fa-mobile-screen", Excerpt = "微信小程序、H5 应用开发，快速上线获客，覆盖展示、预约、商城等场景。", Content = "<h5>服务内容</h5><p>基于微信生态开发展示型、预约型与商城型小程序。</p><ul><li>小程序 UI 与交互动效设计</li><li>前后端接口联调与性能优化</li><li>微信支付、订阅消息接入</li><li>提审上架全流程协助</li></ul>", Sort = 2, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Service { Id = 510359705469103, Name = "商城系统搭建", Icon = "fa-solid fa-cart-shopping", Excerpt = "B2B/B2C 电商解决方案，商品、订单、支付、售后全流程开箱即用。", Content = "<h5>服务内容</h5><p>提供多商户或单商户商城系统，覆盖商品管理、营销活动、订单履约与会员体系。</p><ul><li>商品/库存/价格多规格管理</li><li>微信支付、支付宝与物流对接</li><li>优惠券、拼团、分销等营销工具</li><li>经营数据报表</li></ul>", Sort = 3, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Service { Id = 510359705469104, Name = "品牌设计", Icon = "fa-solid fa-pen-nib", Excerpt = "Logo、VI、海报等品牌视觉设计，让企业形象更专业、更有记忆点。", Content = "<h5>服务内容</h5><p>从品牌定位出发，输出完整视觉识别体系。</p><ul><li>Logo 与品牌标识设计</li><li>基础 VI 规范手册</li><li>宣传物料与海报设计</li><li>网站/小程序视觉规范</li></ul>", Sort = 4, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Service { Id = 510359705469105, Name = "网站运维与 SEO", Icon = "fa-solid fa-magnifying-glass-chart", Excerpt = "服务器托管、安全加固、搜索引擎优化，让网站稳定运行、持续获客。", Content = "<h5>服务内容</h5><p>提供服务器部署、监控告警、数据备份与 SEO 优化的一站式运维服务。</p><ul><li>云服务器部署与迁移</li><li>安全加固与定期巡检</li><li>关键词布局与内容优化</li><li>访问数据统计与月度报告</li></ul>", Sort = 5, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Service { Id = 510359705469106, Name = "定制软件研发", Icon = "fa-solid fa-code", Excerpt = "按业务场景定制管理系统，贴合中小企业真实流程，快速交付、持续迭代。", Content = "<h5>服务内容</h5><p>基于 .NET + Blazor 技术栈，为中小企业定制业务管理系统与内部工具。</p><ul><li>需求梳理与原型设计</li><li>系统开发与第三方对接</li><li>权限、审批、报表等通用能力</li><li>交付后运维与迭代支持</li></ul>", Sort = 6, IsEnable = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username }
    }).ExecuteAffrows();
}

// 企业站示例数据：产品（表为空时补种，幂等；交付前替换为客户真实内容）
if (!fsql.Select<Product>().Any())
{
    fsql.Insert(new[]
    {
        new Product { Id = 510359705469201, Title = "企业官网套餐", Image = "/images/sample/product-1.svg", Price = 6980.00m, Stock = 999, Excerpt = "含 5 个标准页面（首页/服务/产品/新闻/联系），自适应 PC 与手机，交付即上线。", Content = "<h5>套餐包含</h5><ul><li>首页、服务、产品、新闻、联系 5 个标准页面</li><li>PC + 手机自适应布局</li><li>后台内容管理系统，随时更新</li><li>SEO 基础优化与 SSL 证书配置</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Product { Id = 510359705469202, Title = "微信小程序套餐", Image = "/images/sample/product-2.svg", Price = 9800.00m, Stock = 999, Excerpt = "展示型/预约型/商城型小程序，含后台管理，快速上线获客。", Content = "<h5>套餐包含</h5><ul><li>小程序端设计与开发</li><li>后台内容与订单管理</li><li>微信支付、订阅消息接入</li><li>提审上架全流程协助</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Product { Id = 510359705469203, Title = "电商商城系统", Image = "/images/sample/product-3.svg", Price = 19800.00m, Stock = 999, Excerpt = "B2C 商城全功能，含支付、物流、优惠券、会员体系与经营报表。", Content = "<h5>套餐包含</h5><ul><li>商品、库存、订单全流程管理</li><li>微信/支付宝支付与物流对接</li><li>优惠券、会员等级等营销能力</li><li>经营数据报表</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Product { Id = 510359705469204, Title = "品牌 VI 设计", Image = "/images/sample/product-4.svg", Price = 3980.00m, Stock = 999, Excerpt = "Logo 设计 + 基础 VI 规范手册，让品牌形象统一专业。", Content = "<h5>套餐包含</h5><ul><li>Logo 创意设计与多方案比选</li><li>标准色、标准字规范</li><li>名片、信封等基础应用规范</li><li>源文件与使用说明交付</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Product { Id = 510359705469205, Title = "SEO 年度服务", Image = "/images/sample/product-5.svg", Price = 9600.00m, Stock = 999, Excerpt = "关键词优化、内容更新与网站诊断，按月提供数据报告。", Content = "<h5>服务包含</h5><ul><li>关键词策略与页面优化</li><li>月度内容更新与发布</li><li>网站结构与速度诊断</li><li>排名与流量月度报告</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username },
        new Product { Id = 510359705469206, Title = "年度运维托管", Image = "/images/sample/product-6.svg", Price = 6000.00m, Stock = 999, Excerpt = "云服务器、数据库备份、安全巡检与故障响应，保障网站稳定运行。", Content = "<h5>服务包含</h5><ul><li>云服务器部署与资源监控</li><li>数据库自动备份与恢复演练</li><li>安全补丁更新与定期巡检</li><li>故障响应与紧急恢复</li></ul>", IsOnSale = true, CreatedUserId = adminUser.Id, CreatedUserName = adminUser.Username }
    }).ExecuteAffrows();
}
#endregion

app.Run();
