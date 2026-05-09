import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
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
  Popup,
  Steps,
  Step,
} from "@nutui/nutui-react-taro"
import {
  customerVisitDetailsUrl,
  customerVisitDoaddUrl,
  customerVisitDeleteUrl,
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
  visible1: boolean,
  type: any,
  pickerList: any,
  formData: any,
  visitData: Array<any>,
  visitChange: any,
  logData: any,
  btnLoading: boolean,
  settingData: any,
  changOne: any,
}
export default class Index extends Component<PropsType, StateType> {
  ImgUpload: any;
  constructor(props) {
    super(props);
    this.state = {
      changOne: null,
      showLoading: false,
      isNew: false,
      visible: false,// 新建||修改弹窗
      visible1: false,// 推进弹窗
      pickerList: [],
      type: false,
      formData: {
        CustomerTableId: {
          Text: '请选择客户',
        },
        UserId: {
          Text: '请选择拜访人',
        },
        Actual_UserId: {
          Text: '请选择实际拜访人',
        },
        Remark: '',
      },
      visitData: [],
      visitChange: {
        CustomerTableId: {
          Text: '请选择客户',
        },
        UserId: {
          Text: '请选择拜访人',
        },
        Actual_UserId: {
          Text: '请选择实际拜访人',
        },
        Remark: '',
      },
      logData: {
        ID: '',
        Files: [],
        Remark: '',
      },
      settingData: {},
      btnLoading: false
    };
  }
  componentDidMount() {
    this.loadSetting()
    let params = getCurrentInstance().router?.params;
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
    let thisAPI = customerVisitDetailsUrl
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
          formData: rsp.Data,
          visitData: rsp.Data.VisitsTableLog,
        });
      }
    })
  }
  changeFun = (e, key) => {
    let form = this.state.visitChange
    form[key] = e
    this.setState({
      visitChange: form
    })
  }
  changeFollow = (e) => {
    let newForm = this.state.logData
    newForm['Remark'] = e
    this.setState({
      logData: newForm
    })
  }
  onPickerChange = (key: string, val: { detail: { value: any } }) => {
    let form = { ...this.state.visitChange };
    form[key] = val.detail.value;
    this.setState({ visitChange: form });
  }
  // 新建 || 修改
  handleSubmit = () => {
    let formData = { ...this.state.visitChange };
    formData.CustomerTableId = this.state.formData.ID
    if (this.state.changOne != null) {
      formData.id = this.state.changOne.ID
    }
    if (formData.UserId.Text && formData.UserId.Text == "请选择拜访人") {
      Taro.showToast({ title: "请选择拜访人", icon: "none" });
      return;
    } else if (formData.UserId.Text && formData.UserId.Text != "请选择拜访人") {
      formData.UserId = formData.UserId.Value
    }

    if (formData.Actual_UserId.Text && formData.Actual_UserId.Text == "请选择实际拜访人") {
      Taro.showToast({ title: "请选择实际拜访人", icon: "none" });
      return;
    } else if (formData.Actual_UserId.Text && formData.Actual_UserId.Text != "请选择实际拜访人") {
      formData.Actual_UserId = formData.Actual_UserId.Value
    }

    console.log('handleSubmit1>>', formData)
    let api = customerVisitDoaddUrl
    setTimeout(() => {
      this.setState({ btnLoading: false });
      console.log('btnDisabled1', this.state.btnLoading)
    }, 2000);
    this.setState({ btnLoading: !this.state.btnLoading });
    request(api, formData, 'POST', true).then((rsp) => {
      if (rsp.Code == 0) {
        Taro.showToast({ icon: "success", title: "提交成功" });
        setTimeout(() => {
          Taro.redirectTo({
            url: 'pages/customer/index',
          })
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
        let thisAPI = customerVisitDeleteUrl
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
  setVisible = (key, data, choose) => {
    if (choose != null) {
      this.setState({
        ...this.state,
        [key]: data,
        changOne: choose,
        visitChange: choose
      })
    } else {
      this.setState({
        ...this.state,
        [key]: data,
        changOne: null,
      })
    }
  }
  closePop = () => {
    this.setVisible('visible', false, null)
  }
  // 切换Picker 
  confirmPicker = (key, keySel, val) => {
    let data = this.state.pickerList[keySel][val.detail.value]
    let thisForm = this.state.formData
    thisForm[key] = data
    this.setState({ formData: thisForm });
  }
  visitPicker = (key, keySel, val) => {
    let data = this.state.pickerList[keySel][val.detail.value]
    let thisForm = this.state.visitChange
    thisForm[key] = data
    this.setState({ visitChange: thisForm });
  }
  delCustomer = (data) => {
    Dialog.open('confirm', {
      title: '确认',
      content: '是否删除当前拜访记录',
      onConfirm: () => {
        Dialog.close('confirm')
        let req = {
          id: data
        };
        let thisAPI = customerVisitDeleteUrl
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
  render() {
    let { formData, isNew, btnLoading } = this.state
    return (
      <>
        <ConfigProvider>
          <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '0 24px', }}>
            {(formData.CustomerTableName != '' || isNew) &&
              <Form
                className='form-box'
                initialValues={formData}
              >
                {isNew ?
                  <Form.Item
                    label="联系人"
                    name='CustomerTableName'
                    rules={[{ required: true, message: '请输入联系人' }]}
                  >
                    <Input placeholder="请输入联系人" type="text" onChange={e => this.changeFun(e, 'CustomerTableName')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="联系人"
                    name='CustomerTableName'
                    rules={[{ required: true, message: '暂无名称' }]}
                  >
                    <View>{formData.CustomerTableName ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="联系方式"
                    name='CustomerTablePhone'
                    rules={[{ required: true, message: '请输入联系方式' }]}
                  >
                    <Input placeholder="请输入联系方式" type="text" onChange={e => this.changeFun(e, 'CustomerTablePhone')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="联系方式"
                    name='CustomerTablePhone'
                    rules={[{ required: true, message: '暂无联系方式' }]}
                  >
                    <View>{formData.CustomerTablePhone ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="拜访日期"
                    name='VisitDate'
                    rules={[{ required: true, message: '请输入拜访日期' }]}
                  >
                    <Input placeholder="请输入拜访日期" type="text" onChange={e => this.changeFun(e, 'VisitDate')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="拜访日期"
                    name='VisitDate'
                    rules={[{ required: true, message: '暂无拜访日期' }]}
                  >
                    <View>{formData.VisitDate ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="拜访地址"
                    name='Address'
                    rules={[{ required: true, message: '请输入拜访地址' }]}
                  >
                    <Input placeholder="请输入拜访地址" type="text" onChange={e => this.changeFun(e, 'Address')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="拜访地址"
                    name='Address'
                    rules={[{ required: true, message: '暂无拜访地址' }]}
                  >
                    <View>{formData.Address ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="拜访主题"
                    name='Visit_Theme'
                    rules={[{ required: true, message: '请输入拜访主题' }]}
                  >
                    <Input placeholder="请输入拜访日期" type="text" onChange={e => this.changeFun(e, 'Visit_Theme')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="拜访主题"
                    name='Visit_Theme'
                    rules={[{ required: true, message: '暂无拜访主题' }]}
                  >
                    <View>{formData.Visit_Theme ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="姓名"
                    name='Name'
                    rules={[{ required: true, message: '请输入姓名' }]}
                  >
                    <Input placeholder="请输入姓名" type="text" onChange={e => this.changeFun(e, 'UserId')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="姓名"
                    name='Name'
                    rules={[{ required: true, message: '暂无姓名' }]}
                  >
                    <View>{formData.UserId.Text ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="实际拜访日期"
                    name='Actual_VisitDate'
                    rules={[{ required: true, message: '请输入实际拜访日期' }]}
                  >
                    <Input placeholder="请输入实际拜访日期" type="text" onChange={e => this.changeFun(e, 'Actual_VisitDate')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="实际拜访日期"
                    name='Actual_VisitDate'
                    rules={[{ required: true, message: '暂无实际拜访日期' }]}
                  >
                    <View>{formData.Actual_VisitDate ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="拜访反馈"
                    name='FeedBack'
                    rules={[{ required: true, message: '请输入拜访反馈' }]}
                  >
                    <Input placeholder="请输入拜访反馈" type="text" onChange={e => this.changeFun(e, 'FeedBack')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="拜访反馈"
                    name='FeedBack'
                    rules={[{ required: true, message: '暂无拜访反馈' }]}
                  >
                    <View>{formData.FeedBack ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="下次拜访日期"
                    name='Next_Visit'
                    rules={[{ required: true, message: '请输入下次拜访日期' }]}
                  >
                    <Input placeholder="请输入下次拜访日期" type="text" onChange={e => this.changeFun(e, 'Next_Visit')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="下次拜访日期"
                    name='Next_Visit'
                    rules={[{ required: true, message: '暂无下次拜访日期' }]}
                  >
                    <View>{formData.Next_Visit ?? '暂无'}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="拜访备注"
                    name='Remark'
                    rules={[{ required: true, message: '请输入拜访备注' }]}
                  >
                    <Input placeholder="请输入拜访备注" type="text" onChange={e => this.changeFun(e, 'Remark')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="拜访备注"
                    name='Remark'
                    rules={[{ required: true, message: '暂无拜访备注' }]}
                  >
                    <View>{formData.Remark ?? '暂无'}</View>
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
              {/* <Col span="10">
                <Button onClick={this.delFun} block type="default" style={{ background: '#FFF' }}>
                  删除
                </Button>
              </Col> */}
              {/* <Col span="21">
                <Button onClick={() => this.setVisible('visible', true, null)} block type="primary">
                  拜访
                </Button>
              </Col> */}
              {/* <Col span="7">
                <Button onClick={() => this.setVisible('visible1', true)} block type="primary">
                  推进
                </Button>
              </Col> */}
            </Row>
          }

          <Dialog id="confirm" />
        </ConfigProvider>
      </>
    )
  }
}

