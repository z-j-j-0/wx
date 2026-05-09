// utils/api.js
const app = getApp();

/**
 * 封装wx.request
 * @param {string} url 接口地址
 * @param {string} method 请求方法
 * @param {object} data 请求数据
 * @param {boolean} needLogin 是否需要登录
 */
function request(url, method = 'POST', data = {}, needLogin = true) {
  return new Promise((resolve, reject) => {
    // 显示加载中
    wx.showLoading({
      title: '加载中...',
      mask: true
    });

    // 构建请求头
    const header = {
      'Content-Type': 'application/json'
    };

    // 添加token
    if (needLogin && app.globalData.token) {
      header['Authorization'] = `Bearer ${app.globalData.token}`;
    }

    wx.request({
      url: `${app.globalData.baseUrl}${url}`,
      method: method,
      data: data,
      header: header,
      success: (res) => {
        wx.hideLoading();

        if (res.statusCode === 200) {
          if (res.data.code === 0 || res.data.Code === 0) {
            resolve(res.data.Data || res.data);
          } else {
            wx.showToast({
              title: res.data.Msg || res.data.msg || '请求失败',
              icon: 'none',
              duration: 2000
            });
            reject(res.data);
          }
        } else if (res.statusCode === 401) {
          // token过期，跳转登录
          wx.showToast({
            title: '登录已过期，请重新登录',
            icon: 'none'
          });
          app.clearLoginInfo();
          setTimeout(() => {
            wx.reLaunch({
              url: '/pages/login/login'
            });
          }, 1500);
          reject({ code: 401, message: '未授权' });
        } else {
          wx.showToast({
            title: '网络错误',
            icon: 'none'
          });
          reject({ code: res.statusCode, message: '网络错误' });
        }
      },
      fail: (err) => {
        wx.hideLoading();
        wx.showToast({
          title: '网络连接失败',
          icon: 'none'
        });
        reject(err);
      }
    });
  });
}

/**
 * 用户登录相关API
 */
const LoginAPI = {
  // 小程序授权登录
  wxMiniAppLogin: (code, userInfo) => {
    return request('/api/user/WxMiniAppLogin', 'POST', {
      code: code,
      userInfo: userInfo
    }, false);
  },

  // 绑定手机号
  bindPhone: (tempToken, phone, nickName) => {
    return request('/api/user/BindPhone', 'POST', {
      tempToken: tempToken,
      phone: phone,
      nickName: nickName
    }, false);
  }
};

/**
 * 活动相关API
 */
const ActivityAPI = {
  // 获取活动列表
  getList: (params) => {
    return request('/api/activity/Activity/List', 'POST', params);
  },

  // 获取活动详情
  getDetail: (id) => {
    return request('/api/activity/Activity/Detail', 'POST', { id });
  },

  // 抢单
  grab: (activityId) => {
    return request('/api/activity/Activity/Grab', 'POST', { activityId });
  },

  // 收藏/取消收藏
  toggleFavorite: (activityId) => {
    return request('/api/activity/Activity/ToggleFavorite', 'POST', { activityId });
  },

  // 获取我的收藏
  getMyFavorites: (params) => {
    return request('/api/activity/Activity/MyFavorites', 'POST', params);
  },

  // 获取我的抢单记录
  getMyGrabs: (params) => {
    return request('/api/activity/Activity/MyGrabs', 'POST', params);
  }
};

module.exports = {
  request,
  LoginAPI,
  ActivityAPI
};
