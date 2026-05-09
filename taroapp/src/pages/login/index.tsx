import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
import { View, Text, Input } from '@tarojs/components'
import { wechatAppLoginUrl, loginUrl, wxMiniAppLoginUrl, bindPhoneUrl } from "../../utils/apis";
import { request, getToken, updateToken, getWxtokenSync } from "../../utils/request";
import {
  ConfigProvider,
} from "@nutui/nutui-react-taro"
import './index.scss'

interface PropsType {
  showLoading: boolean
}
interface StateType {
  showLoading: boolean,
  formData: any,
  loginStep: 'login' | 'bindPhone' | 'manualLogin',
  tempToken: string,
  wxCode: string,
}
export default class Login extends Component<PropsType, StateType> {
  constructor(props) {
    super(props);
    this.state = {
      showLoading: false,
      formData: {
        UserName: '',
        Password: '',
        Phone: '',
      },
      loginStep: 'login',
      tempToken: '',
      wxCode: '',
    };
  }

  componentDidMount(): void {
    // 判断是否是小程序环境
    if (process.env.TARO_ENV === 'weapp') {
      // 个人认证小程序无法使用微信登录，直接显示账号密码登录
      this.setState({ loginStep: 'manualLogin' })
    } else {
      let code = this.getQueryString("code");
      let wxtoken = Taro.getStorageSync('wxtoken');
      if (!code) {
        console.log('Index-!code')
        // 去向后台确认跳转页面链接
        this.wxLogin()
      } else {
        if (!wxtoken) {
          console.log('!wxtoken')
          // 获取wxtoken
          getWxtokenSync(loginUrl)
        } else {
          setTimeout(() => {
            Taro.reLaunch({
              url: 'pages/index/index',
            })
          }, 1000);
        }
      }
    }
  }

  // 小程序微信登录
  wxMiniAppLogin = async () => {
    try {
      // 获取微信登录code
      const loginRes = await Taro.login()
      const wxCode = loginRes.code

      if (!wxCode) {
        Taro.showToast({ title: "获取微信code失败", icon: "none" });
        return
      }

      this.setState({ wxCode })

      // 调用后端接口
      const res = await request(wxMiniAppLoginUrl, {
        Code: wxCode
      }, 'POST', false)

      if (res.Code === 0) {
        // 登录成功
        Taro.setStorageSync('token', res.Data.token)
        Taro.setStorageSync('UserName', res.Data.userName)
        Taro.reLaunch({ url: '/pages/index/index' })
      } else if (res.Code === 10001) {
        // 需要绑定手机号
        this.setState({
          loginStep: 'bindPhone',
          tempToken: res.Data.tempToken
        })
      } else {
        Taro.showToast({ title: res.Msg || "登录失败", icon: "none" });
      }
    } catch (err) {
      console.error('微信登录失败', err)
      Taro.showToast({ title: "登录失败", icon: "none" });
    }
  }

  // 绑定手机号
  bindPhone = async () => {
    const { formData, tempToken, wxCode } = this.state

    if (!formData.Phone) {
      Taro.showToast({ title: "请输入手机号", icon: "none" });
      return
    }

    if (!/^1[3-9]\d{9}$/.test(formData.Phone)) {
      Taro.showToast({ title: "请输入正确的手机号", icon: "none" });
      return
    }

    this.setState({ showLoading: true })

    try {
      const res = await request(bindPhoneUrl, {
        TempToken: tempToken,
        Phone: formData.Phone
      }, 'POST', false)

      if (res.Code === 0) {
        Taro.setStorageSync('token', res.Data.token)
        Taro.setStorageSync('UserName', res.Data.userName)
        Taro.showToast({ icon: "success", title: "绑定成功" });
        setTimeout(() => {
          Taro.reLaunch({ url: '/pages/index/index' })
        }, 1000)
      } else {
        Taro.showToast({ title: res.Msg || "绑定失败", icon: "none" });
      }
    } catch (err) {
      console.error('绑定失败', err)
      Taro.showToast({ title: "绑定失败", icon: "none" });
    } finally {
      this.setState({ showLoading: false })
    }
  }

  changeFun = (value, key) => {
    let form = this.state.formData
    form[key] = value
    this.setState({
      formData: form
    })
  }

  formSubmit = () => {
    let formData = this.state.formData
    if (formData.UserName == "" || formData.Password == "") {
      Taro.showToast({ title: "请输入帐号和密码", icon: "none" });
      return;
    }
    this.setState({ showLoading: true });
    request(loginUrl, formData, 'POST', true).then((rsp) => {
      if (rsp.Code == 0) {
        console.log('login1', rsp)
        this.setState({ showLoading: false });
        Taro.showToast({ icon: "success", title: "成功" });
        Taro.setStorageSync('UserName', formData.UserName)
        Taro.setStorageSync('token', rsp.Data.token)
        Taro.setStorageSync('subscribe', rsp.Data?.teacherInfo?.subscribe)
        Taro.reLaunch({
          url: '/pages/index/index',
        })
      } else {
        console.log('login2', rsp)
        Taro.showToast({ title: rsp.Msg });
      }
    })
  }

  //获取Code
  getQueryString = (name) => {
    var reg: any = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
    var r = window.location.search.substr(1).match(reg);
    var context = "";
    if (r != null) context = r[2];
    reg = null;
    r = null;
    return context == null || context == "" || context == "undefined"
      ? ""
      : context;
  }

  // 向后台确认跳转页面链接
  wxLogin = () => {
    const token = getToken()
    const header = {
      'platform': process.env.TARO_ENV,
      'fromuser': Taro.getStorageSync('fromuser')
    }
    if (token) {
      header['authorization'] = token
    }
    Taro.request({
      url: wechatAppLoginUrl,
      data: {
        "ReturnUrl": "https://xmglxt.a.2009xc.com",
        "EventKey": "STATE"
      },
      method: 'POST',
      header: header,
    }).then(res => {
      // 清数据
      updateToken({});
      Taro.removeStorageSync('UserName')
      Taro.removeStorageSync('token')
      Taro.removeStorageSync('wxtoken')
      window.location.href = res.data.Data
    })
  }

  render() {
    const { loginStep, formData, showLoading } = this.state

    // 小程序绑定手机号页面
    if (process.env.TARO_ENV === 'weapp' && loginStep === 'bindPhone') {
      return (
        <ConfigProvider>
          <View className="login-page">
            <View className="login-content">
              <View className="login-header">
                <Text className="logo-icon">📱</Text>
                <Text className="login-title">绑定手机号</Text>
                <Text className="login-subtitle">请输入您的手机号完成绑定</Text>
              </View>

              <View className="login-form">
                <View className="input-group">
                  <Text className="input-icon">📞</Text>
                  <Input
                    name='Phone'
                    placeholder='请输入手机号'
                    type='number'
                    className='login-input'
                    value={formData.Phone}
                    onInput={e => this.changeFun(e.detail.value, 'Phone')}
                  />
                </View>

                <View className={`login-btn ${showLoading ? 'loading' : ''}`} onClick={this.bindPhone}>
                  <Text className="btn-text">{showLoading ? '绑定中...' : '立即绑定'}</Text>
                  <Text className="btn-icon">✨</Text>
                </View>
              </View>

              <View className="login-footer">
                <Text className="footer-text">安全 · 可靠 · 便捷</Text>
              </View>
            </View>
          </View>
        </ConfigProvider >
      )
    }

    // 小程序/个人版小程序 - 账号密码登录页面
    if (process.env.TARO_ENV === 'weapp' || loginStep === 'manualLogin') {
      return (
        <ConfigProvider>
          <View className="login-page">
            <View className="login-content">
              <View className="login-header">
                <Text className="logo-icon">🎉</Text>
                <Text className="login-title">项目管理系统</Text>
                <Text className="login-subtitle">欢迎回来，开始精彩的一天</Text>
              </View>

              <View className="login-form">
                <View className="input-group">
                  <Text className="input-icon">👤</Text>
                  <Input
                    name='UserName'
                    placeholder='请输入账号'
                    className='login-input'
                    value={formData.UserName}
                    onInput={e => this.changeFun(e.detail.value, 'UserName')}
                  />
                </View>

                <View className="input-group">
                  <Text className="input-icon">🔒</Text>
                  <Input
                    name='Password'
                    placeholder='请输入密码'
                    password
                    className='login-input'
                    value={formData.Password}
                    onInput={e => this.changeFun(e.detail.value, 'Password')}
                  />
                </View>

                <View className={`login-btn ${showLoading ? 'loading' : ''}`} onClick={this.formSubmit}>
                  <Text className="btn-text">{showLoading ? '登录中...' : '立即登录'}</Text>
                  <Text className="btn-icon">🚀</Text>
                </View>
              </View>

              <View className="login-footer">
                <Text className="footer-text">安全 · 可靠 · 便捷</Text>
              </View>
            </View>
          </View>
        </ConfigProvider >
      )
    }

    // H5登录页面
    return (
      <ConfigProvider>
        <View className="login-page">
          <View className="login-content">
            <View className="login-header">
              <Text className="logo-icon">🎉</Text>
              <Text className="login-title">项目管理系统</Text>
              <Text className="login-subtitle">欢迎回来，开始精彩的一天</Text>
            </View>

            <View className="login-form">
              <View className="input-group">
                <Text className="input-icon">👤</Text>
                <Input
                  name='UserName'
                  placeholder='请输入账号'
                  className='login-input'
                  value={formData.UserName}
                  onInput={e => this.changeFun(e.detail.value, 'UserName')}
                />
              </View>

              <View className="input-group">
                <Text className="input-icon">🔒</Text>
                <Input
                  name='Password'
                  placeholder='请输入密码'
                  type='password'
                  className='login-input'
                  value={formData.Password}
                  onInput={e => this.changeFun(e.detail.value, 'Password')}
                />
              </View>

              <View className="login-btn" onClick={this.formSubmit}>
                <Text className="btn-text">立即登录</Text>
                <Text className="btn-icon">🚀</Text>
              </View>
            </View>

            <View className="login-footer">
              <Text className="footer-text">安全 · 可靠 · 便捷</Text>
            </View>
          </View>
        </View>
      </ConfigProvider >
    )
  }
}
