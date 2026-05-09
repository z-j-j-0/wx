import Taro from '@tarojs/taro'
import React, { Component } from 'react'
import { Button, Text } from '@tarojs/components'
import { request } from '@utils/request'
import { DecryptUrl } from '@utils/apis'

class UserInfo extends Component {
  constructor(prop) {
    super(prop)
    this.state = {
      canIUse: Taro.canIUse('getUserInfo')
    }
  }
  static options = {
    addGlobalClass: true
  }
  onGetUserInfo = (e) => {
    if (e.detail.iv) {
      request(DecryptUrl, e.detail).then((rsp) => {
        if (rsp.Code == 0) {
          this.props.onData(rsp.Data)
        } else {
          Taro.showToast({ title: rsp.Msg || '网络异常', icon: 'none' })
        }
      })
    }
  }
  getData = (e) => {
    e.stopPropagation()
    Taro.getUserInfo({
      success: (res) => {
        console.log('res :>> ', res)
        request(DecryptUrl, { iv: res.iv, encryptedData: res.encryptedData }).then((rsp) => {
          if (rsp.Code == 0) {
            this.props.onData(rsp.Data)
          } else {
            Taro.showToast({ title: rsp.Msg || '网络异常', icon: 'none' })
          }
        })
      }
    })
  }
  render() {
    let { text, btnClass, textIcon } = this.props
    return this.state.canIUse ? (
      <Button className={btnClass} onClick={this.getData}>
        <Text className={textIcon}></Text>
        {text}
        {this.props.children}
      </Button>
    ) : (
      <Button className={btnClass} openType='getUserInfo' onGetUserInfo={this.onGetUserInfo}>
        <Text className={textIcon}></Text>
        {text}
        {this.props.children}
      </Button>
    )
  }
}
UserInfo.defaultProps = {
  btnClass: 'cu-btn bg-green',
  textIcon: '',
  text: '获取公开信息'
}
export default UserInfo
