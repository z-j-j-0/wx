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
  customerDoaddUrl,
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
  visible1: boolean,
  type: any,
  pickerList: any,
  formData: any,
  logData: any,
  btnLoading: boolean,
  settingData: any,
}
export default class Index extends Component<PropsType, StateType> {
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
        CompanyInfoName: {
          Text: '请选择单位名称',
        },
        CustomersTypeTxt: {
          Text: '请选择客户档级',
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
  componentDidShow() {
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
    console.log(e, key)
    let { formData } = this.state
    formData[key] = e
    this.setState({
      ...this.state,
      formData
    })
    console.log('changeFun', this.state.formData)
  }
  changeFollow = (e) => {
    let newForm = this.state.logData
    newForm['Remark'] = e
    this.setState({
      logData: newForm
    })
  }
  // 上传附件
  onUpload = (name, data) => {
    let newForm = this.state[name]
    if (data.length > 0) {
      newForm.Files = data
      this.setState({
        ...this.state,
        [name]: newForm
      })
    } else {
      newForm.Files = []
      this.setState({
        ...this.state,
        [name]: newForm
      })
    }
  }
  // 提交附件时赋值
  fileFn = (key) => {
    console.log('fileFn>>', key)
    if (key == null || key == '') {
      return key
    } else if (key[0].FileId != undefined) {
      let newArr: any = []
      for (var i = 0; i < key.length; i++) {
        if (key[i].FileId) {
          newArr.push(key[i].FileId)
        } else {
          newArr.push(key[i])
        }
      }
      return newArr
    } else {
      return key
    }
  }
  // 新建 || 修改
  handleSubmit = () => {
    let formData = this.state.formData
    console.log('handleSubmit>>', formData)
    if (formData.CompanyInfoName.Text && formData.CompanyInfoName.Text == "请选择单位名称") {
      Taro.showToast({ title: "请选择单位名称", icon: "none" });
      return;
    } else if (formData.CompanyInfoName.Text && formData.CompanyInfoName.Text != "请选择单位名称") {
      formData.CompanyInfoId = formData.CompanyInfoName.Value
    }

    if (formData.CustomersTypeTxt.Text && formData.CustomersTypeTxt.Text == "请选择客户档级") {
      Taro.showToast({ title: "请选择客户档级", icon: "none" });
      return;
    } else if (formData.CustomersTypeTxt.Text && formData.CustomersTypeTxt.Text != "请选择客户档级") {
      formData.CustomersType = formData.CustomersTypeTxt.Value
    }

    console.log('handleSubmit1>>', formData)
    let api = customerDoaddUrl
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
            url: 'pages/customer/index',
          })
        }, 1000);
      }
    })
  }
  // 提交推进
  // followSubmit = () => {
  //   let params = getCurrentInstance().router?.params;
  //   console.log(params)
  //   console.log(this.state.logData)
  //   if (this.state.logData.Remark == "") {
  //     Taro.showToast({ title: "请输入推进内容", icon: "none" });
  //     return;
  //   }
  //   let api = customerDoaddUrl
  //   let req = {
  //     Remark: this.state.logData.Remark,
  //     LogFiles: this.fileFn(this.state.logData.Files),
  //     id: this.state.logData.ID,
  //     IndustryOpportunityId: params?.id
  //   };
  //   console.log('点击事件', req)
  //   this.setState({ showLoading: true });
  //   request(api, req, 'POST', true).then((rsp) => {
  //     console.log(rsp)
  //     this.setState({ showLoading: false });
  //     if (rsp.Code == 0) {
  //       Taro.showToast({ icon: "success", title: "提交成功" });
  //       setTimeout(() => {
  //         Taro.redirectTo({
  //           url: 'pages/customer/add?id=' + params?.id + '&type=' + params?.type,
  //         })
  //       }, 1000);
  //     }
  //   })
  // }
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
  // 重置新建
  resetFun = () => {
    const pages = getCurrentPages()
    const perpage = pages[pages.length - 1]
    perpage.onLoad()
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
  chooseLog = (key, data) => {
    console.log(key, data)
    if (key == 'change') {
      let newForm = this.state.logData
      newForm['ID'] = data.ID
      newForm['Files'] = data.LogFiles
      newForm['Remark'] = data.Remark
      this.setState({
        logData: newForm
      })
      this.setVisible('visible1', true)
    }
  }
  // 切换Picker 
  confirmPicker = (key, keySel, val) => {
    let data = this.state.pickerList[keySel][val.detail.value]
    let thisForm = this.state.formData
    thisForm[key] = data
    this.setState({ formData: thisForm });
  }
  navTo = (url, data) => {
    console.log('navTo>>', url, data)
    Taro.navigateTo({ url: url + data })
  }
  render() {
    let { formData, pickerList, isNew, visible, visible1, btnLoading } = this.state
    return (
      <>
        <ConfigProvider>
          {(formData?.Name != '' || isNew) &&
            <View>
              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>基础信息</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', padding: '0' }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >
                  {isNew ?
                    <Form.Item
                      label="单位名称"
                      name='CompanyInfoName'
                      rules={[{ required: true, message: '请输入单位' }]}
                      style={{ width: '75%', float: 'left' }}
                    >
                      <Picker mode='selector' range={pickerList.CompanyList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CompanyInfoName', 'CompanyList')} >
                        <View className='picker'>{formData?.CompanyInfoName?.Text ? formData.CompanyInfoName?.Text : formData.CompanyInfoName}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="单位名称"
                      name='CompanyInfoName'
                      rules={[{ required: true, message: '暂无单位' }]}
                      style={{ width: '75%', float: 'left' }}
                    >
                      <View>{formData.CompanyInfoName}</View>
                    </Form.Item>
                  }
                  <Button style={{ width: '20%', float: 'left', marginTop: '7px' }} onClick={() => this.navTo('pages/customer/unit?id=', null)}>新建</Button>

                  {isNew ?
                    <Form.Item
                      label="联系人"
                      name='Name'
                      rules={[{ required: true, message: '请输入联系人' }]}
                    >
                      <Input placeholder="请输入联系人" type="text" onChange={e => this.changeFun(e, 'Name')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="联系人"
                      name='Name'
                      rules={[{ required: true, message: '暂无名称' }]}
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
                      label="所在部门"
                      name='Department'
                      rules={[{ required: true, message: '请输入所在部门' }]}
                    >
                      <Input placeholder="请输入所在部门" type="text" onChange={e => this.changeFun(e, 'Department')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="所在部门"
                      name='Department'
                      rules={[{ required: true, message: '暂无所在部门' }]}
                    >
                      <View>{formData.Department}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="职位"
                      name='Position'
                      rules={[{ required: true, message: '请输入职位' }]}
                    >
                      <Input placeholder="请输入职位" type="text" onChange={e => this.changeFun(e, 'Position')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="职位"
                      name='Position'
                      rules={[{ required: true, message: '暂无职位' }]}
                    >
                      <View>{formData.Position}</View>
                    </Form.Item>
                  }
                </Form>
              </Cell>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>相关信息</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 100px', padding: '0' }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >

                  {isNew ?
                    <Form.Item
                      label="客户档级"
                      name='CustomersTypeTxt'
                      rules={[{ required: true, message: '请输入客户档级' }]}
                    >
                      <Picker mode='selector' range={pickerList.customerRankType} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CustomersTypeTxt', 'customerRankType')} >
                        <View className='picker'>{formData?.CustomersTypeTxt?.Text}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label="客户档级"
                      name='CustomersTypeTxt'
                      rules={[{ required: true, message: '暂无客户档级' }]}
                    >
                      <View>{formData?.CustomersTypeTxt?.Text ? formData?.CustomersTypeTxt?.Text : formData.CustomersTypeTxt}</View>
                    </Form.Item>
                  }


                  {isNew ?
                    <Form.Item
                      label="客户档案"
                      name='Customer_level'
                      rules={[{ required: true, message: '请输入客户档案' }]}
                    >
                      {/* <Input placeholder="请输入客户档案" type="text" onChange={e => this.changeFun(e, 'Customer_level')} /> */}
                      <TextArea placeholder='请输入客户档案' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Customer_level')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="客户档案"
                      name='Customer_level'
                      rules={[{ required: true, message: '暂无客户档案' }]}
                    >
                      <View>{formData.Customer_level}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='备注'
                      name='Remark'
                      rules={[
                        { required: true, message: '请输入备注' },
                      ]}
                      style={{ width: '100%' }}
                    >
                      <TextArea placeholder='请输入备注' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Remark')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='备注'
                      name='Remark'
                      rules={[
                        { required: true, message: '暂无备注' },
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
              {/* <Col span="7">
                <Button onClick={() => this.setVisible('visible1', true)} block type="primary">
                  推进
                </Button>
              </Col> */}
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
            <View className='' style={{ fontSize: '16px', margin: '5px 24px 0' }}>基础信息</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
              <Form
                initialValues={formData}
              >
                <Form.Item
                  label="单位名称"
                  name='CompanyInfoName'
                  rules={[{ required: true, message: '请输入单位名称' }]}
                >
                  <Picker mode='selector' range={pickerList.CompanyList} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CompanyInfoName', 'CompanyList')} >
                    <View className='picker'>{formData.CompanyInfoName?.Text ? formData.CompanyInfoName?.Text : formData.CompanyInfoName}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label="联系人"
                  name='Name'
                  rules={[{ required: true, message: '请输入联系人' }]}
                >
                  <Input placeholder="请输入联系人" type="text" onChange={e => this.changeFun(e, 'Name')} />
                </Form.Item>

                <Form.Item
                  label="联系方式"
                  name='Phone'
                  rules={[{ required: true, message: '请输入联系方式' }]}
                >
                  <Input placeholder="请输入联系方式" type="text" onChange={e => this.changeFun(e, 'Phone')} />
                </Form.Item>

                <Form.Item
                  label="所在部门"
                  name='Department'
                  rules={[{ required: true, message: '请输入所在部门' }]}
                >
                  <Input placeholder="请输入所在部门" type="text" onChange={e => this.changeFun(e, 'Department')} />
                </Form.Item>

                <Form.Item
                  label="职位"
                  name='Position'
                  rules={[{ required: true, message: '请输入职位' }]}
                >
                  <Input placeholder="请输入职位" type="text" onChange={e => this.changeFun(e, 'Position')} />
                </Form.Item>
              </Form>
            </Cell >

            <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>相关信息</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
              <Form
                initialValues={formData}
                style={{ width: '100%' }}
              >
                <Form.Item
                  label="客户档级"
                  name='CustomersTypeTxt'
                  rules={[{ required: true, message: '请输入客户档级' }]}
                >
                  <Picker mode='selector' range={pickerList.customerRankType} rangeKey='Text' onChange={this.confirmPicker.bind(this, 'CustomersTypeTxt', 'customerRankType')} >
                    <View className='picker'>{formData?.CustomersTypeTxt?.Text ? formData?.CustomersTypeTxt?.Text : formData.CustomersTypeTxt}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label="客户档案"
                  name='Customer_level'
                  rules={[{ required: true, message: '请输入客户档案' }]}
                >
                  {/* <Input placeholder="请输入客户档案" type="text" onChange={e => this.changeFun(e, 'Customer_level')} /> */}
                  <TextArea placeholder='请输入客户档案' showCount maxLength={200} rows={10} onChange={e => this.changeFun(e, 'Customer_level')} />
                </Form.Item>

                <Form.Item
                  label='备注'
                  name='Remark'
                  rules={[
                    { required: true, message: '请输入备注' },
                  ]}
                >
                  <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFun(e, 'Remark')} />
                </Form.Item>

                <Row type="flex" justify="center" gutter="20">
                  <Col span="21">
                    <Button onClick={this.handleSubmit} block type="primary">
                      提交修改
                    </Button>
                  </Col>
                </Row>

              </Form>
            </Cell >
          </Popup >


          {/* 推进弹窗 */}
          < Popup
            visible={visible1}
            position="top"
            onClose={() => {
              this.setVisible('visible1', false)
            }
            }

            lockScroll
            round={true}
          >
          </Popup>

          <Dialog id="confirm" />
        </ConfigProvider >
      </>
    )
  }
}

