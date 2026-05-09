import { Component } from 'react'
import Taro, { getCurrentInstance, getCurrentPages } from "@tarojs/taro";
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
  Popup
} from "@nutui/nutui-react-taro"
import {
  customerDetailsUrl,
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
  logData: any,
  btnLoading: boolean,
  settingData: any,
}
export default class Visit extends Component<PropsType, StateType> {
  ImgUpload: any;
  constructor(props) {
    super(props);
    this.state = {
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
        Name: '',
        Remark: '',
        // Log: [],
        // Files: [],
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
    let form = this.state.formData
    form[key] = e
    this.setState({
      formData: form
    })
    console.log('changeFun', this.state.formData)
  }
  onPickerChange(key, val) {
    let form = this.state.formData;
    form[key] = val.detail.value;
    this.setState({ formData: form });
  }
  // 新建 || 修改
  handleSubmit = () => {
    let formData = this.state.formData
    console.log('handleSubmit>>', formData)
    if (formData.CustomerTableId.Text && formData.CustomerTableId.Text == "请选择客户") {
      Taro.showToast({ title: "请选择客户", icon: "none" });
      return;
    } else if (formData.CustomerTableId.Text && formData.CustomerTableId.Text != "请选择客户") {
      formData.CustomerTableId = formData.CustomerTableId.Value
    }

    if (formData.UserId.Text && formData.UserId.Text == "请选择拜访人") {
      Taro.showToast({ title: "请选择拜访人", icon: "none" });
      return;
    } else if (formData.UserId.Text && formData.UserId.Text != "请选择拜访人") {
      formData.UserId = formData.UserId.Value
    }

    if (formData.Actual_UserId?.Text && formData.Actual_UserId?.Text == "请选择实际拜访人") {
      delete formData.Actual_UserId
    } else if (formData.Actual_UserId?.Text && formData.Actual_UserId?.Text != "请选择实际拜访人") {
      formData.Actual_UserId = formData.Actual_UserId?.Value
    }

    console.log('handleSubmit1>>', formData)
    let api = customerVisitDoaddUrl
    // formData.Files = this.fileFn(formData.Files)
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
            url: 'pages/index/index',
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
                url: 'pages/index/index',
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
  changeFollow = (e, key) => {
    let newForm = this.state.logData
    newForm[key] = e
    this.setState({
      ...this.state,
      logData: newForm
    })
  }
  // 切换Picker 
  confirmPicker = (key, keySel, val) => {
    let data = this.state.pickerList[keySel][val.detail.value]
    let thisForm = this.state.formData
    thisForm[key] = data
    this.setState({ formData: thisForm });
  }
  render() {
    let { formData, pickerList, isNew, btnLoading } = this.state
    console.log('formData>>', formData)
    return (
      <>
        <ConfigProvider>
          {(formData.Name != '' || isNew) &&
            <View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '24px', }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >
                  {isNew ?
                    <Form.Item
                      label="客户"
                      name='CustomerTableId'
                      rules={[{ required: true, message: '请输入客户' }]}
                    >
                      <Picker mode='selector' range={pickerList.customerTableList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CustomerTableId', 'customerTableList')} >
                        <View className='picker'>{formData.CustomerTableId?.Text ? formData.CustomerTableId?.Text : formData.CustomerTableId}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="客户"
                      name='CustomerTableId'
                      rules={[{ required: true, message: '暂无客户' }]}
                    >
                      <View>{formData.CustomerTableId}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="拜访人"
                      name='UserId'
                      rules={[{ required: true, message: '请输入拜访人' }]}
                    >
                      <Picker mode='selector' range={pickerList.userList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'UserId', 'userList')} >
                        <View className='picker'>{formData.UserId?.Text ? formData.UserId?.Text : formData.UserId}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="拜访人"
                      name='UserId'
                      rules={[{ required: true, message: '暂无拜访人' }]}
                    >
                      <View>{formData.UserId}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="拜访日期"
                      name='VisitDate'
                      rules={[{ required: true, message: '请输入拜访日期' }]}
                    >
                      <Picker mode='date' onChange={this.onPickerChange.bind(this, "VisitDate")}>
                        <View className='picker'>{formData.VisitDate?.split(' ')[0] || '请输入拜访日期'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="拜访日期"
                      name='VisitDate'
                      rules={[{ required: true, message: '暂无拜访日期' }]}
                    >
                      <View>{formData.VisitDate || '暂无拜访日期'}</View>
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
                      <View>{formData.Address}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="拜访主题"
                      name='Visit_Theme'
                      rules={[{ required: true, message: '请输入拜访主题' }]}
                    >
                      <Input placeholder="请输入拜访主题" type="text" onChange={e => this.changeFun(e, 'Visit_Theme')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="拜访主题"
                      name='Visit_Theme'
                      rules={[{ required: true, message: '暂无拜访主题' }]}
                    >
                      <View>{formData.Visit_Theme}</View>
                    </Form.Item>
                  }

                </Form>
              </Cell>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>如已拜访，可填写实际拜访情况：</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '10px 24px 100px', }}>
                <Form>

                  <View className='nut-cell nut-form-item' style={{ alignItems: 'flex-start' }}>
                    <View className='nut-cell-title nut-form-item-label'>是否已拜访</View>
                    <RadioGroup className='nut-cell-value' style={{ display: 'block' }}>
                      <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                        <Radio className='checkbox-list__checkbox' value='true' checked={formData.isFlag} onClick={e => this.changeFollow(true, 'isFlag')}>是</Radio>
                      </Label>
                      <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                        <Radio className='checkbox-list__checkbox' value='false' checked={!formData.isFlag} onClick={e => this.changeFollow(false, 'isFlag')}>否</Radio>
                      </Label>
                    </RadioGroup>
                  </View>

                  {isNew ?
                    <Form.Item
                      label="实际拜访人"
                      name='Actual_UserId'
                      rules={[{ message: '请输入实际拜访人' }]}
                    >
                      <Picker mode='selector' range={pickerList.userList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'Actual_UserId', 'userList')} >
                        <View className='picker'>{formData.Actual_UserId?.Text}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="实际拜访人"
                      name='Actual_UserId'
                      rules={[{ message: '暂无实际拜访人' }]}
                    >
                      <View>{formData.Actual_UserId?.Text ? formData.Actual_UserId?.Text : formData.Actual_UserId}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="实际拜访日期"
                      name='Actual_VisitDate'
                      rules={[{ message: '请输入实际拜访日期' }]}
                    >
                      <Picker mode='date' onChange={this.onPickerChange.bind(this, "Actual_VisitDate")}>
                        <View className='picker'>{formData.Actual_VisitDate?.split(' ')[0] || '请输入实际拜访日期'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="实际拜访日期"
                      name='Actual_VisitDate'
                      rules={[{ message: '暂无实际拜访日期' }]}
                    >
                      <View>{formData.Actual_VisitDate || '暂无实际拜访日期'}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="拜访反馈"
                      name='FeedBack'
                      rules={[{ message: '请输入拜访反馈' }]}
                    >
                      <Input placeholder="请输入拜访反馈" type="text" onChange={e => this.changeFun(e, 'FeedBack')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="拜访反馈"
                      name='FeedBack'
                      rules={[{ message: '暂无拜访反馈' }]}
                    >
                      <View>{formData.FeedBack}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="下次拜访日期"
                      name='Next_Visit'
                      rules={[{ message: '请输入下次拜访日期' }]}
                    >
                      <Picker mode='date' onChange={this.onPickerChange.bind(this, "Next_Visit")}>
                        <View className='picker'>{formData.Next_Visit?.split(' ')[0] || '请输入下次拜访日期'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="下次拜访日期"
                      name='Next_Visit'
                      rules={[{ message: '暂无下次拜访日期' }]}
                    >
                      <View>{formData.Next_Visit || '暂无下次拜访日期'}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='拜访备注'
                      name='Remark'
                      rules={[
                        { message: '请输入拜访备注' },
                      ]}
                      style={{ width: '100%' }}
                    >
                      <TextArea placeholder='请输入拜访备注' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Remark')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='拜访备注'
                      name='Remark'
                      rules={[
                        { message: '暂无拜访备注' },
                      ]}
                    >
                      <View>{formData.Remark}</View>
                    </Form.Item>
                  }

                </Form>
              </Cell>
            </View>
          }

          {/* 功能按钮 */}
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

          <Dialog id="confirm" />
        </ConfigProvider>
      </>
    )
  }
}

