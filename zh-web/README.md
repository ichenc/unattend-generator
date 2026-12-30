# 中文版 autounattend.xml 生成器（本地 Web 界面）

这是 [schneegans.de 在线生成器](https://schneegans.de/windows/unattend-generator/) 的**本地中文版**：界面、说明、错误提示全部为中文，功能由你仓库里的 [`UnattendGenerator`](../) 库提供，生成的 `autounattend.xml` 与官方完全一致。

## 快速开始

1. 双击 `install-dotnet.cmd` 安装本地 .NET SDK 10（仅首次需要，约 300 MB，无需管理员权限）。
2. 双击 `start.cmd` 启动服务，浏览器会自动打开 <http://127.0.0.1:5180>。
3. 勾选需要的选项 → 点击右上角「生成 autounattend.xml」→ 在右侧「下载 autounattend.xml」。

也可以在命令行直接运行：

```bash
dotnet run -p:TargetFrameworks=net10.0
```

> 说明：库的 `UnattendGenerator.csproj` 同时面向 `net8.0;net9.0;net10.0;net11.0`，本机只装了 SDK 10，因此构建时统一用 `-p:TargetFrameworks=net10.0` 只编译 net10.0 目标。

## 界面分区

| 区域 | 内容 |
| --- | --- |
| ① 语言与区域 | 显示语言、区域格式、键盘布局、地理位置、时区；选择区域会自动带出对应的键盘与地理位置 |
| ② 用户账户与登录 | 交互式微软账户 / 交互式本地账户 / 预置本地管理员账户（含自动登录方式） |
| ③ 计算机名 | 随机生成、自定义、安装时弹窗询问 |
| ④ 密码有效期与账户锁定 | 密码有效期策略、锁定阈值与时长 |
| ⑤ 隐私与安全 | 绕过硬件要求、关闭 UAC、SmartScreen、内存完整性、设备加密、长路径、远程桌面、AppLocker 等 |
| ⑥ 界面、任务栏与资源管理器 | 任务栏搜索框样式、文件扩展名、隐藏文件、视觉效果、经典右键菜单、Edge 相关开关等 |
| ⑦ 个性化 | 深/浅主题、强调色、壁纸 |
| ⑧ 无线网络 | 安装时自动连接指定 Wi-Fi |
| ⑨ 磁盘分区与 Windows 安装 | 默认模式或自定义 `pe.cmd` 模式：分区布局、系统/恢复分区大小、目标磁盘、安装来源、CompactOS 等 |
| ⑩ 清理预装应用 | 60 项预装应用清单，支持搜索 |
| ⑪ Windows 版本与产品密钥 | 指定版本或自定义密钥 |
| ⑫ 自定义脚本 | cmd / PowerShell / reg / vbs，可选执行阶段 |
| ⑬ 自定义 XML 组件 | 直接注入原始 XML 片段 |
| ⑭ 处理器架构 | amd64 / arm64 / x86 |
| ⑮ 其他选项 | 讲述人、隐藏 PowerShell 窗口、保留敏感文件 |

右上角还有三个预设：**精简**、**单个本地账户**、**隐私优化**。

## 代码结构

| 文件 | 作用 |
| --- | --- |
| `Program.cs` | 最小 API：`GET /api/options` 返回内置数据表，`POST /api/generate` 生成应答文件 |
| `Dtos.cs` | 前端表单数据结构 |
| `ConfigurationFactory.cs` | 表单 → 库 `Configuration` 对象的映射 |
| `OptionsBuilder.cs` | 把库内置数据表整理成中文下拉选项 |
| `ChineseNames.cs` | 英文 → 中文名称对照表（语言、版本、时区、国家、键盘、预装应用） |
| `SummaryBuilder.cs` | 生成结果的中文摘要 |
| `wwwroot/` | 前端页面（原生 HTML/CSS/JS，无框架依赖） |

## 常见问题

- **生成失败提示看不懂？** 错误信息已是中文，例如「账户名 'xxx' 无效」「产品密钥 'xxx' 格式无效」，按提示修改即可。
- **中文会不会写进应答文件？** 不会。`UnattendGenerator.Serialize()` 以 ASCII 输出，中文只存在于界面层；应答文件里的注释与提示仍是英文，以保证 Windows 安装程序能正确解析。
- **想再加选项？** 在 `Dtos.cs` 加字段 → 在 `ConfigurationFactory.cs` 做映射 → 在 `wwwroot/index.html` 加控件 → 在 `wwwroot/app.js` 的 `collect()` 里读取。
