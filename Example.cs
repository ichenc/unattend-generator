using System;
using System.Collections.Immutable;
using System.Xml;
using System.IO;

namespace Schneegans.Unattend;

/// <summary>
/// 本文件演示如何把该生成器作为独立应用程序使用。要运行这段代码，请在 Visual Studio 中
/// 将项目的输出类型从“类库”改为“控制台应用程序”。
/// </summary>
class Example
{
  public static void Main(string[] args)
  {
    UnattendGenerator generator = new();
    XmlDocument xml = generator.GenerateXml(
      Configuration.Default with
      {
        LanguageSettings = new UnattendedLanguageSettings(
          ImageLanguage: generator.Lookup<ImageLanguage>("en-US"),
          LocaleAndKeyboard: new LocaleAndKeyboard(
            generator.Lookup<UserLocale>("en-US"),
            generator.Lookup<KeyboardIdentifier>("00000409")
          ),
          LocaleAndKeyboard2: null,
          LocaleAndKeyboard3: null,
          GeoLocation: generator.Lookup<GeoLocation>("244")
        ),
        Bloatwares = ImmutableList.CreateRange(
          [
            generator.Lookup<Bloatware>("RemoveTeams"),
            generator.Lookup<Bloatware>("RemoveOutlook"),
          ]
        ),
      }
    );

    string path = Environment.ExpandEnvironmentVariables(@"%TEMP%\autounattend.xml");
    File.WriteAllBytes(path, UnattendGenerator.Serialize(xml));
  }
}
