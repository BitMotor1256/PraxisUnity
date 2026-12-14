# Praxis

AI 辅助的 Unity 项目创作框架。**当前处于研究阶段，API 不稳定。**

## 安装

本仓库以「包开发模式」组织，包本体位于仓库根的 `Packages/com.bitmotor.praxis/`。

在 `PraxisUnity/Packages/manifest.json` 的 `dependencies` 中加入：

```json
"com.bitmotor.praxis": "file:../../Packages/com.bitmotor.praxis"
```

## 要求

| 项 | 值 |
|---|---|
| Unity | 2022.3 及以上 |
| 渲染管线 | 不限 |

## 结构

| 目录 | 职责 |
|---|---|
| `Runtime/` | 运行时逻辑与共享契约（**保持薄**） |
| `Editor/` | 编辑器工具与 AI 生成链路（主要工作量在此） |
| `Tests/` | EditMode 与 PlayMode 测试 |
| `Samples~/` | 示例工程 |

## 程序集依赖约束

```
Praxis.Editor  ──→  Praxis.Runtime
Praxis.Tests.* ──→  Praxis.Runtime / (Editor)
```

`Praxis.Runtime` **不得**反向引用 `Praxis.Editor`。该约束一旦被破坏，移动端构建会直接失败。

## 许可证

MIT，见 `LICENSE.md`。
