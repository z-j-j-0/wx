# 实体任务模板 (task{ID}.md)

复制以下内容创建 `.dev_plan/task{ID}.md`：

```markdown
# 任务 {ID}: {实体中文名} ({EntityName}) 设计

## 1. 目标 (Goal)
{简要描述该实体的业务目标和用途，1-2句话}

---

## 2. 实体定义 (Entity Definition)

### 基本信息
| 属性 | 值 |
|------|-----|
| 实体名称 | `{EntityName}` |
| 基类 | `BasePoco` / `TreePoco` |
| 多租户 | `true` / `false` |
| 命名空间 | `Zlink.Model.{Module}` |

### 字段定义
| 字段名 | 类型 | 必填 | 长度 | 显示名 | 特性 | 关联 | 备注 |
|--------|------|------|------|--------|------|------|------|
| Name | `string` | 是 | 100 | 名称 | 搜索, 列表, 表单 | - | 主要标识字段 |
| Status | `StatusEnum` | 是 | - | 状态 | 搜索, 列表, 表单 | - | 业务状态 |
| CategoryId | `Guid?` | 否 | - | 分类 | 搜索, 列表, 表单 | Category | 外键关联 |
| ImageId | `Guid?` | 否 | - | 图片 | 表单 | FileAttachment | 文件上传 |

### 枚举定义 (如有)
**StatusEnum**:
| 值 | 显示名 | 说明 |
|----|--------|------|
| `Active` | 已激活 | 正常状态 |
| `Inactive` | 未激活 | 禁用状态 |

---

## 3. 代码生成配置 (CodeGen Config Block)

**注意**: 以下 JSON 将被提取用于代码生成，请确保格式正确。

```json
{
  "entity": {
    "name": "{EntityName}",
    "displayName": "{实体中文名}",
    "namespace": "Zlink.Model.{Module}",
    "baseClass": "BasePoco",
    "implementsTenant": true
  },
  "area": "{area}",
  "module": "{module}",
  "fields": [
    {
      "name": "Name",
      "type": "string",
      "displayName": "名称",
      "required": true,
      "maxLength": 100,
      "isSearcher": true,
      "isList": true,
      "isForm": true
    },
    {
      "name": "CategoryId",
      "type": "Guid?",
      "displayName": "分类",
      "isSearcher": true,
      "isList": true,
      "isForm": true,
      "relatedEntity": "Category",
      "relatedField": "Name"
    },
    {
      "name": "ImageId",
      "type": "Guid?",
      "displayName": "图片",
      "isForm": true,
      "isFile": true
    }
  ],
  "output": {
    "modelPath": "../Zlink.Model",
    "viewModelPath": "../Zlink.ViewModel",
    "controllerPath": "../Zlink.Web/Areas",
    "viewPath": "../Zlink.Web/Areas"
  }
}
```

---

## 4. 关联关系 (Relations)
| 关联实体 | 关系类型 | 外键字段 |
|----------|----------|----------|
| Category | ManyToOne | CategoryId |
| FileAttachment | ManyToOne | ImageId |

---

## 5. 审查清单 (Verification Checklist)
- [ ] `implementsTenant` 逻辑已确认
- [ ] 所有必填字段已标注 `required: true`
- [ ] 外键关系 `relatedEntity` 和 `relatedField` 正确
- [ ] 字符串字段都有 `maxLength`
- [ ] decimal 字段已考虑精度
- [ ] `area` 和 `module` 为小写
- [ ] `entity.name` 为 PascalCase
- [ ] JSON 语法正确（无多余逗号，布尔值非字符串）
```

---

## 字段配置参考

### 字符串字段
```json
{
  "name": "Title",
  "type": "string",
  "displayName": "标题",
  "required": true,
  "maxLength": 200,
  "isSearcher": true,
  "isList": true,
  "isForm": true
}
```

### 数值字段
```json
{
  "name": "Price",
  "type": "decimal",
  "displayName": "价格",
  "required": true,
  "isList": true,
  "isForm": true
}
```

### 外键字段（必填）
```json
{
  "name": "CategoryId",
  "type": "Guid",
  "displayName": "分类",
  "required": true,
  "isSearcher": true,
  "isList": true,
  "isForm": true,
  "relatedEntity": "Category",
  "relatedField": "Name"
}
```

### 外键字段（可选）
```json
{
  "name": "CategoryId",
  "type": "Guid?",
  "displayName": "分类",
  "isSearcher": true,
  "isList": true,
  "isForm": true,
  "relatedEntity": "Category",
  "relatedField": "Name"
}
```

### 文件上传字段
```json
{
  "name": "AttachmentId",
  "type": "Guid?",
  "displayName": "附件",
  "isForm": true,
  "isFile": true
}
```

### 日期字段
```json
{
  "name": "DueDate",
  "type": "DateTime?",
  "displayName": "截止日期",
  "isList": true,
  "isForm": true
}
```

### 布尔字段
```json
{
  "name": "IsActive",
  "type": "bool",
  "displayName": "是否激活",
  "isList": true,
  "isForm": true
}
```
