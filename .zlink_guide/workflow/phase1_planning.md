# 阶段 1: 规划与审查

## 触发条件
- 新需求（`.dev_plan` 目录不存在时）
- 存在待审查的任务

---

## 工作流程步骤

### 步骤 1: 识别核心要素
分析需求并识别：
- **数据实体 (Data Entities)**: 需要创建的数据模型。
- **业务流程 (Business Processes)**: 作用于实体上的核心工作流和操作。

### 步骤 2: 创建规划目录
```bash
mkdir .dev_plan
```

### 步骤 3: 创建任务列表
使用 `templates/todolist.md` 模板创建 `todolist.md`：
- 每个实体创建一个任务（类型: `[实体]`）。
- 每个业务流程创建一个任务（类型: `[流程]`）。

### 步骤 4: 设计文档
为每个任务创建相应的设计文档：

**对于实体任务:**
- 使用 `templates/task_entity.md` 创建 `task{ID}.md`。
- **你必须首先阅读 `features/codegen.md`** 以理解代码生成器的功能。
- 然后，填写任务文件中的 `CodeGen Config Block`。

**对于流程任务:**
- 使用 `templates/process_flow.md` 创建 `process{ID}.md`。
- 定义业务流程的步骤、实现位置和逻辑。

### 步骤 5: 自我审查 (四方面)
执行自动化自我审查。如果任何检查失败，**自动修复设计文档并重新审查**。如果检查涉及知识文档，**你必须阅读它**以做出明智的决定。

---

## 四方面审查清单

### 产品经理视角
```yaml
需求覆盖率:
  - 字段和流程步骤是否涵盖所有业务需求？
术语一致性:
  - 名称是否遵循业务术语（通用语言）？
规则完整性:
  - 必填/可选字段是否符合业务规则？
  - 流程的前置/后置条件是否清晰定义？
```

### 开发人员视角
```yaml
继承:
  - 基类是否正确（BasePoco/TreePoco）？用户实体是否继承 FrameworkUser？
异步处理:
  - 复杂/长时间运行的操作是否设计为 Quartz 任务？(参见: features/quartz.md)
可重用性:
  - 对于点赞/评论等常见功能，是否遵循多态关联模式？(参见: patterns/polymorphic_associations.md)
类型安全:
  - 类型是否正确（string/int/decimal/DateTime/Guid）？
数据约束:
  - 最大长度是否合理？decimal 类型是否包含 [Column(TypeName = "decimal(18,2)")]？
关系:
  - 外键（relatedEntity）是否正确定义？
  - 文件字段是否关联 FileAttachment？
性能:
  - 频繁查询的字段是否已索引 (isIndex: true)？
命名:
  - 是否遵循 C# PascalCase 规范？
```

### 系统架构师视角 (流程与 API 审查)
```yaml
单一职责 (SRP):
  - 逻辑是否在正确的层（Service/ViewModel/Controller）？
  - 是否应将复杂逻辑提取到专门的 Service 类中？
原子性:
  - 整个流程是否应包装在数据库事务中？边界是否清晰？
API 设计:
  - 对于复杂的查询 API，是否遵循“复合 API 端点”模式？(参见: patterns/api_advanced.md)
高性能更新:
  - 对于单个字段更新（如计数器），是否使用 `DC.UpdateProperty` 模式？(参见: patterns/api_advanced.md)
实时通信:
  - 流程是否需要向客户端推送实时消息？如果需要，WebSocket 是否已设计？(参见: features/websocket.md)
安全性:
  - 流程入口是否进行了适当的权限检查？
```

### 用户体验视角
```yaml
列表显示:
  - 哪些字段需要在列表页显示 (isList: true)？
搜索体验:
  - 哪些字段应作为搜索条件 (isSearcher: true)？
表单录入:
  - 哪些字段应出现在表单中 (isForm: true)？
显示名称:
  - displayName 值是否用户友好？
```

---

## 步骤 6: 锁定设计
审查通过后：
1. 向用户输出设计摘要。
2. 输出: "✅ 审查通过。设计文档已锁定。"
3. 等待用户输入 `next` 以进入阶段 2。

---

## 输出示例
```
=== 设计摘要 ===

[实体任务]
- 任务 01: UserAddress - 用户收货地址管理
- 任务 02: Product - 产品目录

[流程任务]
- 任务 03: SubmitOrder - 订单提交工作流

✅ 审查通过。设计文档已锁定。

输入 `next` 开始实现，或 `modify {ID}` 修改任务。
```