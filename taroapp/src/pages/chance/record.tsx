import { Component } from 'react'
import Taro from "@tarojs/taro";
import Empty from '../../components/Empty';
import { Button } from '@tarojs/components'
import { ConfigProvider, Cell, Row, Col, Ellipsis } from "@nutui/nutui-react-taro"
// import { ShoppingCheck, Home, User } from '@nutui/icons-react-taro'
import { businessopportunityListlogUrl } from "../../utils/apis";
import { request } from "../../utils/request";
import './index.scss'

interface PropsType {
}
interface StateType {
  tabValue1: number,
  showLoading: boolean,
  UserName: string,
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
      tabValue1: 0,
      showLoading: false,
      UserName: Taro.getStorageSync('UserName'),
      Page: 0,
      Limit: 20,
      PageCount: 1,
      dataList: [],
      visible1: false,
      subscribe: 0,
    };
  }
  componentDidMount() {
    this.resetData();
  }

  onReachBottom() {
    this.loadData();
  }
  resetData() {
    this.setState(
      {
        Page: 0,
        Limit: 10,
        PageCount: 1,
        dataList: []
      },
      this.loadData
    )
  }
  navTo = (data) => {
    Taro.navigateTo({ url: 'pages/chance/detail?id=' + data })
  }
  loadData = () => {
    if (this.state.Page >= this.state.PageCount) {
      return
    }
    let req = {
      Page: this.state.Page + 1,
      Limit: this.state.Limit,
    };
    this.setState({ showLoading: true });
    request(businessopportunityListlogUrl, req, 'POST', true).then((rsp) => {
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
              <Cell align="center" onClick={() => this.navTo(x.ID)}>
                <Row>
                  <Col span="16">
                    {x.RecordTheme}
                  </Col>
                  <Col span="8" style={{ textAlign: 'right' }}>
                    <Button
                      size="mini"
                      type={x.isFlag == true ? 'default' : 'warn'}
                      style={{borderRadius: '10px',height: '20px',lineHeight: '20px'}}
                    >{x.isFlag == true ? '已推进' : '待推进'}</Button>
                  </Col>
                </Row>
              </Cell>
              <Cell style={{ paddingTop: '0' }} onClick={() => this.navTo(x.ID)}>
                {x.RecordTime.split(' ')[0]}
              </Cell>
            </Cell.Group>
          ))}
          <Button className='btn' onClick={() => this.navTo(null)}>
            新建
          </Button>
        </ConfigProvider>
      </>
    )
  }
}

