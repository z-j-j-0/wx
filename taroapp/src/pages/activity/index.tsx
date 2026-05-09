import Taro from '@tarojs/taro'
import { Component } from 'react'
import { View, ScrollView, Image, Text, Input } from '@tarojs/components'
import { request } from '../../utils/request'
import { activityListUrl, activityFavoriteUrl, baseUrl } from '../../utils/apis'
import './index.scss'

interface PropsType {}
interface StateType {
  list: any[]
  loading: boolean
  keyword: string
  showFavoritesOnly: boolean
}

class ActivityIndex extends Component<PropsType, StateType> {
  constructor(props: PropsType) {
    super(props)
    this.state = {
      list: [],
      loading: false,
      keyword: '',
      showFavoritesOnly: false
    }
  }

  componentDidMount() {
    this.loadList()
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
        this.setState({ list: res.Items || [] })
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

  render() {
    const { list, loading, showFavoritesOnly } = this.state

    return (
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
    )
  }
}

export default ActivityIndex
