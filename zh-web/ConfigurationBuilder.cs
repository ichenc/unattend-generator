using System.Collections.Immutable;
using System.Drawing;
using System.Globalization;
using Schneegans.Unattend;

namespace UnattendGeneratorZh;

/// <summary>把前端提交的中文表单转换成库里的 <see cref="Configuration"/> 对象。</summary>
public static class ConfigurationFactory
{
  public static Configuration Build(UnattendGenerator generator, RequestDto r)
  {
    Configuration c = Configuration.Default;

    c = ApplyLanguage(generator, c, r);
    c = ApplyTimeZone(generator, c, r);
    c = ApplyAccount(c, r);
    c = ApplyComputerName(c, r);
    c = ApplyPassword(c, r);
    c = ApplyLockout(c, r);
    c = ApplySecurity(c, r);
    c = ApplyOptimizations(c, r);
    c = ApplyPersonalization(c, r);
    c = ApplyWifi(c, r);
    c = ApplyDisk(generator, c, r);
    c = ApplyEdition(generator, c, r);
    c = ApplyBloatware(generator, c, r);
    c = ApplyScripts(c, r);
    c = ApplyComponents(c, r);
    c = ApplyArchitectures(c, r);

    c = c with
    {
      UseNarrator = r.UseNarrator,
      HidePowerShellWindows = r.HidePowerShellWindows,
      KeepSensitiveFiles = r.KeepSensitiveFiles,
    };

    return c;
  }

  // ---------- 语言与区域 ----------
  private static Configuration ApplyLanguage(UnattendGenerator generator, Configuration c, RequestDto r)
  {
    LanguageDto? l = r.Language;
    if (l is null || string.IsNullOrEmpty(l.DisplayLanguage) || string.IsNullOrEmpty(l.Locale)
      || string.IsNullOrEmpty(l.Keyboard) || string.IsNullOrEmpty(l.GeoLocation))
    {
      return c;
    }

    LocaleAndKeyboard? second = null;
    if (!string.IsNullOrEmpty(l.SecondaryLocale) && !string.IsNullOrEmpty(l.SecondaryKeyboard))
    {
      second = new LocaleAndKeyboard(
        generator.Lookup<UserLocale>(l.SecondaryLocale),
        generator.Lookup<KeyboardIdentifier>(l.SecondaryKeyboard));
    }

    LocaleAndKeyboard? third = null;
    if (!string.IsNullOrEmpty(l.TertiaryLocale) && !string.IsNullOrEmpty(l.TertiaryKeyboard))
    {
      third = new LocaleAndKeyboard(
        generator.Lookup<UserLocale>(l.TertiaryLocale),
        generator.Lookup<KeyboardIdentifier>(l.TertiaryKeyboard));
    }

    return c with
    {
      LanguageSettings = new UnattendedLanguageSettings(
        ImageLanguage: generator.Lookup<ImageLanguage>(l.DisplayLanguage),
        LocaleAndKeyboard: new LocaleAndKeyboard(
          generator.Lookup<UserLocale>(l.Locale),
          generator.Lookup<KeyboardIdentifier>(l.Keyboard)),
        LocaleAndKeyboard2: second,
        LocaleAndKeyboard3: third,
        GeoLocation: generator.Lookup<GeoLocation>(l.GeoLocation)),
    };
  }

  // ---------- 时区 ----------
  private static Configuration ApplyTimeZone(UnattendGenerator generator, Configuration c, RequestDto r)
  {
    if (string.IsNullOrEmpty(r.TimeZone))
    {
      return c;
    }

    return c with
    {
      TimeZoneSettings = new ExplicitTimeZoneSettings(generator.Lookup<TimeOffset>(r.TimeZone)),
    };
  }

  // ---------- 用户账户 ----------
  private static Configuration ApplyAccount(Configuration c, RequestDto r)
  {
    AccountDto? a = r.Account;
    if (a is null)
    {
      return c;
    }

    switch (a.Mode)
    {
      case "microsoft":
        return c with { AccountSettings = new InteractiveMicrosoftAccountSettings() };
      case "local":
        return c with { AccountSettings = new InteractiveLocalAccountSettings() };
      case "unattended":
        string name = (a.Name ?? "user").Trim();
        string displayName = string.IsNullOrWhiteSpace(a.DisplayName) ? name : a.DisplayName.Trim();
        string password = a.Password ?? string.Empty;

        IAutoLogonSettings autoLogon = a.AutoLogon switch
        {
          "builtin" => new BuiltinAutoLogonSettings(password),
          "own" => new OwnAutoLogonSettings(),
          _ => new NoneAutoLogonSettings(),
        };

        Account account = new(name, displayName, password, Constants.AdministratorsGroup);
        return c with
        {
          AccountSettings = new UnattendedAccountSettings(
            ImmutableList.Create(account),
            autoLogon,
            obscurePasswords: true),
        };
      default:
        return c;
    }
  }

  // ---------- 计算机名 ----------
  private static Configuration ApplyComputerName(Configuration c, RequestDto r)
  {
    ComputerNameDto? n = r.ComputerName;
    if (n is null)
    {
      return c;
    }

    return c with
    {
      ComputerNameSettings = n.Mode switch
      {
        "custom" => new CustomComputerNameSettings(n.Name),
        "prompt" => new PromptComputerNameSettings(),
        _ => new RandomComputerNameSettings(),
      },
    };
  }

  // ---------- 密码有效期 ----------
  private static Configuration ApplyPassword(Configuration c, RequestDto r)
  {
    PasswordDto? p = r.Password;
    if (p is null)
    {
      return c;
    }

    return c with
    {
      PasswordExpirationSettings = p.Mode switch
      {
        "unlimited" => new UnlimitedPasswordExpirationSettings(),
        "custom" => new CustomPasswordExpirationSettings(p.MaxAge ?? 42),
        _ => new DefaultPasswordExpirationSettings(),
      },
    };
  }

  // ---------- 账户锁定 ----------
  private static Configuration ApplyLockout(Configuration c, RequestDto r)
  {
    LockoutDto? l = r.Lockout;
    if (l is null)
    {
      return c;
    }

    return c with
    {
      LockoutSettings = l.Mode switch
      {
        "disabled" => new DisableLockoutSettings(),
        "custom" => new CustomLockoutSettings(l.Threshold ?? 0, l.Duration ?? 30, l.Window ?? 30),
        _ => new DefaultLockoutSettings(),
      },
    };
  }

  // ---------- 安全 ----------
  private static Configuration ApplySecurity(Configuration c, RequestDto r)
  {
    SecurityDto? s = r.Security;
    if (s is null)
    {
      return c;
    }

    c = c with
    {
      BypassNetworkCheck = s.BypassNetworkCheck,
      DisableUac = s.DisableUac,
      DisableSmartScreen = s.DisableSmartScreen,
      DisableCoreIsolation = s.DisableCoreIsolation,
      PreventDeviceEncryption = s.PreventDeviceEncryption,
      EnableLongPaths = s.EnableLongPaths,
      EnableRemoteDesktop = s.EnableRemoteDesktop,
      AllowPowerShellScripts = s.AllowPowerShellScripts,
      PreventAutomaticReboot = s.PreventAutomaticReboot,
      DisableAutomaticRestartSignOn = s.DisableAutomaticRestartSignOn,
      HardenSystemDriveAcl = s.HardenSystemDriveAcl,
      PreventDeviceApps = s.PreventDeviceApps,
      DisableWpbt = s.DisableWpbt,
    };

    if (!string.IsNullOrWhiteSpace(s.AppLockerPolicyXml))
    {
      c = c with { AppLockerSettings = new ConfigureAppLockerSettings(s.AppLockerPolicyXml!) };
    }

    return c;
  }

  // ---------- 优化 ----------
  private static Configuration ApplyOptimizations(Configuration c, RequestDto r)
  {
    OptimizationDto? o = r.Optimizations;
    if (o is null)
    {
      return c;
    }

    c = c with
    {
      TaskbarSearch = o.TaskbarSearch switch
      {
        "Hide" => TaskbarSearchMode.Hide,
        "Icon" => TaskbarSearchMode.Icon,
        "Label" => TaskbarSearchMode.Label,
        _ => TaskbarSearchMode.Box,
      },
      LeftTaskbar = o.LeftTaskbar,
      HideTaskViewButton = o.HideTaskViewButton,
      ShowFileExtensions = o.ShowFileExtensions,
      ShowAllTrayIcons = o.ShowAllTrayIcons,
      ClassicContextMenu = o.ClassicContextMenu,
      DisablePointerPrecision = o.DisablePointerPrecision,
      DisableWindowsUpdate = o.DisableWindowsUpdate,
      DeleteWindowsOld = o.DeleteWindowsOld,
      DisableFastStartup = o.DisableFastStartup,
      DisableSystemRestore = o.DisableSystemRestore,
      DisableWidgets = o.DisableWidgets,
      TurnOffSystemSounds = o.TurnOffSystemSounds,
      DisableAppSuggestions = o.DisableAppSuggestions,
      DisableSac = o.DisableSac,
      DisableBingResults = o.DisableBingResults,
      HideEdgeFre = o.HideEdgeFre,
      DisableEdgeStartupBoost = o.DisableEdgeStartupBoost,
      MakeEdgeUninstallable = o.MakeEdgeUninstallable,
      DeleteEdgeDesktopIcon = o.DeleteEdgeDesktopIcon,
      LaunchToThisPC = o.LaunchToThisPC,
      HideInfoTip = o.HideInfoTip,
      ShowEndTask = o.ShowEndTask,
      DeleteJunctions = o.DeleteJunctions,
      DisableLastAccess = o.DisableLastAccess,
      PreventAutomaticReboot = o.PreventAutomaticReboot,
      VBoxGuestAdditions = o.VBoxGuestAdditions,
      VMwareTools = o.VMwareTools,
      VirtIoGuestTools = o.VirtIoGuestTools,
      ParallelsTools = o.ParallelsTools,
      ProcessAuditSettings = o.EnableProcessAudit
        ? new EnabledProcessAuditSettings(o.IncludeCommandLine)
        : new DisabledProcessAuditSettings(),
      HideFiles = o.HideFiles switch
      {
        "hidden" => HideModes.Hidden,
        "hiddenSystem" => HideModes.HiddenSystem,
        _ => HideModes.None,
      },
      Effects = o.Effects switch
      {
        "performance" => new BestPerformanceEffects(),
        "appearance" => new BestAppearanceEffects(),
        _ => new DefaultEffects(),
      },
      StickyKeysSettings = o.StickyKeys switch
      {
        "off" => new DisabledStickyKeysSettings(),
        _ => new DefaultStickyKeysSettings(),
      },
    };

    return c;
  }

  // ---------- 个性化 ----------
  private static Configuration ApplyPersonalization(Configuration c, RequestDto r)
  {
    PersonalizationDto? p = r.Personalization;
    if (p is null)
    {
      return c;
    }

    if (p.ColorMode == "custom")
    {
      Color accent = ParseColor(p.AccentColor, Color.FromArgb(0, 120, 212));
      c = c with
      {
        ColorSettings = new CustomColorSettings(
          SystemTheme: p.SystemTheme == "light" ? ColorTheme.Light : ColorTheme.Dark,
          AppsTheme: p.AppsTheme == "light" ? ColorTheme.Light : ColorTheme.Dark,
          EnableTransparency: p.EnableTransparency,
          AccentColorOnStart: p.AccentColorOnStart,
          AccentColorOnBorders: p.AccentColorOnBorders,
          AccentColor: accent),
      };
    }

    if (p.WallpaperMode == "solid")
    {
      c = c with
      {
        WallpaperSettings = new SolidWallpaperSettings(ParseColor(p.WallpaperColor, Color.Black)),
      };
    }

    return c;
  }

  private static Color ParseColor(string? text, Color fallback)
  {
    if (string.IsNullOrWhiteSpace(text))
    {
      return fallback;
    }

    string value = text.Trim();
    if (value.StartsWith('#'))
    {
      value = value[1..];
    }

    if (value.Length == 6 && int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb))
    {
      return Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
    }

    try
    {
      return ColorTranslator.FromHtml(value);
    }
    catch (Exception)
    {
      return fallback;
    }
  }

  // ---------- 无线网络 ----------
  private static Configuration ApplyWifi(Configuration c, RequestDto r)
  {
    WifiDto? w = r.Wifi;
    if (w is null || !w.Enabled || string.IsNullOrWhiteSpace(w.Ssid))
    {
      return c with { WifiSettings = new SkipWifiSettings() };
    }

    bool hasPassword = !string.IsNullOrEmpty(w.Password);

    return c with
    {
      WifiSettings = new ParameterizedWifiSettings(
        Name: w.Ssid!.Trim(),
        Password: w.Password ?? string.Empty,
        ConnectAutomatically: w.ConnectAutomatically,
        Authentication: hasPassword ? WifiAuthentications.WPA2PSK : WifiAuthentications.Open,
        NonBroadcast: false),
    };
  }

  // ---------- 磁盘与安装 ----------
  private static Configuration ApplyDisk(UnattendGenerator generator, Configuration c, RequestDto r)
  {
    DiskDto? d = r.Disk;
    if (d is null)
    {
      return c;
    }

    if (d.Mode != "generate")
    {
      return c with
      {
        PESettings = new DefaultPESettings(
          EditionSettings: new InteractiveEditionSettings(),
          BypassRequirementsCheck: d.UseConfigurationSet ? false : true,
          UseConfigurationSet: d.UseConfigurationSet),
      };
    }

    ITargetDiskSettings targetDisk = d.TargetDiskMode switch
    {
      "fixed" => new FixedTargetDiskSettings(d.TargetDiskIndex ?? 0),
      "generated" => new GeneratedTargetDiskSettings(
        minSizeGiB: d.MinSizeGiB,
        maxSizeGiB: d.MaxSizeGiB,
        index: d.TargetDiskIndex ?? 0,
        assertNoPartitions: d.AssertNoPartitions),
      _ => new InteractiveTargetDiskSettings(),
    };

    IPartitionSettings partitionSettings = new UnattendedPartitionSettings(
      TargetDiskSettings: targetDisk,
      PartitionLayout: d.PartitionLayout switch
      {
        "MBR" => PartitionLayout.MBR,
        "Automatic" => PartitionLayout.Automatic,
        _ => PartitionLayout.GPT,
      },
      RecoveryMode: d.RecoveryMode == "none" ? RecoveryMode.None : RecoveryMode.Partition,
      SystemSize: d.SystemSize ?? Constants.SystemPartitionSize,
      RecoverySize: d.RecoverySize ?? Constants.RecoveryPartitionSize);

    IInstallFromSettings installFrom = d.InstallFromMode switch
    {
      "edition" => new EditionInstallFromSettings(generator.Lookup<WindowsEdition>(d.Edition ?? "pro")),
      "index" => new IndexInstallFromSettings(d.InstallIndex ?? 0),
      _ => new InteractiveInstallFromSettings(),
    };

    return c with
    {
      PESettings = new GeneratePESettings(
        PartitionSettings: partitionSettings,
        InstallFromSettings: installFrom,
        PagingFileSettings: new AutomaticPagingFileSettings(),
        DisableDefender: d.DisableDefender,
        Disable8Dot3Names: d.Disable8Dot3Names,
        PauseBeforeFormatting: d.PauseBeforeFormatting,
        PauseBeforeReboot: d.PauseBeforeReboot,
        CompactOs: d.CompactOs,
        SkipIntegrityCheck: d.SkipIntegrityCheck),
    };
  }

  // ---------- 版本与密钥 ----------
  private static Configuration ApplyEdition(UnattendGenerator generator, Configuration c, RequestDto r)
  {
    EditionDto? e = r.Edition;
    if (e is null)
    {
      return c;
    }

    if (e.Mode == "custom" && !string.IsNullOrWhiteSpace(e.ProductKey))
    {
      ProductKey key = new(e.ProductKey!.Trim());
      c = c with { ActivationKey = key };

      if (c.PESettings is DefaultPESettings dps)
      {
        c = c with
        {
          PESettings = dps with { EditionSettings = new CustomEditionSettings(key) },
        };
      }
    }
    else if (e.Mode == "edition" && !string.IsNullOrWhiteSpace(e.Edition))
    {
      WindowsEdition edition = generator.Lookup<WindowsEdition>(e.Edition!);

      if (c.PESettings is DefaultPESettings dps)
      {
        c = c with
        {
          PESettings = dps with { EditionSettings = new UnattendedEditionSettings(edition) },
        };
      }
    }

    return c;
  }

  // ---------- 预装软件清理 ----------
  private static Configuration ApplyBloatware(UnattendGenerator generator, Configuration c, RequestDto r)
  {
    if (r.Bloatware is null || r.Bloatware.Count == 0)
    {
      return c;
    }

    ImmutableList<Bloatware>.Builder list = ImmutableList.CreateBuilder<Bloatware>();
    foreach (string id in r.Bloatware)
    {
      if (generator.Bloatwares.TryGetValue(id, out Bloatware? bw))
      {
        list.Add(bw);
      }
    }

    return c with { Bloatwares = list.ToImmutable() };
  }

  // ---------- 自定义脚本 ----------
  private static Configuration ApplyScripts(Configuration c, RequestDto r)
  {
    if (r.Scripts is null || r.Scripts.Count == 0)
    {
      return c;
    }

    ImmutableList<Script>.Builder scripts = ImmutableList.CreateBuilder<Script>();
    foreach (ScriptDto s in r.Scripts)
    {
      if (string.IsNullOrWhiteSpace(s.Content))
      {
        continue;
      }

      ScriptPhase phase = s.Phase switch
      {
        "FirstLogon" => ScriptPhase.FirstLogon,
        "UserOnce" => ScriptPhase.UserOnce,
        "DefaultUser" => ScriptPhase.DefaultUser,
        _ => ScriptPhase.System,
      };

      ScriptType type = s.Type switch
      {
        "Cmd" => ScriptType.Cmd,
        "Reg" => ScriptType.Reg,
        "Vbs" => ScriptType.Vbs,
        _ => ScriptType.Ps1,
      };

      scripts.Add(new Script(s.Content!, phase, type));
    }

    return c with
    {
      ScriptSettings = new ScriptSettings(scripts.ToImmutable(), RestartExplorer: false),
    };
  }

  // ---------- 自定义 XML 组件 ----------
  private static Configuration ApplyComponents(Configuration c, RequestDto r)
  {
    if (r.Components is null || r.Components.Count == 0)
    {
      return c;
    }

    ImmutableDictionary<ComponentAndPass, string>.Builder dict =
      ImmutableDictionary.CreateBuilder<ComponentAndPass, string>();

    foreach (ComponentDto item in r.Components)
    {
      if (string.IsNullOrWhiteSpace(item.Xml) || string.IsNullOrWhiteSpace(item.Component))
      {
        continue;
      }

      Pass pass = item.Pass switch
      {
        "offlineServicing" => Pass.offlineServicing,
        "windowsPE" => Pass.windowsPE,
        "generalize" => Pass.generalize,
        "auditSystem" => Pass.auditSystem,
        "auditUser" => Pass.auditUser,
        "oobeSystem" => Pass.oobeSystem,
        _ => Pass.specialize,
      };

      dict[new ComponentAndPass(item.Component!.Trim(), pass)] = item.Xml!;
    }

    return c with { Components = dict.ToImmutable() };
  }

  // ---------- 处理器架构 ----------
  private static Configuration ApplyArchitectures(Configuration c, RequestDto r)
  {
    if (r.Architectures is null || r.Architectures.Count == 0)
    {
      return c;
    }

    ImmutableHashSet<ProcessorArchitecture>.Builder archs = ImmutableHashSet.CreateBuilder<ProcessorArchitecture>();
    foreach (string a in r.Architectures)
    {
      archs.Add(a switch
      {
        "arm64" => ProcessorArchitecture.arm64,
        "x86" => ProcessorArchitecture.x86,
        _ => ProcessorArchitecture.amd64,
      });
    }

    return c with { ProcessorArchitectures = archs.ToImmutable() };
  }
}
