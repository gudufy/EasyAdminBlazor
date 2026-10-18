using EasyAdminBlazor;
using EasyAdminBlazor.Cms;
using EasyAdminBlazor.CodeGenerator;
using EasyAdminBlazorDemo;
using EasyAdminBlazorDemo.Blog;
using EasyAdminBlazorDemo.Components;
using EasyAdminBlazorDemo.Feedbacks;
using EasyAdminBlazorDemo.Pages;
using EasyAdminBlazorDemo.Products;
using EasyAdminBlazorDemo.Services;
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
    .AddEasyAdminBlazorTinyMCEEditor() // 编辑器扩展
    //.AddEasyAdminBlazorRedis(configuration["Redis:ConnectionString"]!)
    //.AddEasyAdminBlazorChat() // 聊天插件（依赖redis，没配置则不启用）
    //.AddEasyAdminBlazorWeChat() // 微信插件
    //.AddEasyAdminBlazorScheduler() // 计划任务扩展
    //.AddEasyAdminBlazorFusionCache()
    //.AddEasyAdminBlazorMultiTenant()
    //AddEasyAdminBlazorPrint()
    .AddEasyAdminBlazorCms()
    .AddEasyAdminBlazorCodeGenerator()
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

app.MapRazorPages();

// 使用 Session
app.UseSession();

app.UseEasyAdminBlazor<App>();
app.MapControllers();

#region 初始化演示数据
// 初始化演示数据需使用主库 ORM，IFreeSql 已注册为 Scoped，通过 MainOrmHandle 获取
var fsql = app.Services.GetRequiredService<MainOrmHandle>().Orm;
var adminUser = fsql.Select<SysUser>().Where(a => a.Roles.Any(b => b.IsAdministrator)).First()
    ?? throw new InvalidOperationException("演示数据初始化失败：未找到管理员账号。");

// 演示审批：把管理员所在组织的负责人设为管理员本人，便于体验"部门负责人"审批节点
if (adminUser is not null && adminUser.OrgId > 0
    && fsql.Select<SysOrg>().Where(a => a.Id == adminUser.OrgId && a.ResponsibleUserId == null).Any())
{
    fsql.Update<SysOrg>()
        .Where(a => a.Id == adminUser.OrgId)
        .Set(a => a.ResponsibleUserId, (long?)adminUser!.Id)
        .ExecuteAffrows();
}

// ---------- CMS 演示数据 ----------
// 全新数据库首次启动时先确保 CMS 表存在；以下初始化都按内容类型判空，可重复执行。
fsql.CodeFirst.SyncStructure<CmsData>();
fsql.CodeFirst.SyncStructure<CmsComment>();
fsql.CodeFirst.SyncStructure<CmsCategory>();
fsql.CodeFirst.SyncStructure<CmsField>();
fsql.CodeFirst.SyncStructure<CmsElement>();
fsql.CodeFirst.SyncStructure<CmsPageSeo>();

var cmsNow = DateTime.Now;
var cmsActorId = adminUser!.Id;
var cmsActorName = adminUser.Username ?? "admin";

void Stamp(CmsData entity)
{
    entity.CreatedUserId = cmsActorId;
    entity.CreatedUserName = cmsActorName;
    entity.CreatedTime = cmsNow;
}

long EnsureCategory(string contentType, string name, string slug, int sort, string data)
{
    var existing = fsql.Select<CmsCategory>()
        .Where(a => a.ContentType == contentType && a.Slug == slug)
        .First();
    if (existing is not null) return existing.Id;

    return fsql.Insert(new CmsCategory
    {
        ContentType = contentType,
        Name = name,
        Slug = slug,
        Data = data,
        Sort = sort,
        Enable = true,
        CreatedUserId = cmsActorId,
        CreatedUserName = cmsActorName,
        CreatedTime = cmsNow
    }).ExecuteIdentity();
}

void EnsureElement(string contentType, string code, string content)
{
    if (fsql.Select<CmsElement>().Any(a => a.ContentType == contentType && a.Code == code)) return;

    fsql.Insert(new CmsElement
    {
        Title = code,
        Code = code,
        ContentType = contentType,
        ContentCn = content,
        CreatedUserId = cmsActorId,
        CreatedUserName = cmsActorName,
        CreatedTime = cmsNow
    }).ExecuteAffrows();
}

// 新闻分类
var newsCategoryEasyAdmin = EnsureCategory(
    DemoCmsContentTypes.News,
    "EasyAdminBlazor",
    "news-category-510337460719685",
    0,
    CmsDataJson.SetString("{}", "legacyClassifyId", "510337460719685"));
EnsureCategory(
    DemoCmsContentTypes.News,
    "FreeSql",
    "news-category-510337284071493",
    0,
    CmsDataJson.SetString("{}", "legacyClassifyId", "510337284071493"));

// 产品
if (!fsql.Select<CmsData>().Any(a => a.ContentType == DemoCmsContentTypes.Products))
{
    const string product1Content = """
<h5>套餐包含</h5>
<ul>
<li>首页、服务、产品、新闻、联系 5 个标准页面</li>
<li>PC + 手机自适应布局</li>
<li>后台内容管理系统，随时更新</li>
<li>SEO 基础优化与 SSL 证书配置</li>
</ul>
""";
    const string product2Content = """
<h5>套餐包含</h5>
<ul>
<li>小程序端设计与开发</li>
<li>后台内容与订单管理</li>
<li>微信支付、订阅消息接入</li>
<li>提审上架全流程协助</li>
</ul>
""";
    const string product3Content = """
<h5>套餐包含</h5>
<ul>
<li>商品、库存、订单全流程管理</li>
<li>微信/支付宝支付与物流对接</li>
<li>优惠券、会员等级等营销能力</li>
<li>经营数据报表</li>
</ul>
""";
    const string product4Content = """
<h5>套餐包含</h5>
<ul>
<li>Logo 创意设计与多方案比选</li>
<li>标准色、标准字规范</li>
<li>名片、信封等基础应用规范</li>
<li>源文件与使用说明交付</li>
</ul>
""";
    const string product5Content = """
<h5>服务包含</h5>
<ul>
<li>关键词策略与页面优化</li>
<li>月度内容更新与发布</li>
<li>网站结构与速度诊断</li>
<li>排名与流量月度报告</li>
</ul>
""";
    const string product6Content = """
<h5>服务包含</h5>
<ul>
<li>云服务器部署与资源监控</li>
<li>数据库自动备份与恢复演练</li>
<li>安全补丁更新与定期巡检</li>
<li>故障响应与紧急恢复</li>
</ul>
""";

    var products = new List<CmsData>
    {
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469201",
            Title = "企业官网套餐",
            Summary = "含 5 个标准页面（首页/服务/产品/新闻/联系），自适应 PC 与手机，交付即上线。",
            Content = product1Content,
            Image = "/images/sample/product-1.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "6980.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469202",
            Title = "微信小程序套餐",
            Summary = "展示型/预约型/商城型小程序，含后台管理，快速上线获客。",
            Content = product2Content,
            Image = "/images/sample/product-2.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "9800.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469203",
            Title = "电商商城系统",
            Summary = "B2C 商城全功能，含支付、物流、优惠券、会员体系与经营报表。",
            Content = product3Content,
            Image = "/images/sample/product-3.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "19800.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469204",
            Title = "品牌 VI 设计",
            Summary = "Logo 设计 + 基础 VI 规范手册，让品牌形象统一专业。",
            Content = product4Content,
            Image = "/images/sample/product-4.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "3980.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469205",
            Title = "SEO 年度服务",
            Summary = "关键词优化、内容更新与网站诊断，按月提供数据报告。",
            Content = product5Content,
            Image = "/images/sample/product-5.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "9600.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Products,
            Slug = "product-510359705469206",
            Title = "年度运维托管",
            Summary = "云服务器、数据库备份、安全巡检与故障响应，保障网站稳定运行。",
            Content = product6Content,
            Image = "/images/sample/product-6.svg",
            Data = CmsDataJson.SetString(CmsDataJson.SetString("{}", "price", "6000.00"), "stock", "999"),
            Enable = true,
            IsAudit = true
        }
    };

    foreach (var product in products) Stamp(product);
    fsql.Insert(products).ExecuteAffrows();
}

// 服务
if (!fsql.Select<CmsData>().Any(a => a.ContentType == DemoCmsContentTypes.Services))
{
    const string service1Content = """
<h5>服务内容</h5>
<p>提供企业官网、产品展示站、营销活动页等全流程设计与开发服务，一次沟通即可交付。</p>
<ul>
<li>网站策划与信息架构梳理</li>
<li>UI/UX 视觉设计</li>
<li>前后台开发与数据对接</li>
<li>上线部署与售后维护</li>
</ul>
""";
    const string service2Content = """
<h5>服务内容</h5>
<p>基于微信生态开发展示型、预约型与商城型小程序，支持后台管理、支付与消息通知。</p>
<ul>
<li>小程序 UI 与交互动效设计</li>
<li>前后端接口联调与性能优化</li>
<li>微信支付、订阅消息接入</li>
<li>提审上架全流程协助</li>
</ul>
""";
    const string service3Content = """
<h5>服务内容</h5>
<p>提供多商户或单商户商城系统，覆盖商品管理、营销活动、订单履约与会员体系。</p>
<ul>
<li>商品/库存/价格多规格管理</li>
<li>微信支付、支付宝与物流对接</li>
<li>优惠券、拼团、分销等营销工具</li>
<li>经营数据报表</li>
</ul>
""";
    const string service4Content = """
<h5>服务内容</h5>
<p>从品牌定位出发，输出完整视觉识别体系，覆盖线上线下主要应用场景。</p>
<ul>
<li>Logo 与品牌标识设计</li>
<li>基础 VI 规范手册</li>
<li>宣传物料与海报设计</li>
<li>网站/小程序视觉规范</li>
</ul>
""";
    const string service5Content = """
<h5>服务内容</h5>
<p>提供服务器部署、监控告警、数据备份与 SEO 优化的一站式运维服务。</p>
<ul>
<li>云服务器部署与迁移</li>
<li>安全加固与定期巡检</li>
<li>关键词布局与内容优化</li>
<li>访问数据统计与月度报告</li>
</ul>
""";
    const string service6Content = """
<h5>服务内容</h5>
<p>基于 .NET + Blazor 技术栈，为中小企业定制业务管理系统与内部工具。</p>
<ul>
<li>需求梳理与原型设计</li>
<li>系统开发与第三方对接</li>
<li>权限、审批、报表等通用能力</li>
<li>交付后运维与迭代支持</li>
</ul>
""";

    var services = new List<CmsData>
    {
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469101",
            Title = "企业官网建设",
            Summary = "从策划、设计到开发上线，为企业打造高端品牌官网与营销活动页。",
            Content = service1Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-display"),
            Sort = 1,
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469102",
            Title = "小程序开发",
            Summary = "微信小程序、H5 应用开发，快速上线获客，覆盖展示、预约、商城等场景。",
            Content = service2Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-mobile-screen"),
            Sort = 2,
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469103",
            Title = "商城系统搭建",
            Summary = "B2B/B2C 电商解决方案，商品、订单、支付、售后全流程开箱即用。",
            Content = service3Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-cart-shopping"),
            Sort = 3,
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469104",
            Title = "品牌设计",
            Summary = "Logo、VI、海报等品牌视觉设计，让企业形象更专业、更有记忆点。",
            Content = service4Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-pen-nib"),
            Sort = 4,
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469105",
            Title = "网站运维与 SEO",
            Summary = "服务器托管、安全加固、搜索引擎优化，让网站稳定运行、持续获客。",
            Content = service5Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-magnifying-glass-chart"),
            Sort = 5,
            Enable = true,
            IsAudit = true
        },
        new()
        {
            ContentType = DemoCmsContentTypes.Services,
            Slug = "service-510359705469106",
            Title = "定制软件研发",
            Summary = "按业务场景定制管理系统，贴合中小企业真实流程，快速交付、持续迭代。",
            Content = service6Content,
            Data = CmsDataJson.SetString("{}", "icon", "fa-solid fa-code"),
            Sort = 6,
            Enable = true,
            IsAudit = true
        }
    };

    foreach (var service in services) Stamp(service);
    fsql.Insert(services).ExecuteAffrows();
}

// 新闻与评论
long newsArticleId = 0;
if (!fsql.Select<CmsData>().Any(a => a.ContentType == DemoCmsContentTypes.News))
{
    var newsData = "{}";
    newsData = CmsDataJson.SetBool(newsData, "recommend", false);
    newsData = CmsDataJson.SetBool(newsData, "isStickie", false);
    newsData = CmsDataJson.SetBool(newsData, "commentable", true);
    newsData = CmsDataJson.SetString(newsData, "viewHits", "1");

    var article = new CmsData
    {
        ContentType = DemoCmsContentTypes.News,
        CategoryId = newsCategoryEasyAdmin,
        Slug = "news-510359705468997",
        Title = "EasyAdminBlazor让开发变得更简单",
        Summary = "...",
        Content = "EasyAdminBlazor基于 .NET 10 + Blazor 技术栈的企业级后台管理框架，由 BootstrapBlazor 组件库驱动 UI，FreeSql 提供数据访问能力。功能全面、开箱即用、扩展灵活，完美兼容 PC 端与移动端小屏设备，是个人开发者接私活、外包项目的利器。",
        Data = newsData,
        Enable = true,
        IsAudit = true
    };
    Stamp(article);
    newsArticleId = fsql.Insert(article).ExecuteIdentity();
}
else
{
    newsArticleId = fsql.Select<CmsData>()
        .Where(a => a.ContentType == DemoCmsContentTypes.News)
        .OrderBy(a => a.Id)
        .First()?.Id ?? 0;
}

if (newsArticleId > 0
    && !fsql.Select<CmsComment>().Any(a => a.ContentType == DemoCmsContentTypes.News
                                            && a.ContentId == newsArticleId))
{
    // 优先迁移旧 cms_data 里的 newsComments，迁移后评论走独立 cms_comment 表。
    var legacyComments = fsql.Select<CmsData>()
        .Where(a => a.ContentType == DemoCmsContentTypes.NewsComments)
        .ToList()
        .Where(a => CmsDataJson.GetString(a.Data, "articleId") == newsArticleId.ToString())
        .OrderBy(a => a.Id)
        .ToList();

    if (legacyComments.Count > 0)
    {
        foreach (var old in legacyComments)
        {
            fsql.Insert(new CmsComment
            {
                ContentType = DemoCmsContentTypes.News,
                ContentId = newsArticleId,
                AuthorName = old.Title ?? "匿名",
                Content = old.Content,
                IsApproved = old.IsAudit,
                ApprovedTime = old.IsAudit ? old.CreatedTime : null,
                CreatedUserId = old.CreatedUserId,
                CreatedUserName = old.CreatedUserName,
                CreatedTime = old.CreatedTime ?? cmsNow
            }).ExecuteAffrows();
        }
    }
    else
    {
        fsql.Insert(new CmsComment
        {
            ContentType = DemoCmsContentTypes.News,
            ContentId = newsArticleId,
            AuthorName = "admin",
            Content = "非常好用~~",
            IsApproved = true,
            ApprovedTime = cmsNow,
            CreatedUserId = cmsActorId,
            CreatedUserName = "admin",
            CreatedTime = cmsNow
        }).ExecuteAffrows();
    }
}

// 页面元素：布局元素按页面内容类型各存一份，后台每个页面的“元素”Tab 都能直接编辑。
const string layoutSiteName = "EasyAdminBlazor";
const string layoutFooterBrand = """
<p class="mb-2 text-lg font-bold text-white">EasyAdminBlazor</p>
<p class="text-sm text-slate-400">基于 .NET + Blazor 的企业网站解决方案</p>
""";
const string layoutFooterContact = """<p class="mb-1">电话：400-000-0000　邮箱：contact@example.com</p>""";
const string homeHero = """
<p class="mb-6 inline-block rounded-full border border-indigo-200 bg-indigo-50 px-4 py-1 text-sm font-medium text-indigo-600">企业建站 · 开箱即用</p>
<h1 class="mb-6 text-4xl font-bold tracking-tight text-slate-900 sm:text-5xl">让每个企业都拥有自己的网站</h1>
<p class="mx-auto mb-10 max-w-2xl text-lg leading-relaxed text-slate-500">基于 EasyAdminBlazor 快速搭建企业官网，前台展示 + 后台管理开箱即用。</p>
""";
const string homeServicesHeader = """
<p class="mb-2 text-sm font-semibold text-indigo-600">SERVICES</p>
<h2 class="text-3xl font-bold text-slate-900">核心服务</h2>
""";
const string homeProductsHeader = """
<p class="mb-2 text-sm font-semibold text-indigo-600">PRODUCTS</p>
<h2 class="text-3xl font-bold text-slate-900">最新产品</h2>
""";
const string homeNewsHeader = """
<p class="mb-2 text-sm font-semibold text-indigo-600">NEWS</p>
<h2 class="text-3xl font-bold text-slate-900">最新新闻</h2>
""";
const string contactHeader = """
<p class="mb-2 text-sm font-semibold text-indigo-600">CONTACT</p>
<h1 class="text-3xl font-bold text-slate-900 sm:text-4xl">联系我们</h1>
<p class="mt-3 text-slate-500">欢迎留下您的需求，我们会尽快与您联系</p>
""";
const string contactInfo = """
<h2 class="mb-6 text-lg font-semibold text-white">联系方式</h2>
<ul class="space-y-5">
<li class="flex items-start gap-4">
<span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-white/10 text-indigo-400"><i class="fa-solid fa-location-dot"></i></span>
<div>
<p class="mb-0.5 text-sm font-medium text-white">地址</p>
<p class="text-sm">北京市朝阳区示例路 88 号</p>
</div>
</li>
<li class="flex items-start gap-4">
<span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-white/10 text-indigo-400"><i class="fa-solid fa-phone"></i></span>
<div>
<p class="mb-0.5 text-sm font-medium text-white">电话</p>
<p class="text-sm">400-000-0000</p>
</div>
</li>
<li class="flex items-start gap-4">
<span class="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-white/10 text-indigo-400"><i class="fa-solid fa-envelope"></i></span>
<div>
<p class="mb-0.5 text-sm font-medium text-white">邮箱</p>
<p class="text-sm">contact@example.com</p>
</div>
</li>
</ul>
""";
const string privacyContent = """<h1>隐私政策</h1><p>请在后台“隐私政策”页面的元素 Tab 中填写您的隐私政策内容。</p>""";

var layoutContentTypes = new[]
{
    DemoCmsContentTypes.Home,
    DemoCmsContentTypes.Services,
    DemoCmsContentTypes.Products,
    DemoCmsContentTypes.News,
    DemoCmsContentTypes.Contact,
    DemoCmsContentTypes.Privacy
};

// 全局兜底元素：未匹配到具体页面内容类型时使用。
EnsureElement(string.Empty, "LAYOUT_SITE_NAME", layoutSiteName);
EnsureElement(string.Empty, "LAYOUT_FOOTER_BRAND", layoutFooterBrand);
EnsureElement(string.Empty, "LAYOUT_FOOTER_CONTACT", layoutFooterContact);

foreach (var contentType in layoutContentTypes)
{
    EnsureElement(contentType, "LAYOUT_SITE_NAME", layoutSiteName);
    EnsureElement(contentType, "LAYOUT_FOOTER_BRAND", layoutFooterBrand);
    EnsureElement(contentType, "LAYOUT_FOOTER_CONTACT", layoutFooterContact);
}

EnsureElement(DemoCmsContentTypes.Home, "HOME_HERO", homeHero);
EnsureElement(DemoCmsContentTypes.Home, "HOME_SERVICES_HEADER", homeServicesHeader);
EnsureElement(DemoCmsContentTypes.Home, "HOME_PRODUCTS_HEADER", homeProductsHeader);
EnsureElement(DemoCmsContentTypes.Home, "HOME_NEWS_HEADER", homeNewsHeader);
EnsureElement(DemoCmsContentTypes.Contact, "CONTACT_HEADER", contactHeader);
EnsureElement(DemoCmsContentTypes.Contact, "CONTACT_INFO", contactInfo);
EnsureElement(DemoCmsContentTypes.Privacy, "PRIVACY_CONTENT", privacyContent);

// cms_field 由 [CmsPage] / CmsFieldProvisioner 在 CMS 启动时自动同步，这里不重复维护。
// cms_page_seo 当前演示库没有配置，保持为空，可在后台各页面的 SEO Tab 中填写。
#endregion

app.Run();
