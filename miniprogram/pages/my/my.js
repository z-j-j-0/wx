// pages/my/my.js
const app = getApp();
const Auth = require('../../utils/auth.js');

Page({
  data: {
    isLogin: false,
    userInfo: {},
    stats: {
      grabCount: 0,
      favoriteCount: 0
    }
  },

  onLoad() {
    this.checkLogin();
  },

  onShow() {
    // 页面显示时刷新数据
    if (app.globalData.isLogin) {
      this.setData({
        isLogin: true,
        userInfo: app.globalData.userInfo || {}
      });
      this.loadStats();
    }
  },

  // 检查登录状态
  checkLogin() {
    if (!Auth.checkLogin()) {
      this.setData({ isLogin: false });
      wx.reLaunch({
        url: '/pages/login/login'
      });
    } else {
      this.setData({
        isLogin: true,
        userInfo: app.globalData.userInfo || {}
      });
      this.loadStats();
    }
  },

  // 加载统计数据
  loadStats() {
    // 获取抢单数量
    this.getMyGrabsCount();

    // 获取收藏数量
    this.getMyFavoritesCount();
  },

  // 获取抢单数量
  getMyGrabsCount() {
    const api = require('../../utils/api.js');

    api.ActivityAPI.getMyGrabs({ page: 1, limit: 1 })
      .then(res => {
        this.setData({
          'stats.grabCount': res.count || 0
        });
      })
      .catch(err => {
        console.error('获取抢单数量失败:', err);
      });
  },

  // 获取收藏数量
  getMyFavoritesCount() {
    const api = require('../../utils/api.js');

    api.ActivityAPI.getMyFavorites({ page: 1, limit: 1 })
      .then(res => {
        this.setData({
          'stats.favoriteCount': res.count || 0
        });
      })
      .catch(err => {
        console.error('获取收藏数量失败:', err);
      });
  },

  // 跳转我的抢单
  goMyGrabs() {
    wx.navigateTo({
      url: '/pages/my-grabs/my-grabs'
    });
  },

  // 跳转我的收藏
  goMyFavorites() {
    wx.navigateTo({
      url: '/pages/my-favorites/my-favorites'
    });
  },

  // 分享
  onShare() {
    wx.showModal({
      title: '分享',
      content: '点击右上角按钮分享给好友',
      showCancel: false
    });
  },

  // 关于我们
  onAbout() {
    wx.showModal({
      title: '关于我们',
      content: '活动抢单平台 v1.0.0\n\n专业的活动抢单服务平台',
      showCancel: false
    });
  },

  // 退出登录
  onLogout() {
    wx.showModal({
      title: '退出登录',
      content: '确定要退出登录吗？',
      success: (res) => {
        if (res.confirm) {
          Auth.logout();
        }
      }
    });
  }
});
