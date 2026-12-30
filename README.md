# UnattendGenerator（无人值守安装应答文件生成器）

本项目是 [schneegans.de 在线 autounattend.xml 生成器](https://schneegans.de/windows/unattend-generator/) 所依赖的核心 C# 类库。它根据一份 `Configuration` 配置对象，生成 Windows 安装程序使用的 `autounattend.xml` 应答文件，并可自动生成随安装执行的 PowerShell / CMD / VBS 脚本，实现 Windows 的无人值守安装与系统定制。

> 本仓库已完成**简体中文汉化**：源码注释、XML 文档注释、参数校验与异常提示、README 及使用示例均为中文。
> 想快速看懂整个项目，请阅读 **[中文指南.md](中文指南.md)**；英文原版说明见 [README.en.md](README.en.md)。

## 快速开始

- C# 调用示例：[Example.cs](Example.cs)（把项目输出类型从“类库”改为“控制台应用程序”即可运行）
- PowerShell 7.4.x 调用示例：[Example.ps1](Example.ps1)（Windows PowerShell 5.x 不支持）

核心调用只需要两步：

```csharp
UnattendGenerator generator = new();
XmlDocument xml = generator.GenerateXml(configuration);
byte[] bytes = UnattendGenerator.Serialize(xml); // 写出为 autounattend.xml
```

## 目录一览

| 路径 | 说明 |
| --- | --- |
| `Main.cs` | 配置模型 `Configuration`、查找表、`UnattendGenerator.GenerateXml()` 与生成管线 |
| `Util.cs` / `Extensions.cs` / `Validation.cs` | 资源读取、XSD 校验、XML 辅助扩展与参数校验 |
| `modifier/*.cs` | 28 个按顺序执行的修改器（Modifier），逐项改写应答文件与安装脚本 |
| `resource/*.json` | 内置参考数据：语言、区域、键盘、时区、版本、预装软件清理项等 |
| `resource/*.ps1` `*.vbs` `*.xml` | 嵌入到 `autounattend.xml` 中的安装脚本与配置模板 |
| `resource/*.xsd` | 用于校验输入与生成结果的 XML 架构定义 |
| `Example.cs` / `Example.ps1` | 独立调用示例 |

## 中文版网页生成器（`zh-web/`）

除了库本身，本仓库还附带一个**界面全中文**的本地网页生成器，功能与 [schneegans.de 在线生成器](https://schneegans.de/windows/unattend-generator/) 一致：

- 15 个中文分区，覆盖语言区域、账户、安全、优化、个性化、磁盘分区与安装、预装应用清理等全部常用选项；
- 错误提示同样是中文（例如「计算机名 'xxx' 无效」）；
- 直接调用本仓库的 `UnattendGenerator` 库生成 `autounattend.xml`。

```bash
cd zh-web
dotnet run -p:TargetFrameworks=net10.0     # 然后打开 http://127.0.0.1:5180
```

详细说明见 [`zh-web/README.md`](zh-web/README.md)。

## 一个重要的技术约束

`UnattendGenerator.Serialize()` 会把最终的 `autounattend.xml` 以 **ASCII** 编码写出（尽管 XML 声明为 `utf-8`），因为 Windows 安装程序实际只可靠支持 ASCII 字符。因此：

- **可以汉化**：C# 注释、文档注释、异常提示、Markdown 文档、未声明 ASCII 编码的 XSD 注释（均不进入生成的 XML）。
- **必须保持 ASCII / 英文**：`resource/` 下的脚本与数据、嵌入生成的 `cmd` / `PowerShell` 提示文字、XML 元素名与注册表值等。否则生成的应答文件会出现乱码或失效。

详细的架构说明、修改器清单与术语对照表见 [中文指南.md](中文指南.md)。
