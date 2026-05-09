import Taro, { getCurrentInstance } from '@tarojs/taro'
import { Component } from 'react'
import { View, ScrollView, Image, Text } from '@tarojs/components'
import { request } from '../../utils/request'
import { activityDetailUrl, activityGrabUrl, activityFavoriteUrl, baseUrl } from '../../utils/apis'
import './detail.scss'

interface PropsType {}
interface StateType {
  detail: any
  loading: boolean
  grabbing: boolean
  showQrCode: boolean
  qrCodeUrl: string
}

class ActivityDetail extends Component<PropsType, StateType> {
  constructor(props: PropsType) {
    super(props)
    this.state = {
      detail: null,
      loading: false,
      grabbing: false,
      showQrCode: false,
      qrCodeUrl: ''
    }
  }

  componentDidMount() {
    const instance = getCurrentInstance()
    const id = instance?.router?.params?.id
    if (id) {
      this.loadDetail(id)
    } else {
      Taro.showToast({ icon: 'error', title: '缺少活动ID' })
      setTimeout(() => Taro.navigateBack(), 1500)
    }
  }

  loadDetail = async (id: string) => {
    this.setState({ loading: true })

    try {
      const res = await request(activityDetailUrl, {
        ActivityId: id
      }, 'POST')

      console.log('活动详情返回：', res)
      console.log('UserGrabbed:', res.Data?.UserGrabbed)
      console.log('CustomerServiceQrCode:', res.Data?.CustomerServiceQrCode)

      if (res.Code === 0) {
        if (res.Data) {
          this.setState({ detail: res.Data })
        } else {
          Taro.showToast({ icon: 'error', title: '活动不存在' })
          setTimeout(() => Taro.navigateBack(), 1500)
        }
      } else {
        Taro.showToast({ icon: 'error', title: res.Msg || '加载失败' })
        setTimeout(() => Taro.navigateBack(), 1500)
      }
    } catch (err) {
      console.error('加载失败', err)
      Taro.showToast({ icon: 'error', title: '加载失败' })
    } finally {
      this.setState({ loading: false })
    }
  }

  handleGrab = async () => {
    const { detail } = this.state
    if (!detail || this.state.grabbing) return

    const statusValue = this.getStatusValue(detail.Status)

    if (statusValue === 2) {
      Taro.showToast({ icon: 'none', title: '活动已结束' })
      return
    }

    if (detail.GrabbedCount >= detail.TotalCount) {
      Taro.showToast({ icon: 'none', title: '名额已满' })
      return
    }

    if (detail.UserGrabbed) {
      Taro.showToast({ icon: 'none', title: '您已抢过该活动' })
      return
    }

    this.setState({ grabbing: true })

    try {
      const res = await request(activityGrabUrl, {
        ActivityId: detail.ID
      }, 'POST')

      console.log('抢购返回：', res)

      if (res.Code === 0) {
        Taro.showToast({ icon: 'success', title: '抢购成功' })
        // 重新加载详情以获取最新的UserGrabbed状态
        await this.loadDetail(detail.ID)
      } else {
        Taro.showToast({ icon: 'error', title: res.Msg || '抢购失败' })
      }
    } catch (err) {
      console.error('抢购失败', err)
      Taro.showToast({ icon: 'error', title: '抢购失败' })
    } finally {
      this.setState({ grabbing: false })
    }
  }

  handleFavorite = async () => {
    const { detail } = this.state
    if (!detail) return

    try {
      const res = await request(activityFavoriteUrl, {
        ActivityId: detail.ID
      }, 'POST')

      if (res.Code === 0) {
        Taro.showToast({
          icon: 'success',
          title: res.Data?.isFavorited ? '已收藏' : '已取消收藏'
        })
        this.loadDetail(detail.ID)
      } else {
        Taro.showToast({ icon: 'error', title: res.Msg || '操作失败' })
      }
    } catch (err) {
      console.error('操作失败', err)
      Taro.showToast({ icon: 'error', title: '操作失败' })
    }
  }

  showCustomerService = () => {
    const { detail } = this.state
    console.log('showCustomerService - detail:', detail)
    console.log('showCustomerService - UserGrabbed:', detail?.UserGrabbed)
    console.log('showCustomerService - CustomerServiceQrCode:', detail?.CustomerServiceQrCode)

    if (detail?.CustomerServiceQrCode) {
      // 拼接完整的URL
      const fullUrl = detail.CustomerServiceQrCode.startsWith('http')
        ? detail.CustomerServiceQrCode
        : `${baseUrl}${detail.CustomerServiceQrCode}`
      console.log('showCustomerService - fullUrl:', fullUrl)
      this.setState({ showQrCode: true, qrCodeUrl: fullUrl })
    } else {
      Taro.showModal({
        title: '联系客服',
        content: '暂无客服二维码，请联系管理员添加',
        showCancel: false
      })
    }
  }

  hideQrCode = () => {
    this.setState({ showQrCode: false })
  }

  saveQrCode = () => {
    const { qrCodeUrl } = this.state
    Taro.downloadFile({
      url: qrCodeUrl,
      success: (res) => {
        Taro.saveImageToPhotosAlbum({
          filePath: res.tempFilePath,
          success: () => {
            Taro.showToast({ icon: 'success', title: '已保存到相册' })
          },
          fail: () => {
            Taro.showToast({ icon: 'none', title: '保存失败' })
          }
        })
      },
      fail: () => {
        Taro.showToast({ icon: 'none', title: '加载失败' })
      }
    })
  }

  previewImage = () => {
    const { qrCodeUrl } = this.state
    Taro.previewImage({
      urls: [qrCodeUrl],
      current: qrCodeUrl
    })
  }

  getStatusText = (status: any) => {
    // 处理枚举字符串或数字
    if (typeof status === 'string') {
      switch (status) {
        case 'Pending': return '未开始'
        case 'Active': return '进行中'
        case 'Ended': return '已结束'
        default: return ''
      }
    }
    // 处理数字
    switch (status) {
      case 0: return '未开始'
      case 1: return '进行中'
      case 2: return '已结束'
      default: return ''
    }
  }

  getStatusClass = (status: any) => {
    // 处理枚举字符串或数字
    if (typeof status === 'string') {
      switch (status) {
        case 'Pending': return 'status-pending'
        case 'Active': return 'status-active'
        case 'Ended': return 'status-ended'
        default: return ''
      }
    }
    // 处理数字
    switch (status) {
      case 0: return 'status-pending'
      case 1: return 'status-active'
      case 2: return 'status-ended'
      default: return ''
    }
  }

  // 获取状态值对应的数字
  getStatusValue = (status: any): number => {
    if (typeof status === 'string') {
      switch (status) {
        case 'Pending': return 0
        case 'Active': return 1
        case 'Ended': return 2
        default: return 0
      }
    }
    return status as number || 0
  }

  render() {
    const { detail, grabbing, showQrCode, qrCodeUrl } = this.state

    if (!detail) {
      return (
        <View className='activity-detail-page'>
          <View className='loading-state'>
            <Text>加载中...</Text>
          </View>
        </View>
      )
    }

    const canGrab = this.getStatusValue(detail.Status) === 1 && detail.GrabbedCount < detail.TotalCount && !detail.UserGrabbed

    console.log('render - UserGrabbed:', detail.UserGrabbed)
    console.log('render - CustomerServiceQrCode:', detail.CustomerServiceQrCode)
    console.log('render - canGrab:', canGrab)

    // 拼接完整的封面图URL
    const coverUrl = detail.CoverUrl && detail.CoverUrl.startsWith('http')
      ? detail.CoverUrl
      : (detail.CoverUrl ? `${baseUrl}${detail.CoverUrl}` : '')

    // 拼接完整的图片列表URL
    const images = detail.Images?.map((img: string) =>
      img.startsWith('http') ? img : `${baseUrl}${img}`
    ) || []

    // 拼接完整的客服二维码URL
    const qrCodeUrlFull = detail.CustomerServiceQrCode && detail.CustomerServiceQrCode.startsWith('http')
      ? detail.CustomerServiceQrCode
      : (detail.CustomerServiceQrCode ? `${baseUrl}${detail.CustomerServiceQrCode}` : '')

    return (
      <View className='activity-detail-page'>
        <ScrollView scrollY className='detail-content'>
          {/* 封面图 */}
          <View className='cover-section'>
            {coverUrl ? (
              <Image src={coverUrl} mode='aspectFill' className='cover-image' />
            ) : (
              <View className='cover-placeholder'>
                <Text className='placeholder-icon'>🎁</Text>
              </View>
            )}
            <View className={`status-badge ${this.getStatusClass(detail.Status)}`}>
              {this.getStatusText(detail.Status)}
            </View>
          </View>

          {/* 主要内容 */}
          <View className='main-content'>
            {/* 标题和收藏 */}
            <View className='title-section'>
              <Text className='activity-title'>{detail.Name}</Text>
              <View
                className={`favorite-btn ${detail.IsFavorited ? 'favorited' : ''}`}
                onClick={this.handleFavorite}
              >
                <Text>{detail.IsFavorited ? '★' : '☆'}</Text>
              </View>
            </View>

            {/* 价格 */}
            <View className='price-section'>
              <Text className='current-price'>¥{detail.Price}</Text>
              {detail.OriginalPrice && (
                <Text className='original-price'>¥{detail.OriginalPrice}</Text>
              )}
            </View>

            {/* 信息列表 */}
            <View className='info-list'>
              <View className='info-item'>
                <Text className='icon'>📅</Text>
                <Text className='label'>开始时间</Text>
                <Text className='value'>{detail.StartTime?.replace('T', ' ')}</Text>
              </View>
              <View className='info-item'>
                <Text className='icon'>📅</Text>
                <Text className='label'>结束时间</Text>
                <Text className='value'>{detail.EndTime?.replace('T', ' ')}</Text>
              </View>
              <View className='info-item'>
                <Text className='icon'>📍</Text>
                <Text className='label'>活动地点</Text>
                <Text className='value'>{detail.Location}</Text>
              </View>
              <View className='info-item'>
                <Text className='icon'>🎫</Text>
                <Text className='label'>名额</Text>
                <Text className='value highlight'>{detail.GrabbedCount || 0} / {detail.TotalCount}</Text>
              </View>
            </View>

            {/* 活动详情 */}
            <View className='section'>
              <Text className='section-title'>活动详情</Text>
              <Text className='section-content'>{detail.Description}</Text>
            </View>

            {/* 活动图片 */}
            {images && images.length > 0 && (
              <View className='section'>
                <Text className='section-title'>活动图片</Text>
                <View className='images-grid'>
                  {images.map((img: string, idx: number) => (
                    <Image
                      key={idx}
                      src={img}
                      mode='aspectFill'
                      className='activity-image'
                      onClick={() => Taro.previewImage({
                        urls: images,
                        current: img
                      })}
                    />
                  ))}
                </View>
              </View>
            )}

            {/* 客服联系 - 抢购成功后显示 */}
            {detail.UserGrabbed && (
              <View className='section'>
                <Text className='section-title'>客服联系</Text>
                <View className='contact-btn' onClick={this.showCustomerService}>
                  <Text className='btn-text'>联系客服</Text>
                </View>
              </View>
            )}
          </View>
        </ScrollView>

        {/* 底部操作栏 */}
        <View className='bottom-bar'>
          <View
            className={`grab-btn ${canGrab ? 'active' : 'disabled'}`}
            onClick={canGrab && !grabbing ? this.handleGrab : undefined}
          >
            <Text className='btn-text'>
              {grabbing ? '抢购中...' :
                detail.UserGrabbed ? '已抢购' :
                  detail.GrabbedCount >= detail.TotalCount ? '名额已满' :
                    this.getStatusValue(detail.Status) === 2 ? '已结束' :
                      this.getStatusValue(detail.Status) === 0 ? '未开始' : '立即抢购'}
            </Text>
          </View>
        </View>

        {/* 二维码弹窗 */}
        {showQrCode && (
          <View className='qrcode-modal' onClick={this.hideQrCode}>
            <View className='qrcode-content' onClick={(e) => e.stopPropagation()}>
              <Text className='qrcode-title'>客服二维码</Text>
              <Image
                src={qrCodeUrl}
                mode='widthFix'
                className='qrcode-image'
                onClick={this.previewImage}
              />
              <View className='qrcode-actions'>
                <View className='action-btn primary' onClick={this.saveQrCode}>
                  <Text className='btn-text'>保存到相册</Text>
                </View>
                <View className='action-btn' onClick={this.hideQrCode}>
                  <Text className='btn-text'>关闭</Text>
                </View>
              </View>
            </View>
          </View>
        )}
      </View>
    )
  }
}

export default ActivityDetail
