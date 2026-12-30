using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using Schneegans.Unattend;
using UnattendGeneratorZh;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
  options.SerializerOptions.PropertyNameCaseInsensitive = true;
  options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

WebApplication app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// 复用同一个生成器实例（内部已加载全部内置数据表）
UnattendGenerator generator = new();

app.MapGet("/api/options", () => OptionsBuilder.Build(generator));

app.MapPost("/api/generate", async (HttpContext context) =>
{
  RequestDto? request;
  try
  {
    request = await context.Request.ReadFromJsonAsync<RequestDto>();
  }
  catch (Exception e)
  {
    return Results.BadRequest(new { error = $"请求内容无法解析：{e.Message}" });
  }

  if (request is null)
  {
    return Results.BadRequest(new { error = "请求内容为空。" });
  }

  try
  {
    Configuration configuration = ConfigurationFactory.Build(generator, request);
    XmlDocument document = generator.GenerateXml(configuration);
    byte[] bytes = UnattendGenerator.Serialize(document);
    string xml = System.Text.Encoding.UTF8.GetString(bytes);

    return Results.Ok(new
    {
      xml,
      bytes = bytes.Length,
      summary = SummaryBuilder.Build(generator, request),
    });
  }
  catch (Exception e)
  {
    return Results.BadRequest(new { error = e.Message });
  }
});

// 生成一份"最小化"示例，方便快速体验
app.MapGet("/api/sample", () => new { xml = "<xml/>" });

app.MapFallbackToFile("index.html");

Console.WriteLine("中文版 autounattend.xml 生成器已启动：http://127.0.0.1:5180");
app.Run("http://127.0.0.1:5180");
