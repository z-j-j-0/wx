# 阶段 3: 迁移与最终化

## 触发条件
`todolist.md` 中的所有任务都为 `[Completed]` 状态，用户输入 `migrate`。

---

## 工作流程步骤

### 步骤 1: 构建检查
```bash
dotnet build
```
确保所有集成的代码编译无错误。

### 步骤 2: 创建索引 (Create Indexes)
为了提升查询性能，在添加迁移之前，**必须**为高频查询字段创建数据库索引。
打开 `Zlink.DataAccess/DataContext.cs` 文件，在 `OnModelCreating` 方法中，使用 `HasIndex` 添加索引。

**示例**:
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // 为 Product 实体的 Name 和 Code 字段创建索引
    modelBuilder.Entity<Product>().HasIndex(x => x.Name);
    modelBuilder.Entity<Product>().HasIndex(x => x.Code);

    // 为 Order 实体的 OrderNo 字段创建唯一索引
    modelBuilder.Entity<Order>().HasIndex(x => x.OrderNo).IsUnique();

    base.OnModelCreating(modelBuilder);
}
```

### 步骤 3: 添加迁移
导航到 `Zlink.Web` 目录并创建迁移：
```bash
cd Zlink.Web
dotnet ef migrations add <MigrationName> -p ../Zlink.DataAccess
```

**迁移命名约定:**
- 使用有意义的名称描述变更。
- 示例:
  - `AddOrderModule`
  - `AddUserAddressEntity`
  - `AddProductCatalog`
  - `UpdatePaymentFields`

### 步骤 4: 更新数据库
```bash
dotnet ef database update
```

### 步骤 5: 最终输出
```
所有模块已成功迁移到数据库。开发周期完成！
```

---

## 迁移检查清单

运行迁移前：
- [ ] `DataContext.cs` 中所有实体都已添加 `DbSet<T>`。
- [ ] 所有必需的 `global using` 语句都已添加。
- [ ] 必要的数据库索引已在 `OnModelCreating` 中配置。
- [ ] 没有构建错误。
- [ ] `todolist.md` 中没有待处理的任务。

---

## 常见迁移问题

### 问题: "No changes detected" (未检测到更改)
**原因**: 实体未在 DbContext 中注册。
**修复**: 在 `DataContext.cs` 中添加 `public DbSet<EntityName> EntityNames { get; set; }`。

### 问题: "Foreign key constraint failed" (外键约束失败)
**原因**: 关联实体不存在或顺序错误。
**修复**:
1. 检查数据库中是否存在关联实体。
2. 如果不存在，请先为关联实体创建迁移。

### 问题: "Column 'TenantCode' already exists" (列 'TenantCode' 已存在)
**原因**: 同一迁移中存在多个 `ITenant` 实体。
**修复**: 通常这没有问题 - EF 会自动处理。

---

## 迁移后任务

成功迁移后：
1. **自动生成菜单 (Auto-generate Menus)**:
   - **必须**基于新创建的 Controller 及其 `[ActionDescription]` 自动生成导航菜单。
   - **定位文件**: `Zlink.Web/Controllers/_FrameworkController.cs`。
   - **操作**: 在 `GetMenus()` 方法中，模仿现有菜单结构，为新模块添加菜单项和子菜单。
   - **示例**:
     ```csharp
     // Zlink.Web/Controllers/_FrameworkController.cs -> GetMenus()
     
     // 添加一个新的顶级菜单 "商城管理"
     menus.Add(new TopMenu
     {
         PageName = "商城管理",
         Icon = "layui-icon-cart",
         Children = new List<SimpleMenu>
         {
             // 在此添加子菜单，Url 指向 Controller/Action
             CreateSimpleMenu("shop", "Product", "产品管理"), // Url: /shop/Product/Index
             CreateSimpleMenu("shop", "Order", "订单管理"),   // Url: /shop/Order/Index
         }
     });
     ```
2. **测试应用程序**: 启动应用程序并验证新功能是否正常工作。
3. **配置权限**: 在系统管理的角色权限设置中，为相应角色分配新菜单的权限。
4. **初始化数据** (如果需要): 为查找表添加初始数据。

---

## 回滚 (如果需要)

回滚上次迁移：
```bash
dotnet ef migrations remove
```

回滚到特定迁移：
```bash
dotnet ef database update <PreviousMigrationName>
```

**警告**: 仅在开发环境中使用回滚。在没有适当备份的情况下，切勿在生产环境中回滚。
