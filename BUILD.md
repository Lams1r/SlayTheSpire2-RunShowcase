# 构建说明

本Mod采用闭源发布，你需要在本地构建后才能使用。

## 环境要求

- .NET SDK 6.0 或更高版本
- 杀戮尖塔2 游戏

## 构建步骤

### 1. 克隆源码仓库（私有）

源码存放在私有仓库中，请联系作者获取访问权限。

```bash
git clone [私有仓库地址]
cd SlayTheSpire2-RunShowcase
```

### 2. 设置游戏路径

**Windows:**
```cmd
set GamePath=D:\SteamLibrary\steamapps\common\Slay the Spire 2
```

**Linux/Mac:**
```bash
export GamePath="/path/to/slay/the/spire2"
```

### 3. 构建项目

```bash
build.bat build
```

### 4. 安装到游戏

```bash
build.bat install
```

或者手动复制 `mod/` 文件夹到游戏目录：
```
Slay the Spire 2/mods/STS2-RunShowcase/
```

## 文件说明

构建完成后，`mod/` 目录下会生成：

| 文件 | 说明 |
|------|------|
| `STS2-RunShowcase.dll` | 编译后的Mod主文件 |
| `STS2-RunShowcase.json` | Mod元数据配置 |
| `config.ini` | 用户配置文件 |

## 故障排除

### 构建失败

1. 确保已安装 .NET SDK 6.0+
2. 确保 `GamePath` 环境变量正确设置
3. 确保游戏目录下存在必要的DLL文件

### Mod无法加载

1. 确保文件在正确的目录：`mods/STS2-RunShowcase/`
2. 确保 `STS2-RunShowcase.json` 文件存在
3. 查看游戏日志获取错误信息

## 联系方式

如有问题，请通过 GitHub Issues 反馈。
