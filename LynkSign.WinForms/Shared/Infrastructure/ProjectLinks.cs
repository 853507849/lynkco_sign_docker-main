namespace LynkSign.Infrastructure;

/// <summary>
/// 项目的公开地址（源码仓库 / 最新版安装包下载页）。
///
/// <para>
/// 只在这里写一次：设置页的「项目与下载」卡片、README、安装包信息都指向同一份，
/// 免得改仓库地址时漏掉某一处、留一个已经失效的链接。
/// </para>
/// </summary>
public static class ProjectLinks
{
    /// <summary>源码仓库主页。</summary>
    public const string Repository = "https://github.com/853507849/lynkco_sign_docker-main";

    /// <summary>
    /// GitHub「最新 Release」地址：自动跳到最新一个正式版，
    /// 页面上挂着 <c>LynkSignGUI-Setup-&lt;版本&gt;.exe</c> 附件。
    /// 不写死某个版本号，发新版后不用改代码。
    /// </summary>
    public const string LatestRelease = Repository + "/releases/latest";

    /// <summary>问题反馈（Issue）列表。</summary>
    public const string Issues = Repository + "/issues";
}
