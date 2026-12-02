# EasyAdminBlazor

<p align="center">
    <span>English</span> |
    <a href="README_zh-CN.md">中文</a>
</p>

**EasyAdminBlazor** is an admin framework built on **.NET 10 / .NET 11 + Blazor**, with **BootstrapBlazor** driving the UI and **FreeSql** handling data access. Core features and extensions are decoupled — reference an extension only when you need it.

**Official Website**: [https://easyadmin.wang-zhan.com.cn/en-US](https://easyadmin.wang-zhan.com.cn/en-US)

---

## Core Features

### Modular Architecture

Core and extension features are decoupled. Install only the NuGet packages you need — no bloated dependencies:

| Module          | Description                                                                                                                                   |
| --------------- | --------------------------------------------------------------------------------------------------------------------------------------------- |
| User Management | CRUD, status management, multi-device login detection, batch role/department/password operations                                              |
| Role Management | Role-based permission assignment, admin flag, deletion reference protection                                                                   |
| Menu Management | Unlimited-level menu tree, button-level permissions, visual config, favorites, hide control                                                   |
| Organization    | Tree-structured departments, multi-type (Group/Company/Department/Supplier), data permission isolation, responsible-person binding, org chart |
| Configuration   | Dynamic system parameters, DB-backed, centralized third-party service config                                                                  |
| Dictionary      | Generic dictionary tables, dropdown/multi-select, batch import/export                                                                         |
| Logging         | Operation logs (field-level change details), login logs (IP/city/browser/device), error logs (TraceId)                                        |
| File Management | Upload/download, image compression/WebP conversion, group management, private files stored outside wwwroot (download endpoint implemented by the host app) |
| Code Generator  | Visual CRUD page generation (local dev only; extension `EasyAdminBlazor.CodeGenerator`)                                                       |
| Print Template  | Visual template designer, integrates with AdminTable, one-click print (extension `EasyAdminBlazor.Print`)                                     |
| Message Center  | In-site messages, system notifications                                                                                                        |
| Recycle Bin     | Soft-delete recovery, batch restore, permanent delete (with confirmation)                                                                     |

### Online Application Upgrade (Extension `EasyAdminBlazor.Upgrade`)

Admins click **Check for updates → Upgrade now** in the admin UI: the system stops the service, backs up, replaces files, starts up and runs health checks. A failed step rolls back automatically, and **users stay signed in**.

- **Separated versions**: the app version comes from the host `<Version>`, the framework version is read independently, and both are shown in the footer
- **Per-version incremental upgrades**: 1.0 → 1.1 → 1.2 in order, no manual version skipping
- **Publish once, package automatically**: a Release build drops an incremental package (~1–2 MB) into `updates/v<version>/`
- **Two sources**: local directory (manual copy) and HTTPS release index (customer self-service)
- **Zero data risk**: uploads, logs, keys, configuration and the database are never written to or deleted
- **Security checks**: triple verification (package SHA256 + file hashes + baseline hash) and ZIP path-traversal rejection
- **Failure only rolls back the current step**, then guarantees the app is started again
- **Progress is visible**: a full-screen overlay shows the progress, and the page refreshes on a countdown when the upgrade finishes
- **Deployment aware**: `Direct` / `WindowsService` / `Systemd` / `External`; automatically disabled for IIS in-process hosting
- **Standalone extension**: without the package there is no footer entry, no `/health` and no publish hook, so existing projects behave exactly as before

See [Application Upgrade](https://easyadmin.wang-zhan.com.cn/en-US/doc/应用升级) for details.

### Multi-Tenancy (SaaS)

- **Dedicated or shared databases**: `StorageMode` chooses a database per tenant (physical isolation) or a shared database per group; `DeploymentMode` distinguishes platform-hosted from self-hosted instances
- **Host-based resolution**: Automatically identifies the current tenant from the request Host — zero configuration; the domain-resolution contract now lives in the framework (`ITenantDomainResolver`)
- **Plan-controlled menus**: once a tenant is bound to a plan, the menus ticked in that plan (including ancestor groups and button permissions) are provisioned into a dedicated tenant database (shared tenants keep a single menu catalogue in the main database) — a single write path for feature scope; plus expiry dates and per-tenant user limits
- **File storage isolation**: Uploads are stored per tenant code directory
- **Cache & lock isolation**: Memory cache / Redis keys / distributed locks are all prefixed with `tenant:{code}:`

### Multi-Language

Three layers: UI localisation (switchable at runtime), localized business data (the `EasyAdminBlazor.MultiLang` extension — translation tables + `.FromLang()` + language tabs in edit dialogs), and front-office URL language prefixes (`EnableLangRoute`, `/en-US/…` renders in English, off by default). CMS content and page SEO pick up translations automatically when MultiLang is installed.

### Theme Color Switching

5 built-in primary colors (Default Blue, Fresh Green, Elegant Purple, Vibrant Orange, China Red). Switches take effect instantly and persist.

### Real-Time Chat

In-site instant messaging powered by SignalR, with real-time push and unread reminders.

### Scheduled Tasks

Integrated with FreeScheduler. Supports Cron expressions and the `[Scheduler]` attribute, plus a visual task management UI.

### Lightweight Approval (Extension)

State machine + approval record table, supporting fixed 2–3 level sequential approval. Supports or-sign, revoke, reject, transfer, rounds, and timeline. Conditional updates guarantee concurrency safety; the whole flow is transactional, and notifications are sent only after the transaction commits. Approver sources include department leader / role / specified user / form field.

### Pluggable Extensions

Add capabilities on demand via extension packages:

| Extension                     | Feature                                                                 |
| ----------------------------- | ----------------------------------------------------------------------- |
| `EasyAdminBlazor.Mail`        | SMTP / SendCloud / Tencent Cloud SES email, per-call provider selection |
| `EasyAdminBlazor.Captcha`     | Form CAPTCHA                                                            |
| `EasyAdminBlazor.Redis`       | Redis cache / message persistence                                       |
| `EasyAdminBlazor.FusionCache` | Hybrid cache acceleration                                               |
| `EasyAdminBlazor.Chat`        | Real-time chat plugin                                                   |
| `EasyAdminBlazor.MultiTenant` | Multi-tenancy support                                                   |
| `EasyAdminBlazor.Scheduler`   | Background task scheduling                                              |
| `EasyAdminBlazor.HtmlEditor`  | TinyMCE rich text editor                                                |
| `EasyAdminBlazor.WeChat`      | WeChat Mini Program, WeChat Pay integration                             |
| `EasyAdminBlazor.Approval`    | Lightweight multi-level approval (state machine)                        |
| `EasyAdminBlazor.Print`       | Print templates / report designer                                       |
| `EasyAdminBlazor.CodeGenerator` | Visual CRUD code generator                                            |
| `EasyAdminBlazor.Cms`         | Content management (content types / categories / page elements / comments) and front-office content driving |
| `EasyAdminBlazor.Sms`         | Aggregated SMS (Aliyun / Tencent / SendCloud, self-computed signatures, OTP, send logs), [docs](https://easyadmin.wang-zhan.com.cn/en-US/doc/短信扩展) |
| `EasyAdminBlazor.AliyunSms`   | Aliyun SMS sending (legacy extension, no longer maintained — use `Sms` for new projects) |
| `EasyAdminBlazor.MultiLang`   | Localized business data (translation tables + `.FromLang()` + language tabs) |
| `EasyAdminBlazor.AI`          | AI assistant (chat, model management, Function Calling, tool-call auditing) |
| `EasyAdminBlazor.BotGuard`    | Access gate (crawler checks + JS PoW + IP rate limiting, off by default, middleware must be mounted explicitly), [docs](https://easyadmin.wang-zhan.com.cn/en-US/doc/人机识别与访问闸门) |

The `AI`, `MultiLang` and `BotGuard` extensions are **not published to the public NuGet feed**; they are included for paid source-code licensees (reference the projects under `Extensions/` directly). For every configuration key, default and constraint, see the [Configuration Reference](https://easyadmin.wang-zhan.com.cn/en-US/doc/配置参考).

Your own feature can be packaged the same way — see [How to Build Your Own Extension](https://easyadmin.wang-zhan.com.cn/en-US/doc/如何自建扩展).

### Security Features

- PBKDF2 password hashing (versioned with iteration count)
- Cookie authentication + AES encryption
- CSRF protection (Antiforgery Token)
- Admin route obfuscation (AdminRouteSecret)
- Operation log audit with traceable field-level change details
- Login failure limits + CAPTCHA against brute force
- Login tickets bound to issuing tenant and timestamp; Host whitelist prevents tenant-switching via forged Host header
- SSRF hardening: per-hop address validation, no HTTPS downgrade, pinned validated IP against DNS rebinding
- XSS sanitization: applied to in-site messages, approval comments, and chat Markdown
- Private upload (set `FileSettings:PrivateRoot` to store outside wwwroot; downloads go through a business endpoint with ownership checks)
- Access-gate extension `EasyAdminBlazor.BotGuard`: crawler IP verification, JS PoW challenges on anonymous pages, per-IP sliding-window rate limiting and a global concurrency cap (off by default, middleware must be mounted explicitly by the host)

---

## Tech Stack

| Layer            | Technology                                            |
| ---------------- | ----------------------------------------------------- |
| Framework        | .NET 10 / .NET 11                                    |
| UI               | Blazor Server / BootstrapBlazor                       |
| ORM              | FreeSql (MySQL, Sqlite, PostgreSQL, SQL Server, etc.) |
| Real-time        | SignalR                                               |
| Authentication   | Cookie Authentication + ASP.NET Core Identity         |
| Cache            | IMemoryCache / Redis / FusionCache                    |
| Task Scheduling  | FreeScheduler                                         |
| Image Processing | SkiaSharp                                             |
| ID Generation    | Yitter Snowflake Algorithm                            |
| Excel            | MiniExcel                                             |
| Rich Text        | TinyMCE                                               |

---

## Quick Start

### Requirements

- .NET 10 or .NET 11 SDK
- Database: New projects created from the template default to SQLite — zero config to get running. For production, switch to MySQL 8.0+, SQL Server, PostgreSQL, or any other FreeSql-supported database.
- (Optional) Redis — required for chat, distributed cache, and other extension features.

### New Project

```bash
# Install the template package
dotnet new install EasyAdminBlazor.Templates

# Create a project from the template
dotnet new easyadmin -n MyProjectName

# Navigate into the project and run
cd MyProjectName
dotnet run
```

After startup, open the admin login page: `http://localhost:PORT/admin/{secret}`. The secret is an 8-character code generated randomly on first startup; it is printed in the console log (and kept in `.aspnet/admin-route-secret.txt`, so it survives restarts). Check the console log for the actual port as well. Default credentials: `admin` / `123yyq`.

### Source-licensed customers: reference the source directly

If you bought a source license and want your project to reference **the framework source you received** instead of the public NuGet packages, replace the package references in the generated project with project references:

```xml
<ItemGroup>
  <!-- The framework project -->
  <ProjectReference Include="..\EasyAdminBlazor\EasyAdminBlazor\EasyAdminBlazor.csproj" />
  <!-- Extensions are referenced as needed: one project per folder under Extensions/ -->
  <ProjectReference Include="..\EasyAdminBlazor\Extensions\EasyAdminBlazor.Cms\EasyAdminBlazor.Cms.csproj" />
</ItemGroup>
```

A few notes:

- **No need to reference the core library**: `EasyAdminBlazor.Core` comes transitively from the main framework project
- **Extensions are independent**: reference the project of each extension you need (one project per folder under `Extensions/`)
- **No longer tied to the framework's NuGet version**: upgrading the framework means updating that source tree; only third-party dependencies (BootstrapBlazor, FreeSql, ...) still come from NuGet
- **Publishing is unaffected**: project references only apply at build time, so your application still publishes to a deployable artifact with `dotnet publish`
- **Portability**: keep the framework source next to your project (e.g. `../EasyAdminBlazor`) and avoid absolute or cross-drive relative paths, otherwise nobody else can clone and build your project

---

## Documentation & Source

- Docs: <https://easyadmin.wang-zhan.com.cn/en-US/Doc>
- Source: <https://gitee.com/gudufy/EasyAdminBlazor>

---

## Commercial License & Source Code

**The framework itself is free to use** (NuGet package, including commercial projects); **the source code is a paid license**. Once purchased you may modify it freely, build on top of it, and ship closed-source results to your own clients.

| Capability | Free (NuGet) | Source License |
| --- | :---: | :---: |
| All features: admin, RBAC, multi-tenant, scheduler, ... | ✅ | ✅ |
| Commercial use, private deployment, delivery to clients | ✅ | ✅ |
| View and modify the framework source | ❌ | ✅ |
| Deep customization of the framework itself (base classes, built-in modules) | ❌ | ✅ |
| Lifetime updates | Community cadence | ✅ |
| One-on-one technical support | ❌ | Optional (1 year) |

- Pricing and purchase: <https://easyadmin.wang-zhan.com.cn/en-US/Pay>
- License agreement: [Free use license (NuGet package)](LICENSE), [Source code commercial license](LICENSE-SOURCE)
- Contact: 84383822@qq.com

> Projects that have purchased the source license can set `ShowSourceLink = false` in `AddEasyAdminBlazor` to remove the "Get Source Code" entry from the admin header.
