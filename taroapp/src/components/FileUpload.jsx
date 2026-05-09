import { Component } from 'react'
import { View, Text } from '@tarojs/components'
import Taro, { previewImage, chooseMedia, chooseMessageFile } from '@tarojs/taro'
import { fileUrl as imgUrl, DownloadFileUrl as DownloadUrl } from "../utils/apis";
import { getToken, upload } from '../utils/request'

import './FileUpload.scss'

export default class FileUpload extends Component {
  static defaultProps = {
    count: 1,
    title: '请上传附件',
    images: [],
    onChange: null,/**回调 */
    disabled: null,
    showLoading: false,
    onRef: ''
  }
  constructor(props) {
    super(props)
    let count = 1
    if (props.count) {
      if (props.count > 9)
        count = 9
      else if (props.count < 1)
        count = 1
      else
        count = props.count
    }
    this.state = {
      maxCount: count,
      imgs: props.images,
      disabled: props.disabled,
      del: [],
    }
  }
  componentDidMount() {
    this.props.onRef(this)
    this.refresh()
  }
  componentWillReceiveProps(nextProps) {
    this.setState({ disabled: nextProps.disabled });
  }
  async refresh() {
    const { images } = this.props
    const imgs = await images
    this.setState({ imgs })
  }
  static options = {
    addGlobalClass: true
  }
  notifyChange() {
    let { imgs, del } = this.state
    if (this.props.onChange) {
      this.props.onChange(imgs, del)
    }
  }
  doUpload = (tempFilePaths) => {
    console.log('tempFilePaths：', tempFilePaths)
    Promise.all(
      tempFilePaths.map((f) =>
        upload(
          f.path,
          `${(f.name && f.name.replace("请上传", "")) ??
          "file"
          }`
        )
      )
    ).then((rsps) => {
      console.log(rsps)
      for (let i = 0; i < rsps.length; i++) {
        let temp = {}
        temp.FileName = rsps[i].Data.Name;
        temp.ID = rsps[i].Data.Id;
        temp = this.state.imgs.concat(temp);
        let imgs = temp.filter((v, index, arr) => {
          return arr.indexOf(v, 0) === index;
        });
        this.setState({ imgs: imgs }, this.notifyChange);
      }
    }).catch((err) => {
      console.log("err :>> ", err);
      Taro.showToast({ title: "文件上传失败", icon: "none" });
    });
  }
  openFile(FileId, type, Name, data) {
    console.log(FileId, type, Name, data)
    if (Name.split('.')[1] == 'jpg' || Name.split('.')[1] == 'JPG') {
      let images = Taro.getStorageSync('schoolData').url + imgUrl + FileId
      console.log(images)
      previewImage({
        current: images,
        urls: [images]
      })
    } else if (Name.split('.')[1] == 'pdf' || Name.split('.')[1] == 'PDF') {
      let that = this
      that.setState({ showLoading: true });
      let token = getToken();
      Taro.downloadFile({
        url: Taro.getStorageSync('schoolData').url + DownloadUrl + FileId,//可以是后台传过来的路径
        header: {
          Authorization: token
        },
        success: function (res) {
          that.setState({ showLoading: false });
          console.log('ful:', res)
          const filePath = res.tempFilePath
          Taro.openDocument({
            filePath: filePath,
            fileType: type,
            success: function () {
              //成功
            }
          })
        }
      })
    } else {
      Taro.showToast({ title: "暂不支持此格式", icon: "error" });
    }
  }
  delImg = (img, e) => {
    e.stopPropagation()
    let { del, imgs } = this.state
    let image = imgs.filter(x => x.ID != img)
    del.push(img)
    this.setState({ del: del, imgs: image }, this.notifyChange)
  }
  chooseImg = (type, e) => {
    console.log(type, e)
    // return
    // e.stopPropagation()

    let that = this;
    let { imgs, maxCount } = this.state
    if (type == 'pdf') {
      console.log('pdf', maxCount, imgs.length)
      this.chooseMessageFileFun()
    } else if (type == 'img') {
      console.log('img', maxCount, imgs.length)
      // 可以通过 Taro.getSetting 先查询一下用户是否授权
      Taro.getSetting({
        success: function (res) {
          console.log(res)
          if (!res.authSetting['scope.camera']) {
            Taro.authorize({
              scope: 'scope.camera',
              success: function () {
                that.chooseImageFun()
              },
              fail: function (res) {
                console.log('fail>>', res)
                Taro.showToast({ title: "未授权相应权限，请点击右上角进入设置重新授权。", icon: "error" });
              }
            })
          } else {
            that.chooseImageFun()
          }
        }
      })
    }
  }
  // 上传聊天文件
  chooseMessageFileFun() {
    console.log('chooseMessageFileFun')
    let { imgs, maxCount } = this.state
    chooseMessageFile({
      count: maxCount - imgs.length, // 默认9
      type: 'all', // 可以指定是原图还是压缩图，默认二者都有
      success: (res) => {
        console.log('chooseMessageFile', res)
        // 返回选定照片的本地文件路径列表，tempFilePath可以作为img标签的src属性显示图片
        this.doUpload(res.tempFiles)
      },
      fail: (res) => {
        console.log(res)
      }
    })
  }
  // 上传图片
  chooseImageFun() {
    console.log('chooseImageFun')
    let { imgs, maxCount } = this.state
    chooseMedia({
      count: maxCount - imgs.length, // 默认9
      mediaType: ['image','video'],
      sourceType: ['album', 'camera'], // 可以指定来源是相册还是相机，默认二者都有，在H5浏览器端支持使用 `user` 和 `environment`分别指定为前后摄像头
      success: (res) => {
        console.log('chooseMedia', res)
        res.tempFiles.map((item, index) => res.tempFiles[index].name = item.path)
        // 返回选定照片的本地文件路径列表，tempFilePath可以作为img标签的src属性显示图片
        this.doUpload(res.tempFiles)
      },
      fail: (res) => {
        console.log(res)
      }
    })
  }
  render() {
    let { maxCount, imgs, disabled, showLoading } = this.state
    let { title, isRequired } = this.props
    return (
      <View className='fileupload bg-white'>
        <View className='cu-bar text-df'>
          <View className='action' style={{ margin: 0 }}>
            {isRequired && <Text className=' text-red'>*</Text>}
            <Text className=''>{title}</Text>
          </View>
          <View className='action' style={{ margin: 0 }}>
            {imgs.length}/{maxCount}
          </View>
        </View>
        <View className='img-list'>
          {imgs.map((item) => (
            <View key={item.ID} className='bg-img cu-item' style={{ background: '#f8f8f9' }}>
              <View
                onclick={this.openFile.bind(this, item.ID, item.FileExt, item.FileName)}
                className='w-height w-line-height text-df pdlr24 single-line'
              >{item.FileName}</View>
              {!disabled && (
                <View
                  className='cu-tag'
                  onClick={this.delImg.bind(this, item.ID)}
                  style={{ marginRight: 0, borderBottomLeftRadius: '16px' }}
                >
                  <Text className='cuIcon-close' >删除</Text>
                </View>
              )}
            </View>
          ))}
          {imgs.length < maxCount && !disabled && (
            <View className='solids cu-item' style={{ borderRadius: '0' }}>
              <View className='w-sbtn text-df' onClick={this.chooseImg.bind(this, 'pdf')}>添加PDF附件</View>
              <View className='w-sbtn text-df' onClick={this.chooseImg.bind(this, 'img')}>添加图片附件</View>
            </View>
          )}
        </View>
      </View>
    );
  }
}
