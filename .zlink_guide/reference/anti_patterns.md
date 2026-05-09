# 反模式 (Anti-Patterns)

## 概述
本文档列出了常见的错误做法，帮助你避免踩坑。

---

## VM 构造函数注入（最常见错误）

**VM 是通过 `Wtm.CreateVM<T>()` 创建的，构造函数注入完全不生效！**

```csharp
// 错误做法 - 这是最常见的错误！
public class OrderVM : BaseCRUDVM<Order>
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrderVM> _logger;

    // 构造函数注入在 VM 中不生效，这些服务会是 null
    public OrderVM(IOrderService orderService, ILogger<OrderVM> logger)
    {
        _orderService = orderService;  // null!
        _logger = logger;              // null!
    }
}

// 正确做法 - 在需要时通过 ServiceProvider 获取
public class OrderVM : BaseCRUDVM<Order>
{
    public override void DoAdd()
    {
        // 在方法内部获取服务
        var orderService = Wtm.ServiceProvider.GetService<IOrderService>();
        var logger = Wtm.ServiceProvider.GetService<ILogger<OrderVM>>();

        logger.LogInformation("创建订单");
        orderService.ProcessOrder(Entity);
        base.DoAdd();
    }
}
```

---

## 字段名猜测错误

| 错误写法 | 正确写法 | 说明 |
|----------|----------|------|
| `x.CreatedAt` | `x.CreateTime` | BasePoco 使用 CreateTime |
| `x.CreatedBy` | `x.CreateBy` | BasePoco 使用 CreateBy |
| `x.User.UserName` | `x.User.ITCode` | FrameworkUser 使用 ITCode |
| `x.User.FullName` | `x.User.Name` | FrameworkUser 使用 Name |
| `x.Category.Title` | `x.Category.Name` | 先读取文件确认实际字段名 |

---

## 命令行错误

| 错误写法 | 正确写法 | 说明 |
|----------|----------|------|
| `ls -la` | `dir` | Windows 环境 |
| `rm -rf` | `rmdir /s /q` | Windows 环境 |
| `cat file.txt` | `type file.txt` | Windows 环境 |
| `grep pattern` | `findstr pattern` | Windows 环境 |
| `touch file.txt` | `echo. > file.txt` | Windows 环境 |
| `mkdir -p a/b/c` | 逐级创建 | Windows mkdir 不支持 -p |

---

## 实体定义错误

### 错误：decimal 没有精度定义
```csharp
// 错误
public decimal Price { get; set; }

// 正确
[Column(TypeName = "decimal(18,2)")]
public decimal Price { get; set; }
```

### 错误：直接定义文件字段
```csharp
// 错误
public FileAttachment Image { get; set; }

// 正确
public Guid? ImageId { get; set; }
public virtual FileAttachment Image { get; set; }
```

### 错误：TenantCode 没有初始化
```csharp
// 错误
public string TenantCode { get; set; }

// 正确
public string TenantCode { get; set; } = "";
```

### 错误：缺少 virtual 关键字
```csharp
// 错误
public Category Category { get; set; }

// 正确
public virtual Category Category { get; set; }
```

---

## 查询错误

### 错误：没有 Include 导航属性
```csharp
// 错误 - Category 会是 null
var orders = DC.Set<Order>()
    .Select(x => new { x.Name, CategoryName = x.Category.Name });

// 正确
var orders = DC.Set<Order>()
    .Include(x => x.Category)  // 必须 Include
    .Select(x => new { x.Name, CategoryName = x.Category.Name });
```

### 错误：在 Select 后使用 Include
```csharp
// 错误 - Include 必须在 Select 之前
var orders = DC.Set<Order>()
    .Select(x => new { x.ID, x.Name })
    .Include(x => x.Category);  // 错误位置

// 正确
var orders = DC.Set<Order>()
    .Include(x => x.Category)   // Include 在前
    .Select(x => new { x.ID, x.Name, CategoryName = x.Category.Name });
```

---

## 控制器错误

### 错误：Edit POST 没有 ValidateFormItemOnly
```csharp
// 错误
[HttpPost]
public ActionResult Edit(MyVM vm) { ... }

// 正确
[HttpPost]
[ValidateFormItemOnly]
public ActionResult Edit(MyVM vm) { ... }
```

### 错误：Area 名称不匹配
```csharp
// 错误 - Area 和目录不一致
[Area("Shop")]  // 大写
// 但目录是 Areas/shop/ (小写)

// 正确 - 保持一致
[Area("shop")]  // 小写，与目录一致
```

---

## 代码生成配置错误

### 错误：布尔值用字符串
```json
// 错误
{
  "required": "true",
  "implementsTenant": "false"
}

// 正确
{
  "required": true,
  "implementsTenant": false
}
```

### 错误：Area/Module 大写
```json
// 错误
{
  "area": "Shop",
  "module": "Shop"
}

// 正确
{
  "area": "shop",
  "module": "shop"
}
```

### 错误：最后一个字段有多余逗号
```json
// 错误
{
  "fields": [
    { "name": "Name", ... },
    { "name": "Code", ... },  // 多余的逗号
  ]
}

// 正确
{
  "fields": [
    { "name": "Name", ... },
    { "name": "Code", ... }   // 无逗号
  ]
}
```

---

## 业务逻辑错误

### 错误：同步执行耗时任务
```csharp
// 错误 - 会阻塞请求
public ActionResult GenerateReport()
{
    // 耗时操作直接在请求中执行
    var data = LoadLargeData();
    var report = GeneratePdf(data);
    return File(report, "application/pdf");
}

// 正确 - 使用 Quartz 异步执行
public ActionResult GenerateReport()
{
    // 创建后台任务
    scheduler.TriggerJob(new JobKey("ReportJob"));
    return Json(new { message = "报表生成中，完成后会通知您" });
}
```

### 错误：在循环中调用数据库
```csharp
// 错误 - N+1 查询问题
foreach (var order in orders)
{
    var customer = DC.Set<Customer>().Find(order.CustomerId);
}

// 正确 - 批量查询
var customerIds = orders.Select(x => x.CustomerId).Distinct();
var customers = DC.Set<Customer>()
    .Where(x => customerIds.Contains(x.ID))
    .ToDictionary(x => x.ID);
```

---

## 避免的做法

1. **不要猜测字段名** - 先读取文件确认
2. **不要手动移动生成的文件** - 修正配置重新生成
3. **不要在请求中执行耗时操作** - 使用 Quartz
4. **不要硬编码配置** - 使用 IKVConfService
5. **不要跳过验证** - 始终验证用户输入
6. **不要忽略错误处理** - 捕获异常并记录日志
