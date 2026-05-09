import Taro from '@tarojs/taro'
import { Component } from 'react'
import { View, ScrollView, Text } from '@tarojs/components'
import { request } from '../../utils/request'
import { activityMyFavoritesUrl, activityMyGrabsUrl } from '../../utils/apis'
import './my.scss'

interface PropsType {}
interface StateType {
  activeTab: 'favorites' | 'grabs'
  favorites: any[]
  grabs: any[]
  loading: boolean
}

class ActivityMy extends Component<PropsType, StateType> {
  constructor(props: PropsType) {
    super(props)
    this.state = {
      activeTab: 'favorites',
      favorites: [],
      grabs: [],
      loading: false
    }
  }

  componentDidMount() {
    this.loadFavorites()
  }

  onPullDownRefresh = () => {
    if (this.state.activeTab === 'favorites') {
      this.loadFavorites().then(() => {
        Taro.stopPullDownRefresh()
      })
    } else {
      this.loadGrabs().then(() => {
        Taro.stopPullDownRefresh()
      })
    }
  }

  loadFavorites = async () => {
    this.setState({ loading: true })

    try {
      const res = await request(activityMyFavoritesUrl, {}, 'POST')

      console.log('我的收藏返回：', res)

      if (res.Code === 0) {
        // 处理后端返回的数据结构
        const data = res.Data || []
        // 如果 Data 是对象且有 Items 属性
        const items = Array.isArray(data) ? data : (data.Items || [])
        this.setState({ favorites: items })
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

  loadGrabs = async () => {
    this.setState({ loading: true })

    try {
      const res = await request(activityMyGrabsUrl, {}, 'POST')

      console.log('我的抢购返回：', res)

      if (res.Code === 0) {
        // 处理后端返回的数据结构
        const data = res.Data || []
        // 如果 Data 是对象且有 Items 属性
        const items = Array.isArray(data) ? data : (data.Items || [])
        this.setState({ grabs: items })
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

  switchTab = (tab: 'favorites' | 'grabs') => {
    if (tab === this.state.activeTab) return

    this.setState({ activeTab: tab })
    if (tab === 'favorites' && this.state.favorites.length === 0) {
      this.loadFavorites()
    } else if (tab === 'grabs' && this.state.grabs.length === 0) {
      this.loadGrabs()
    }
  }

  goToDetail = (id: string) => {
    Taro.navigateTo({ url: `/pages/activity/detail?id=${id}` })
  }

  getGrabStatusText = (status: number) => {
    switch (status) {
      case 0: return '已抢购'
      case 1: return '已取消'
      case 2: return '已完成'
      default: return ''
    }
  }

  getGrabStatusClass = (status: number) => {
    switch (status) {
      case 0: return 'status-success'
      case 1: return 'status-cancelled'
      case 2: return 'status-completed'
      default: return ''
    }
  }

  render() {
    const { activeTab, favorites, grabs, loading } = this.state
    const list = activeTab === 'favorites' ? favorites : grabs

    return (
      <View className='activity-my-page'>
        {/* 标签栏 */}
        <View className='tab-bar'>
          <View
            className={`tab-item ${activeTab === 'favorites' ? 'active' : ''}`}
            onClick={() => this.switchTab('favorites')}
          >
            <Text className='tab-text'>我的收藏</Text>
            {activeTab === 'favorites' && <View className='tab-indicator' />}
          </View>
          <View
            className={`tab-item ${activeTab === 'grabs' ? 'active' : ''}`}
            onClick={() => this.switchTab('grabs')}
          >
            <Text className='tab-text'>我的抢购</Text>
            {activeTab === 'grabs' && <View className='tab-indicator' />}
          </View>
        </View>

        {/* 列表内容 */}
        <ScrollView
          className='list-content'
          scrollY
          refresherEnabled
          refresherTriggered={loading}
          onRefresherRefresh={this.onPullDownRefresh}
        >
          {list.map(item => (
            <View key={item.ID || item.ActivityId} className='list-item' onClick={() => this.goToDetail(item.ActivityId || item.ID)}>
              <View className='item-header'>
                <Text className='item-title'>{item.ActivityName || item.Name}</Text>
                {activeTab === 'grabs' && (
                  <View className={`status-badge ${this.getGrabStatusClass(item.Status)}`}>
                    {this.getGrabStatusText(item.Status)}
                  </View>
                )}
              </View>

              <Text className='item-desc'>{item.Description}</Text>

              <View className='item-info'>
                <View className='info-row'>
                  <Text className='info-icon'>📅</Text>
                  <Text className='info-text'>{item.StartTime?.substring(0, 10)}</Text>
                </View>
                <View className='info-row'>
                  <Text className='info-icon'>💰</Text>
                  <Text className='info-text price'>¥{item.Price}</Text>
                </View>
              </View>

              {activeTab === 'grabs' && item.GrabTime && (
                <Text className='item-time'>抢购时间：{item.GrabTime?.replace('T', ' ')}</Text>
              )}

              {activeTab === 'favorites' && item.FavoriteTime && (
                <Text className='item-time'>收藏时间：{item.FavoriteTime?.replace('T', ' ')}</Text>
              )}
            </View>
          ))}

          {list.length === 0 && !loading && (
            <View className='empty-state'>
              <Text className='empty-icon'>📭</Text>
              <Text className='empty-text'>暂无{activeTab === 'favorites' ? '收藏' : '抢购'}</Text>
            </View>
          )}
        </ScrollView>
      </View>
    )
  }
}

export default ActivityMy
