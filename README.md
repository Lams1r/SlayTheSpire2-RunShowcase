# STS2-RunShowcase

一个为《杀戮尖塔2》(Slay the Spire 2) 设计的Mod，用于生成精美的战绩展示图。

## 功能特性

- **战绩图生成**: 生成美观、专业的战绩展示图
- **多人战绩展示**: 支持同时展示多局游戏的战绩对比
- **路线地图**: 根据种子生成路线图，标记玩家实际走过的路线
- **卡牌展示**: 展示本局使用过的所有卡牌
- **数据统计**: 显示详细的战斗统计数据
- **自定义标题**: 在游戏内为战绩图自定义标题
- **背景图选取**: 可选择卡牌图片、角色图片作为背景

## 入口方式

- **百科大全入口**: 主页面 → 百科大全 → 历史记录 → 点击"生成战绩图"按钮
- **快捷键**: 按 `F5` 快速打开战绩菜单

## 安装方法

### 下载

从 [Releases](https://github.com/Lams1r/SlayTheSpire2-RunShowcase/releases) 页面下载最新版本的 `STS2-RunShowcase.zip`

### 安装步骤

1. 解压下载的 zip 文件
2. 将 `STS2-RunShowcase` 文件夹复制到游戏 Mod 目录：
   ```
   Slay the Spire 2/mods/STS2-RunShowcase/
   ```
3. 确保目录结构如下：
   ```
   mods/STS2-RunShowcase/
   ├── STS2-RunShowcase.dll
   ├── STS2-RunShowcase.json
   └── config.ini
   ```
4. 启动游戏，Mod 会自动加载

## 使用方法

### 查看单局战绩

1. 正常进行一局游戏，Mod 会自动记录数据
2. 游戏结束后，进入 **百科大全 → 历史记录**
3. 点击 **"生成战绩图"** 按钮（或按 `F5`）
4. 选择要查看的战绩
5. 点击 **"保存"** 生成战绩图

### 多人战绩对比

1. 打开战绩菜单，点击 **"创建多人展示"**
2. 勾选要对比的多局游戏
3. 选择布局模式：
   - **网格布局**: 适合展示较多局数
   - **垂直排列**: 详细查看每局数据
   - **水平排列**: 对比同一方面的数据
   - **对比布局**: 左侧详情 + 右侧统计对比
4. 设置标题和背景
5. 点击 **"生成展示"** → **"保存"**

### 快捷键

| 按键 | 功能 |
|-----|------|
| `F5` | 打开/关闭战绩菜单 |
| `ESC` | 关闭当前菜单 |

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

## 文件保存位置

生成的战绩图保存在游戏目录下：
```
Slay the Spire 2/RunShowcase/
├── Run_Ironclad_20260503_143022.json
├── Run_Silent_20260503_150512.json
└── Showcases/
    └── MultiRunShowcase_20260503_160000.png
```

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
3. 如果没有按钮，尝试按 `F5` 快捷键

### Q: 战绩图没有生成？
A: 请检查：
1. 游戏是否正常结束（非强制退出）
2. `RunShowcase` 文件夹是否有写入权限

## 构建说明

本Mod采用闭源发布。如需自行构建，请参考 [BUILD.md](BUILD.md)

## 许可证

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

## 联系方式

- GitHub Issues: [提交问题或建议](https://github.com/Lams1r/SlayTheSpire2-RunShowcase/issues)

## 支持项目

如果这个Mod对你有帮助，欢迎：
- ⭐ 给项目点个Star
- 🐛 报告遇到的Bug
- 💡 提出新功能建议

---

**注意**: 本Mod为非官方作品，与原游戏开发商无关。使用Mod可能会影响游戏体验，请自行承担风险。
