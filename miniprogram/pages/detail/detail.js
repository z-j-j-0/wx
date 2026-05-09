// pages/detail/detail.js
const app = getApp();
const api = require('../../utils/api.js');

Page({
  data: {
    id: '',
    detail: {},
    showContact: false
  },

  onLoad(options) {
    if (!app.globalData.isLogin) {
      wx.reLaunch({
        url: '/pages/login/login'
      });
      return;
    }

    if (options.id) {
      this.setData({ id: options.id });
      this.loadDetail();
    } else {
      wx.showToast({
        title: '参数错误',
        icon: 'none'
      });
      setTimeout(() => {
        wx.navigateBack();
      }, 1500);
    }
  },

  // 加载活动详情
  loadDetail() {
    wx.showLoading({
      title: '加载中...'
    });

    api.ActivityAPI.getDetail(this.data.id)
      .then(res => {
        wx.hideLoading();

        // 处理时间显示
        if (res.startTime) {
          res.startTime = this.formatTime(res.startTime);
        }
        if (res.endTime) {
          res.endTime = this.formatTime(res.endTime);
        }

        this.setData({
          detail: res,
          showContact: res.isGrabbed // 抢单成功后显示客服二维码
        });
      })
      .catch(err => {
        wx.hideLoading();
        console.error('加载失败:', err);
      });
  },

  // 格式化时间
  formatTime(timeStr) {
    if (!timeStr) return '';

    const date = new Date(timeStr);
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hour = String(date.getHours()).padStart(2, '0');
    const minute = String(date.getMinutes()).padStart(2, '0');

    return `${year}-${month}-${day} ${hour}:${minute}`;
  },

  // 抢单
  onGrab() {
    if (this.data.detail.isGrabbed) {
      return;
    }

    wx.showModal({
      title: '确认抢单',
      content: '确定要抢单此活动吗？',
      success: (res) => {
        if (res.confirm) {
          this.doGrab();
        }
      }
    });
  },

  // 执行抢单
  doGrab() {
    wx.showLoading({
      title: '抢单中...'
    });

    api.ActivityAPI.grab(this.data.id)
      .then(res => {
        wx.hideLoading();

        wx.showToast({
          title: '抢单成功！',
          icon: 'success'
        });

        // 刷新详情
        setTimeout(() => {
          this.loadDetail();
        }, 1500);
      })
      .catch(err => {
        wx.hideLoading();
        console.error('抢单失败:', err);
      });
  },

  // 收藏/取消收藏
  onToggleFavorite() {
    api.ActivityAPI.toggleFavorite(this.data.id)
      .then(res => {
        const detail = { ...this.data.detail };
        detail.isFavorited = res.isFavorited;

        this.setData({ detail });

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

  // 下载文件
  onDownloadFile(e) {
    const url = e.currentTarget.dataset.url;

    wx.showLoading({
      title: '下载中...'
    });

    wx.downloadFile({
      url: app.globalData.baseUrl + url,
      success: (res) => {
        wx.hideLoading();

        if (res.statusCode === 200) {
          wx.openDocument({
            filePath: res.tempFilePath
          });
        }
      },
      fail: (err) => {
        wx.hideLoading();
        wx.showToast({
          title: '下载失败',
          icon: 'none'
        });
        console.error('下载失败:', err);
      }
    });
  },

  // 转发分享
  onShareAppMessage() {
    const { detail } = this.data;

    return {
      title: detail.activityName || '活动分享',
      path: `/pages/detail/detail?id=${this.data.id}`,
      imageUrl: ''
    };
  }
});
