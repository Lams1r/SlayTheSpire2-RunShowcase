# STS2-RunShowcase 开发文档

本文档为开发者提供详细的开发指南和技术文档。

## 开发环境要求

### 必需软件
- **.NET SDK 6.0** 或更高版本
- **Visual Studio 2022** 或 **JetBrains Rider** (推荐)
- **Git** 版本控制

### 游戏依赖
- **杀戮尖塔2** (Slay the Spire 2) 最新版本
- **BepInEx 5.x** - Unity游戏Mod框架
- **HarmonyX** - 运行时方法补丁库

### 可选工具
- **dnSpy** - .NET反编译工具，用于查看游戏代码
- **Unity Explorer** - Unity运行时调试工具
- **BepInEx.ConfigurationManager** - 运行时配置管理

## 项目架构

### 核心模块

#### 1. Plugin.cs - 插件入口
```csharp
[BepInPlugin(ModGuid, ModName, ModVersion)]
public class Plugin : BaseUnityPlugin
{
    // BepInEx插件入口点
    // 负责初始化配置、应用Harmony补丁
}
```

#### 2. ConfigManager.cs - 配置管理
```csharp
public static class ConfigManager
{
    // 管理所有Mod配置项
    // 使用BepInEx的ConfigFile系统
}
```

#### 3. RunDataCollector.cs - 数据收集器
```csharp
public class RunDataCollector
{
    // 收集游戏中的各种数据
    // 管理当前运行的状态
}
```

#### 4. GamePatches.cs - 游戏补丁
```csharp
public static class GamePatches
{
    // 使用Harmony钩住游戏方法
    // 在游戏事件发生时收集数据
}
```

### 数据模块

#### RunData.cs - 数据模型
```csharp
[Serializable]
public class RunData
{
    // 运行数据的完整模型
    // 包含路线、卡牌、统计数据等
}
```

### UI模块

#### UIManager.cs - UI管理器
```csharp
public class UIManager : MonoBehaviour
{
    // 管理所有UI面板
    // 处理用户交互
}
```

#### RunShowcaseGenerator.cs - 战绩图生成器
```csharp
public class RunShowcaseGenerator : MonoBehaviour
{
    // 生成战绩展示图
    // 处理图片合成和渲染
}
```

### 工具模块

#### RouteGenerator.cs - 路线生成器
```csharp
public class RouteGenerator
{
    // 根据种子生成路线
    // 标记已访问的节点
}
```

#### RunHistoryManager.cs - 历史管理器
```csharp
public class RunHistoryManager
{
    // 管理历史战绩的保存和加载
    // 提供搜索和统计功能
}
```

## Harmony补丁详解

### 补丁类型

1. **前缀补丁 (Prefix)**
   - 在原方法执行前运行
   - 可以阻止原方法执行
   - 返回false阻止执行

2. **后缀补丁 (Postfix)**
   - 在原方法执行后运行
   - 可以访问原方法的返回值
   - 不能阻止原方法执行

3. **转换补丁 (Transpiler)**
   - 修改IL代码
   - 高级用法，用于复杂修改

### 示例补丁

```csharp
// 游戏开始补丁
[HarmonyPatch(typeof(Game), "StartNewRun")]
public static class GameStartPatch
{
    public static void Postfix(string characterName, string seed)
    {
        // 在游戏开始后收集数据
        RunDataCollector.StartCollecting(characterName, seed);
    }
}

// 卡牌使用补丁
[HarmonyPatch(typeof(Card), "Play")]
public static class CardPlayPatch
{
    public static void Postfix(Card __instance)
    {
        // 在卡牌使用后记录数据
        var cardInfo = new CardInfo
        {
            CardId = __instance.CardId,
            CardName = __instance.CardName,
            // ...
        };
        RunDataCollector.AddCard(cardInfo, true);
    }
}
```

## UI系统

### Canvas设置

```csharp
// 创建Canvas
Canvas canvas = gameObject.AddComponent<Canvas>();
canvas.renderMode = RenderMode.ScreenSpaceOverlay;
canvas.sortingOrder = 100;

// 添加CanvasScaler
CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
scaler.referenceResolution = new Vector2(1920, 1080);
```

### UI组件

1. **Panel** - 面板容器
2. **Button** - 按钮
3. **Text** - 文本显示
4. **Image** - 图片显示
5. **InputField** - 输入框
6. **ScrollRect** - 滚动视图

### 事件处理

```csharp
// 按钮点击事件
button.onClick.AddListener(() => {
    // 处理点击
});

// 输入框事件
inputField.onValueChanged.AddListener((value) => {
    // 处理输入变化
});
```

## 图片处理

### 截图功能

```csharp
IEnumerator CaptureScreenshot()
{
    yield return new WaitForEndOfFrame();

    int width = Screen.width;
    int height = Screen.height;

    Texture2D screenshot = new Texture2D(width, height, TextureFormat.RGB24, false);
    screenshot.ReadPixels(new Rect(0, 0, width, height), 0, 0);
    screenshot.Apply();

    byte[] bytes = screenshot.EncodeToPNG();
    File.WriteAllBytes(path, bytes);
}
```

### 图片合成

```csharp
Texture2D CombineImages(Texture2D background, Texture2D overlay, Vector2 position)
{
    // 创建结果纹理
    Texture2D result = new Texture2D(background.width, background.height);

    // 复制背景
    Color[] bgPixels = background.GetPixels();
    result.SetPixels(bgPixels);

    // 覆盖前景
    for (int x = 0; x < overlay.width; x++)
    {
        for (int y = 0; y < overlay.height; y++)
        {
            Color overlayColor = overlay.GetPixel(x, y);
            Color bgColor = result.GetPixel(x + (int)position.x, y + (int)position.y);

            // Alpha混合
            Color blended = Color.Lerp(bgColor, overlayColor, overlayColor.a);
            result.SetPixel(x + (int)position.x, y + (int)position.y, blended);
        }
    }

    result.Apply();
    return result;
}
```

## 路线生成算法

### 种子随机数生成

```csharp
public class RouteGenerator
{
    private System.Random _random;

    public RouteGenerator(string seed)
    {
        int seedHash = seed.GetHashCode();
        _random = new System.Random(seedHash);
    }

    public List<RouteNode> GenerateRoute(int totalFloors)
    {
        List<RouteNode> route = new List<RouteNode>();

        for (int floor = 0; floor < totalFloors; floor++)
        {
            NodeType nodeType = GetRandomNodeType(floor);
            Vector2 position = GetNodePosition(floor, nodeType);

            route.Add(new RouteNode
            {
                Floor = floor,
                Type = nodeType,
                Position = position
            });
        }

        return route;
    }
}
```

### 节点类型概率

```csharp
private NodeType GetRandomNodeType(int floor)
{
    int roll = _random.Next(100);

    if (floor < 10)
    {
        // 前期：更多怪物和事件
        if (roll < 50) return NodeType.Monster;
        if (roll < 70) return NodeType.Event;
        if (roll < 85) return NodeType.Elite;
        if (roll < 95) return NodeType.Rest;
        return NodeType.Shop;
    }
    // ...
}
```

## 数据持久化

### JSON序列化

```csharp
// 保存数据
string json = JsonUtility.ToJson(runData, true);
File.WriteAllText(filePath, json);

// 加载数据
string json = File.ReadAllText(filePath);
RunData runData = JsonUtility.FromJson<RunData>(json);
```

### 文件路径管理

```csharp
public static class PathHelper
{
    public static string GetSaveDirectory()
    {
        return Path.Combine(
            Application.dataPath,
            ConfigManager.SaveDirectory.Value);
    }

    public static string GetRunFilePath(RunData runData)
    {
        string fileName = $"Run_{runData.CharacterName}_{runData.StartTime:yyyyMMdd_HHmmss}.json";
        return Path.Combine(GetSaveDirectory(), fileName);
    }
}
```

## 调试技巧

### 日志输出

```csharp
// 使用BepInEx日志
Plugin.Log.LogInfo("Info message");
Plugin.Log.LogWarning("Warning message");
Plugin.Log.LogError("Error message");
```

### Unity调试

```csharp
// Unity控制台输出
Debug.Log("Debug message");
Debug.LogWarning("Warning");
Debug.LogError("Error");

// 运行时检查
Debug.Assert(condition, "Assertion message");
```

### 性能分析

```csharp
// 计时器
System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
stopwatch.Start();

// 执行代码

stopwatch.Stop();
Plugin.Log.LogInfo($"Elapsed: {stopwatch.ElapsedMilliseconds}ms");
```

## 测试策略

### 单元测试

```csharp
[TestFixture]
public class RouteGeneratorTests
{
    [Test]
    public void GenerateRoute_ReturnsCorrectFloorCount()
    {
        var generator = new RouteGenerator("test-seed");
        var route = generator.GenerateRoute(50);

        Assert.AreEqual(50, route.Count);
    }

    [Test]
    public void SameSeed_GeneratesSameRoute()
    {
        var generator1 = new RouteGenerator("test-seed");
        var generator2 = new RouteGenerator("test-seed");

        var route1 = generator1.GenerateRoute(50);
        var route2 = generator2.GenerateRoute(50);

        for (int i = 0; i < route1.Count; i++)
        {
            Assert.AreEqual(route1[i].Type, route2[i].Type);
            Assert.AreEqual(route1[i].Position, route2[i].Position);
        }
    }
}
```

### 集成测试

```csharp
[TestFixture]
public class RunDataCollectorTests
{
    [Test]
    public void StartCollecting_CreatesNewRun()
    {
        RunDataCollector.StartCollecting("Ironclad", "ABC123");

        Assert.IsNotNull(RunDataCollector.CurrentRun);
        Assert.AreEqual("Ironclad", RunDataCollector.CurrentRun.CharacterName);
        Assert.AreEqual("ABC123", RunDataCollector.CurrentRun.Seed);
    }
}
```

## 发布流程

### 版本号管理

使用语义化版本 (Semantic Versioning):
- **MAJOR.MINOR.PATCH**
- 例如: 1.0.0, 1.1.0, 1.1.1

### 发布检查清单

- [ ] 代码通过编译，无错误和警告
- [ ] 所有测试通过
- [ ] 更新版本号
- [ ] 更新CHANGELOG.md
- [ ] 创建Git标签
- [ ] 构建Release版本
- [ ] 打包发布文件
- [ ] 上传到GitHub Releases
- [ ] 更新Thunderstore包

### GitHub Actions自动构建

```yaml
name: Build and Release

on:
  push:
    tags:
      - 'v*'

jobs:
  build:
    runs-on: windows-latest

    steps:
    - uses: actions/checkout@v2

    - name: Setup .NET
      uses: actions/setup-dotnet@v1
      with:
        dotnet-version: '6.0.x'

    - name: Build
      run: dotnet build -c Release

    - name: Package
      run: |
        mkdir release
        copy src\STS2-RunShowcase\bin\Release\net472\STS2-RunShowcase.dll release\
        copy README.md release\
        copy LICENSE release\

    - name: Upload Artifact
      uses: actions/upload-artifact@v2
      with:
        name: STS2-RunShowcase
        path: release/

    - name: Create Release
      uses: softprops/action-gh-release@v1
      with:
        files: release/*
      env:
        GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

## 常见问题解答

### Q: 如何查看游戏内部类和方法？
A: 使用dnSpy反编译游戏的Assembly-CSharp.dll文件。

### Q: 如何处理游戏更新导致的兼容性问题？
A: 
1. 重新反编译游戏DLL查看变化
2. 更新Harmony补丁中的类型和方法名
3. 测试所有功能是否正常

### Q: 如何优化性能？
A:
1. 避免在Update中频繁分配内存
2. 使用对象池管理UI元素
3. 异步加载大型资源
4. 减少不必要的日志输出

## 参考资源

- [BepInEx文档](https://docs.bepinex.dev/)
- [Harmony文档](https://harmony.pardeike.net/)
- [Unity脚本API](https://docs.unity3d.com/ScriptReference/)
- [C# 编程指南](https://docs.microsoft.com/en-us/dotnet/csharp/)

## 联系方式

如有开发相关问题，请通过以下方式联系：
- GitHub Issues
- Discord社区
- 开发者邮箱
