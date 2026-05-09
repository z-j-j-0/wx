import { Component } from 'react'
import Taro, { getCurrentInstance, getCurrentPages } from "@tarojs/taro";
import { View, Picker } from '@tarojs/components'
// import ImgUpload from "../../components/ImgUpload";
import {
  ConfigProvider,
  Cell,
  Form,
  Button,
  Input,
  TextArea,
  Row,
  Col,
  Dialog,
  Popup
} from "@nutui/nutui-react-taro"
import {
  customerDetailsUrl,
  companyinfoDoaddUrl,
  customerDeleteUrl,
  settingtablistUrl
} from "../../utils/apis";
import { request } from "../../utils/request";
import './add.scss'

interface PropsType {
  tabValue: number
}
interface StateType {
  showLoading: boolean,
  isNew: boolean,
  visible: boolean,
  type: any,
  pickerList: any,
  formData: any,
  btnLoading: boolean,
}
export default class Index extends Component<PropsType, StateType> {
  ImgUpload: any;
  constructor(props) {
    super(props);
    this.state = {
      showLoading: false,
      isNew: false,
      visible: false,// 新建||修改弹窗
      pickerList: [],
      type: false,
      formData: {
        Name: '',
        Address: '',
        Type: {
          Text: '请选择类型',
        },
      },
      btnLoading: false
    };
  }
  componentDidMount() {
    console.log('componentDidMount')
    this.loadSetting()
    let params = getCurrentInstance().router?.params;
    console.log('params', params)
    if (params?.id == null || params?.id == 'null') {
      this.setState({ isNew: true });
    } else {
      this.loadData()
    }
  }
  loadSetting = () => {
    request(settingtablistUrl, '', 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({
          pickerList: rsp.Data
        });
      }
    })
  }
  loadData = () => {
    let params = getCurrentInstance().router?.params;
    let thisAPI = customerDetailsUrl
    let req = {
      id: ''
    };
    if (params?.id) {
      req.id = params.id
    }
    this.setState({ showLoading: true });
    request(thisAPI + '?id=' + params?.id, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({
          showLoading: false,
          formData: rsp.Data
        });
      }
    })
  }
  changeFun = (e, key) => {
    console.log(e, key)
    let { formData } = this.state
    formData[key] = e
    this.setState({
      ...this.state,
      formData
    })
    console.log('changeFun', this.state.formData)
  }
  // 新建 || 修改
  handleSubmit = () => {
    let formData = this.state.formData
    if (formData.Name && formData.Name == "请选择单位名称") {
      Taro.showToast({ title: "请选择单位名称", icon: "none" });
      return;
    }

    if (formData.Type.Text && formData.Type.Text == "请选择类型") {
      Taro.showToast({ title: "请选择类型", icon: "none" });
      return;
    } else if (formData.Type.Text && formData.Type.Text != "请选择类型") {
      formData.Type = formData.Type.Value
    }

    let api = companyinfoDoaddUrl
    setTimeout(() => {
      this.setState({ btnLoading: false });
    }, 2000);
    this.setState({ btnLoading: !this.state.btnLoading });
    request(api, formData, 'POST', true).then((rsp) => {
      if (rsp.Code == 0) {
        Taro.showToast({ icon: "success", title: "提交成功" });
        setTimeout(() => {
          Taro.navigateBack({
            delta: 1
          })
          // Taro.redirectTo({
          //   url: 'pages/customer/add',
          // })
        }, 1000);
      }
    })
  }
  // 删除
  delFun = () => {
    Dialog.open('confirm', {
      title: '确认',
      content: '是否删除当前项目',
      onConfirm: () => {
        Dialog.close('confirm')
        let params = getCurrentInstance().router?.params;
        let req = {
          id: ''
        };
        if (params?.id) {
          req.id = params.id
        }
        let thisAPI = customerDeleteUrl
        this.setState({ showLoading: true });
        request(thisAPI + '?id=' + req.id, req, 'POST', true).then((rsp) => {
          console.log(rsp)
          this.setState({ showLoading: false });
          if (rsp.Code == 0) {
            Taro.showToast({ icon: "success", title: "删除成功" });
            setTimeout(() => {
              Taro.redirectTo({
                url: 'pages/customer/index',
              })
            }, 1000);
          }
        })
      },
      onCancel: () => {
        Dialog.close('confirm')
      },
    })
  }
  // 打开 || 关闭弹窗
  setVisible = (key, data) => {
    this.setState({
      ...this.state,
      [key]: data
    })
  }
  closePop = () => {
    let params = getCurrentInstance().router?.params;
    Taro.redirectTo({
      url: 'pages/customer/add?id=' + params?.id + '&type=' + params?.type,
    })
    this.setVisible('visible', false)
  }
  // 切换Picker 
  confirmPicker = (key, keySel, val) => {
    let data = this.state.pickerList[keySel][val.detail.value]
    let thisForm = this.state.formData
    thisForm[key] = data
    this.setState({ formData: thisForm });
  }
  render() {
    let { formData, pickerList, isNew, visible, btnLoading } = this.state
    return (
      <>
        <ConfigProvider>
          <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '24px', }}>
            {(formData?.Name != '' || isNew) &&
              <Form
                className='form-box'
                initialValues={formData}
              >
                {isNew ?
                  <Form.Item
                    label="单位名称"
                    name='Name'
                    rules={[{ required: true, message: '请输入单位名称' }]}
                  >
                    <Input placeholder="请输入单位名称" type="text" onChange={e => this.changeFun(e, 'Name')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="单位名称"
                    name='Name'
                    rules={[{ required: true, message: '暂无单位名称' }]}
                  >
                    <View>{formData?.Name}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="地址"
                    name='Address'
                    rules={[{ required: true, message: '请输入地址' }]}
                  >
                    <Input placeholder="请输入地址" type="text" onChange={e => this.changeFun(e, 'Address')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="地址"
                    name='Address'
                    rules={[{ required: true, message: '暂无地址' }]}
                  >
                    <View>{formData.Address}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="类型"
                    name='Type'
                    rules={[{ required: true, message: '请输入类型' }]}
                  >
                    <Picker mode='selector' range={pickerList?.customerType} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'Type', 'customerType')} >
                      <View className='picker'>{formData?.Type?.Text}</View>
                    </Picker>
                  </Form.Item>
                  :
                  <Form.Item
                    label="类型"
                    name='Type'
                    rules={[{ required: true, message: '暂无类型' }]}
                  >
                    <View>{formData?.Type?.Text ? formData?.Type?.Text : formData.Type}</View>
                  </Form.Item>
                }

              </Form>
            }
          </Cell>

          {/* 功能按钮 */}
          {isNew ?
            <Row type="flex" justify="center" gutter="20" className='fixed-bottom'>
              <Col span="22">
                <Button
                  onClick={this.handleSubmit}
                  block type="primary"
                  loading={btnLoading}
                >
                  提交
                </Button>
              </Col>
            </Row>
            :
            <Row type="flex" justify="center" gutter="20" className='fixed-bottom'>
              <Col span="10">
                <Button onClick={this.delFun} block type="default" style={{ background: '#FFF' }}>
                  删除
                </Button>
              </Col>
              <Col span="10">
                <Button onClick={() => this.setVisible('visible', true)} block type="primary">
                  修改
                </Button>
              </Col>
            </Row>
          }

          {/* 修改弹窗 */}
          <Popup
            visible={visible}
            position="top"
            onClose={() => {
              this.closePop()
            }}            
            lockScroll
            round={true}
          >
            <Form
              initialValues={formData}
            >
              <Form.Item
                label="单位名称"
                name='Name'
                rules={[{ required: true, message: '请输入单位名称' }]}
              >
                <Picker mode='selector' range={pickerList?.CompanyList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'Name', 'CompanyList')} >
                  <View className='picker'>{formData.Name ? formData.Name : formData.Name}</View>
                </Picker>
              </Form.Item>

              <Form.Item
                label="地址"
                name='Address'
                rules={[{ required: true, message: '请输入地址' }]}
              >
                <Input placeholder="请输入地址" type="text" onChange={e => this.changeFun(e, 'Address')} />
              </Form.Item>

              <Form.Item
                label="类型"
                name='Type'
                rules={[{ required: true, message: '请输入类型' }]}
              >
                <Picker mode='selector' range={pickerList?.customerType} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'Type', 'customerType')} >
                  <View className='picker'>{formData?.Type?.Text ? formData?.Type?.Text : formData.Type}</View>
                </Picker>
              </Form.Item>

              <Row type="flex" justify="center" gutter="20">
                <Col span="21">
                  <Button onClick={this.handleSubmit} block type="primary">
                    提交修改
                  </Button>
                </Col>
              </Row>
            </Form>
          </Popup>



          <Dialog id="confirm" />
        </ConfigProvider>
      </>
    )
  }
}

