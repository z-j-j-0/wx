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
    this.loadType()
    console.log('Index>>', this.state.subscribe)
    if (this.state.subscribe == 0) {
      this.setState({
        visible1: true
      })
    }
    let params = getCurrentInstance().router?.params;
    console.log('componentDidMount-params>>', params)
    if (params?.tabData) {
      this.setState({
        tabValue: parseInt(params?.tabData)
      })
    }
  }

  onReachBottom() {
    this.loadData();
  }
  navTo = (data) => {
    Taro.navigateTo({ url: 'pages/chance/add?id=' + data + '&type=' + this.state.tabbarValue, })
  }
  loadType = () => {
    request(projecttypeListUrl, {}, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        let newList = rsp.Data.map(obj => {
          // 使用解构赋值来提取name属性，然后在新的对象中使用新的属性名Name  
          const { Text, Value, ...rest } = obj;
          return { ...rest, text: Text, value: Value };
        });
        this.setState({
          tabList: newList
        }, () => this.loadData()
        );
      }
    })
  }
  loadData = () => {
    let thisType = "Objective"
    thisType = this.state.tabList[this.state.tabValue].value
    // 行业 || 商业
    let thisAPI = businessopportunityListUrl
    let req = {
      Page: this.state.Page + 1,
      Limit: this.state.Limit,
      Type: thisType
    };
    this.setState({ showLoading: true });
    request(thisAPI, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({ showLoading: false, dataList: rsp.Data });
      }
    })
  }
  // 机会管理
  setTabValueChance = (data) => {
    this.setState({
      tabValue: data,
      dataList: []
    }, () => { this.loadData() })
  }
  setTabValue = (data) => {
    this.setState({
      tabValue: data,
      dataList: []
    }, () => { this.loadData() })
  }
  render() {
    let { tabValueChance, tabValue, tabValue1, tabbarValue, dataList, tabList, visible1 } = this.state
    return (
      <>
        <ConfigProvider>
          <Tabs
            value={tabValue}
            onChange={(value) => {
              this.setTabValue(value)
            }}
            style={{ marginBottom: '100px' }}
            activeType="card"
          >
            {tabList?.map((item, index) => (
              <Tabs.TabPane title={item.text} key={index}>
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
              </Tabs.TabPane>
            ))}
          </Tabs>
          <Button className='btn' onClick={() => this.navTo(null)}>
            新建
          </Button>
        </ConfigProvider>
      </>
    )
  }
}

