namespace UnattendGeneratorZh;

/// <summary>把内置数据表里的英文名称翻译成中文，方便直接阅读。</summary>
public static class ChineseNames
{
  private static Dictionary<string, string> Parse(string block)
  {
    Dictionary<string, string> map = new(StringComparer.OrdinalIgnoreCase);
    foreach (string line in block.Split('\n', StringSplitOptions.RemoveEmptyEntries))
    {
      int index = line.IndexOf('=');
      if (index <= 0)
      {
        continue;
      }

      string key = line[..index].Trim();
      string value = line[(index + 1)..].Trim();
      if (key.Length > 0 && value.Length > 0)
      {
        map[key] = value;
      }
    }

    return map;
  }

  private static readonly Dictionary<string, string> Languages = Parse(
    """
    Arabic=阿拉伯语
    Brazilian Portuguese=巴西葡萄牙语
    Bulgarian=保加利亚语
    Chinese Simplified=简体中文
    Chinese Traditional=繁体中文
    Croatian=克罗地亚语
    Czech=捷克语
    Danish=丹麦语
    Dutch=荷兰语
    English=英语
    English International=国际英语（英国）
    Estonian=爱沙尼亚语
    Finnish=芬兰语
    French=法语
    French Canadian=加拿大法语
    German=德语
    Greek=希腊语
    Hebrew=希伯来语
    Hungarian=匈牙利语
    Italian=意大利语
    Japanese=日语
    Korean=韩语
    Latvian=拉脱维亚语
    Lithuanian=立陶宛语
    Norwegian=挪威语
    Polish=波兰语
    Portuguese=葡萄牙语
    Romanian=罗马尼亚语
    Russian=俄语
    Serbian Latin=塞尔维亚语（拉丁字母）
    Slovak=斯洛伐克语
    Slovenian=斯洛文尼亚语
    Spanish=西班牙语
    Spanish (Mexico)=西班牙语（墨西哥）
    Swedish=瑞典语
    Thai=泰语
    Turkish=土耳其语
    Ukrainian=乌克兰语
    """);

  private static readonly Dictionary<string, string> Editions = Parse(
    """
    Home=家庭版
    Home N=家庭版 N
    Home Single Language=家庭版（单语言）
    Education=教育版
    Education N=教育版 N
    Pro=专业版
    Pro N=专业版 N
    Pro Education=专业教育版
    Pro Education N=专业教育版 N
    Pro for Workstations=专业版（工作站版）
    Pro N for Workstations=专业版 N（工作站版）
    Enterprise=企业版
    Enterprise N=企业版 N
    """);

  private static readonly Dictionary<string, string> TimeZones = Parse(
    """
    UTC=协调世界时（UTC）
    China Standard Time=中国标准时间（UTC+08:00）
    Taipei Standard Time=台北标准时间（UTC+08:00）
    Singapore Standard Time=新加坡标准时间（UTC+08:00）
    Tokyo Standard Time=东京标准时间（UTC+09:00）
    Korea Standard Time=韩国标准时间（UTC+09:00）
    W. Australia Standard Time=西澳大利亚标准时间（UTC+08:00）
    SE Asia Standard Time=东南亚标准时间（UTC+07:00）
    India Standard Time=印度标准时间（UTC+05:30）
    Russian Standard Time=俄罗斯标准时间（UTC+03:00）
    Central Europe Standard Time=中欧标准时间（UTC+01:00）
    W. Europe Standard Time=西欧标准时间（UTC+01:00）
    Romance Standard Time=南欧标准时间（UTC+01:00）
    Central European Standard Time=中欧标准时间（UTC+02:00）
    E. Europe Standard Time=东欧标准时间（UTC+02:00）
    GTB Standard Time=希腊标准时间（UTC+02:00）
    South Africa Standard Time=南非标准时间（UTC+02:00）
    Egypt Standard Time=埃及标准时间（UTC+02:00）
    Eastern Standard Time=东部标准时间（UTC-05:00）
    Central Standard Time=中部标准时间（UTC-06:00）
    Mountain Standard Time=山地标准时间（UTC-07:00）
    Pacific Standard Time=太平洋标准时间（UTC-08:00）
    GMT Standard Time=GMT 标准时间
    Greenwich Standard Time=格林尼治标准时间
    Hawaiian Standard Time=夏威夷标准时间（UTC-10:00）
    Alaskan Standard Time=阿拉斯加标准时间（UTC-09:00）
    Aleutian Standard Time=阿留申标准时间（UTC-10:00）
    Marquesas Standard Time=马克萨斯标准时间（UTC-09:30）
    Newfoundland Standard Time=纽芬兰标准时间（UTC-03:30）
    Atlantic Standard Time=大西洋标准时间（UTC-04:00）
    Venezuela Standard Time=委内瑞拉标准时间（UTC-04:00）
    SA Western Standard Time=西 SA 标准时间（UTC-05:00）
    SA Pacific Standard Time=太平洋 SA 标准时间（UTC-05:00）
    SA Eastern Standard Time=东部 SA 标准时间（UTC-02:00）
    Azores Standard Time=亚速尔标准时间（UTC-01:00）
    Cape Verde Standard Time=佛得角标准时间（UTC-01:00）
    UTC+08=协调世界时 +08:00
    UTC-11=协调世界时 -11:00
    """);

  private static readonly Dictionary<string, string> Countries = Parse(
    """
    China=中国
    Hong Kong SAR=中国香港
    Macao SAR=中国澳门
    Taiwan=中国台湾
    United States=美国
    United Kingdom=英国
    Russia=俄罗斯
    Japan=日本
    Korea=韩国
    North Korea=朝鲜
    Singapore=新加坡
    Malaysia=马来西亚
    Thailand=泰国
    Vietnam=越南
    Indonesia=印度尼西亚
    Philippines=菲律宾
    India=印度
    Pakistan=巴基斯坦
    Bangladesh=孟加拉国
    Myanmar=缅甸
    Cambodia=柬埔寨
    Laos=老挝
    Mongolia=蒙古
    Kazakhstan=哈萨克斯坦
    Kyrgyzstan=吉尔吉斯斯坦
    Uzbekistan=乌兹别克斯坦
    Turkmenistan=土库曼斯坦
    Tajikistan=塔吉克斯坦
    Afghanistan=阿富汗
    Nepal=尼泊尔
    Sri Lanka=斯里兰卡
    Bhutan=不丹
    Maldives=马尔代夫
    Australia=澳大利亚
    New Zealand=新西兰
    Papua New Guinea=巴布亚新几内亚
    Fiji=斐济
    Solomon Islands=所罗门群岛
    Vanuatu=瓦努阿图
    Samoa=萨摩亚
    Tonga=汤加
    Kiribati=基里巴斯
    Tuvalu=图瓦卢
    Micronesia=密克罗尼西亚
    Palau=帕劳
    Marshall Islands=马绍尔群岛
    Nauru=瑙鲁
    Guam=关岛
    American Samoa=美属萨摩亚
    Northern Mariana Islands=北马里亚纳群岛
    Canada=加拿大
    Mexico=墨西哥
    Guatemala=危地马拉
    Belize=伯利兹
    El Salvador=萨尔瓦多
    Honduras=洪都拉斯
    Nicaragua=尼加拉瓜
    Costa Rica=哥斯达黎加
    Panama=巴拿马
    Cuba=古巴
    Jamaica=牙买加
    Haiti=海地
    Dominican Republic=多米尼加共和国
    Puerto Rico=波多黎各
    Trinidad and Tobago=特立尼达和多巴哥
    Bahamas, The=巴哈马
    Barbados=巴巴多斯
    Grenada=格林纳达
    Saint Lucia=圣卢西亚
    Saint Kitts and Nevis=圣基茨和尼维斯
    Antigua and Barbuda=安提瓜和巴布达
    Dominica=多米尼克
    Saint Vincent and the Grenadines=圣文森特和格林纳丁斯
    Guyana=圭亚那
    Suriname=苏里南
    Brazil=巴西
    Argentina=阿根廷
    Chile=智利
    Colombia=哥伦比亚
    Venezuela=委内瑞拉
    Ecuador=厄瓜多尔
    Peru=秘鲁
    Bolivia=玻利维亚
    Paraguay=巴拉圭
    Uruguay=乌拉圭
    France=法国
    Germany=德国
    Italy=意大利
    Spain=西班牙
    Portugal=葡萄牙
    Netherlands=荷兰
    Belgium=比利时
    Switzerland=瑞士
    Austria=奥地利
    Luxembourg=卢森堡
    Liechtenstein=列支敦士登
    Monaco=摩纳哥
    Ireland=爱尔兰
    United Kingdom (Europe)=英国
    Denmark=丹麦
    Norway=挪威
    Sweden=瑞典
    Finland=芬兰
    Iceland=冰岛
    Estonia=爱沙尼亚
    Latvia=拉脱维亚
    Lithuania=立陶宛语
    Poland=波兰
    Czech Republic=捷克
    Slovakia=斯洛伐克
    Hungary=匈牙利
    Romania=罗马尼亚
    Bulgaria=保加利亚
    Greece=希腊
    Croatia=克罗地亚
    Serbia=塞尔维亚
    Slovenia=斯洛文尼亚
    Bosnia and Herzegovina=波斯尼亚和黑塞哥维那
    Montenegro=黑山
    North Macedonia=北马其顿
    Albania=阿尔巴尼亚
    Kosovo=科索沃
    Turkey=土耳其
    Cyprus=塞浦路斯
    Georgia=格鲁吉亚
    Armenia=亚美尼亚
    Azerbaijan=阿塞拜疆
    Ukraine=乌克兰
    Belarus=白俄罗斯
    Moldova=摩尔多瓦
    Egypt=埃及
    Libya=利比亚
    Tunisia=突尼斯
    Algeria=阿尔及利亚
    Morocco=摩洛哥
    Sudan=苏丹
    South Sudan=南苏丹
    Ethiopia=埃塞俄比亚
    Somalia=索马里
    Kenya=肯尼亚
    Uganda=乌干达
    Tanzania=坦桑尼亚
    Rwanda=卢旺达
    Burundi=布隆迪
    Cameroon=喀麦隆
    Central African Republic=中非共和国
    Chad=乍得
    Niger=尼日尔
    Nigeria=尼日利亚
    Ghana=加纳
    Ivory Coast=科特迪瓦
    Guinea=几内亚
    Senegal=塞内加尔
    Gambia=冈比亚
    Benin=贝宁
    Togo=多哥
    Angola=安哥拉
    Mozambique=莫桑比克
    Malawi=马拉维
    Zambia=赞比亚
    Zimbabwe=津巴布韦
    Namibia=纳米比亚
    Botswana=博茨瓦纳
    Eswatini=斯威士兰
    Lesotho=莱索托
    Madagascar=马达加斯加
    Mauritius=毛里求斯
    Seychelles=塞舌尔
    Comoros=科摩罗
    Gabon=加蓬
    Equatorial Guinea=赤道几内亚
    Congo=刚果（布）
    Congo (DRC)=刚果（金）
    South Africa=南非
    """);

  private static readonly Dictionary<string, string> Keyboards = Parse(
    """
    Chinese (Simplified, China)=中文（简体，中国）
    Chinese (Simplified, Hong Kong SAR)=中文（简体，中国香港）
    Chinese (Simplified, Macao SAR)=中文（简体，中国澳门）
    Chinese (Simplified, Singapore)=中文（简体，新加坡）
    Chinese (Traditional, Hong Kong SAR)=中文（繁体，中国香港）
    Chinese (Traditional, Macao SAR)=中文（繁体，中国澳门）
    Chinese (Traditional, Taiwan)=中文（繁体，中国台湾）
    Chinese (Traditional)=中文（繁体）
    Chinese=中文
    Chinese (Simplified) - US=中文（简体）键盘布局
    Chinese (Traditional) - US=中文（繁体）键盘布局
    Chinese (Simplified, Singapore) - US=中文（简体，新加坡）键盘布局
    Chinese (Traditional, Hong Kong S.A.R.) - US=中文（繁体，中国香港）键盘布局
    Chinese (Simplified, China) Microsoft Pinyin IME=中文（简体，中国）微软拼音输入法
    Chinese (Simplified, China) Microsoft Wubi IME=中文（简体，中国）微软五笔输入法
    Chinese (Traditional, Taiwan) Array IME=中文（繁体，中国台湾）数组输入法
    Chinese (Traditional, Taiwan) DaYi IME=中文（繁体，中国台湾）大易输入法
    Chinese (Traditional, Taiwan) Microsoft Bopomofo IME=中文（繁体，中国台湾）微软注音输入法
    Chinese (Traditional, Taiwan) Microsoft Changjie IME=中文（繁体，中国台湾）微软仓颉输入法
    Chinese (Traditional, Taiwan) Microsoft Quick IME=中文（繁体，中国台湾）微软快速输入法
    US=美国英语
    English (United States)=英语（美国）
    English (United Kingdom)=英语（英国）
    English (International)=英语（国际）
    English (United States)=英语（美国）
    English (United Kingdom)=英语（英国）
    English (International)=英语（国际）
    Japanese=日语
    Korean=韩语
    """);

  private static readonly Dictionary<string, string> Locales = Parse(
    """
    Chinese (Simplified, China)=中文（简体，中国）
    Chinese (Traditional, Taiwan)=中文（繁体，中国台湾）
    Chinese (Simplified, Hong Kong SAR)=中文（简体，中国香港）
    Chinese (Simplified, Macao SAR)=中文（简体，中国澳门）
    Chinese (Simplified, Singapore)=中文（简体，新加坡）
    Chinese (Traditional, Hong Kong SAR)=中文（繁体，中国香港）
    Chinese (Traditional, Macao SAR)=中文（繁体，中国澳门）
    Chinese=中文
    English (United States)=英语（美国）
    English (United Kingdom)=英语（英国）
    English (International)=英语（国际）
    Japanese (Japan)=日语（日本）
    Korean (Korea)=韩语（韩国）
    German (Germany)=德语（德国）
    French (France)=法语（法国）
    Spanish (Spain)=西班牙语（西班牙）
    Spanish (Mexico)=西班牙语（墨西哥）
    Portuguese (Brazil)=葡萄牙语（巴西）
    Portuguese (Portugal)=葡萄牙语（葡萄牙）
    Russian (Russia)=俄语（俄罗斯）
    Italian (Italy)=意大利语（意大利）
    Arabic (Saudi Arabia)=阿拉伯语（沙特阿拉伯）
    Hindi (India)=印地语（印度）
    Thai (Thailand)=泰语（泰国）
    Vietnamese (Vietnam)=越南语（越南）
    Indonesian (Indonesia)=印度尼西亚语（印度尼西亚）
    Turkish (Turkey)=土耳其语（土耳其）
    Polish (Poland)=波兰语（波兰）
    Dutch (Netherlands)=荷兰语（荷兰）
    Ukrainian (Ukraine)=乌克兰语（乌克兰）
    Greek (Greece)=希腊语（希腊）
    Hebrew (Israel)=希伯来语（以色列）
    Czech (Czechia)=捷克语（捷克）
    Swedish (Sweden)=瑞典语（瑞典）
    Danish (Denmark)=丹麦语（丹麦）
    Finnish (Finland)=芬兰语（芬兰）
    Norwegian (Norway)=挪威语（挪威）
    Hungarian (Hungary)=匈牙利语（匈牙利）
    Czech Republic=捷克
    """);

  private static readonly Dictionary<string, string> BloatwareNames = Parse(
    """
    Internet Explorer=Internet Explorer（IE）
    Windows Media Player (classic)=Windows Media Player（经典版）
    Windows Media Player (modern)=Windows Media Player（新版）
    Media Features=媒体功能
    WordPad=写字板
    Notepad (classic)=记事本（经典版）
    Notepad (modern)=记事本（新版）
    Steps Recorder=步骤记录器
    Paint=画图
    Paint 3D=Paint 3D
    Skype=Skype
    Snipping Tool=截图工具
    Movies & TV=电影和电视
    Xbox Apps=Xbox 应用
    Photos=照片
    News=资讯
    Weather=天气
    People=人脉
    To Do=待办
    Solitaire Collection=微软纸牌合集
    Sticky Notes=便笺
    3D Viewer=3D 查看器
    Maps=地图
    Voice Recorder=录音机
    Clipchamp=Clipchamp
    Power Automate=Power Automate
    Windows Terminal=Windows 终端
    OneNote=OneNote
    Clock=时钟
    Calculator=计算器
    Camera=相机
    Your Phone / Phone Link=手机连接（Your Phone）
    Get Help=获取帮助
    Feedback Hub=反馈中心
    Office 365=Office 365
    Tips=使用技巧
    Cortana=Cortana（小娜）
    Math Input Panel=数学输入面板
    PowerShell ISE=PowerShell ISE
    OpenSSH Client=OpenSSH 客户端
    OneDrive=OneDrive
    Teams=Microsoft Teams
    Quick Assist=快速助手
    Family=Microsoft Family
    Mail and Calendar=邮件和日历
    Outlook for Windows=Outlook（新版）
    Dev Home=开发人员主页
    Copilot=Copilot
    Bing Search=Bing 搜索
    Mixed Reality=Mixed Reality
    Recall=Recall（回顾）
    Remote Desktop Client=远程桌面客户端
    Wallet=Microsoft 钱包
    Facial recognition (Windows Hello)=人脸识别（Windows Hello）
    PowerShell 2.0=PowerShell 2.0
    Handwriting (all languages)=手写（所有语言）
    Speech (all languages)=语音（所有语言）
    OneSync=OneSync
    Game Assist=游戏助手
    Microsoft Store=Microsoft Store
    """);

  public static string Language(string english) => Lookup(Languages, english);

  public static string Edition(string english) => Lookup(Editions, english);

  public static string TimeZone(string english) => Lookup(TimeZones, english);

  public static string Country(string english) => Lookup(Countries, english);

  public static string Keyboard(string english) => Lookup(Keyboards, english);

  public static string Bloatware(string english) => Lookup(BloatwareNames, english);

  public static string Locale(string english) => Lookup(Locales, english);

  private static string Lookup(Dictionary<string, string> map, string english)
  {
    return map.TryGetValue(english, out string? chinese) ? chinese : english;
  }
}
