# 基类核心字段参考

## 概述
在创建新实体时，需要了解基类已经包含的字段，避免重复定义。

---

## BasePoco

**最常用的基类**，提供审计字段。

```csharp
public class BasePoco
{
    public Guid ID { get; set; }           // 主键

    public DateTime? CreateTime { get; set; }   // 创建时间 (不是 CreatedAt)
    public string CreateBy { get; set; }        // 创建人 (不是 CreatedBy)
    public DateTime? UpdateTime { get; set; }   // 更新时间
    public string UpdateBy { get; set; }        // 更新人
}
```

**注意**：
- 字段名是 `CreateTime` 和 `CreateBy`，不是 `CreatedAt` 和 `CreatedBy`
- 这些字段在 `DoAdd()` 和 `DoEdit()` 时会自动填充

---

## TreePoco<T>

**树形结构基类**，用于组织架构、分类等层级数据。

```csharp
public class TreePoco<T> : BasePoco where T : TreePoco<T>
{
    // 继承自 BasePoco 的字段
    // ID, CreateTime, CreateBy, UpdateTime, UpdateBy

    // 树形结构字段
    public Guid? ParentId { get; set; }         // 父节点 ID
    public T Parent { get; set; }               // 父节点导航属性
    public List<T> Children { get; set; }       // 子节点集合
}
```

**使用示例**：
```csharp
public class Department : TreePoco<Department>, ITenant
{
    [Required]
    [StringLength(100)]
    [Display(Name = "部门名称")]
    public string Name { get; set; }

    [Display(Name = "_Admin.Tenant")]
    [StringLength(50)]
    public string TenantCode { get; set; } = "";
}
```

---

## PersistPoco

**软删除基类**，不会真正删除数据。

```csharp
public class PersistPoco : BasePoco
{
    public bool IsValid { get; set; } = true;   // 是否有效，false 表示已删除
}
```

---

## FrameworkUser

**用户基类**，自定义用户实体时必须继承此类。

```csharp
public class FrameworkUser : BasePoco, ITenant
{
    public string ITCode { get; set; }          // 用户账号 (不是 UserName)
    public string Password { get; set; }        // 密码
    public string Name { get; set; }            // 姓名 (不是 FullName)
    public string Email { get; set; }           // 邮箱
    public string CellPhone { get; set; }       // 手机号
    public Guid? PhotoId { get; set; }          // 头像文件 ID
    public bool IsValid { get; set; }           // 是否有效
    public string TenantCode { get; set; }      // 租户代码

    // ... 其他字段
}
```

**注意**：
- 用户账号字段是 `ITCode`，不是 `UserName` 或 `Account`
- 姓名字段是 `Name`，不是 `FullName` 或 `DisplayName`

---

## ITenant 接口

**多租户接口**，实现此接口的实体会自动按租户隔离数据。

```csharp
public interface ITenant
{
    string TenantCode { get; set; }
}
```

**使用方式**：
```csharp
public class MyEntity : BasePoco, ITenant
{
    // ... 其他字段

    [Display(Name = "_Admin.Tenant")]
    [StringLength(50)]
    public string TenantCode { get; set; } = "";  // 必须初始化为空字符串
}
```

---

## FileAttachment

**文件附件实体**，用于存储上传的文件。

```csharp
public class FileAttachment : TopBasePoco
{
    public string FileName { get; set; }        // 文件名
    public string FileExt { get; set; }         // 扩展名
    public string Path { get; set; }            // 存储路径
    public long? Length { get; set; }           // 文件大小
    public byte[] FileData { get; set; }        // 文件数据（如果存数据库）
    public string SaveMode { get; set; }        // 存储模式
}
```

**在实体中引用文件**：
```csharp
[Display(Name = "附件")]
public Guid? AttachmentId { get; set; }
public virtual FileAttachment Attachment { get; set; }
```

---

## 常见错误

| 错误写法 | 正确写法 |
|----------|----------|
| `x.CreatedAt` | `x.CreateTime` |
| `x.CreatedBy` | `x.CreateBy` |
| `x.User.UserName` | `x.User.ITCode` |
| `x.User.FullName` | `x.User.Name` |
| `public FileAttachment File` | `public Guid? FileId` + `public virtual FileAttachment File` |
