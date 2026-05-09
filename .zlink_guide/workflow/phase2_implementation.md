# 阶段 2: 任务实现

## 触发条件
阶段 1 审查通过，用户输入 `next`

---

## 原子执行序列

**你必须严格遵循此序列以确保 todolist 实时更新。**

### 步骤 1: 锁定任务并更新状态
1. 在 `todolist.md` 中查找第一个状态为 `[Pending]` 的任务。
2. **立即**将其状态更新为 `[In Progress]` 并保存。
3. **这是你在此阶段的第一个行动**。

### 步骤 2: 执行核心任务

#### 如果任务类型是 [实体]

1. **提取配置**
   - 读取 `task{ID}.md`。
   - 提取 `CodeGen Config Block` 中的 JSON 内容。

2. **生成前审查**
   在保存之前，进行快速审查：
   - `area` 和 `module` 是否为**小写**？
   - `entity.name` 是否为 **PascalCase**？
   - `output` 路径是否为相对路径，例如 `../Zlink.Model`？

3. **保存配置文件**
   将 JSON 保存到 `tools/codegen-{entityName}.json`。

4. **运行生成器**
   ```powershell
   cd ./tools
   ./generate.bat ./codegen-{entityName}.json
   cd ..
   ```

5. **!!! 路径验证 !!!** (关键步骤)
   使用 `dir` 或 `glob` 验证生成的文件是否存在于以下位置：
   - Model: `Zlink.Model/{Module}/{EntityName}.cs`
   - VMs: `Zlink.ViewModel/{module}/{EntityName}VMs/` (检查目录)
   - Controller: `Zlink.Web/Areas/{area}/Controllers/{EntityName}Controller.cs`
   - Views: `Zlink.Web/Areas/{area}/Views/{EntityName}/` (检查目录)

6. **处理路径错误**
   - **如果路径不正确**:
     - 停止 (STOP)
     - 检查 `codegen.json` 中的 `area`, `module`, `entity.name` 和 `output` 错误。
     - 修复错误。
     - 从步骤 3 重新运行。
     - **绝不要手动移动文件**。
   - **如果路径正确**: 继续。

7. **集成实体**
   - 将 `DbSet<EntityName>` 添加到 `DataContext.cs`。
   - 如果需要，更新 `GlobalUsings.cs`。

#### 如果任务类型是 [流程]

1. **定位与读取**
   - 读取 `process{ID}.md`。
   - 从 `Implementation Location` 字段中找到目标文件。

2. **实现逻辑**
   - 遵循流程文档中定义的**核心步骤**。
   - **必须**优先使用 `features/extensions.md` 中的工具。

### 步骤 3: 验证构建
```bash
dotnet build
```

### 步骤 4: 最终更新与报告

#### 如果构建成功
1. **立即**更新 `todolist.md`，将当前任务标记为 `[Completed]`。
2. 输出: "任务 {ID} 已完成。输入 `next` 继续，或当所有任务完成后输入 `migrate`。"

#### 如果构建失败
1. **立即**更新 `todolist.md`，将当前任务标记为 `[Blocked]`。
2. 进入错误处理工作流。
3. 向用户报告错误。

### 步骤 5: 同步设计文档 (Synchronize Design Document)
**原则：任务文档是唯一事实来源 (Single Source of Truth)。**
每一次代码修改完成后，**必须**回顾并与 `.dev_plan` 中的任务描述（`task{ID}.md` 或 `process{ID}.md`）进行比对。
- **如果实际完成的任务与文档描述不一致**，**必须立即更新任务文档**，确保文档的准确性。
- **确保任何时候，任务文档都是对当前代码实现的最新、最准确的描述。**
---

## 错误处理协议

当构建失败时：
1. **停止 (STOP)** - 不要编写更多代码。
2. **读取 (READ)** - 阅读错误文件以及同类型的一个正常工作文件。
3. **对比 (COMPARE)** - 找出模式上的差异。
4. **修复 (FIX)** - 只修复错误部分。
5. **验证 (VERIFY)** - 再次运行 `dotnet build`。

常见错误和修复方法: 参见 `reference/error_diagnosis.md`

---

## 执行流程示例

```
User: next

AI: [Step 1] Updating todolist.md - Task 01 now [In Progress]
    [Step 2] Reading task01.md - Extracting CodeGen config
    [Step 2.2] Pre-generation review passed
    [Step 2.3] Saving tools/codegen-UserAddress.json
    [Step 2.4] Running generate.bat...
    [Step 2.5] Validating paths...
            - Zlink.Model/Shop/UserAddress.cs
            - Zlink.ViewModel/shop/UserAddressVMs/
            - Zlink.Web/Areas/shop/Controllers/UserAddressController.cs
            - Zlink.Web/Areas/shop/Views/UserAddress/
            所有路径已验证！
    [Step 2.7] Adding DbSet<UserAddress> to DataContext.cs
    [Step 3] Running dotnet build... 构建成功！
    [步骤 4] Updating todolist.md - Task 01 now [Completed]

任务 01 已完成。输入 `next` 继续，或当所有任务完成后输入 `migrate`。
```
