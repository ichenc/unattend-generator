using Schneegans.Unattend;

namespace UnattendGeneratorZh;

/// <summary>把库内置的数据表整理成前端可以直接使用的下拉选项（名称已汉化）。</summary>
public static class OptionsBuilder
{
  public static object Build(UnattendGenerator generator)
  {
    List<object> displayLanguages = new();
    foreach (ImageLanguage language in generator.ImageLanguages.Values.OrderBy(l => l.DisplayName))
    {
      displayLanguages.Add(new { id = language.Id, name = ChineseNames.Language(language.DisplayName) });
    }

    List<object> locales = new();
    foreach (UserLocale locale in generator.UserLocales.Values.OrderBy(l => l.DisplayName))
    {
      locales.Add(new
      {
        id = locale.Id,
        name = ChineseNames.Locale(locale.DisplayName),
        lcid = locale.LCID,
        keyboard = locale.KeyboardLayout?.Id,
        geo = locale.GeoLocation?.Id,
      });
    }

    List<object> keyboards = new();
    foreach (KeyboardIdentifier keyboard in generator.KeyboardIdentifiers.Values.OrderBy(k => k.DisplayName))
    {
      keyboards.Add(new { id = keyboard.Id, name = ChineseNames.Keyboard(keyboard.DisplayName) });
    }

    List<object> geoLocations = new();
    foreach (GeoLocation geo in generator.GeoLocations.Values.OrderBy(g => g.DisplayName))
    {
      geoLocations.Add(new { id = geo.Id, name = ChineseNames.Country(geo.DisplayName) });
    }

    List<object> timeZones = new();
    foreach (TimeOffset timeZone in generator.TimeOffsets.Values.OrderBy(t => t.DisplayName))
    {
      timeZones.Add(new { id = timeZone.Id, name = ChineseNames.TimeZone(timeZone.Id) });
    }

    List<object> editions = new();
    foreach (WindowsEdition edition in generator.WindowsEditions.Values.OrderBy(e => e.DisplayName))
    {
      editions.Add(new
      {
        id = edition.Id,
        name = ChineseNames.Edition(edition.DisplayName),
        key = edition.ProductKey,
        visible = edition.Visible,
      });
    }

    List<object> bloatware = new();
    foreach (Bloatware item in generator.Bloatwares.Values.OrderBy(b => b.DisplayName))
    {
      bloatware.Add(new
      {
        id = item.Id,
        name = ChineseNames.Bloatware(item.DisplayName),
        steps = item.StepsLabel,
      });
    }

    List<object> components = new();
    foreach (Component component in generator.Components.Values.OrderBy(c => c.Id))
    {
      components.Add(new
      {
        id = component.Id,
        passes = component.Passes.Select(p => p.ToString()).ToArray(),
        uri = component.Uri,
      });
    }

    return new
    {
      displayLanguages,
      locales,
      keyboards,
      geoLocations,
      timeZones,
      editions,
      bloatware,
      components,
      passes = Enum.GetNames<Pass>(),
      architectures = Enum.GetNames<ProcessorArchitecture>(),
      scriptPhases = new[] { "System", "FirstLogon", "UserOnce", "DefaultUser" },
      scriptTypes = new[] { "Cmd", "Ps1", "Reg", "Vbs" },
    };
  }
}
