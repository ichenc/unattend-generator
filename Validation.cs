using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Schneegans.Unattend;

public static class Validation
{
  public static T NotNull<T>([NotNull] T? property, [CallerArgumentExpression(nameof(property))] string field = "") where T : struct
  {
    if (property == null)
    {
      throw new ConfigurationException($"必须设置参数 '{field}'。");
    }
    else
    {
      return (T)property;
    }
  }

  public static string StringNotEmpty([NotNull] string? property, [CallerArgumentExpression(nameof(property))] string field = "")
  {
    if (string.IsNullOrEmpty(property))
    {
      throw new ConfigurationException($"必须设置参数 '{field}'。");
    }
    else
    {
      return property;
    }
  }

  [return: NotNull]
  public static int InRange([NotNull] int? property, int? min = null, int? max = null, [CallerArgumentExpression(nameof(property))] string field = "")
  {
    NotNull(property, field);

    if (min.HasValue)
    {
      if (property < min)
      {
        throw new ConfigurationException($"参数 '{field}' 的值不能小于 {min}，实际为 {property}。");
      }
    }
    if (max.HasValue)
    {
      if (property > max)
      {
        throw new ConfigurationException($"参数 '{field}' 的值不能大于 {max}，实际为 {property}。");
      }
    }

    return (int)property;
  }
}