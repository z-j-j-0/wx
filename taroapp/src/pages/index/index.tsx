import Taro from '@tarojs/taro'
import { Component } from 'react'
import { View, ScrollView, Image, Text, Input} from '@tarojs/components'
import { ConfigProvider } from "@nutui/nutui-react-taro"
import { request } from '../../utils/request'
import { activityListUrl, activityFavoriteUrl, activityGrabUrl, activityDetailUrl, baseUrl } from '../../utils/apis'
import './index.scss'

interface PropsType {}
interface StateType {
  list: any[]
  loading: boolean
  keyword: string
  showFavoritesOnly: boolean
  showDetailModal: boolean
  modalDetail: any
  grabbing: boolean
  showQrCode: boolean
  qrCodeUrl: string
  hasShownModal: boolean
}

class ActivityIndex extends Component<PropsType, StateType> {
  constructor(props: PropsType) {
    super(props)
    this.state = {
      list: [],
      loading: false,
      keyword: '',
      showFavoritesOnly: false,
      showDetailModal: false,
      modalDetail: null,
      grabbing: false,
      showQrCode: false,
      qrCodeUrl: '',
      hasShownModal: false
    }
  }

  componentDidMount() {
    // 先检查登录状态
    this.checkLogin()
  }

  checkLogin = () => {
    try {
      const token = Taro.getStorageSync('token')
      if (!token) {
        // 未登录，跳转到登录页
        Taro.redirectTo({ url: '/pages/login/index' })
        return
      }
      // 已登录，加载活动列表
      this.loadList()
    } catch (err) {
      console.error('登录检查失败', err)
      Taro.redirectTo({ url: '/pages/login/index' })
    }
  }

  onPullDownRefresh = () => {
    this.loadList().then(() => {
      Taro.stopPullDownRefresh()
    })
  }

  loadList = async () => {
    if (this.state.loading) return
    this.setState({ loading: true })

    try {
      const res = await request(activityListUrl, {
        Keyword: this.state.keyword,
        ShowFavoritesOnly: this.state.showFavoritesOnly
      }, 'POST')

      console.log('活动列表返回：', res)

      if (res.Code === 0) {
        // 后端返回的是 { Code: 0, Items: [...] }
        const items = res.Items || []
        this.setState({ list: items })

        // 如果有活动且没有搜索关键词，自动弹出第一个活动详情
        if (items.length > 0 && !this.state.keyword && !this.state.showFavoritesOnly && !this.state.hasShownModal) {
          this.loadModalDetail(items[0].ID)
          this.setState({ hasShownModal: true })
        }
      } else {
        Taro.showToast({ icon: 'error', title: res.Msg || '加载失败' })
      }
    } catch (err) {
      console.error('加载失败', err)
      Taro.showToast({ icon: 'error', title: '加载失败' })
    } finally {
      this.setState({ loading: false })
    }
  }

  loadModalDetail = async (id: string) => {
    try {
      const res = await request(activityDetailUrl, {
        ActivityId: id
      }, 'POST')

      if (res.Code === 0 && res.Data) {
        this.setState({
          modalDetail: res.Data,
          showDetailModal: true
        })
      }
    } catch (err) {
      console.error('加载详情失败', err)
    }
  }

  handleSearch = (e: any) => {
    this.setState({ keyword: e.detail.value }, () => {
      this.loadList()
    })
  }

  toggleFavorites = () => {
    this.setState({ showFavoritesOnly: !this.state.showFavoritesOnly }, () => {
      this.loadList()
    })
  }

  goToDetail = (id: string) => {
    Taro.navigateTo({ url: `/pages/activity/detail?id=${id}` })
  }

  goToMy = () => {
    Taro.navigateTo({ url: `/pages/activity/my` })
  }

  toggleFavorite = async (item: any, e: any) => {
    e.stopPropagation()
    try {
      const res = await request(activityFavoriteUrl, {
        ActivityId: item.ID
      }, 'POST')

      if (res.Code === 0) {
        Taro.showToast({ icon: 'success', title: res.Data?.isFavorited ? '已收藏' : '已取消收藏' })
        this.loadList()
      } else {
        Taro.showToast({ icon: 'error', title: res.Msg || '操作失败' })
      }
    } catch (err) {
      console.error('操作失败', err)
      Taro.showToast({ icon: 'error', title: '操作失败' })
    }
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

  closeDetailModal = () => {
    this.setState({ showDetailModal: false, modalDetail: null })
  }

  handleModalGrab = async () => {
    const { modalDetail } = this.state
    if (!modalDetail || this.state.grabbing) return

    const statusValue = this.getStatusValue(modalDetail.Status)

    if (statusValue === 2) {
      Taro.showToast({ icon: 'none', title: '活动已结束' })
      return
    }

    if (modalDetail.GrabbedCount >= modalDetail.TotalCount) {
      Taro.showToast({ icon: 'none', title: '名额已满' })
      return
    }

    if (modalDetail.UserGrabbed) {
      Taro.showToast({ icon: 'none', title: '您已抢过该活动' })
      return
    }

    this.setState({ grabbing: true })

    try {
      const res = await request(activityGrabUrl, {
        ActivityId: modalDetail.ID
      }, 'POST')

      if (res.Code === 0) {
        Taro.showToast({ icon: 'success', title: '抢购成功' })
        // 重新加载弹框详情和列表
        await this.loadModalDetail(modalDetail.ID)
        this.loadList()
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

  showCustomerService = () => {
    const { modalDetail } = this.state
    if (modalDetail?.CustomerServiceQrCode) {
      const fullUrl = modalDetail.CustomerServiceQrCode.startsWith('http')
        ? modalDetail.CustomerServiceQrCode
        : `${baseUrl}${modalDetail.CustomerServiceQrCode}`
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

  render() {
    const { list, loading, showFavoritesOnly, showDetailModal, modalDetail, grabbing, showQrCode, qrCodeUrl } = this.state

    const modalCanGrab = modalDetail && this.getStatusValue(modalDetail.Status) === 1 && modalDetail.GrabbedCount < modalDetail.TotalCount && !modalDetail.UserGrabbed

    // 拼接弹框的图片URL
    const modalCoverUrl = modalDetail?.CoverUrl && modalDetail.CoverUrl.startsWith('http')
      ? modalDetail.CoverUrl
      : (modalDetail?.CoverUrl ? `${baseUrl}${modalDetail.CoverUrl}` : '')

    const modalImages = modalDetail?.Images?.map((img: string) =>
      img.startsWith('http') ? img : `${baseUrl}${img}`
    ) || []

    return (
     <ConfigProvider style={{paddingTop:'90px'}}>
      <View className='activity-page'>
        {/* 搜索栏 */}
        <View className='search-header'>
          <View className='search-box'>
            <Text className='search-icon'>🔍</Text>
            <Input
              className='search-input'
              type='text'
              placeholder='搜索活动名称'
              value={this.state.keyword}
              onInput={this.handleSearch}
            />
          </View>
          <View className={`filter-btn ${showFavoritesOnly ? 'active' : ''}`} onClick={this.toggleFavorites}>
            <Text className='icon'>{showFavoritesOnly ? '★' : '☆'}</Text>
            <Text className='text'>收藏</Text>
          </View>
        </View>

        {/* 活动列表 */}
        <View   className='activity-list'>
        <ScrollView
          scrollY
          refresherEnabled
          refresherTriggered={loading}
          onRefresherRefresh={this.onPullDownRefresh}
        >
          {list.map(item => {
            // 拼接完整的图片URL
            const coverUrl = item.CoverUrl && item.CoverUrl.startsWith('http')
              ? item.CoverUrl
              : (item.CoverUrl ? `${baseUrl}${item.CoverUrl}` : '')

            return (
              <View key={item.ID} className='activity-card' onClick={() => this.goToDetail(item.ID)}>
                <View className='card-image'>
                  {coverUrl ? (
                    <Image src={coverUrl} mode='aspectFill' className='image' />
                  ) : (
                    <View className='image-placeholder'>
                      <Text className='placeholder-text'>🎁</Text>
                    </View>
                  )}
                  <View className={`status-tag ${this.getStatusClass(item.Status)}`}>
                    {this.getStatusText(item.Status)}
                  </View>
                </View>

                <View className='card-content'>
                  <View className='card-header'>
                    <Text className='activity-name'>{item.Name}</Text>
                    <View
                      className={`favorite-icon ${item.IsFavorited ? 'favorited' : ''}`}
                      onClick={(e) => this.toggleFavorite(item, e)}
                    >
                      <Text>{item.IsFavorited ? '★' : '☆'}</Text>
                    </View>
                  </View>

                  <Text className='activity-desc'>{item.Description}</Text>

                  <View className='card-info'>
                    <View className='info-item'>
                      <Text className='icon'>📅</Text>
                      <Text className='text'>{item.StartTime?.substring(0, 10)}</Text>
                    </View>
                    <View className='info-item'>
                      <Text className='icon'>📍</Text>
                      <Text className='text'>{item.Location}</Text>
                    </View>
                  </View>

                  <View className='card-footer'>
                    <View className='price-section'>
                      <Text className='price'>¥{item.Price}</Text>
                      {item.OriginalPrice && (
                        <Text className='original-price'>¥{item.OriginalPrice}</Text>
                      )}
                    </View>
                    <View className='grab-info'>
                      <Text className='grab-count'>已抢 {item.GrabbedCount || 0}</Text>
                      <Text className='separator'>/</Text>
                      <Text className='total-count'>{item.TotalCount}</Text>
                    </View>
                  </View>
                </View>
              </View>
            )
          })}

          {list.length === 0 && !loading && (
            <View className='empty-state'>
              <Text className='empty-icon'>📭</Text>
              <Text className='empty-text'>暂无活动</Text>
            </View>
          )}
        </ScrollView>
        </View>
        {/* 我的按钮 */}
        <View className='my-btn' onClick={this.goToMy}>
          <Text className='my-icon'>👤</Text>
          <Text className='my-text'>我的</Text>
        </View>
      </View>

      {/* 详情弹框 */}
      {showDetailModal && modalDetail && (
        <View className='detail-modal' onClick={this.closeDetailModal}>
          <View className='modal-content' onClick={(e) => e.stopPropagation()}>
            {/* 关闭按钮 */}
            <View className='modal-close' onClick={this.closeDetailModal}>
              <Text className='close-icon'>✕</Text>
            </View>

            <ScrollView scrollY className='modal-scroll'>
              {/* 封面图 */}
              <View className='modal-cover'>
                {modalCoverUrl ? (
                  <Image src={modalCoverUrl} mode='aspectFill' className='cover-image' />
                ) : (
                  <View className='cover-placeholder'>
                    <Text className='placeholder-icon'>🎁</Text>
                  </View>
                )}
                <View className={`status-badge ${this.getStatusClass(modalDetail.Status)}`}>
                  {this.getStatusText(modalDetail.Status)}
                </View>
              </View>

              {/* 主要内容 */}
              <View className='modal-main'>
                {/* 标题 */}
                <Text className='modal-title'>{modalDetail.Name}</Text>

                {/* 价格 */}
                <View className='modal-price'>
                  <Text className='current-price'>¥{modalDetail.Price}</Text>
                  {modalDetail.OriginalPrice && (
                    <Text className='original-price'>¥{modalDetail.OriginalPrice}</Text>
                  )}
                </View>

                {/* 信息列表 */}
                <View className='modal-info'>
                  <View className='info-item'>
                    <Text className='icon'>📅</Text>
                    <Text className='label'>开始时间</Text>
                    <Text className='value'>{modalDetail.StartTime?.replace('T', ' ')}</Text>
                  </View>
                  <View className='info-item'>
                    <Text className='icon'>📅</Text>
                    <Text className='label'>结束时间</Text>
                    <Text className='value'>{modalDetail.EndTime?.replace('T', ' ')}</Text>
                  </View>
                  <View className='info-item'>
                    <Text className='icon'>📍</Text>
                    <Text className='label'>活动地点</Text>
                    <Text className='value'>{modalDetail.Location}</Text>
                  </View>
                  <View className='info-item'>
                    <Text className='icon'>🎫</Text>
                    <Text className='label'>名额</Text>
                    <Text className='value highlight'>{modalDetail.GrabbedCount || 0} / {modalDetail.TotalCount}</Text>
                  </View>
                </View>

                {/* 活动详情 */}
                <View className='modal-section'>
                  <Text className='section-title'>活动详情</Text>
                  <Text className='section-content'>{modalDetail.Description}</Text>
                </View>

                {/* 活动图片 */}
                {modalImages && modalImages.length > 0 && (
                  <View className='modal-section'>
                    <Text className='section-title'>活动图片</Text>
                    <View className='images-grid'>
                      {modalImages.map((img: string, idx: number) => (
                        <Image
                          key={idx}
                          src={img}
                          mode='aspectFill'
                          className='activity-image'
                          onClick={() => Taro.previewImage({
                            urls: modalImages,
                            current: img
                          })}
                        />
                      ))}
                    </View>
                  </View>
                )}

                {/* 客服联系 - 抢购成功后显示 */}
                {modalDetail.UserGrabbed && (
                  <View className='modal-section'>
                    <Text className='section-title'>客服联系</Text>
                    <View className='contact-btn' onClick={this.showCustomerService}>
                      <Text className='btn-text'>联系客服</Text>
                    </View>
                  </View>
                )}
              </View>
            </ScrollView>

            {/* 底部操作栏 */}
            <View className='modal-bottom'>
              <View
                className={`modal-grab-btn ${modalCanGrab ? 'active' : 'disabled'}`}
                onClick={modalCanGrab && !grabbing ? this.handleModalGrab : undefined}
              >
                <Text className='btn-text'>
                  {grabbing ? '抢购中...' :
                    modalDetail.UserGrabbed ? '已抢购' :
                      modalDetail.GrabbedCount >= modalDetail.TotalCount ? '名额已满' :
                        this.getStatusValue(modalDetail.Status) === 2 ? '已结束' :
                          this.getStatusValue(modalDetail.Status) === 0 ? '未开始' : '立即抢购'}
                </Text>
              </View>
            </View>
          </View>
        </View>
      )}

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
       </ConfigProvider>
    )
  }
}

export default ActivityIndex
