import Taro, { getLaunchOptionsSync } from '@tarojs/taro'
import { loginUrl, wechatAppLoginUrl, wxLoginUrl, uploadUrl, userSettingsUrl, userInfoUrl, createAuthUrl, baseUrl } from './apis'
import { isMD5 } from './util'

function updateWxToken(token) {
  Taro.setStorageSync('wxtoken', token)
}
const updateToken = function (data = {}) {
  if (data) {
    console.log('updateToken-token', data)
    // 保存完整的 token 对象，包含 access_token, token_type, refresh_token 等
    if (data.access_token) {
      Taro.setStorageSync('token', data)
    } else if (data.token) {
      Taro.setStorageSync('token', data.token)
    }
  } else {
    Taro.removeStorageSync('token')
  }
}
const getToken = function () {
  try {
    let value = Taro.getStorageSync('token')
    if (value) {
      return value.token_type + ' ' + value.access_token
    }
  } catch (e) {
  }
  return ''
}
const getRefreshToken = function () {
  try {
    let value = Taro.getStorageSync('token')
    if (value) {
      return value.refresh_token
    }
  } catch (e) {
  }
  return ''
}
const refreshToken = function () {
  let token = getRefreshToken()
  console.log('token :>> ', token);
  // return request(refreshTokenUrl+token)
}
const getQueryString = function (name) {
  var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)", "i");
  var r = window.location.search.substr(1).match(reg); //获取url中"?"符后的字符串并正则匹配
  var context = "";
  if (r != null) context = r[2];
  reg = null;
  r = null;
  return context == null || context == "" || context == "undefined"
    ? ""
    : context;
}
const upload = function (filePath, fileName) {
  return getWxtokenSync(uploadUrl).then(wxToken => {
    const token = getToken()
    const header = {
      'wxtoken': wxToken,
      'platform': process.env.TARO_ENV,
      'fromuser': Taro.getStorageSync('fromuser')
    }
    if (token) {
      header['authorization'] = token
    }
    return Taro.uploadFile({
      url: uploadUrl,
      filePath: filePath,
      name: fileName,
      fileName: fileName,
      header: header
    }).then(res => {
      return JSON.parse(res.data)
    }).catch(err => {
      console.log('upload err :>> ', err)
      return { Code: -1, Msg: '网络请求失败' }
    })
  })

}
// const wssClient = function (path = '') {
//   return getWxtokenSync(wsUrl).then(wxtoken => {
//     const token = getToken()
//     let header = {
//       'wxtoken': wxtoken,
//       'platform': process.env.TARO_ENV,
//       'content-type': 'application/json'
//     }
//     if (token) {
//       header['authorization'] = token
//     }
//     return Taro.connectSocket({
//       url: wsUrl + path + '?access_token=' + getToken().replace('Bearer ', ''),
//       header: header,
//     })
//   })
// }
let wxing = false;
const getWxtokenSync = async function (url) {
  // 小程序环境下（个人认证无法使用微信登录），直接返回空字符串
  if (process.env.TARO_ENV !== 'h5') {
    return '';
  }

  // console.log('getWxtokenSync>>', url)
  // console.log('wechatAppLoginUrl>>', wechatAppLoginUrl)
  let wx = Taro.getStorageSync('wxtoken')
  if (wx) {
    return wx;
  }
  if (url.startsWith(wechatAppLoginUrl)) {
    return '';
  }
  // const token = getToken()
  // const header = {
  //   'platform': process.env.TARO_ENV,
  //   'fromuser': Taro.getStorageSync('fromuser')
  // }
  // if (token) {
  //   header['authorization'] = token
  // }
  // Taro.request({
  //   url: wechatAppLoginUrl,
  //   data: {
  //     "ReturnUrl": "https://xmglxt.a.2009xc.com",
  //     "EventKey": "STATE"
  //   },
  //   method: 'POST',
  //   header: header,
  // }).then(res => {
  //   console.log(res)
  //   window.location.href = res.data.Data
  //   const code = url.substring(6, url.indexOf("&"))
  //   alert('code1' + code)
  // })

  // return
  console.log('wxing>>', wxing)
  if (!wxing) {
    console.log('!wxing')
    wxing = true
    let code = await getQueryString("code");
    if (code) {
      const token = getToken()
      const header = {
        'platform': process.env.TARO_ENV,
        'fromuser': Taro.getStorageSync('fromuser')
      }
      if (token) {
        header['authorization'] = token
      }
      // console.log('Taro.getStorageSync(wxtoken)', Taro.getStorageSync('wxtoken'))
      let rsp = ''
      if (Taro.getStorageSync('wxtoken')) {
        rsp = Taro.getStorageSync('wxtoken')
      } else {
        rsp = await Taro.request({
          url: wxLoginUrl + '?code=' + code,
          data: {},
          method: 'POST',
          header: header,
        })
      }
      wxing = false
      console.log('getWxtokenSync rsp :>> ', rsp);
      if (rsp.data.Code == 0 || rsp.data.Code == 10000) {
        console.log('getWxtokenSync rsp data:>> ', rsp.data);
        updateWxToken(rsp.data.Msg)
        if (rsp.data.Data) {
          updateToken(rsp.data.Data)
          Taro.setStorageSync('UserName', rsp.data.Data.teacherInfo.Name)
          Taro.setStorageSync('subscribe', rsp.data.Data.teacherInfo.subscribe)
          Taro.showToast({ icon: "success", title: "自动登录成功" });
          Taro.reLaunch({
            url: 'pages/index/index',
          })
        } else {
          Taro.showToast({ icon: "success", title: "自动登录失败" });
          Taro.navigateTo({
            url: 'pages/login/index',
          })
        }
        return rsp.data.Msg
      } else if (rsp.data.Code == 99) {
        return ''
      } else {
        if (isMD5(rsp.data.Msg)) {
          console.log('isMD5-getWxtokenSync rsp data:>> ', rsp.data);
          updateWxToken(rsp.data.Msg)
          updateToken(rsp.data.Data)
          return rsp.data.Msg
        } else {
          return ''
        }
        return ''
      }
      return ''
    }
  }
  console.log('等待时间 :>>开始 ', new Date().getTime());
  await new Promise((resolve) => {
    setTimeout(() => {
      resolve('等待时间')
    }, 1000);
  }).then((val) => {
    console.log('setTimeout :>> ', val);
  })
  console.log('等待时间 :>>结束 ', new Date().getTime());
  console.log('等待时间 :>> 1秒钟');
  return await getWxtokenSync(url)
}

const request = function (url, data = {}, method = 'POST', redirect = false) {
  // 如果URL是相对路径，自动拼接baseUrl
  const fullUrl = url.startsWith('http') ? url : baseUrl + url

  //在页面的mounted或者created生命周期里面获取就可以
  return getWxtokenSync(url).then(wxToken => {
    if (process.env.TARO_ENV == 'h5') {
      if (wxToken == '' && url.indexOf(createAuthUrl) == -1 && url.indexOf(wxLoginUrl) == -1) {
        setTimeout(() => {
          let router = Taro.getCurrentInstance().router
          let params = []
          // eslint-disable-next-line no-unused-vars
          for (let skey in router.params) {
            if (skey != 'stamp' && skey != '$taroTimestamp') params.push(`${skey}=${router.params[skey]}`)
          }
          let temp = router.path.split('?')[0]
          let path = `${temp}?${params.join('&')}`
          Taro.redirectTo({ url: `/pages/login/index?url=${path}` })
        }, 1000);
        return { Code: 401, Msg: '请先登陆' }
      }
      const token = getToken()
      const header = {
        'wxtoken': wxToken,
        'platform': process.env.TARO_ENV,
        'fromuser': Taro.getStorageSync('fromuser')
      }
      if (token) {
        header['authorization'] = token
      }

      return Taro.request({
        url: fullUrl,
        data: data,
        method: method,
        header: header,
      }).then(res => {
        Taro.stopPullDownRefresh()
        if (res.data.Code === 0 || res.data.Code === 20 || res.data.Code === 10000) {
          if (url.startsWith(loginUrl) || url.startsWith(wxLoginUrl)) {
            if (res.data.Data) {
              updateToken(res.data.Data)
              updateToken(res.data.Data.token)
            }
            if (url.startsWith(wxLoginUrl)) {
              updateWxToken(res.data.Msg)
              updateToken(res.data.Data.token)
            }
          }
        } else {
          Taro.showModal({
            title: res.data.Msg || '无权进行该操作',
            content: '该操作需要授权方可使用\n 点击确定去登录',
            success: (r) => {
              if (r.confirm) {
                Taro.redirectTo({ url: '/pages/login/index' })
              } else {
                Taro.navigateBack({
                  delta: 1,
                  fail: () => {
                    Taro.redirectTo({ url: '/pages/index/index', fail: () => { Taro.switchTab({ url: '/pages/index/index' }) } })
                  }
                })
              }
            }
          })
          // Taro.reLaunch({ url: '/pages/login/index', fail: () => { Taro.switchTab({ url: '/pages/login/index' }) } })
        }
        if (res.statusCode == 401 || res.statusCode == 403 || res.data.Code === 403 || res.data.Code === 401) {
          updateToken({});
          Taro.removeStorageSync('UserName')
          Taro.removeStorageSync('token')
          Taro.removeStorageSync('wxtoken')
          //userSettingsUrl userInfoUrl
          if (redirect || url.startsWith(userInfoUrl) || url.startsWith(userSettingsUrl)) {
            Taro.showModal({
              title: res.data.Msg || '无权进行该操作',
              content: '该操作需要授权方可使用\n 点击确定去登录',
              success: (r) => {
                if (r.confirm) {
                  Taro.redirectTo({ url: '/pages/login/index' })
                } else {
                  Taro.navigateBack({
                    delta: 1,
                    fail: () => {
                      Taro.redirectTo({ url: '/pages/index/index', fail: () => { Taro.switchTab({ url: '/pages/index/index' }) } })
                    }
                  })
                }
              }
            })
          } else {
            console.log('请登录 :>> ', res)
            return { Code: 403, Msg: '请登录' }
          }
        }
        if (res.data.Msg == '不是有效的会话') {
          res.data.Msg = '请重试'
          updateWxToken('')
        }
        return res.data
      }).catch(err => {
        console.log('http err :>> 请重新登录', err)
        Taro.showToast({ icon: "error", title: "请重新登录" });
        Taro.reLaunch({ url: '/pages/login/index', fail: () => { Taro.switchTab({ url: '/pages/login/index' }) } })
        return { Code: -1, Msg: '网络请求失败' }
      })
    } else {
      // 小程序环境
      if (process.env.TARO_ENV != 'swan') {
        let params = getLaunchOptionsSync().query
        if (params && params.distribution) {
          data.DistributionCode = params.distribution
          console.log('params :>> ', params);
        }
      }

      // 检查登录状态
      const token = getToken()
      if (!token) {
        // 未登录，直接跳转登录页（除登录接口外）
        if (url.indexOf(loginUrl) === -1) {
          Taro.redirectTo({ url: '/pages/login/index' })
          return { Code: 401, Msg: '请先登陆' }
        }
      }

      const wxToken = ''
      const header = {
        'wxtoken': wxToken,
        'platform': process.env.TARO_ENV,
        'fromuser': Taro.getStorageSync('fromuser')
      }
      if (method === 'POST') {
        header['content-type'] = 'application/json'
      }
      if (token) {
        header['authorization'] = token
      }
      return Taro.request({
        url: fullUrl,
        data: data,
        method: method,
        header: header,
      }).then(res => {
        Taro.stopPullDownRefresh()
        if (res.data.Code === 0) {
          if (url.startsWith(loginUrl) || url.startsWith(wechatAppLoginUrl)) {
            if (res.data.Data) {
              updateToken(res.data.Data.token)
            }
            if (url.startsWith(wechatAppLoginUrl)) {
              updateWxToken(res.data.Msg)
            }
          }
        }
        if ((res.statusCode == 401 || res.statusCode == 403 || res.data.Code === 403 || res.data.Code === 401)) {
          if (redirect) {
            Taro.showModal({
              title: res.data.Msg || '无权进行该操作',
              content: '该操作需要授权方可使用\n 点击确定去登录',
              success: (r) => {
                if (r.confirm) {
                  Taro.redirectTo({ url: '/pages/login/index' })
                } else {
                  Taro.navigateBack({
                    delta: 1,
                    fail: () => {
                      Taro.redirectTo({ url: '/pages/index/index', fail: () => { Taro.switchTab({ url: '/pages/index/index' }) } })
                    }
                  })
                }
              }
            })
          } else {
            Taro.redirectTo({ url: '/pages/login/index' })
            return { Code: 403, Msg: '请登录' }
          }
        }
        if (res.data.Msg == '不是有效的会话') {
          res.data.Msg = '请重试'
          updateWxToken('')
        }
        return res.data
      }).catch(err => {
        console.log('http err :>> ', err)
        Taro.showToast({ icon: "error", title: "请重新登录" });
        Taro.reLaunch({ url: '/pages/login/error', fail: () => { Taro.switchTab({ url: '/pages/login/error' }) } })
        return { Code: -1, Msg: '网络请求失败' }
      })
    }
  })
}

export {
  request,
  getToken,
  refreshToken,
  upload,
  updateToken,
  getWxtokenSync,
  // wssClient
}