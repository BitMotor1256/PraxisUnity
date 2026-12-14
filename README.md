# PraxisUnity

AI 辅助的 Unity 项目创作框架。**研究阶段，API 不稳定。**

## 仓库结构

本仓库采用「包开发模式」：框架本体是一个独立的 UPM 包，与用于验证的 Unity 工程分离。

```
PraxisUnity/
├── Packages/
│   └── com.bitmotor.praxis/   ← 框架本体（可独立被 UPM 引用）
│       ├── Runtime/           运行时与共享契约
│       ├── Editor/            编辑器工具与 AI 生成链路
│       ├── Tests/             EditMode / PlayMode 测试
│       └── Samples~/          示例
├── PraxisUnity/               ← 用于验证的 Unity 工程（不发布）
├── docs/                      设计文档与架构决策记录
└── LICENSE                    MIT
```

## 环境

| 项 | 值 |
|---|---|
| 引擎 | Unity 2022.3.62f3c1（中国版） |
| 兼容声明 | `2022.3` 及以上，含团结引擎 |
| 版本控制 | Git + Git LFS（Unity YAML 与二进制资源） |

选择 2022.3 而非 Unity 6 的原因：Unity 6 已于 2025 年 4 月起不再向中国大陆及中国香港、中国澳门地区提供；且微信小游戏官方转换插件支持范围为 Unity 2018~2022。

## 快速开始

```bash
git lfs install
```

用 Unity Hub 打开 `PraxisUnity/` 目录，Package Manager 中选择 `In Project` 即可看到 `Praxis` 包。

## 协作约束

- `Praxis.Runtime` 不得引用 `Praxis.Editor`，依赖方向必须单向
- 提交前确认 `git status` 中不含 `Library/` 等生成目录
- Unity 工程文件（`.unity` / `.prefab` / `.asset`）走 LFS，不走文本合并

## 许可证

MIT，见 `LICENSE`。
