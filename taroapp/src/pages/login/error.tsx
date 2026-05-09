import { Component } from 'react'
import Taro from "@tarojs/taro";
import { View, Text } from '@tarojs/components'
import {
  ConfigProvider,
  Button,
} from "@nutui/nutui-react-taro"
import './index.scss'

interface PropsType {
  showLoading: boolean
}
interface StateType {
  showLoading: boolean,
}
export default class Error extends Component<PropsType, StateType> {
  constructor(props) {
    super(props);
    this.state = {
      showLoading: false,
    };
  }

  componentDidMount(): void {
  }
  navTo = () => {
    Taro.navigateTo({ url: 'pages/login/index' })
  }
  render() {
    return (
      <ConfigProvider>
        <View className="nutui-react-demo">
          <View className="index">
            网络出错，请稍后重试。
          </View>

          <Button type="primary" onClick={() => this.navTo()}>
            <Text className='cuIcon-save' ></Text>重试
          </Button>
        </View>
      </ConfigProvider >
    )
  }
}

