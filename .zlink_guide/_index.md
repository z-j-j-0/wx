# Zlink 知识库索引 (Zlink Knowledge Base Index)

## 目的
此索引可帮助你快速找到当前任务的正确文档。使用关键词匹配来查找相关文档。

---

## 核心文档 (Core Documents)

| 文档 | 描述 |
|:---|:---|
| `AI_Architect_Core_Prompt.md` | **AI 架构师核心指令**: 定义 Zlink Guardian AI 的角色、高阶工作流和核心原则，主要用于**新功能开发**。**必读**。 |
| `Logic_Modification_Prompt.md` | **业务逻辑修正指令**: 指导 AI 如何安全、精确地**修改现有复杂业务逻辑**。**必读**。 |

---

## 关键词文档映射 (Keyword Document Mapping)

### 工作流与流程 (Workflow & Process)
| 关键词 | 文档 | 描述 |
|:---|:---|:---|
| 新需求, 规划, 设计, 任务创建, 审查 | `workflow/phase1_planning.md` | 阶段 1: 规划与审查 |
| 实现, 执行, next, 构建, 生成 | `workflow/phase2_implementation.md` | 阶段 2: 任务实现 |
| 迁移, 数据库, ef, 迁移, 最终化 | `workflow/phase3_migration.md` | 阶段 3: 迁移与最终化 |
| 修改, 调整, bug, 修复, 业务逻辑 | `Logic_Modification_Prompt.md` | 指导如何修改现有业务逻辑 |

### 技术文档 (Technical Documentation)
| 关键词 | 文档 | 描述 |
|:---|:---|:---|
| 架构, 技术栈, 配置, WTM框架, 目录结构 | `../.claude/docs/technical/architecture.md` | 项目架构与技术栈 |
| 数据库, 实体, 模型, BasePoco, TreePoco, ITenant | `../.claude/docs/technical/database-design.md` | 数据库设计 |
| API, 接口, Result, JWT, 认证, 复合API | `../.claude/docs/technical/api-interfaces.md` | API接口文档 |
| ViewModel, 服务, WebSocket, Quartz, KVConf, 扩展 | `../.claude/docs/technical/business-logic.md` | 业务逻辑说明 |
| 代码生成器, codegen, generate, json配置 | `../.claude/docs/technical/code-generation.md` | 代码生成使用 |
| 代码发现, 模仿代码, 模式提取 | `../.claude/skills/code-discovery/SKILL.md` | **代码发现协议 (Skill)** |
| 视图, cshtml, razor, wt:form, wt:grid, 标签助手 | `patterns/view_patterns.md` | Razor 视图模式 |

### 参考 (Reference)
| 关键词 | 文档 | 描述 |
|:---|:---|:---|
| BasePoco, TreePoco, FrameworkUser, ID, CreateTime | `reference/base_classes.md` | 基类字段参考 |
| 禁止, 必需, 约束, 规则 | `reference/constraints.md` | 硬性约束 |
| 反模式, 错误, 失误, 不 | `reference/anti_patterns.md` | 要避免的反模式 |
| 错误, CS0246, CS0103, 404, 调试, 修复 | `reference/error_diagnosis.md` | 错误诊断指南 |
| Result, ResultPaged, ResultCodes, API 返回 | `reference/api_result.md` | API 返回类型 |

### 模板 (Templates)
| 关键词 | 文档 | 描述 |
|:---|:---|:---|
| todolist, 任务列表, 状态 | `templates/todolist.md` | 任务列表模板 |
| 实体任务, 任务设计, codegen 配置 | `templates/task_entity.md` | 实体任务模板 |
| 流程, 流, 业务逻辑 | `templates/process_flow.md` | 流程模板 |

---

## 决策树 (Decision Tree)

```mermaid
graph TD
    A[开始] --> B{阅读核心文档?};
    B -- 是 --> C1[加载: AI_Architect_Core_Prompt.md];
    B -- 是 --> C2[加载: ../.claude/skills/架构文档];
    B -- 否 --> D{新需求/规划?};
    D -- 是 --> E[加载: workflow/phase1_planning.md];
    D -- 否 --> F{实现实体/VM/Controller/View?};
    F -- 是 --> G{什么类型?};
    G -- 实体/模型 --> H1[加载: ../.claude/docs/technical/database-design.md];
    G -- ViewModel/服务 --> H2[加载: ../.claude/docs/technical/business-logic.md];
    G -- API 控制器 --> H5[加载: ../.claude/docs/technical/api-interfaces.md];
    G -- 视图 --> H7[加载: patterns/view_patterns.md];
    F -- 否 --> I{实现业务功能/复杂逻辑?};
    I -- 是 --> J{哪种类型?};
    J -- 代码生成 --> K5[加载: ../.claude/docs/technical/code-generation.md];
    J -- 业务逻辑 --> K9[加载: ../.claude/docs/technical/business-logic.md];
    J -- 先找参考代码 --> K13[加载: ../.claude/skills/code-discovery/SKILL.md];
    I -- 否 --> L{调试错误?};
    L -- 是 --> M[加载: reference/error_diagnosis.md];
    L -- 否 --> N{查询规则/字段/约束?};
    N -- 是 --> O1[加载: reference/base_classes.md];
    N -- 是 --> O2[加载: reference/constraints.md];
    N -- 是 --> O3[加载: reference/anti_patterns.md];
    N -- 是 --> O4[加载: reference/api_result.md];
```

---

## 快速加载命令 (Quick Load Commands)

```
# 加载所有核心文档
Read: AI_Architect_Core_Prompt.md, Logic_Modification_Prompt.md

# 加载所有工作流文档
Read: workflow/phase1_planning.md, workflow/phase2_implementation.md, workflow/phase3_migration.md

# 加载所有技术文档 (按需加载)
Read: ../.claude/skills/code-discovery/SKILL.md  # 代码发现协议（优先, Skill）
Read: ../.claude/docs/technical/architecture.md, ../.claude/docs/technical/database-design.md, ../.claude/docs/technical/api-interfaces.md, ../.claude/docs/technical/business-logic.md, ../.claude/docs/technical/code-generation.md

# 加载所有参考文档
Read: reference/base_classes.md, reference/constraints.md, reference/anti_patterns.md, reference/error_diagnosis.md, reference/api_result.md
```