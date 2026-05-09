// utils/auth.js
const app = getApp();
const api = require('./api.js');

/**
 * 认证工具类
 */
const Auth = {
  /**
   * 检查登录状态
   */
  checkLogin() {
    return app.globalData.isLogin;
  },

  /**
   * 获取用户信息
   */
  getUserInfo() {
    return app.globalData.userInfo;
  },

  /**
   * 获取token
   */
  getToken() {
    return app.globalData.token;
  },

  /**
   * 微信授权登录
   */
  wxLogin() {
    return new Promise((resolve, reject) => {
      wx.login({
        success: (res) => {
          if (res.code) {
            // 调用后端登录接口
            api.LoginAPI.wxMiniAppLogin(res.code, {})
              .then(data => {
                // 判断是否需要绑定手机号
                if (data.needBindPhone) {
                  // 需要绑定手机号
                  resolve({ needBindPhone: true, tempToken: data.tempToken });
                } else {
                  // 登录成功
                  app.setLoginInfo(data.token.token, data.token.teacherInfo);
                  wx.showToast({
                    title: '登录成功',
                    icon: 'success'
                  });
                  resolve({ success: true });
                }
              })
              .catch(err => {
                reject(err);
              });
          } else {
            wx.showToast({
              title: '获取登录信息失败',
              icon: 'none'
            });
            reject({ message: '获取code失败' });
          }
        },
        fail: (err) => {
          wx.showToast({
            title: '微信授权失败',
            icon: 'none'
          });
          reject(err);
        }
      });
    });
  },

  /**
   * 绑定手机号
   */
  bindPhone(tempToken, phone, nickName = '') {
    return api.LoginAPI.bindPhone(tempToken, phone, nickName);
  },

  /**
   * 退出登录
   */
  logout() {
    app.clearLoginInfo();
    wx.showToast({
      title: '已退出登录',
      icon: 'success'
    });
    setTimeout(() => {
      wx.reLaunch({
        url: '/pages/login/login'
      });
    }, 1500);
  }
};

module.exports = Auth;
