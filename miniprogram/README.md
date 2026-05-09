# 小程序活动抢单 - 使用说明

## 📁 项目结构

```
miniprogram/
├── app.js              # 小程序入口文件
├── app.json            # 小程序配置文件
├── app.wxss            # 全局样式
├── sitemap.json        # 站点地图
│
├── pages/              # 页面目录
│   ├── login/          # 登录页
│   │   ├── login.wxml
│   │   ├── login.wxss
│   │   ├── login.js
│   │   └── login.json
│   │
│   ├── index/          # 首页（活动列表）
│   │   ├── index.wxml
│   │   ├── index.wxss
│   │   ├── index.js
│   │   └── index.json
│   │
│   ├── detail/         # 活动详情页
│   │   ├── detail.wxml
│   │   ├── detail.wxss
│   │   ├── detail.js
│   │   └── detail.json
│   │
│   └── my/             # 个人中心
│       ├── my.wxml
│       ├── my.wxss
│       ├── my.js
│       └── my.json
│
└── utils/              # 工具类
    ├── api.js          # API封装
    └── auth.js         # 认证工具
```

## ⚙️ 配置说明

### 1. 修改后端地址

在 `app.js` 中修改后端API地址：

```javascript
globalData: {
  baseUrl: 'http://your-domain.com', // 修改为你的后端地址
  // ...
}
```

### 2. 配置AppID

在微信开发者工具中设置小程序AppID，或在 `project.config.json` 中配置。

### 3. 图片资源

需要添加以下图片资源（放在 `images/` 目录）：

```
images/
├── logo.png                  # Logo图片
├── activity.png              # 活动图标（未选中）
├── activity-active.png       # 活动图标（选中）
├── my.png                    # 我的图标（未选中）
└── my-active.png             # 我的图标（选中）
```

## 🔄 登录流程

1. **微信授权**：用户点击"微信授权登录"按钮
2. **获取code**：调用 `wx.login()` 获取登录凭证
3. **后端验证**：调用 `/api/user/WxMiniAppLogin` 接口
4. **判断状态**：
   - 已绑定微信 → 直接登录成功
   - 未绑定微信 → 显示手机号输入页面
5. **绑定手机号**：用户输入手机号（和昵称），调用 `/api/user/BindPhone`
6. **注册成功**：自动登录并跳转首页

## 📄 页面说明

### 登录页 (pages/login/login)

- 微信授权登录
- 手机号绑定注册
- 用户协议确认

### 首页 (pages/index/index)

- 活动列表展示
- 搜索功能
- Tab切换（全部/我的收藏）
- 下拉刷新/上拉加载
- 收藏/取消收藏

### 活动详情页 (pages/detail/detail)

- 活动详情查看
- 立即抢单
- 收藏功能
- 客服二维码（抢单成功后显示）
- 转发分享

### 个人中心 (pages/my/my)

- 用户信息展示
- 统计数据（抢单数/收藏数）
- 菜单导航
- 退出登录

## 🔌 API接口

所有接口已在 `utils/api.js` 中封装，使用方法：

```javascript
const api = require('../../utils/api.js');

// 活动列表
api.ActivityAPI.getList({ page: 1, limit: 10 })
  .then(data => {
    console.log(data);
  })
  .catch(err => {
    console.error(err);
  });
```

## 🎨 样式说明

- 全局样式定义在 `app.wxss`
- 使用 rpx 单位适配不同屏幕
- 主色调：`#4A90E2`（蓝色）
- 渐变色：`linear-gradient(135deg, #667eea 0%, #764ba2 100%)`

## 📝 注意事项

1. **登录检查**：所有页面都会检查登录状态，未登录自动跳转登录页

2. **Token处理**：Token自动存储在本地，请求时自动添加到请求头

3. **错误处理**：统一的错误提示和401自动跳转登录

4. **图片上传**：客服二维码需要在后台管理中上传

5. **分享功能**：使用微信小程序的分享功能，需要配置合法域名

## 🚀 开发步骤

1. 使用微信开发者工具导入项目

2. 修改 `app.js` 中的 `baseUrl` 为实际后端地址

3. 配置小程序AppID

4. 准备图片资源

5. 真机调试测试

6. 提交审核发布

## 🐛 常见问题

### 1. 登录失败
- 检查后端地址是否正确
- 检查网络请求域名是否已配置
- 查看控制台错误信息

### 2. 数据加载失败
- 检查Token是否有效
- 检查后端接口是否正常

### 3. 图片不显示
- 检查图片路径是否正确
- 检查图片是否已上传

## 📱 兼容性

- 微信小程序基础库 2.0.0 及以上
- 支持 iOS 和 Android

---

如有问题，请查看代码注释或联系开发人员。
