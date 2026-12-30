# 本文件演示如何在 PowerShell 7.4.x 中使用该库。
# 请从 GitHub 下载最近的构建产物并解压，或在 Visual Studio 中自行编译该库。
# 注意：Windows PowerShell 5.x 无法使用此库。

using namespace Schneegans.Unattend;
Import-Module -Name "${env:USERPROFILE}\Downloads\net8.0\UnattendGenerator.dll";
$generator = [UnattendGenerator]::new();
$config = & {
    $o = [Configuration]::Default;
    $o.LanguageSettings = [UnattendedLanguageSettings]::new(
        $generator.Lookup[ImageLanguage]('en-US'),
        [LocaleAndKeyboard]::new(
            $generator.Lookup[UserLocale]('en-US'),
            $generator.Lookup[KeyboardIdentifier]('00000409')
        ),
        $null,
        $null,
        $generator.Lookup[GeoLocation]('244')
    );
    $o.Bloatwares = [System.Collections.Immutable.ImmutableList]::Create(
        $generator.Lookup[Bloatware]('RemoveTeams'),
        $generator.Lookup[Bloatware]('RemoveOutlook')
    );
    return $o;
};
$xml = [UnattendGenerator]::Serialize(
    $generator.GenerateXml( $config )
);
[System.IO.File]::WriteAllBytes( "${env:TEMP}\autounattend.xml", $xml );