# 业务流程模板 (process{ID}.md)

复制以下内容创建 `.dev_plan/process{ID}.md`：

```markdown
# 流程 {ID}: {流程中文名} ({ProcessName}) 设计

## 1. 业务目标 (Goal)
> {描述该流程的业务目标和价值，1-3句话}
>
> 例如：用户选择商品并完成下单支付的整个流程，确保库存扣减和订单创建的原子性。

---

## 2. 核心信息 (Core Info)

| 属性 | 值 |
|------|-----|
| **触发方式** | {用户点击按钮 / API 调用 / 定时任务 / 事件触发} |
| **执行角色** | {FrameworkUser / 管理员 / 系统} |
| **实现位置** | `{Zlink.ViewModel.{Module}.{Name}VM}` 或 `{Zlink.ViewModel.{Module}.{Name}Service}` |
| **方法名称** | `{public async Task<Result> MethodName()}` |
| **事务控制** | {是 / 否} (覆盖步骤 X-Y) |
| **异步需求** | {是 / 否} (步骤 X 需要异步执行) |

---

## 3. 前置条件 (Preconditions)
1. 用户已登录
2. 用户有相应权限
3. {其他前置条件}

---

## 4. 核心步骤 (Steps)

### 步骤 1: {步骤名称}
- **描述**: {详细描述该步骤做什么}
- **输入**: {需要的输入数据}
- **输出**: {产生的输出}
- **调用**: `{具体的代码调用，如 DC.Set<Entity>().Where(...)}`
- **失败处理**: {失败时的处理方式，如返回错误、回滚、重试}

### 步骤 2: {步骤名称}
- **描述**: {详细描述}
- **调用**: `{代码调用}`
- **失败处理**: {处理方式}

### 步骤 3: {步骤名称}
- **描述**: {详细描述}
- **调用**: `{代码调用}`
- **注意**: {特殊注意事项，如并发、性能}

### 步骤 4: 保存数据
- **描述**: 调用 `DC.SaveChanges()` 将所有更改作为一个事务提交
- **调用**: `DC.SaveChanges()` 或 `await DC.SaveChangesAsync()`
- **失败处理**: 事务自动回滚，向上抛出异常

### 步骤 5: 后续处理 (可选)
- **描述**: {发送通知、记录日志等}
- **异步**: 建议使用 Quartz 任务异步执行
- **调用**: `scheduler.TriggerJob(new JobKey("NotificationJob"))`

---

## 5. 异常处理 (Exception Handling)

| 异常场景 | 处理方式 |
|----------|----------|
| 数据不存在 | 返回 `ResultCodes.NotFound` |
| 权限不足 | 返回 `ResultCodes.AuthErr` |
| 参数验证失败 | 返回 `ResultCodes.ParameterErr` |
| 业务规则违反 | 返回 `ResultCodes.Fail` + 具体错误信息 |
| 系统异常 | 记录日志，返回 `ResultCodes.Fail` + 通用错误信息 |

---

## 6. 伪代码示例

```csharp
public async Task<Result> {MethodName}({Parameters})
{
    // 1. 参数验证
    if (param == null)
        return new Result(ResultCodes.ParameterErr, "参数不能为空");

    // 2. 业务逻辑
    try
    {
        // 步骤 1: 查询数据
        var entity = DC.Set<{Entity}>()
            .Include(x => x.RelatedEntity)
            .FirstOrDefault(x => x.ID == id);

        if (entity == null)
            return new Result(ResultCodes.NotFound, "记录不存在");

        // 步骤 2: 业务验证
        if (!ValidateBusinessRule(entity))
            return new Result(ResultCodes.Fail, "业务规则验证失败");

        // 步骤 3: 修改数据
        entity.Status = NewStatus;
        entity.UpdateTime = DateTime.Now;
        entity.UpdateBy = currentUser.Name;

        // 步骤 4: 保存
        DC.SaveChanges();

        // 步骤 5: 后续处理 (异步)
        // await TriggerNotificationAsync(entity);

        return Result.OK;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "{MethodName} 执行失败");
        return new Result(ResultCodes.Fail, "操作失败，请稍后重试");
    }
}
```

---

## 7. 审查清单 (Checklist)

### 架构审查
- [ ] 流程的事务边界是否已明确定义？
- [ ] 逻辑分层是否清晰（Controller/VM/Service）？
- [ ] 是否应该将部分逻辑抽取到独立的 Service 中？

### 性能审查
- [ ] 耗时操作是否已设计为异步？
- [ ] 是否存在 N+1 查询问题？
- [ ] 是否需要添加缓存？

### 安全审查
- [ ] 流程入口是否进行了权限检查？
- [ ] 用户输入是否进行了验证？
- [ ] 敏感数据是否进行了保护？

### 错误处理
- [ ] 每个步骤的失败路径是否都已考虑？
- [ ] 是否有适当的日志记录？
- [ ] 错误信息是否对用户友好？
```

---

## 常用流程类型

### 审批流程
```
1. 验证权限 -> 2. 检查状态 -> 3. 更新状态 -> 4. 记录日志 -> 5. 发送通知
```

### 订单流程
```
1. 验证购物车 -> 2. 检查库存 -> 3. 创建订单 -> 4. 扣减库存 -> 5. 调用支付
```

### 导入流程
```
1. 验证文件 -> 2. 解析数据 -> 3. 数据验证 -> 4. 批量保存 -> 5. 返回结果
```

### 定时任务流程
```
1. 获取待处理数据 -> 2. 批量处理 -> 3. 更新状态 -> 4. 记录日志
```
