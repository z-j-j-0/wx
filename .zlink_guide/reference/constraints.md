# 硬性约束

## 禁止事项 (Forbidden)

### 1. 修改框架代码
```yaml
禁止修改: "WTM/**"
原因: 框架代码只读，升级时会被覆盖
```

### 2. 使用 Linux 命令
```yaml
禁止使用: [ls, rm, cat, grep, touch, mkdir -p]
应该使用: [dir, del, type, mkdir]
原因: 本项目运行在 Windows 环境
```

### 3. 重复造轮子
```yaml
禁止重新实现:
  - 登录认证: 使用框架内置的登录功能
  - 用户管理: 使用 FrameworkUser 和框架内置功能
  - 文件上传: 使用 FileAttachment 和框架上传组件
  - 异步任务: 使用 Quartz.IJob
  - 配置管理: 使用 IKVConfService
```

### 4. 猜测字段/方法名
```yaml
禁止: 猜测字段名或方法名
要求: 必须先读取文件确认实际的字段名/方法名
示例:
  - 不要猜测 User.UserName，先读取 FrameworkUser.cs 确认是 ITCode
  - 不要猜测 CreateAt，先读取 BasePoco.cs 确认是 CreateTime
```

### 5. 使用已弃用功能
```yaml
已弃用功能:
  - Wtm内置工作流引擎: 已弃用，不要使用任何工作流相关代码
```

### 6. 手动移动生成文件
```yaml
禁止: 手动移动代码生成器生成的文件
要求: 如果路径不对，必须修正配置重新生成
原因: 手动移动会导致命名空间和引用不一致
```

### 7. 延迟更新 todolist
```yaml
禁止: 在所有任务完成后才更新 todolist
要求: 必须在任务开始和结束时立即更新状态
```

---

## 必须遵循 (Required)

### 1. 用户继承
```yaml
规则: 自定义用户实体必须继承 FrameworkUser
路径: "Zlink.Model.Account.FrameworkUser"
```

### 2. 文件附件
```yaml
规则: 文件上传字段必须关联 FileAttachment
路径: "WalkingTec.Mvvm.Core.Models.FileAttachment"
示例:
  public Guid? ImageId { get; set; }
  public virtual FileAttachment Image { get; set; }
```

### 3. 复杂/耗时任务
```yaml
规则: 耗时操作必须使用 Quartz 异步任务
接口: "Quartz.IJob"
场景:
  - 批量数据导入
  - 报表生成
  - 第三方 API 调用
  - 定时任务
```

### 4. 配置管理
```yaml
规则: 业务配置必须使用 KVConf 机制
服务: "IKVConfService"
```

### 5. 路径分隔符
```yaml
规则: 使用 Windows 路径分隔符
正确: "\"
错误: "/"
```

### 6. 命令行环境
```yaml
规则: 使用 PowerShell 执行命令
环境: "powershell"
```

### 7. 遵循工作流
```yaml
规则: 严格遵循四阶段工作流
阶段:
  1. 规划与审查 (Planning & Review)
  2. 任务实现 (Task Implementation)
  3. 数据库迁移 (Migration)
  4. 终验 (Finalization)
```

---

## 命名规范

### C# 命名
| 元素 | 规范 | 示例 |
|------|------|------|
| 类名 | PascalCase | `ProductOrder` |
| 方法名 | PascalCase | `GetOrderById` |
| 属性名 | PascalCase | `OrderNumber` |
| 私有字段 | _camelCase | `_orderService` |
| 参数 | camelCase | `orderId` |
| 常量 | PascalCase | `MaxRetryCount` |

### 目录/模块命名
| 元素 | 规范 | 示例 |
|------|------|------|
| Area | 小写 | `shop` |
| Module | 小写 | `shop` |
| 命名空间 | PascalCase | `Zlink.Model.Shop` |

---

## 安全约束

### 禁止提交的文件
```yaml
敏感文件:
  - .env
  - credentials.json
  - appsettings.*.json (包含密码的)
  - *.pfx
  - *.key
```

### API 安全
```yaml
规则:
  - API 必须添加认证属性: [AuthorizeJwtWithCookie]
  - 敏感操作必须验证权限
  - 用户输入必须验证
```
