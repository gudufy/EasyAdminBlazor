# EasyAdminBlazor

<p align="center">
    <span>English</span> |   
    <a href="README.md">中文</a>
</p>

**EasyAdminBlazor** is an enterprise-level admin management framework based on the **.NET 10 + Blazor** technology stack, powered by **BootstrapBlazor** component library for UI and **FreeSql** for data access. It is fully-featured, ready to use out of the box, and flexibly extensible, making it an ideal tool for individual developers taking on freelance and outsourced projects.

🌐 **Official Website**: [https://easyadmim.wang-zhan.com.cn](https://easyadmim.wang-zhan.com.cn)

---

## ✨ Core Features

### 🧩 Modular Architecture

Core functionalities are decoupled from extensions, allowing on-demand installation via NuGet packages to avoid feature bloat:

| Module                   | Description                                                                     |
| ------------------------ | ------------------------------------------------------------------------------- |
| User Management          | User CRUD, status management, multi-device login detection                      |
| Role Management          | Role-based permission assignment, administrator flag                            |
| Menu Management          | Infinite-level menu tree, button-level permissions, visual configuration        |
| Organization             | Tree-structured department management, data permission isolation                |
| Configuration Management | Dynamic system parameter configuration with database storage                    |
| Dictionary Management    | Universal dictionary tables, supports dropdown/multi-select                     |
| Log Management           | Operation logs, login logs, error logs, automatically recorded                  |
| File Management          | Local file upload/download, image compression/WebP conversion, group management |

### 🌐 Multi-Tenant (SaaS)

- **Independent Database**: Each tenant uses its own database
- **Domain-Based Resolution**: Automatically identifies the current tenant by request Host, zero-configuration switching
- **Menu Permission Isolation**: Each tenant can independently assign functional menus
- **File Storage Isolation**: Uploaded files are stored in directories separated by tenant code

### 🌍 Localization

Built-in localization support, dynamically switchable UI languages to meet internationalization needs.

### 💬 Real-Time Chat

In-site instant messaging based on SignalR, supporting real-time message push and unread reminders.

### 📋 Scheduled Tasks

Integrated with FreeScheduler, supporting Cron expressions and `[Scheduler]` attribute annotation, with visual task management.

### 🔌 Pluggable Extensions

On-demand capabilities via extension projects:

| Extension                     | Feature                                      |
| ----------------------------- | -------------------------------------------- |
| `EasyAdminBlazor.Mail`        | SMTP email sending                           |
| `EasyAdminBlazor.Captcha`     | Form CAPTCHA                                 |
| `EasyAdminBlazor.Redis`       | Redis caching/message persistence            |
| `EasyAdminBlazor.FusionCache` | Hybrid cache acceleration                    |
| `EasyAdminBlazor.Chat`        | Real-time chat plugin                        |
| `EasyAdminBlazor.MultiTenant` | Multi-tenant support                         |
| `EasyAdminBlazor.Scheduler`   | Background task scheduling                   |
| `EasyAdminBlazor.HtmlEditor`  | TinyMCE rich text editor                     |
| `EasyAdminBlazor.WeChat`      | WeChat Mini Program & WeChat Pay integration |

### 🛡️ Security Features

- Password PBKDF2 encrypted storage
- Cookie authentication + AES encryption
- CSRF protection (Antiforgery Token)
- Admin route encryption (AdminRouteSecret)
- Operation log auditing
- Login failure limit + CAPTCHA

---

## 🏗️ Technology Stack

| Layer                   | Technology                                                     |
| ----------------------- | -------------------------------------------------------------- |
| Framework               | .NET 10                                                        |
| UI                      | Blazor Server / BootstrapBlazor                                |
| ORM                     | FreeSql (supports MySQL, Sqlite, PostgreSQL, SQL Server, etc.) |
| Real-time Communication | SignalR                                                        |
| Authentication          | Cookie Authentication + ASP.NET Core Identity                  |
| Cache                   | IMemoryCache / Redis / FusionCache                             |
| Task Scheduling         | FreeScheduler                                                  |
| Image Processing        | SixLabors.ImageSharp                                           |
| ID Generation           | Yitter Snowflake Algorithm                                     |

---

## 🚀 Quick Start

### Prerequisites

- .NET 10 SDK
- MySQL 8.0+ (or other database supported by FreeSql)
- (Optional) Redis

### New Project

```bash
# Install the template package
dotnet new install EasyAdminBlazor.Templates

# Create a project using the template
dotnet new easyadmin -n MyProjectName

# Navigate to the project and run
cd MyProjectName
dotnet run
```

### Existing Project

### Step 1: Install NuGet Packages

```bash
# Core package (required)
dotnet add package EasyAdminBlazor

# Database provider (choose based on your database)
dotnet add package FreeSql.Provider.MySqlConnector      # MySQL
dotnet add package FreeSql.Provider.SqlServer  # SQL Server
dotnet add package FreeSql.Provider.Sqlite     # SQLite
dotnet add package FreeSql.Provider.PostgreSQL # PostgreSQL
```

### Step 2: Configure Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.AddEasyAdminBlazor(new EasyAdminBlazorOptions
{
    EnableLoginCaptcha = true,
    EnableMessage   =true,
    ShowHelp =true,
    AesKey= "XME2k7nA9vJy9osiU389469Y",
    AdminRouteSecret= "i4ByMAX4",
    Assemblies = [typeof(Program).Assembly],
    FreeSqlBuilder = a => a
        .UseConnectionString(DataType.MySql, configuration["ConnectionStrings:default"])
        .UseMonitorCommand(cmd => System.Console.WriteLine($"[{DateTime.Now.ToString("HH:mm:ss")}] {cmd.CommandText}\r\n"))
        .UseAutoSyncStructure(true)
})
    .AddEasyAdminBlazorMail()
    .AddEasyAdminBlazorTinyMCEEditor()
    .AddEasyAdminBlazorRedis(configuration["Redis:ConnectionString"]!)
    .AddEasyAdminBlazorChat()
    .AddEasyAdminBlazorWeChat()
    .AddEasyAdminBlazorScheduler()
    .AddEasyAdminBlazorFusionCache()
    .AddEasyAdminBlazorMultiTenant()
    .AddEasyAdminBlazorCaptcha(options =>
    {
        options.Chars = "0123456789";
    });

// Add services to the container.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

// Register Session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAntiforgery(o => o.HeaderName = "XSRF-TOKEN");

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazorTableExportService();

builder.Services.Configure<HubOptions>(option => {
    option.MaximumReceiveMessageSize = null;
});

var app = builder.Build();

// If EnableLocalization=true, uncomment the following:
//var option = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
//if (option != null)
//{
//    app.UseRequestLocalization(option.Value);
//}

app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });

app.UseStaticFiles();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(EasyAdminBlazor._Imports).Assembly)
    .AddInteractiveServerRenderMode();

// Use Session
app.UseSession();

app.UseChat();
app.UseEasyAdminBlazor();

app.Run();
```

### Step 3: Complete `appsettings.json` Configuration Example

```json
{
    "ConnectionStrings": {
        "Default": "Data Source=127.0.0.1;Port=3306;User ID=root;Password=123456; Initial Catalog=freesql_simple;Charset=utf8mb4; SslMode=none;Min pool size=1"
    },
    "Redis": {
        "ConnectionString": "127.0.0.1:6379,poolsize=10"
    },
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*",
    "FileSettings": {
        "DirectoryName": "uploads",
        "IncludeExtension": [".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".webp"],
        "ExcludeExtension": [".exe", ".dll", ".jar", ".php", ".aspx", ".bat", ".cmd", ".vbs", ".js", ".html", ".htm"],
        "DateTimeDirectory": "yyyy/MM/dd",
        "KeepOriginalFile": false,
        "MaxImageWidth": 800,
        "WebpQuality": 80
    },
    "SmtpSettings": {
        "Server": "smtp.example.com",
        "Port": 587,
        "Username": "your_email@example.com",
        "Password": "your_email_password",
        "FromEmail": "your_email@example.com",
        "EnableSsl": true
    },
    "Wechat": {
        "App": {
            "AppKey": "your_app_key",
            "AppSecret": "your_app_secret"
        },
        "PayV3": {
            "AppId": "",
            "MchId": "",
            "ApiV3Key": "",
            "CertificatePath": "certs/apiclient_cert.pem",
            "KeyPath": "certs/apiclient_key.pem",
            "PubPath": "certs/pub_key.pem",
            "NotifyUrl": "",
            "BaseUrl": "https://api.mch.weixin.qq.com"
        }
    },
    "TinyMCE": {
        "ScriptSrc": "https://cdn.wang-zhan.cn/tinymce_8.3.2/tinymce.min.js"
    },
    "BootstrapBlazorOptions": {
        "ToastDelay": 4000,
        "MessageDelay": 4000,
        "SwalDelay": 4000,
        "EnableErrorLogger": true,
        "FallbackCulture": "en",
        "SupportedCultures": ["zh-CN", "en-US"],
        "TableSettings": {
            "CheckboxColumnWidth": 36
        },
        "WebClientOptions": {
            "EnableIpLocator": true
        },
        "IgnoreLocalizerMissing": true,
        "StepSettings": {
            "Short": "1",
            "Int": "1",
            "Long": "1",
            "Float": "0.1",
            "Double": "0.01",
            "Decimal": "0.01"
        },
        "DefaultCultureInfo": "zh-CN"
    }
}
```

### Step 4: Create `App.razor` in the Components folder

```html
<!DOCTYPE html>
<html lang="en" data-bs-theme='light'>

<head>
    <meta charset="utf-8" />
    <meta http-equiv="content-type" content="text/html; charset=UTF-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <meta name="keywords" content="admin template,bootstrap,blazor,wasm,webassembly,UI,netcore,web,assembly">
    <meta name="description" content="Admin management system based on Bootstrap and FreeSql, for enterprise-level backoffice products.">
    <meta name="author" content="gudufy (84383822@qq.com) www.wang-zhan.com.cn">
    <link rel="icon" href="favicon.ico" type="image/x-icon">
    <link rel="shortcut icon" href="favicon.ico" type="image/x-icon">
    <link rel="apple-touch-icon" href="favicon.png">
    <base href="/" />
    <link rel="stylesheet" href="@Assets["_content/BootstrapBlazor.FontAwesome/css/font-awesome.min.css"]" />
    <link rel="stylesheet" href="@Assets["_content/BootstrapBlazor/css/bootstrap.blazor.bundle.min.css"]" />
    <link rel="stylesheet" href="@Assets["_content/EasyAdminBlazor/ant.css"]">
    <link rel="stylesheet" href="@Assets["_content/EasyAdminBlazor/adminblazor.css"]" />
    <link rel="stylesheet" href="@Assets["EasyAdminBlazor.styles.css"]" />
    <link rel="stylesheet" href="@Assets["EasyAdminBlazor.Test.styles.css"]" />
    <title>Admin Management - EasyAdminBlazor</title>
    <ImportMap></ImportMap>
    <HeadOutlet @rendermode="new InteractiveServerRenderMode(false)" />
</head>

<body>
    <Routes @rendermode="new InteractiveServerRenderMode(false)" />

    <ReconnectorOutlet ReconnectInterval="5000" @rendermode="new InteractiveServerRenderMode(false)" />

    <script Src="_content/BootstrapBlazor/js/bootstrap.blazor.bundle.min.js"></script>
    <script src="_framework/blazor.web.js"></script>
    <script src="@Assets["_content/EasyAdminBlazor/adminblazor.js"]"></script>
    <script Src="@Assets["_content/EasyAdminBlazor.HtmlEditor/TinyMCEEditor.razor.js"]"></script>
</body>

</html>
```

### Step 5: Create `Routes.razor` in the Components folder

```razor
<Router AppAssembly="@typeof(Program).Assembly" AdditionalAssemblies="new[] { typeof(MainLayout).Assembly }">
    <Found Context="routeData">
        <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
    </Found>
</Router>
```

### Step 6: Run the Project

```bash
dotnet run
```

Default admin account: `admin`, password: `123yyq`. Tenant default password is auto-generated based on the tenant code (e.g., `vip123`).

---

## 📚 Documentation

| Module                             | Documentation                                    |
| ---------------------------------- | ------------------------------------------------ |
| Project Introduction               | [English](https://easyadmim.wang-zhan.com.cn/doc/项目介绍)                 |
| Quick Start                        | [English](https://easyadmim.wang-zhan.com.cn/doc/快速上手)                 |
| Starting a New Module              | [English](https://easyadmim.wang-zhan.com.cn/doc/开始一个新模块)           |
| Menu Management                    | [English](https://easyadmim.wang-zhan.com.cn/doc/菜单管理)                 |
| Role Management                    | [English](https://easyadmim.wang-zhan.com.cn/doc/角色管理)                 |
| User Management                    | [English](https://easyadmim.wang-zhan.com.cn/doc/用户管理)                 |
| Configuration Management           | [English](https://easyadmim.wang-zhan.com.cn/doc/参数配置)                 |
| Data Dictionary                    | [English](https://easyadmim.wang-zhan.com.cn/doc/数据字典)                 |
| Operation Log                      | [English](https://easyadmim.wang-zhan.com.cn/doc/操作日志)                 |
| Login Log                          | [English](https://easyadmim.wang-zhan.com.cn/doc/登录日志)                 |
| Error Log                          | [English](https://easyadmim.wang-zhan.com.cn/doc/错误日志)                 |
| File Management                    | [English](https://easyadmim.wang-zhan.com.cn/doc/文件管理)                 |
| Localization                       | [English](https://easyadmim.wang-zhan.com.cn/doc/多语言)                   |
| Multi-Tenant                       | [English](https://easyadmim.wang-zhan.com.cn/doc/多租户)                   |
| Data Permission                    | [English](https://easyadmim.wang-zhan.com.cn/doc/数据权限)                 |
| Online Chat                        | [English](https://easyadmim.wang-zhan.com.cn/doc/在线聊天)                 |
| Organization Management            | [English](https://easyadmim.wang-zhan.com.cn/doc/组织架构)                 |
| Changelog                          | [English](https://easyadmim.wang-zhan.com.cn/doc/更新日志)                 |
| AdminTable Component               | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminTable)               |
| AdminCheckboxListGeneric Component | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminCheckboxListGeneric) |
| AdminDictMultiSelect Component     | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminDictMultiSelect)     |
| AdminDictSelect Component          | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminDictSelect)          |
| AdminEditor Component              | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminEditor)              |
| AdminFileInput Component           | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminFileInput)           |
| AdminMultiSelect Component         | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminMultiSelect)         |
| AdminSelectEntity Component        | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminSelectEntity)        |
| AdminSelectEntityFilter Component  | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminSelectEntityFilter)  |
| AdminSelectTable Component         | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminSelectTable)         |
| AdminTree Component                | [English](https://easyadmim.wang-zhan.com.cn/doc/AdminTree)                |
