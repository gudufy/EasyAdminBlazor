using System.Security.Cryptography;

namespace EasyAdminBlazorDemo;

/// <summary>
/// 后台路由安全码（AdminRouteSecret）的生成与持久化。
///
/// 框架用它做后台路由混淆：必须先访问 /Admin/{安全码} 拿到 cookie，
/// 之后的 /Admin/... 请求才不会被 404 掉（见 AdminRouteSecretMiddleware）。
///
/// 这里不写死一个值：写死的值所有客户都一样，扫描器拿到一个就能扫遍所有
/// 用模板建出来的站点。改成首次启动时随机生成 8 位并落盘，之后一直复用——
/// 每个客户的后台入口地址都不同，重启也不会变。
/// </summary>
internal static class AdminRouteSecretProvider
{
    /// <summary>
    /// 候选字符集。去掉 0/O/1/I/l 等容易看错的字符，人工抄写时不容易出错。
    /// 共 56 个字符，8 位约有 46 bit 熵。
    /// </summary>
    private const string Alphabet = "23456789abcdefghjkmnpqrstuvwxyzABCDEFGHJKMNPQRSTUVWXYZ";

    /// <summary>安全码长度。</summary>
    private const int SecretLength = 8;

    /// <summary>进程内缓存，避免每次渲染页面都读一次文件。</summary>
    private static string? _cached;

    /// <summary>
    /// 取当前应用的后台安全码：文件里已有就用，没有就随机生成一个并写入文件。
    /// </summary>
    /// <param name="contentRootPath">应用内容根目录。安全码保存在其下的 .aspnet 目录里。</param>
    public static string GetOrCreate(string contentRootPath)
    {
        if (_cached is not null) { return _cached; }

        var file = Path.Combine(contentRootPath, ".aspnet", "admin-route-secret.txt");
        var secret = TryRead(file);
        if (secret is null)
        {
            secret = Generate();
            TryWrite(file, secret);
        }

        _cached = secret;
        return secret;
    }

    /// <summary>
    /// 用密码学随机数生成安全码。
    /// RandomNumberGenerator.GetInt32 在 [0, max) 上均匀分布，逐位取不会引入偏置。
    /// </summary>
    private static string Generate()
    {
        var chars = new char[SecretLength];
        for (var i = 0; i < SecretLength; i++)
        {
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }
        return new string(chars);
    }

    /// <summary>读取已保存的安全码；文件不存在或内容为空时返回 null。</summary>
    private static string? TryRead(string file)
    {
        try
        {
            if (!File.Exists(file)) { return null; }
            var text = File.ReadAllText(file).Trim();
            return text.Length > 0 ? text : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// 保存安全码。落盘失败（例如内容根目录只读）时不阻断启动：
    /// 本次运行照常可用，只是重启后安全码会重新生成。
    /// </summary>
    private static void TryWrite(string file, string secret)
    {
        try
        {
            var dir = Path.GetDirectoryName(file);
            if (!string.IsNullOrEmpty(dir)) { Directory.CreateDirectory(dir); }
            File.WriteAllText(file, secret);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[警告] 后台安全码写入 {file} 失败：{ex.Message}。本次运行仍可用，重启后安全码会重新生成。");
        }
    }
}
