import { Component } from 'react'
import Taro, { } from "@tarojs/taro";
import Empty from '../../components/Empty';
import { Button, View } from '@tarojs/components'
import { ConfigProvider, Cell } from "@nutui/nutui-react-taro"
import { dodaibanlistUrl } from "../../utils/apis";
import { request } from "../../utils/request";
import './index.scss'

interface PropsType {
  tabValue: number
}
interface StateType {
  tabValueChance: number,
  tabValue: number,
  tabValue1: number,
  tabbarValue: number,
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
      tabValueChance: 0,
      tabValue: 0,
      tabValue1: 0,
      tabbarValue: 0,// 底部功能下标
      showLoading: false,
      UserName: Taro.getStorageSync('UserName'),
      tabList: [],
      Page: 0,
      Limit: 200,
      PageCount: 1,
      dataList: [],
      visible1: false,
      subscribe: 0,
    };
  }
  componentDidMount() {
    this.loadData();
  }

  onReachBottom() {
    console.log('onReachBottom>>', this.state)
    this.loadData();
  }
  navTo = (data) => {
    console.log('navTo>>', data)
    Taro.navigateTo({ url: 'pages/visit/visitDetail?id=' + data })
  }
  loadData = () => {
    let thisAPI = dodaibanlistUrl
    let req = {
      Page: this.state.Page + 1,
      Limit: this.state.Limit,
    };
    this.setState({ showLoading: true });
    request(thisAPI, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({ showLoading: false, dataList: rsp.Data });
      }
    })
  }
  render() {
    let { dataList } = this.state
    return (
      <>
        <ConfigProvider style={{ width: 'calc(100% - 48px)', margin: '10px 24px' }}>
          {dataList.length == 0 && <Empty />}
          {dataList?.map((x) => (
            <Cell
              key={x.ID}
              onClick={() => this.navTo(x.ID)}
              title={x.CustomerTable_Name}
              description={x.Remark}
              extra={x.Department}
            />
          ))}
          {/* <Button className='btn' onClick={() => this.navTo(null)}>
            新建
          </Button> */}
        </ConfigProvider>
      </>
    )
  }
}

