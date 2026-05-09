import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
import Empty from '../../components/Empty';
import { Button, View } from '@tarojs/components'
import { ConfigProvider, Cell, Tabs, Tabbar, Dialog, Avatar, Row, Col } from "@nutui/nutui-react-taro"
import { ShoppingCheck, Home, User } from '@nutui/icons-react-taro'
import { businessopportunityListUrl, industryopportunityListUrl, projecttypeListUrl, customerListUrl, customerVisitListUrl } from "../../utils/apis";
import { request, updateToken } from "../../utils/request";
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
      tabList: [
        { Selected: false, Disabled: false, Text: "可争取", Value: "FollowUp" },
        { Selected: false, Disabled: false, Text: "可推进", Value: "Landing" },
        { Selected: false, Disabled: false, Text: "可落地", Value: "Execute" }
      ],
      Page: 0,
      Limit: 20,
      PageCount: 1,
      dataList: [],
      visible1: false,
      subscribe: 0,
    };
  }
  componentDidMount() {
    let params = getCurrentInstance().router?.params;
    console.log('plan-params>>', params)
    if (params?.tabData) {
      this.setState({
        tabValue: parseInt(params?.tabData)
      })
    }
    this.resetData();
  }

  onReachBottom() {
    console.log('onReachBottom>>', this.state.tabValue)
    this.loadData();
  }
  resetData() {
    this.setState(
      {
        Page: 0,
        Limit: 50,
        PageCount: 1,
        dataList: []
      },
      this.loadData
    )
  }
  navTo = (data) => {
    Taro.navigateTo({ url: 'pages/chance/add?id=' + data + '&type=' + this.state.tabbarValue, })
  }
  loadData = () => {
    if (this.state.Page >= this.state.PageCount) {
      return
    }
    let thisType = "Objective"
    thisType = this.state.tabList[this.state.tabValue].Value
    // 行业 || 商业
    let thisAPI = businessopportunityListUrl
    let req = {
      Page: this.state.Page + 1,
      Limit: this.state.Limit,
    };
    this.setState({ showLoading: true });
    request(thisAPI, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({
          showLoading: false,
          Page: rsp.Page,
          PageCount: rsp.PageCount,
          dataList: this.state.dataList.concat(rsp.Data),
        });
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
            <Cell.Group divider={true} key={x.ID} className='shadow-box'>
              <Cell onClick={() => this.navTo(x.ID)}>
                <Row>
                  <Col span="18">
                    {x.Name}
                  </Col>
                  <Col span="6" style={{ textAlign: 'right' }}>
                    {x.TypeTxt}
                  </Col>
                </Row>
              </Cell>
              <Cell onClick={() => this.navTo(x.ID)}>
                <View>
                  {x.CreateTime}
                </View>
              </Cell>
            </Cell.Group>
          ))}
          {/* <Button className='btn' onClick={() => this.navTo(null)}>
            新建
          </Button> */}
        </ConfigProvider>
      </>
    )
  }
}

