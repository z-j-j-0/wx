# API 返回类型参考

## 概述

Zlink 系统使用统一的 API 返回类型，定义在 `Zlink.Model.Services.CommonResponse` 中。

---

## Result - 基础返回类型

```csharp
public class Result
{
    public int Code { get; set; }   // 状态码
    public string Msg { get; set; } // 消息

    public Result();                         // 默认成功
    public Result(int code, string msg = ""); // 指定状态码和消息

    public static Result OK;                 // 成功结果
    public static Result Fail(string msg);   // 失败结果
    public static Result<T> Data<T>(T d);    // 带数据的结果
}
```

### 使用示例
```csharp
// 成功
return Result.OK;

// 失败
return new Result(ResultCodes.ParameterErr, "参数错误");
return Result.Fail("操作失败");

// 带数据
return Result.Data(new { id = 1, name = "test" });
```

---

## Result<T> - 泛型返回类型

```csharp
public class Result<T> : Result
{
    public T Data { get; set; }  // 返回数据

    public Result();
    public Result(int code, string msg = "");
}
```

### 使用示例
```csharp
// 返回单个实体
return new Result<MyEntity> { Data = entity };

// 返回动态对象
return new Result<dynamic>
{
    Data = new
    {
        id = entity.ID,
        name = entity.Name,
        extra = "value"
    }
};

// 错误返回
return new Result<MyEntity>(ResultCodes.NotFound, "记录不存在");
```

---

## ResultPaged<T> - 分页返回类型

```csharp
public class ResultPaged<T> : Result
{
    public long Count { get; set; }      // 总记录数
    public int Page { get; set; }        // 当前页码
    public int PageCount { get; set; }   // 总页数
    public List<T> Data { get; set; }    // 数据列表
}
```

### 使用示例
```csharp
// 从 ListVM 获取分页结果
var vm = Wtm.CreateVM<MyEntityListVM>();
vm.Searcher = searcher;
return vm.GetApiResult();  // 返回 ResultPaged<Dictionary<string, object>>
```

---

## ResultCodes - 状态码定义

| 常量 | 值 | 说明 |
|------|-----|------|
| `ResultCodes.Success` | 0 | 成功 |
| `ResultCodes.ParameterErr` | 400 | 参数错误 |
| `ResultCodes.AuthErr` | 401 | 认证错误 |
| `ResultCodes.Forbidden` | 403 | 禁止访问 |
| `ResultCodes.ObjectNotFound` | 404 | 对象不存在 |
| `ResultCodes.SystemErr` | 500 | 系统错误 |

### 使用示例
```csharp
// 参数错误
return new Result(ResultCodes.ParameterErr, "用户名不能为空");

// 认证错误
return new Result(ResultCodes.AuthErr, "请先登录");

// 对象不存在
return new Result(ResultCodes.ObjectNotFound, "找不到该记录");

// 系统错误
return new Result(ResultCodes.SystemErr, "服务器错误，请稍后重试");
```

---

## API Controller 完整示例

```csharp
[Api]
[Route("api/[controller]")]
[AuthorizeJwtWithCookie]
[ApiController]
public class MyEntityApiController : BaseApiController
{
    // 列表查询 - 返回分页结果
    [HttpPost("[action]")]
    public Result Index(MySearcher searcher)
    {
        var vm = Wtm.CreateVM<MyEntityListVM>();
        vm.Searcher = searcher;
        return vm.GetApiResult();
    }

    // 获取单个 - 返回泛型结果
    [HttpGet("{id}")]
    public Result<MyEntity> Get(Guid id)
    {
        var entity = DC.Set<MyEntity>().Find(id);
        if (entity == null)
        {
            return new Result<MyEntity>(ResultCodes.ObjectNotFound, "记录不存在");
        }
        return new Result<MyEntity> { Data = entity };
    }

    // 返回动态对象
    [HttpPost("[action]")]
    public Result<dynamic> Info(Guid id)
    {
        var entity = DC.Set<MyEntity>()
            .Include(x => x.Category)
            .FirstOrDefault(x => x.ID == id);

        if (entity == null)
        {
            return new Result<dynamic>(ResultCodes.ObjectNotFound, "记录不存在");
        }

        return new Result<dynamic>
        {
            Data = new
            {
                entity.ID,
                entity.Name,
                CategoryName = entity.Category?.Name,
                CreateTime = entity.CreateTime?.ToString("yyyy-MM-dd HH:mm")
            }
        };
    }

    // 创建 - 返回基础结果
    [HttpPost("[action]")]
    [ValidateFormItemOnly]
    public Result Create(MyEntityVM vm)
    {
        if (!ModelState.IsValid)
        {
            return new Result(ResultCodes.ParameterErr, string.Join(',', ModelState.GetErrorString()));
        }
        vm.DoAdd();
        if (!ModelState.IsValid)
        {
            return new Result(ResultCodes.ParameterErr, string.Join(',', ModelState.GetErrorString()));
        }
        return Result.OK;
    }

    // 删除
    [HttpPost("[action]")]
    public Result Delete(Guid id)
    {
        var vm = Wtm.CreateVM<MyEntityVM>(id);
        vm.DoDelete();
        if (!ModelState.IsValid)
        {
            return new Result(ResultCodes.ParameterErr, string.Join(',', ModelState.GetErrorString()));
        return Result.OK;
    }
}
```

---

## ModelState 扩展

```csharp
// 获取所有错误信息的字符串
var errors =string.Join(',', ModelState.GetErrorString());  // 返回逗号分隔的错误列表
```

---

## 注意事项

1. **API 返回类型声明**：
   - 基础操作（增删改）使用 `Result`
   - 单个对象查询使用 `Result<T>` 或 `Result<dynamic>`
   - 列表查询使用 `Result`（通过 `GetApiResult()` 返回）

2. **错误处理**：
   - 使用 `[Api]` Attribute 自动捕获异常并返回 `Result`
   - 手动判断 `ModelState.IsValid` 处理验证错误

3. **分页查询**：
   - 使用 `vm.GetApiResult()` 返回分页结果
   - 该方法会自动包含 Count、Page、PageCount、Data
