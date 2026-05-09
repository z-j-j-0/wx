// pages/login/login.js
const Auth = require('../../utils/auth.js');

Page({
  data: {
    loading: false,
    agreed: false,
    showBindPhone: false,
    tempToken: '',
    phone: '',
    nickName: ''
  },

  onLoad() {
    // 检查是否已登录
    if (Auth.checkLogin()) {
      wx.switchTab({
        url: '/pages/index/index'
      });
    }
  },

  // 获取用户信息授权
  onGetUserInfo(e) {
    if (!this.data.agreed) {
      wx.showToast({
        title: '请先同意用户协议',
        icon: 'none'
      });
      return;
    }

    if (e.detail.userInfo) {
      // 用户同意授权
      this.setData({ loading: true });

      // 调用微信登录
      Auth.wxLogin()
        .then(res => {
          this.setData({ loading: false });

          if (res.needBindPhone) {
            // 需要绑定手机号
            this.setData({
              showBindPhone: true,
              tempToken: res.tempToken
            });
          } else if (res.success) {
            // 登录成功，跳转首页
            setTimeout(() => {
              wx.switchTab({
                url: '/pages/index/index'
              });
            }, 1500);
          }
        })
        .catch(err => {
          this.setData({ loading: false });
          console.error('登录失败:', err);
        });
    } else {
      // 用户拒绝授权
      wx.showToast({
        title: '需要授权才能登录',
        icon: 'none'
      });
    }
  },

  // 监听协议同意状态
  onAgreementChange(e) {
    this.setData({
      agreed: e.detail.value.length > 0
    });
  },

  // 输入手机号
  onPhoneInput(e) {
    this.setData({
      phone: e.detail.value
    });
  },

  // 输入昵称
  onNickNameInput(e) {
    this.setData({
      nickName: e.detail.value
    });
  },

  // 绑定手机号
  onBindPhone() {
    const { phone, nickName, tempToken } = this.data;

    // 验证手机号
    if (!phone) {
      wx.showToast({
        title: '请输入手机号',
        icon: 'none'
      });
      return;
    }

    if (!/^1[3-9]\d{9}$/.test(phone)) {
      wx.showToast({
        title: '手机号格式不正确',
        icon: 'none'
      });
      return;
    }

    this.setData({ loading: true });

    // 调用绑定接口
    Auth.bindPhone(tempToken, phone, nickName)
      .then(() => {
        this.setData({ loading: false });

        wx.showToast({
          title: '注册成功',
          icon: 'success'
        });

        // 重新登录获取token
        setTimeout(() => {
          Auth.wxLogin()
            .then(res => {
              if (res.success) {
                wx.switchTab({
                  url: '/pages/index/index'
                });
              }
            });
        }, 1500);
      })
      .catch(err => {
        this.setData({ loading: false });
        console.error('绑定失败:', err);
      });
  }
});
