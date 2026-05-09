export default defineAppConfig({
  pages: [
    'pages/index/index',
    'pages/login/index',
    'pages/login/error',
    // 机会
    'pages/chance/index',
    'pages/chance/add',
    'pages/chance/plan',
    'pages/chance/advance',
    'pages/chance/detail',
    'pages/chance/record',
    // 客户
    'pages/customer/index',
    'pages/customer/detail',
    'pages/customer/add',
    'pages/customer/visit',
    'pages/customer/unit',// 单位
    // 拜访
    'pages/visit/index',
    'pages/visit/detail',
    'pages/visit/list',
    'pages/visit/add',
    'pages/visit/visitDetail',
    // 活动
    'pages/activity/index',
    'pages/activity/detail',
    'pages/activity/my',
  ],
  window: {
    backgroundTextStyle: 'light',
    navigationBarBackgroundColor: '#fff',
    navigationBarTitleText: 'WeChat',
    navigationBarTextStyle: 'black'
  }
})
