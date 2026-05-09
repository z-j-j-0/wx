# View Patterns (Razor)

## File Locations
```
Zlink.Web/Areas/{area}/Views/{EntityName}/
├── Index.cshtml        # List page
├── Create.cshtml       # Create form
├── Edit.cshtml         # Edit form
├── Delete.cshtml       # Delete confirmation
├── Details.cshtml      # Detail view
├── Import.cshtml       # Import page
├── BatchEdit.cshtml    # Batch edit form
└── BatchDelete.cshtml  # Batch delete confirmation
```

---

## 1. Index.cshtml (List Page)

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}ListVM

<wt:searchpanel vm="@Model" reset-btn="true">
    <wt:row items-per-row="ItemsPerRowEnum.Four">
        <wt:textbox field="Searcher.Name" />
        <wt:combobox field="Searcher.Status" items="Searcher.AllStatuses" />
        <wt:combobox field="Searcher.CategoryId" items="Searcher.AllCategories" />
        <wt:datetime field="Searcher.StartDate" />
    </wt:row>
</wt:searchpanel>

<wt:grid vm="@Model" url="/{Area}/{EntityName}/Search" />
```

---

## 2. Create.cshtml / Edit.cshtml (Forms)

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}VM

<wt:form vm="@Model">
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:textbox field="Entity.Name" />
        <wt:textbox field="Entity.Code" />
    </wt:row>
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:combobox field="Entity.CategoryId" items="AllCategories" />
        <wt:combobox field="Entity.Status" items="AllStatuses" />
    </wt:row>
    <wt:row items-per-row="ItemsPerRowEnum.One">
        <wt:textarea field="Entity.Description" rows="3" />
    </wt:row>
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:upload field="Entity.ImageId" />
        <wt:datetime field="Entity.DueDate" />
    </wt:row>
    <wt:row align="AlignEnum.Right">
        <wt:submitbutton />
        <wt:closebutton />
    </wt:row>
</wt:form>
```

---

## 3. Delete.cshtml

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}VM

<wt:form vm="@Model">
    <p>Are you sure you want to delete this record?</p>
    <wt:display field="Entity.Name" />
    <wt:row align="AlignEnum.Right">
        <wt:submitbutton text="Delete" />
        <wt:closebutton />
    </wt:row>
</wt:form>
```

---

## 4. Details.cshtml

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}VM

<wt:form vm="@Model" form-mode="FormModeEnum.Details">
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:display field="Entity.Name" />
        <wt:display field="Entity.Code" />
    </wt:row>
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:display field="Entity.CategoryId" />
        <wt:display field="Entity.Status" />
    </wt:row>
    <wt:row align="AlignEnum.Right">
        <wt:closebutton />
    </wt:row>
</wt:form>
```

---

## 5. Import.cshtml

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}ImportVM

<wt:form vm="@Model" upload-file="true">
    <wt:row items-per-row="ItemsPerRowEnum.One">
        <wt:upload field="UploadFileId" />
    </wt:row>
    <wt:row align="AlignEnum.Right">
        <wt:linkbutton text="Download Template" click="downloadTemplate()" />
        <wt:submitbutton text="Import" />
        <wt:closebutton />
    </wt:row>
</wt:form>

@section Scripts {
<script>
    function downloadTemplate() {
        window.location.href = '/@Model.UploadTemplateUrl';
    }
</script>
}
```

---

## 6. BatchEdit.cshtml

```html
@model Zlink.ViewModel.{Module}.{EntityName}VMs.{EntityName}BatchVM

<wt:form vm="@Model">
    <wt:hidden field="Ids" />
    <wt:row items-per-row="ItemsPerRowEnum.Two">
        <wt:combobox field="LinkedVM.Status" items="LinkedVM.AllStatuses" />
        <wt:combobox field="LinkedVM.CategoryId" items="LinkedVM.AllCategories" />
    </wt:row>
    <wt:row align="AlignEnum.Right">
        <wt:submitbutton />
        <wt:closebutton />
    </wt:row>
</wt:form>
```

---

## Common Tag Helpers

### Input Controls
| Tag | Usage |
|-----|-------|
| `<wt:textbox>` | Text input |
| `<wt:textarea>` | Multi-line text |
| `<wt:combobox>` | Dropdown select |
| `<wt:checkbox>` | Checkbox |
| `<wt:datetime>` | Date/time picker |
| `<wt:upload>` | File upload |
| `<wt:richtext>` | Rich text editor |
| `<wt:display>` | Read-only display |
| `<wt:hidden>` | Hidden field |

### Layout Controls
| Tag | Usage |
|-----|-------|
| `<wt:form>` | Form container |
| `<wt:row>` | Row layout |
| `<wt:col>` | Column layout |
| `<wt:card>` | Card container |
| `<wt:tab>` | Tab container |

### Buttons
| Tag | Usage |
|-----|-------|
| `<wt:submitbutton>` | Form submit |
| `<wt:closebutton>` | Close dialog |
| `<wt:linkbutton>` | Custom button |

### Data Display
| Tag | Usage |
|-----|-------|
| `<wt:grid>` | Data grid |
| `<wt:searchpanel>` | Search form |

---

## Tag Helper 详解 (Tag Helper Details)

### `wt:combobox` - 下拉框

`<wt:combobox>` 是用于生成下拉选择框的核心标签。

**核心规则：如果模型中的字段是枚举(Enum)类型，则在视图中必须使用 `<wt:combobox>` 来渲染。**

**工作原理：**
当 `field` 属性绑定到一个枚举类型的字段时，框架会自动：
1.  查找该枚举的所有成员。
2.  使用每个枚举成员上标记的 `[Display(Name = "...")]` 属性作为下拉框选项的显示文本。
3.  将枚举的整数值作为选项的 `value`。

这使得从后端模型到前端UI的绑定完全自动化，无需手动构建下拉框。

#### 完整示例：使用枚举的下拉框

**1. Model (实体或枚举定义)**
```csharp
// 在 Model 文件中定义枚举
public enum OrderStatus
{
    [Display(Name = "待处理")]
    Pending,
    [Display(Name = "已发货")]
    Shipped,
    [Display(Name = "已完成")]
    Completed
}

// 在实体中使用该枚举
public class Order : BasePoco
{
    [Display(Name = "订单状态")]
    public OrderStatus Status { get; set; }
    // ... 其他字段
}
```

**2. ViewModel (准备数据源)**
在 `Searcher` 或 `VM` 的 `InitVM` 方法中，使用 `EnumHelper` 为 `items` 准备数据源。
```csharp
// In OrderSearcher.cs or OrderVM.cs
public class OrderSearcher : BaseSearcher
{
    [Display(Name = "订单状态")]
    public OrderStatus? Status { get; set; } // Searcher中用可空类型

    // 用于绑定到 wt:combobox 的 items 属性
    public List<ComboSelectListItem> AllStatuses { get; set; }

    protected override void InitVM()
    {
        // 自动从枚举生成下拉列表项
        AllStatuses = EnumHelper.GetEnumComboSelects<OrderStatus>();
    }
}
```

**3. View (使用标签)**
在 `Index.cshtml` (搜索面板) 或 `Create.cshtml` (表单) 中使用 `wt:combobox`。
```html
@model Zlink.ViewModel.OrderVMs.OrderListVM

<wt:searchpanel vm="@Model">
    <wt:row items-per-row="ItemsPerRowEnum.Four">
        ...
        <!-- 将 Searcher.Status 字段绑定到下拉框 -->
        <!-- 将 Searcher.AllStatuses 绑定到数据源 -->
        <wt:combobox field="Searcher.Status" items="Searcher.AllStatuses" />
    </wt:row>
</wt:searchpanel>
```

通过这三步，即可实现一个功能完整的枚举下拉框，其数据完全由后端模型驱动。

---

## Common Attributes

### Row Layout
```html
<wt:row items-per-row="ItemsPerRowEnum.One">    <!-- 1 column -->
<wt:row items-per-row="ItemsPerRowEnum.Two">    <!-- 2 columns -->
<wt:row items-per-row="ItemsPerRowEnum.Three">  <!-- 3 columns -->
<wt:row items-per-row="ItemsPerRowEnum.Four">   <!-- 4 columns -->
<wt:row align="AlignEnum.Right">                <!-- Right align -->
```

### Field Required
```html
<wt:textbox field="Entity.Name" required="true" />
```

### Placeholder
```html
<wt:textbox field="Entity.Name" placeholder="Enter name..." />
```

### Disabled/Readonly
```html
<wt:textbox field="Entity.Name" disabled="true" />
<wt:textbox field="Entity.Code" readonly="true" />
```

### Upload Options
```html
<wt:upload field="Entity.ImageId"
           limit="1"
           file-types="image/*"
           max-size="5242880" />
```
