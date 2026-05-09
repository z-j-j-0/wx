import { Component } from 'react'
import Taro from "@tarojs/taro";
import Empty from '../../components/Empty';
import { Button,View } from '@tarojs/components'
import { ConfigProvider, Cell,  } from "@nutui/nutui-react-taro"
import { customerVisitListUrl } from "../../utils/apis";
import { request } from "../../utils/request";
import './index.scss'

interface PropsType {
}
interface StateType {
  showLoading: boolean,
  UserName: string,
  tabList: any,
  Page: number,
  Limit: number,
  PageCount: number,
  dataList: any,
  subscribe: any,
  visible1: boolean
}
export default class Index extends Component<PropsType, StateType> {
  constructor(props) {
    super(props);
    this.state = {
      showLoading: false,
      UserName: Taro.getStorageSync('UserName'),
      tabList: [],
      Page: 0,
      Limit: 500,
      PageCount: 1,
      dataList: [],
      visible1: false,
      subscribe: 0,
    };
  }
  componentDidMount() {
    this.loadData()
  }
  onReachBottom() {
    this.loadData();
  }
  navTo = (data) => {
      if (data == null) {
        Taro.navigateTo({ url: 'pages/visit/add?id=' + data })
      } else {
        Taro.navigateTo({ url: 'pages/visit/visitDetail?id=' + data })
      }
  }
  loadData = () => {
    let thisAPI = customerVisitListUrl
    let req = {
      Page: this.state.Page + 1,
      Limit: this.state.Limit,
    };
    this.setState({ showLoading: true });
    request(thisAPI, req, 'POST', true).then((rsp) => {
      console.log('loadData1-rsp>>', rsp)
      if (rsp?.Code == 0) {
        this.setState({ showLoading: false, dataList: rsp.Data });
      }
    })
  }
  render() {
    let {  dataList } = this.state
    return (
      <>
        <ConfigProvider>
          <View className='' style={{padding: '0 20px'}}>
          {dataList.length == 0 && <Empty />}
          {dataList?.map((x) => (
            <Cell.Group divider={true} key={x.ID} className='shadow-box'>
              <Cell title={x.Name} extra={x.CreateTime} onClick={() => this.navTo(x.ID)} />
            </Cell.Group>
          ))}
          </View>
          <Button className='btn' onClick={() => this.navTo(null)}>
            新建
          </Button>
        </ConfigProvider>
      </>
    )
  }
}

