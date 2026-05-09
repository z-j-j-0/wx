import { Component } from 'react'
import { getCurrentInstance } from "@tarojs/taro";
import { ConfigProvider, Form, Input, Row, Col, Steps, Step } from "@nutui/nutui-react-taro"
import { businessopportunityDetailsUrl, industryopportunityDetailsUrl } from "../../utils/apis";
import { request } from "../../utils/request";
import './detail.scss'

interface PropsType {
  // tabValue: number
}
interface StateType {
  showLoading: boolean,
  formData: any,
}
export default class Index extends Component<PropsType, StateType> {
  constructor(props) {
    super(props);
    this.state = {
      showLoading: false,
      formData: null
    };
  }
  componentDidMount() {
    this.loadData()
  }
  loadData = () => {
    let params = getCurrentInstance().router?.params;
    console.log(params)
    let thisAPI = businessopportunityDetailsUrl
    if (params?.type == '1') {
      thisAPI = industryopportunityDetailsUrl
    }
    let req = {
      id: 'params.id'
    };
    if (params?.id) {
      req.id = params.id
    }
    this.setState({ showLoading: true });
    request(thisAPI + '?id=' + params?.id, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({ showLoading: false, formData: rsp.Data });
      }
    })
  }
  render() {
    let { formData } = this.state
    console.log(formData)
    return (
      <>
        <ConfigProvider>
          {formData != null && <Form
            initialValues={formData}
          >
            <Form.Item
              label="名称"
              name='Name'
              rules={[{ required: true, message: '请输入名称' }]}
            >
              <Input placeholder="请输入名称" type="text" readOnly />
            </Form.Item>
            <Form.Item
              label='状态'
              name='TypeTxt'
              rules={[
                { required: true, message: '请输入状态' },
              ]}
            >
              <Input placeholder="请输入状态" type="text" readOnly />
            </Form.Item>
          </Form>}

          <Row type="flex" justify="center">
            <Col span="20">
              <Steps direction="vertical" value={formData?.Log.length}>
                {formData?.Log.map((item, index) => (
                  <Step
                    key={index}
                    value={index + 1}
                    title={item.CreateTime}
                    description={
                      <>
                        <p style={{ color: '#333' }}>{item.CreateBy}</p>
                        <p style={{ marginBottom: '10px' }}>备注：{item.Remark}</p>
                      </>
                    }
                  />
                ))}
              </Steps>
            </Col>
          </Row>
        </ConfigProvider>
      </>
    )
  }
}

