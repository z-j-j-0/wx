import { Component } from 'react'
import { View, Image, Text } from '@tarojs/components'
// import Loading from "@components/Loading";
import Taro, { chooseImage, previewImage } from '@tarojs/taro'
import { imageUrl as imgUrl } from "../utils/apis";
import { upload } from '../utils/request'
import './imgUpload.scss'
import { Add, Del } from '@nutui/icons-react-taro'

export default class ImgUpload extends Component {
  static defaultProps = {
    showLoading: false,
    count: 1,
    title: '请上传图片',
    images: [],
    onChange: null,/**回调**/
    disabled: true,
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
  // componentDidMount(){
  //   this.props.onRef(this)
  //   console.log(this)
  //   this.refresh()
  // }
  // async refresh() {
  //   console.log(this.props)
  //   const { images } = this.props
  //   const imgs = await images
  //   console.log('页面数据', images)
  //   this.setState({ imgs })
  // }
  static options = {
    addGlobalClass: true
  }
  notifyChange() {
    let { imgs, del } = this.state
    console.log('notifyChange:>> ', imgs, del);
    if (this.props.onChange) {
      // console.log('发送通知 :>> ',imgs);
      this.props.onChange(imgs, del)
    }
  }
  componentWillReceiveProps(nextProps) {
    this.setState({ imgs: nextProps.images });
  }
  doUpload = (tempFilePaths) => {
    console.log("tempFilePaths:>> ", tempFilePaths);
    Promise.all(
      tempFilePaths.map((f) =>
        upload(
          f,
          `${(this.props.title && this.props.title.replace("请上传", "")) ??
          "file"
          }.jpg`
        )
      )
    ).then((rsps) => {
      console.log(rsps)
      let temp = rsps.map((x) => x.Data.Id);
      temp = this.state.imgs.concat(temp);
      let imgs = temp.filter((v, index, arr) => {
        return arr.indexOf(v, 0) === index;
      });
      console.log("doUpload imgs :>> ", imgs);
      this.setState({ imgs: imgs, showLoading: false }, this.notifyChange);
    }).catch((err) => {
      console.log("err :>> ", err);
      Taro.showToast({ title: "图片上传失败", icon: "none" });
    });

  }
  ViewImage = (index, e) => {
    // e.stopPropagation()
    // let index = e.currentTarget.dataset.index || 0
    console.log(this.state.imgs)
    let images = this.state.imgs.map(img => imgUrl + img)
    console.log(images)
    previewImage({
      current: images[index],
      urls: images
    })
  }
  delImg = (img, e) => {
    e.stopPropagation()
    console.log(' delImg e :>> ', e);
    let { del, imgs } = this.state
    let image = imgs.filter(x => x != img)
    del.push(img)
    this.setState({ del: del, imgs: image }, this.notifyChange)
  }
  chooseImg = e => {
    e.stopPropagation()
    let { imgs, maxCount } = this.state
    chooseImage({
      count: maxCount - imgs.length, // 默认9
      sizeType: ['original', 'compressed'], // 可以指定是原图还是压缩图，默认二者都有
      sourceType: ['album', 'camera'], // 可以指定来源是相册还是相机，默认二者都有，在H5浏览器端支持使用 `user` 和 `environment`分别指定为前后摄像头
      success: (res) => {
        console.log(res)
        this.setState({ showLoading: true });
        // 返回选定照片的本地文件路径列表，tempFilePath可以作为img标签的src属性显示图片
        //this.setState({tempFilePaths:res.tempFilePaths},this.doUpload)
        this.doUpload(res.tempFilePaths)
      }
    })
  }
  render() {
    let { maxCount, imgs, disabled, showLoading } = this.state
    let { title, isRequired } = this.props
    return (
      <View className='imgupload bg-white'>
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
          {imgs.map((img, index) => (
            <View key={index} className='bg-img cu-item' style={{ background: '#f8f8f9' }}>
              {img.FileId ?
                <Image
                  onClick={this.ViewImage.bind(this, index)}
                  src={
                    img.FileId.toLowerCase().indexOf("http") == 0
                      ? img.FileId
                      : imgUrl + img.FileId
                  }
                  mode='aspectFill'
                ></Image>
                :
                <Image
                  onClick={this.ViewImage.bind(this, index)}
                  src={
                    img.toLowerCase().indexOf("http") == 0
                      ? img
                      : imgUrl + img
                  }
                  mode='aspectFill'
                ></Image>
              }
              {!disabled && (
                <View
                  className='cu-tag'
                  onClick={this.delImg.bind(this, img)}
                  style={{ marginRight: 0, borderBottomLeftRadius: '16px' }}
                >
                  <Del style={{ margin: '5px 5px 3px 5px' }} />
                </View>
              )}
            </View>
          ))}
          {imgs.length < maxCount && !disabled && (
            <View className='solids cu-item' onClick={this.chooseImg} style={{ border: '1px solid #eee' }}>
              {/* <Text className='cuIcon-cameraadd' ></Text> */}
              <Add style={{ margin: '38.5px' }} />
            </View>
          )}
        </View>
        {/* {showLoading && <Loading title='加载中' />} */}
      </View>
    );
  }
}
