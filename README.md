# STS2-RunShowcase

一个为《杀戮尖塔2》(Slay the Spire 2) 设计的Mod，用于生成精美的战绩展示图。

## 功能特性

### 核心功能
- **战绩图生成**: 生成美观、专业的战绩展示图
- **多人战绩展示**: 支持同时展示多局游戏的战绩对比
- **路线地图**: 根据种子生成路线图，标记玩家实际走过的路线
- **卡牌展示**: 展示本局使用过的所有卡牌
- **数据统计**: 显示详细的战斗统计数据

### 入口方式
- **百科大全入口**: 在主页面 → 百科大全 → 历史记录中，点击"生成战绩图"按钮
- **快捷键入口**: 按 `F5` 快速打开战绩菜单

### 多人战绩功能
- **同时展示多局**: 可选择多局游戏同时展示
- **多种布局**: 网格布局、垂直排列、水平排列、对比布局
- **数据对比**: 自动计算平均层数、分数、伤害、胜率等统计
- **自定义展示**: 为多人展示设置标题和背景

### 自定义功能
- **标题命名**: 在游戏内为战绩图自定义标题
- **背景图选取**: 可选择卡牌图片、角色图片或其他图片作为背景
- **主题切换**: 支持多种视觉主题（暗黑、明亮、霓虹、经典）

---

## 安装方法

### 方法一：手动安装（推荐）

1. **下载Mod**
   - 从 GitHub Releases 下载最新版本的 `STS2-RunShowcase-v1.0.0.zip`
   - 或者克隆本仓库并构建

2. **解压到游戏Mod目录**
   ```
   Slay the Spire 2/
   └── mods/
       └── STS2-RunShowcase/
           ├── STS2-RunShowcase.dll
           ├── STS2-RunShowcase.json
           └── config.ini
   ```

3. **启动游戏**
   - Mod会自动加载
   - 在百科大全 → 历史记录中可以看到"生成战绩图"按钮

### 方法二：使用构建脚本

1. **克隆仓库**
   ```bash
   git clone https://github.com/yourusername/STS2-RunShowcase.git
   cd STS2-RunShowcase
   ```

2. **构建并安装**
   ```bash
   # 构建
   build.bat build
   
   # 安装到游戏目录
   build.bat install
   ```

3. **或者指定游戏路径**
   ```bash
   build.bat install "D:\Steam\steamapps\common\Slay the Spire 2"
   ```

---

## 使用方法

### 基本使用

1. **开始游戏**: 正常开始一局游戏，Mod会自动记录数据
2. **结束游戏**: 游戏结束后，Mod会自动保存战绩
3. **查看战绩**: 有两种方式打开战绩菜单：
   - **方式一**: 主页面 → 百科大全 → 历史记录 → 点击"生成战绩图"按钮
   - **方式二**: 按 `F5` 快捷键
4. **生成图片**: 在战绩详情页点击"保存"按钮生成战绩图

### 多人战绩展示

1. 打开战绩菜单后，点击"创建多人展示"
2. 在列表中选择要展示的多局游戏（可多选）
3. 点击"确认选择"进入自定义页面
4. 设置展示标题、布局方式、显示选项等
5. 可选择背景图（卡牌图片、角色图片等）
6. 点击"生成展示"预览效果
7. 点击"保存"导出战绩图

### 布局模式

| 布局模式 | 说明 | 适用场景 |
|---------|------|---------|
| 网格布局 | 将多局战绩以网格形式排列 | 展示较多局数 |
| 垂直排列 | 每局战绩垂直堆叠 | 详细查看每局数据 |
| 水平排列 | 每局战绩水平排列 | 对比同一方面的数据 |
| 对比布局 | 左侧显示各局详情，右侧显示统计数据对比 | 深度分析 |

### 快捷键

| 快捷键 | 功能 |
|-------|------|
| `F5` | 打开/关闭战绩菜单 |
| `ESC` | 关闭当前菜单 |

---

## 配置文件

配置文件位于：`mods/STS2-RunShowcase/config.ini`

```ini
[general]
enabled=true          ; 启用/禁用Mod
auto_save=false       ; 游戏结束后自动保存战绩

[display]
show_card_list=true   ; 显示卡牌列表
show_route_map=true   ; 显示路线地图
show_stats=true       ; 显示统计数据

[image]
quality=95            ; 图片质量 (1-100)

[paths]
save_directory=RunShowcase  ; 保存目录
```

---

## 项目结构

```
STS2-RunShowcase/
├── mod/                           # Mod输出目录
│   ├── STS2-RunShowcase.dll      # 编译后的Mod
│   ├── STS2-RunShowcase.json     # Mod元数据
│   └── config.ini                # 配置文件
├── src/
│   └── STS2-RunShowcase/
│       ├── Core/                  # 核心功能
│       │   ├── ConfigManager.cs  # 配置管理
│       │   ├── RunDataCollector.cs # 数据收集器
│       │   └── GameEvents.cs     # 游戏事件
│       ├── Data/                  # 数据模型
│       │   └── RunData.cs        # 战绩数据模型
│       ├── UI/                    # 用户界面
│       │   ├── UIManager.cs      # UI管理器
│       │   ├── HistoryEntryPatch.cs # 百科大全入口
│       │   ├── MultiRunShowcaseMenu.cs # 多人展示菜单
│       │   └── ...               # 其他UI组件
│       ├── Utils/                 # 工具类
│       │   ├── RouteGenerator.cs # 路线生成器
│       │   └── RunHistoryManager.cs # 历史管理
│       ├── Plugin.cs             # Mod入口点
│       └── RunShowcaseMod.cs     # Mod主逻辑
├── docs/                          # 文档
├── build.bat                      # 构建脚本
├── README.md                      # 项目说明
└── LICENSE                        # 开源许可
```

---

## 开发指南

### 环境要求

- .NET SDK 6.0 或更高版本
- 杀戮尖塔2 游戏

### 构建项目

```bash
# 清理
build.bat clean

# 构建
build.bat build

# 打包
build.bat package

# 安装
build.bat install
```

### 设置游戏路径

可以通过以下方式设置游戏路径：

1. **环境变量**
   ```bash
   set GamePath=D:\Steam\steamapps\common\Slay the Spire 2
   ```

2. **命令行参数**
   ```bash
   build.bat install "D:\Steam\steamapps\common\Slay the Spire 2"
   ```

### 贡献指南

1. Fork 项目
2. 创建功能分支：`git checkout -b feature/your-feature`
3. 提交更改：`git commit -m 'Add some feature'`
4. 推送到分支：`git push origin feature/your-feature`
5. 创建Pull Request

---

## 常见问题

### Q: Mod没有加载怎么办？
A: 请检查：
1. Mod文件是否在正确的目录（`mods/STS2-RunShowcase/`）
2. `STS2-RunShowcase.json` 文件是否存在
3. 查看游戏日志是否有错误信息

### Q: 找不到"生成战绩图"按钮？
A: 请确保：
1. Mod已正确加载
2. 进入百科大全 → 历史记录页面
3. 按钮应该在页面右上角
4. 如果没有，尝试按 `F5` 快捷键

### Q: 战绩图没有生成？
A: 请检查：
1. 游戏是否正常结束（非强制退出）
2. `RunShowcase` 文件夹是否有写入权限
3. 配置文件中的路径是否正确

### Q: 多人展示时某些战绩没有数据？
A: 原因：
- 战绩数据是在Mod安装后才开始记录的
- 安装Mod之前的游戏记录无法获取

---

## 更新日志

### v1.0.0 (初始版本)
- 基础战绩数据收集功能
- 战绩图生成
- 路线地图展示
- 卡牌展示
- 自定义标题和背景
- 多人战绩展示
- 百科大全入口
- 多种布局模式

---

## 许可证

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

---

## 致谢

- 感谢杀戮尖塔社区的支持和反馈
- 感谢所有贡献者的努力

---

## 联系方式

- GitHub Issues: [提交问题或建议](https://github.com/yourusername/STS2-RunShowcase/issues)

---

## 支持项目

如果这个Mod对你有帮助，欢迎：
- ⭐ 给项目点个Star
- 🐛 报告遇到的Bug
- 💡 提出新功能建议
- 🔧 提交代码改进

---

**注意**: 本Mod为非官方作品，与原游戏开发商无关。使用Mod可能会影响游戏体验，请自行承担风险。
