# 错误诊断指南

## 调试协议

遇到错误时，**必须**遵循以下步骤：

```
1. 停止 (STOP)    - 不要继续写新代码
2. 读取 (READ)    - 读取报错文件的完整内容
3. 参考 (REFER)   - 读取同类型的正常文件作为参考
4. 对比 (COMPARE) - 找出写法上的差异
5. 修复 (FIX)     - 精确地只修复错误部分
6. 验证 (VERIFY)  - 重新编译或运行
```

---

## 常见编译错误

### CS0246: 找不到类型或命名空间

**错误信息**：
```
error CS0246: The type or namespace name 'XXX' could not be found
```

**常见原因**：
1. 缺少 `using` 语句
2. 缺少项目引用
3. 类名拼写错误

**解决方案**：
```csharp
// 1. 在 GlobalUsings.cs 中添加
global using Zlink.Model.{模块};

// 2. 或在文件顶部添加
using Zlink.Model.{模块};
```

---

### CS0103: 当前上下文中不存在名称

**错误信息**：
```
error CS0103: The name 'XXX' does not exist in the current context
```

**常见原因**：
1. 字段名拼写错误
2. 猜测了不存在的字段名
3. 变量未定义

**解决方案**：
1. 读取实际文件确认正确的字段名
2. 检查变量是否在当前作用域内

**常见拼写错误**：
| 错误 | 正确 |
|------|------|
| `CreatedAt` | `CreateTime` |
| `CreatedBy` | `CreateBy` |
| `UserName` | `ITCode` |
| `FullName` | `Name` |

---

### CS0234: 命名空间中不存在类型

**错误信息**：
```
error CS0234: The type or namespace name 'XXX' does not exist in the namespace 'YYY'
```

**解决方案**：
1. 检查命名空间是否正确
2. 检查类名是否正确
3. 确认目标项目是否已引用

---

### CS0535: 未实现接口成员

**错误信息**：
```
error CS0535: 'XXX' does not implement interface member 'YYY'
```

**解决方案**：
对于 `ITenant` 接口，添加：
```csharp
[Display(Name = "_Admin.Tenant")]
[StringLength(50)]
public string TenantCode { get; set; } = "";
```

---

### CS1061: 不包含定义

**错误信息**：
```
error CS1061: 'XXX' does not contain a definition for 'YYY'
```

**常见原因**：
1. 调用了不存在的方法或属性
2. 类型推断错误

**解决方案**：
1. 读取类定义确认可用的方法和属性
2. 检查变量类型是否正确

---

## 运行时错误

### HTTP 404 Not Found

**常见原因**：
1. Area 名称不匹配
2. Controller 名称不匹配
3. Action 名称不匹配
4. 路由配置错误

**检查项**：
```csharp
// 检查 Controller 的 Area 属性
[Area("shop")]  // 必须与目录名一致

// 检查 URL 格式
// 正确: /shop/Product/Index
// 错误: /Shop/Product/Index (大小写不匹配)
```

---

### 数据为空 / 外键为 null

**常见原因**：
1. DbSet 未添加到 DataContext
2. 数据库迁移未执行
3. 未 Include 导航属性

**解决方案**：

1. 添加 DbSet：
```csharp
// DataContext.cs
public DbSet<MyEntity> MyEntities { get; set; }
```

2. 执行迁移：
```bash
dotnet ef migrations add AddMyEntity -p ../Zlink.DataAccess
dotnet ef database update
```

3. Include 导航属性：
```csharp
var query = DC.Set<Order>()
    .Include(x => x.Category)  // 必须 Include
    .Include(x => x.Customer)
    .Select(x => new { ... });
```

---

### NullReferenceException

**常见原因**：
1. 导航属性未加载
2. 数据不存在
3. 未做空值检查

**解决方案**：
```csharp
// 1. 使用空值条件运算符
var name = entity?.Category?.Name ?? "未知";

// 2. 检查是否为 null
if (entity == null)
{
    return new Result(ResultCodes.NotFound, "记录不存在");
}

// 3. 确保 Include 了导航属性
.Include(x => x.Category)
```

---

### InvalidOperationException: 已有打开的关联数据读取器

**常见原因**：
在遍历查询结果时又执行了新查询

**解决方案**：
```csharp
// 错误
foreach (var item in DC.Set<Order>())  // 未 ToList()
{
    var customer = DC.Set<Customer>().Find(item.CustomerId);  // 另一个查询
}

// 正确
var orders = DC.Set<Order>().ToList();  // 先 ToList()
foreach (var item in orders)
{
    var customer = DC.Set<Customer>().Find(item.CustomerId);
}

// 更好的做法 - 批量查询
var customerIds = orders.Select(x => x.CustomerId).Distinct().ToList();
var customers = DC.Set<Customer>()
    .Where(x => customerIds.Contains(x.ID))
    .ToDictionary(x => x.ID);
```

---

## 代码生成器错误

### 生成的文件路径不正确

**原因**：`area`、`module` 或 `output` 配置错误

**解决方案**：
1. 检查 `area` 和 `module` 是否为小写
2. 检查 `output` 路径是否正确
3. 修正配置后重新生成
4. **禁止**手动移动文件

### JSON 解析错误

**常见原因**：
- 多余的逗号
- 缺少引号
- 布尔值用了字符串

**解决方案**：
使用 JSON 校验工具检查语法
