namespace UnattendGeneratorZh;

/// <summary>前端提交的表单数据（全部字段可缺省，缺省表示"沿用默认值"）。</summary>
public class RequestDto
{
  public LanguageDto? Language { get; set; }
  public string? TimeZone { get; set; }
  public AccountDto? Account { get; set; }
  public ComputerNameDto? ComputerName { get; set; }
  public PasswordDto? Password { get; set; }
  public LockoutDto? Lockout { get; set; }
  public SecurityDto? Security { get; set; }
  public OptimizationDto? Optimizations { get; set; }
  public PersonalizationDto? Personalization { get; set; }
  public WifiDto? Wifi { get; set; }
  public DiskDto? Disk { get; set; }
  public EditionDto? Edition { get; set; }
  public List<string>? Bloatware { get; set; }
  public List<ScriptDto>? Scripts { get; set; }
  public List<ComponentDto>? Components { get; set; }
  public List<string>? Architectures { get; set; }
  public bool UseNarrator { get; set; }
  public bool HidePowerShellWindows { get; set; }
  public bool KeepSensitiveFiles { get; set; }
}

public class LanguageDto
{
  public string? DisplayLanguage { get; set; }
  public string? Locale { get; set; }
  public string? Keyboard { get; set; }
  public string? SecondaryLocale { get; set; }
  public string? SecondaryKeyboard { get; set; }
  public string? TertiaryLocale { get; set; }
  public string? TertiaryKeyboard { get; set; }
  public string? GeoLocation { get; set; }
}

public class AccountDto
{
  /// <summary>microsoft | local | unattended</summary>
  public string? Mode { get; set; }

  public string? Name { get; set; }
  public string? DisplayName { get; set; }
  public string? Password { get; set; }

  /// <summary>none | builtin | own</summary>
  public string? AutoLogon { get; set; }
}

public class ComputerNameDto
{
  /// <summary>random | custom | prompt</summary>
  public string? Mode { get; set; }

  public string? Name { get; set; }
}

public class PasswordDto
{
  /// <summary>default | unlimited | custom</summary>
  public string? Mode { get; set; }

  public int? MaxAge { get; set; }
}

public class LockoutDto
{
  /// <summary>default | disabled | custom</summary>
  public string? Mode { get; set; }

  public int? Threshold { get; set; }
  public int? Duration { get; set; }
  public int? Window { get; set; }
}

public class SecurityDto
{
  public bool BypassRequirementsCheck { get; set; }
  public bool BypassNetworkCheck { get; set; }
  public bool DisableUac { get; set; }
  public bool DisableSmartScreen { get; set; }
  public bool DisableDefenderNotifications { get; set; }
  public bool DisableCoreIsolation { get; set; }
  public bool PreventDeviceEncryption { get; set; }
  public bool EnableLongPaths { get; set; }
  public bool EnableRemoteDesktop { get; set; }
  public bool AllowPowerShellScripts { get; set; }
  public bool PreventAutomaticReboot { get; set; }
  public bool DisableAutomaticRestartSignOn { get; set; }
  public bool HardenSystemDriveAcl { get; set; }
  public bool PreventDeviceApps { get; set; }
  public bool DisableWpbt { get; set; }
  public string? AppLockerPolicyXml { get; set; }
}

public class OptimizationDto
{
  /// <summary>Hide | Icon | Box | Label</summary>
  public string? TaskbarSearch { get; set; }

  public bool LeftTaskbar { get; set; }
  public bool HideTaskViewButton { get; set; }
  public bool ShowFileExtensions { get; set; }
  public bool ShowAllTrayIcons { get; set; }
  public bool ClassicContextMenu { get; set; }
  public bool DisablePointerPrecision { get; set; }
  public bool DisableWindowsUpdate { get; set; }
  public bool DeleteWindowsOld { get; set; }
  public bool DisableFastStartup { get; set; }
  public bool DisableSystemRestore { get; set; }
  public bool DisableWidgets { get; set; }
  public bool TurnOffSystemSounds { get; set; }
  public bool DisableAppSuggestions { get; set; }
  public bool DisableSac { get; set; }
  public bool DisableBingResults { get; set; }
  public bool HideEdgeFre { get; set; }
  public bool DisableEdgeStartupBoost { get; set; }
  public bool MakeEdgeUninstallable { get; set; }
  public bool DeleteEdgeDesktopIcon { get; set; }
  public bool LaunchToThisPC { get; set; }
  public bool HideInfoTip { get; set; }
  public bool ShowEndTask { get; set; }
  public bool DeleteJunctions { get; set; }
  public bool DisableLastAccess { get; set; }
  public bool PreventAutomaticReboot { get; set; }
  public bool EnableProcessAudit { get; set; }
  public bool IncludeCommandLine { get; set; }

  /// <summary>none | hidden | hiddenSystem</summary>
  public string? HideFiles { get; set; }

  /// <summary>default | performance | appearance</summary>
  public string? Effects { get; set; }

  /// <summary>default | off | custom</summary>
  public string? StickyKeys { get; set; }

  public bool VBoxGuestAdditions { get; set; }
  public bool VMwareTools { get; set; }
  public bool VirtIoGuestTools { get; set; }
  public bool ParallelsTools { get; set; }
}

public class PersonalizationDto
{
  /// <summary>default | custom</summary>
  public string? ColorMode { get; set; }

  /// <summary>dark | light</summary>
  public string? SystemTheme { get; set; }

  /// <summary>dark | light</summary>
  public string? AppsTheme { get; set; }

  public bool EnableTransparency { get; set; }
  public bool AccentColorOnStart { get; set; }
  public bool AccentColorOnBorders { get; set; }
  public string? AccentColor { get; set; }

  /// <summary>default | solid</summary>
  public string? WallpaperMode { get; set; }

  public string? WallpaperColor { get; set; }
}

public class WifiDto
{
  public bool Enabled { get; set; }
  public string? Ssid { get; set; }
  public string? Password { get; set; }
  public bool ConnectAutomatically { get; set; }
}

public class DiskDto
{
  /// <summary>default | generate</summary>
  public string? Mode { get; set; }

  /// <summary>MBR | GPT | Automatic</summary>
  public string? PartitionLayout { get; set; }

  /// <summary>none | partition</summary>
  public string? RecoveryMode { get; set; }

  public int? SystemSize { get; set; }
  public int? RecoverySize { get; set; }

  /// <summary>interactive | fixed | generated</summary>
  public string? TargetDiskMode { get; set; }

  public int? TargetDiskIndex { get; set; }
  public int? MinSizeGiB { get; set; }
  public int? MaxSizeGiB { get; set; }
  public bool AssertNoPartitions { get; set; }

  /// <summary>interactive | edition | index</summary>
  public string? InstallFromMode { get; set; }

  public string? Edition { get; set; }
  public int? InstallIndex { get; set; }

  public bool CompactOs { get; set; }
  public bool SkipIntegrityCheck { get; set; }
  public bool Disable8Dot3Names { get; set; }
  public bool PauseBeforeFormatting { get; set; }
  public bool PauseBeforeReboot { get; set; }
  public bool DisableDefender { get; set; }
  public bool UseConfigurationSet { get; set; }
}

public class EditionDto
{
  /// <summary>interactive | custom</summary>
  public string? Mode { get; set; }

  public string? Edition { get; set; }
  public string? ProductKey { get; set; }
}

public class ScriptDto
{
  /// <summary>System | FirstLogon | UserOnce | DefaultUser</summary>
  public string? Phase { get; set; }

  /// <summary>Cmd | Ps1 | Reg | Vbs</summary>
  public string? Type { get; set; }

  public string? Content { get; set; }
}

public class ComponentDto
{
  public string? Pass { get; set; }
  public string? Component { get; set; }
  public string? Xml { get; set; }
}
