import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
import {
  View,
  Picker,
  Label,
  RadioGroup,
  Radio,
} from '@tarojs/components'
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
  customerDetailsUrl,
  customerVisitDoaddUrl,
  customerVisitDeleteUrl,
  settingtablistUrl
} from "../../utils/apis";
import { request } from "../../utils/request";
import './visitDetail.scss'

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
  changeFollow = (e, key) => {
    let newForm = this.state.visitChange
    newForm[key] = e
    this.setState({
      ...this.state,
      visitChange: newForm
    })
    console.log('changeFollow>>', this.state.visitChange)
  }
  onPickerChange = (key: string, val: { detail: { value: any } }) => {
    let form = { ...this.state.visitChange };
    form[key] = val.detail.value;
    this.setState({ visitChange: form });
  }
  // 新建 || 修改
  handleSubmit = () => {
    let thisData = { ...this.state.visitChange };
    console.log('handleSubmit>>', this.state.visitChange)
    thisData.CustomerTableId = this.state.formData.ID
    if (this.state.changOne != null) {
      thisData.id = this.state.changOne.ID
    }
    if (thisData.UserId.Text && thisData.UserId.Text == "请选择拜访人") {
      Taro.showToast({ title: "请选择拜访人", icon: "none" });
      return;
    } else if (thisData.UserId.Text && thisData.UserId.Text != "请选择拜访人") {
      thisData.UserId = thisData.UserId.Value
    }
    if (JSON.stringify(thisData.Actual_UserId) == '{}') {
      Taro.showToast({ title: "请选择实际拜访人", icon: "none" });
      return;
    }
    if (thisData.Actual_UserId.Text && thisData.Actual_UserId.Text == "请选择实际拜访人") {
      Taro.showToast({ title: "请选择实际拜访人", icon: "none" });
      return;
    } else if (thisData.Actual_UserId.Text && thisData.Actual_UserId.Text != "请选择实际拜访人") {
      thisData.Actual_UserId = thisData.Actual_UserId.Value
    }

    let api = customerVisitDoaddUrl
    // thisData.Files = this.fileFn(thisData.Files)
    setTimeout(() => {
      this.setState({ btnLoading: false });
      console.log('btnDisabled1', this.state.btnLoading)
    }, 2000);
    this.setState({ btnLoading: !this.state.btnLoading });
    request(api, thisData, 'POST', true).then((rsp) => {
      if (rsp.Code == 0) {
        Taro.showToast({ icon: "success", title: "提交成功" });
        setTimeout(() => {
          Taro.redirectTo({
            url: 'pages/visit/list',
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
                url: 'pages/visit/list',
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
    console.log(key, data, choose)
    if (data) {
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
            Address: '',
          },
        })
      }
    } else {
      this.setState({
        ...this.state,
        [key]: data,
        changOne: null,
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
          Address: '',
        },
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
    console.log(data)
    Dialog.open('confirm', {
      title: '确认',
      content: '是否删除当前拜访记录',
      onConfirm: () => {
        Dialog.close('confirm')
        // let params = getCurrentInstance().router?.params;
        let req = {
          id: data
        };
        // if (params?.id) {
        //   req.id = params.id
        // }
        let thisAPI = customerVisitDeleteUrl
        this.setState({ showLoading: true });
        request(thisAPI + '?id=' + req.id, req, 'POST', true).then((rsp) => {
          console.log(rsp)
          this.setState({ showLoading: false });
          if (rsp.Code == 0) {
            Taro.showToast({ icon: "success", title: "删除成功" });
            setTimeout(() => {
              Taro.redirectTo({
                url: 'pages/visit/list',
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
    let { formData, visitData, visitChange, pickerList, isNew, visible, visible1, btnLoading } = this.state
    console.log('visitChange>>', visitChange)
    return (
      <>
        <ConfigProvider>
          <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '24px', }}>
            {(formData.Name != '' || isNew) &&
              <Form
                className='form-box'
                initialValues={formData}
              >
                {isNew ?
                  <Form.Item
                    label="客户"
                    name='Name'
                    rules={[{ required: true, message: '请选择客户' }]}
                  >
                    <Input placeholder="请输入客户" type="text" onChange={e => this.changeFun(e, 'Name')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="客户"
                    name='Name'
                    rules={[{ required: true, message: '请选择客户' }]}
                  >
                    <View>{formData.Name}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label="联系方式"
                    name='Phone'
                    rules={[{ required: true, message: '请输入联系方式' }]}
                  >
                    <Input placeholder="请输入联系方式" type="text" onChange={e => this.changeFun(e, 'Phone')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label="联系方式"
                    name='Phone'
                    rules={[{ required: true, message: '暂无联系方式' }]}
                  >
                    <View>{formData.Phone}</View>
                  </Form.Item>
                }
                {isNew ?
                  <Form.Item
                    label="客户档级"
                    name='CustomersTypeTxt'
                    rules={[{ required: true, message: '请输入客户档级' }]}
                  >
                    <Picker mode='selector' range={pickerList.customerRankType} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CustomersTypeTxt', 'customerRankType')} >
                      <View className='picker'>{formData.CustomersTypeTxt.Text}</View>
                    </Picker>
                  </Form.Item>
                  :
                  <Form.Item
                    label="客户档级"
                    name='CustomersTypeTxt'
                    rules={[{ required: true, message: '暂无客户档级' }]}
                  >
                    <View>{formData.CustomersTypeTxt?.Text ? formData.CustomersTypeTxt?.Text : formData.CustomersTypeTxt}</View>
                  </Form.Item>
                }
              </Form>
            }
          </Cell>

          {visitData.length > 0 &&
            <View style={{ width: 'calc(100% - 48px)', margin: '10px 24px 0', fontSize: '14px' }}>拜访记录：</View>
          }
          <View style={{ width: 'calc(100% - 48px)', margin: '10px 24px 0', }}>
            <Steps direction="vertical" value={1} dot>
              {visitData?.map((x, index) => (
                <Step
                  key={index}
                  value={index + 1}
                  description={
                    <>
                      <p style={{ color: '#000', fontSize: '14px' }}>拜访主题：{x.Visit_Theme || '无'}</p>
                      <p>拜访时间：{x.VisitDate?.split(' ')[0] || '无'}</p>
                      <p>拜访备注：{x?.Remark || '无'}</p>
                      <p>是否已拜访：{x?.isFlag ? '是' : '否'}</p>
                      <Button style={{ margin: '10px 10px 20px 0' }} size="mini" onClick={() => this.delCustomer(x.ID)}>删除</Button>
                      <Button style={{ margin: '10px 10px 20px 0' }} size="mini" onClick={() => this.setVisible('visible', true, x)} type="primary">修改</Button>
                    </>
                  }
                />
              ))}
            </Steps>
          </View>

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
              <Col span="21">
                <Button onClick={() => this.setVisible('visible', true, null)} block type="primary">
                  拜访
                </Button>
              </Col>
            </Row>
          }

          {/* 拜访弹窗 */}
          <Popup
            visible={visible}
            position="top"
            onClose={() => {
              this.closePop()
            }}
            className='visit-popup'
            lockScroll
            round={true}
          >
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', padding: 0, display: 'block' }}>
              <Cell.Group>
                <Cell title="拜访人" extra={
                  <Picker style={{}} mode='selector' range={pickerList.userList} rangeKey='Text' onChange={this.visitPicker.bind(this, 'UserId', 'userList')} >
                    <View className='picker'>{visitChange.UserId?.Text ? visitChange.UserId?.Text : visitChange.UserId}</View>
                  </Picker>
                } />
                <Cell title="拜访日期" extra={
                  <Picker style={{}} mode='date' value={visitChange.VisitDate?.split(' ')[0] || '请输入拜访日期'} onChange={this.onPickerChange.bind(this, "VisitDate")}>
                    <View className='picker'>{visitChange.VisitDate?.split(' ')[0] || '请输入拜访日期'}</View>
                  </Picker>
                } />
                <Cell title="拜访地址" extra={
                  <Input style={{ padding: 0 }} placeholder="请输入拜访地址" type="text" onChange={e => this.changeFun(e, 'Address')} value={visitChange?.Address} />
                } />
                <Cell title="拜访主题" extra={
                  <Input style={{ padding: 0 }} placeholder="请输入拜访主题" type="text" onChange={e => this.changeFun(e, 'Visit_Theme')} value={visitChange?.Visit_Theme} />
                } />
              </Cell.Group>
            </Cell>

            <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>如已拜访，可填写实际拜访情况：</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', padding: 0, display: 'block', }}>
              <Cell.Group>
                <Cell title="实际拜访人" extra={
                  <Picker mode='selector' range={pickerList.userList} rangeKey='Text' onChange={this.visitPicker.bind(this, 'Actual_UserId', 'userList')} >
                    <View className='picker'>{visitChange?.Actual_UserId?.Text ? visitChange.Actual_UserId?.Text : '请选择实际拜访人'}</View>
                  </Picker>
                } />
                <Cell title="实际拜访日期" extra={
                  <Picker mode='date' value={visitChange.Actual_VisitDate?.split(' ')[0] || '请输入实际拜访日期'} onChange={this.onPickerChange.bind(this, "Actual_VisitDate")}>
                    <View className='picker'>{visitChange.Actual_VisitDate?.split(' ')[0] || '请输入实际拜访日期'}</View>
                  </Picker>
                } />
                <Cell title="是否已拜访" extra={
                  <RadioGroup className='nut-cell-value' style={{ display: 'block' }}>
                    <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                      <Radio className='checkbox-list__checkbox' value='true' checked={visitChange.isFlag} onClick={e => this.changeFollow(true, 'isFlag')}>是</Radio>
                    </Label>
                    <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                      <Radio className='checkbox-list__checkbox' value='false' checked={!visitChange.isFlag} onClick={e => this.changeFollow(false, 'isFlag')}>否</Radio>
                    </Label>
                  </RadioGroup>
                } />
                <Cell title="下次拜访日期" extra={
                  <Picker mode='date' value={visitChange.Next_Visit?.split(' ')[0] || '请输入下次拜访日期'} onChange={this.onPickerChange.bind(this, "Next_Visit")}>
                    <View className='picker'>{visitChange.Next_Visit?.split(' ')[0] || '请输入下次拜访日期'}</View>
                  </Picker>
                } />
                <Cell title="拜访反馈" extra={
                  <TextArea style={{ padding: 0 }} placeholder='请输入拜访反馈' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'FeedBack')} value={visitChange?.FeedBack} />
                } />
                <Cell title="拜访备注" extra={
                  <TextArea style={{ padding: 0 }} placeholder='请输入拜访备注' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Remark')} value={visitChange?.Remark} />
                } />
              </Cell.Group>
            </Cell>

            <Row type="flex" justify="center" gutter="20" style={{ marginBottom: '24px' }}>
              <Col span="21">
                <Button onClick={this.handleSubmit} block type="primary">
                  提交拜访
                </Button>
              </Col>
            </Row>
          </Popup>

          <Dialog id="confirm" />
        </ConfigProvider >
      </>
    )
  }
}

