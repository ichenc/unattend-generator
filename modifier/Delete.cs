namespace Schneegans.Unattend;

class DeleteModifier(ModifierContext context) : Modifier(context)
{
  public override void Process()
  {
    if (Configuration.KeepSensitiveFiles)
    {
      return;
    }

    if (Configuration.AccountSettings is UnattendedAccountSettings settings)
    {
      if (settings.AutoLogonSettings is NoneAutoLogonSettings)
      {
        throw new ConfigurationException("若要删除敏感文件，必须让 Windows 登录到管理员账户。");
      }
    }

    FirstLogonScript.Append("""
      Remove-Item -LiteralPath @(
        'C:\Windows\Panther\unattend.xml';
        'C:\Windows\Panther\unattend-original.xml';
        'C:\Windows\Setup\Scripts\Wifi.xml';
      ) -Force -ErrorAction 'SilentlyContinue' -Verbose;
      """);
  }
}