using Schneegans.Unattend;

namespace UnattendGeneratorZh;

/// <summary>把用户的选择整理成中文摘要，便于在界面上核对。</summary>
public static class SummaryBuilder
{
  public static List<string> Build(UnattendGenerator generator, RequestDto r)
  {
    List<string> items = new();

    if (r.Language is { } l && !string.IsNullOrEmpty(l.DisplayLanguage))
    {
      string display = l.DisplayLanguage;
      if (generator.ImageLanguages.TryGetValue(l.DisplayLanguage!, out ImageLanguage? imageLanguage))
      {
        display = ChineseNames.Language(imageLanguage.DisplayName);
      }

      string locale = l.Locale ?? string.Empty;
      if (l.Locale is not null && generator.UserLocales.TryGetValue(l.Locale, out UserLocale? userLocale))
      {
        locale = ChineseNames.Locale(userLocale.DisplayName);
      }

      string keyboard = l.Keyboard ?? string.Empty;
      if (l.Keyboard is not null && generator.KeyboardIdentifiers.TryGetValue(l.Keyboard, out KeyboardIdentifier? keyboardIdentifier))
      {
        keyboard = ChineseNames.Keyboard(keyboardIdentifier.DisplayName);
      }

      string geo = l.GeoLocation ?? string.Empty;
      if (l.GeoLocation is not null && generator.GeoLocations.TryGetValue(l.GeoLocation, out GeoLocation? geoLocation))
      {
        geo = ChineseNames.Country(geoLocation.DisplayName);
      }

      items.Add($"显示语言：{display}；区域：{locale}；键盘：{keyboard}；地理位置：{geo}");
    }

    if (!string.IsNullOrEmpty(r.TimeZone))
    {
      items.Add($"时区：{ChineseNames.TimeZone(r.TimeZone)}");
    }

    switch (r.Account?.Mode)
    {
      case "microsoft":
        items.Add("账户：安装时由用户自行登录微软账户");
        break;
      case "local":
        items.Add("账户：安装时由用户自行创建本地账户");
        break;
      case "unattended":
        items.Add($"账户：预置本地账户 {r.Account.Name}"
          + (r.Account.AutoLogon == "builtin" ? "（自动登录内置 Administrator）"
            : r.Account.AutoLogon == "own" ? "（自动登录该账户）" : "（不自动登录）"));
        break;
    }

    switch (r.ComputerName?.Mode)
    {
      case "custom":
        items.Add($"计算机名：{r.ComputerName.Name}");
        break;
      case "prompt":
        items.Add("计算机名：安装过程中弹窗询问");
        break;
      default:
        items.Add("计算机名：随机生成");
        break;
    }

    switch (r.Password?.Mode)
    {
      case "unlimited":
        items.Add("密码有效期：永不过期");
        break;
      case "custom":
        items.Add($"密码有效期：{r.Password.MaxAge} 天");
        break;
      default:
        items.Add("密码有效期：系统默认");
        break;
    }

    switch (r.Lockout?.Mode)
    {
      case "disabled":
        items.Add("账户锁定：已关闭");
        break;
      case "custom":
        items.Add($"账户锁定：阈值 {r.Lockout.Threshold} 次 / 持续 {r.Lockout.Duration} 分钟 / 计数窗口 {r.Lockout.Window} 分钟");
        break;
    }

    List<string> switches = new();
    void Add(bool enabled, string text)
    {
      if (enabled)
      {
        switches.Add(text);
      }
    }

    SecurityDto? s = r.Security;
    if (s is not null)
    {
      Add(s.BypassRequirementsCheck, "绕过 Windows 硬件要求检查");
      Add(s.BypassNetworkCheck, "跳过联网检查");
      Add(s.DisableUac, "关闭 UAC 用户账户控制");
      Add(s.DisableSmartScreen, "关闭 SmartScreen 智能屏幕");
      Add(s.DisableCoreIsolation, "关闭内存完整性（核心隔离）");
      Add(s.PreventDeviceEncryption, "禁止自动设备加密");
      Add(s.EnableLongPaths, "启用长路径支持");
      Add(s.EnableRemoteDesktop, "启用远程桌面");
      Add(s.AllowPowerShellScripts, "允许本地 PowerShell 脚本");
      Add(s.DisableAutomaticRestartSignOn, "防止自动重启后自动登录");
      Add(s.HardenSystemDriveAcl, "加固系统盘访问控制");
      Add(s.PreventDeviceApps, "禁止设备应用程序安装");
      Add(s.DisableWpbt, "关闭 Windows 预启动安全技术");
    }

    OptimizationDto? o = r.Optimizations;
    if (o is not null)
    {
      Add(o.DisableWindowsUpdate, "禁用 Windows 更新");
      Add(o.DisableFastStartup, "关闭快速启动");
      Add(o.DisableSystemRestore, "关闭系统还原");
      Add(o.DisableWidgets, "禁用小组件");
      Add(o.DisableAppSuggestions, "禁用应用推荐与广告");
      Add(o.TurnOffSystemSounds, "关闭系统提示音");
      Add(o.ClassicContextMenu, "使用经典右键菜单");
      Add(o.LeftTaskbar, "任务栏左对齐");
      Add(o.ShowFileExtensions, "显示文件扩展名");
      Add(o.ShowAllTrayIcons, "显示所有托盘图标");
      Add(o.HideTaskViewButton, "隐藏任务视图按钮");
      Add(o.DisableBingResults, "禁用 Bing 搜索");
      Add(o.DisablePointerPrecision, "禁用指针精确度");
      Add(o.HideEdgeFre, "隐藏 Edge 免费版推广");
      Add(o.DisableEdgeStartupBoost, "禁用 Edge 启动增强");
      Add(o.MakeEdgeUninstallable, "使 Edge 无法卸载");
      Add(o.DeleteEdgeDesktopIcon, "删除 Edge 桌面图标");
      Add(o.LaunchToThisPC, "文件资源管理器默认打开「此电脑」");
      Add(o.HideInfoTip, "隐藏提示信息");
      Add(o.ShowEndTask, "显示任务管理器「结束任务」按钮");
      Add(o.DeleteWindowsOld, "删除 Windows.old");
      Add(o.DisableLastAccess, "关闭最后访问时间更新");
      Add(o.PreventAutomaticReboot, "防止自动重启");
      Add(o.DeleteJunctions, "删除目录联接点");
    }

    if (switches.Count > 0)
    {
      items.Add("已启用的开关：" + string.Join("、", switches));
    }

    if (r.Bloatware is { Count: > 0 })
    {
      items.Add($"清理预装应用 {r.Bloatware.Count} 项");
    }

    if (r.Wifi is { Enabled: true } w && !string.IsNullOrWhiteSpace(w.Ssid))
    {
      items.Add($"无线网络：{w.Ssid}（{(w.ConnectAutomatically ? "自动连接" : "手动连接")}）");
    }

    if (r.Disk?.Mode == "generate")
    {
      items.Add("磁盘：使用自定义 pe.cmd 脚本完成分区与安装");
    }

    if (r.Scripts is { Count: > 0 })
    {
      items.Add($"自定义脚本 {r.Scripts.Count} 个");
    }

    if (r.Components is { Count: > 0 })
    {
      items.Add($"自定义 XML 组件 {r.Components.Count} 个");
    }

    if (r.Architectures is { Count: > 0 })
    {
      items.Add("处理器架构：" + string.Join("、", r.Architectures));
    }

    Add(r.UseNarrator, "启用讲述人");
    Add(r.HidePowerShellWindows, "隐藏 PowerShell 窗口");
    Add(r.KeepSensitiveFiles, "保留安装过程中的敏感文件");

    if (r.KeepSensitiveFiles)
    {
      items.Add("已保留安装过程中的敏感文件");
    }

    return items;
  }
}
