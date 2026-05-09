// pages/index/index.js
const app = getApp();
const api = require('../../utils/api.js');

Page({
  data: {
    keyword: '',
    onlyFavorites: false,
    activities: [],
    page: 1,
    limit: 10,
    loading: false,
    hasMore: true
  },

  onLoad() {
    // 检查登录状态
    if (!app.globalData.isLogin) {
      wx.reLaunch({
        url: '/pages/login/login'
      });
      return;
    }

    this.loadActivities();
  },

  onShow() {
    // 页面显示时刷新列表
    this.refreshList();
  },

  // 下拉刷新
  onPullDownRefresh() {
    this.refreshList().then(() => {
      wx.stopPullDownRefresh();
    });
  },

  // 上拉加载更多
  onReachBottom() {
    if (this.data.hasMore && !this.data.loading) {
      this.loadMore();
    }
  },

  // 刷新列表
  refreshList() {
    this.setData({
      page: 1,
      activities: [],
      hasMore: true
    });
    return this.loadActivities();
  },

  // 加载活动列表
  loadActivities() {
    if (this.data.loading) return;

    this.setData({ loading: true });

    const params = {
      page: this.data.page,
      limit: this.data.limit,
      keyword: this.data.keyword,
      onlyFavorites: this.data.onlyFavorites
    };

    api.ActivityAPI.getList(params)
      .then(res => {
        const activities = res.items || [];
        const currentActivities = this.data.page === 1 ? activities : this.data.activities.concat(activities);

        this.setData({
          activities: currentActivities,
          hasMore: activities.length >= this.data.limit,
          loading: false
        });
      })
      .catch(err => {
        console.error('加载失败:', err);
        this.setData({ loading: false });
      });
  },

  // 加载更多
  loadMore() {
    this.setData({
      page: this.data.page + 1
    });
    this.loadActivities();
  },

  // 搜索输入
  onSearchInput(e) {
    this.setData({
      keyword: e.detail.value
    });
  },

  // 搜索
  onSearch() {
    this.refreshList();
  },

  // 切换Tab
  switchTab(e) {
    const favorites = e.currentTarget.dataset.favorites;

    if (this.data.onlyFavorites === favorites) return;

    this.setData({
      onlyFavorites: favorites
    });

    this.refreshList();
  },

  // 收藏/取消收藏
  onToggleFavorite(e) {
    const id = e.currentTarget.dataset.id;

    api.ActivityAPI.toggleFavorite(id)
      .then(res => {
        // 更新列表中的收藏状态
        const activities = this.data.activities.map(item => {
          if (item.id === id) {
            return {
              ...item,
              isFavorited: res.isFavorited
            };
          }
          return item;
        });

        this.setData({ activities });

        wx.showToast({
          title: res.isFavorited ? '收藏成功' : '取消收藏',
          icon: 'success',
          duration: 1500
        });
      })
      .catch(err => {
        console.error('操作失败:', err);
      });
  },

  // 跳转详情
  goDetail(e) {
    const id = e.currentTarget.dataset.id;
    wx.navigateTo({
      url: `/pages/detail/detail?id=${id}`
    });
  }
});
