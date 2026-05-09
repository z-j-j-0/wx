import { Component } from 'react'
import Taro, { getCurrentInstance, getCurrentPages } from "@tarojs/taro";
import {
  View,
  Picker,
  Label,
  RadioGroup,
  Radio,
} from '@tarojs/components'
import ImgUpload from "../../components/ImgUpload";
import {
  ConfigProvider,
  Cell,
  Form,
  Button,
  Input,
  TextArea,
  Row,
  Col,
  Steps,
  Step,
  Dialog,
  Popup,
  // Radio
} from "@nutui/nutui-react-taro"
import {
  businessopportunityDetailsUrl,
  industryopportunityDetailsUrl,
  businessopportunityAddUrl,
  businessopportunityDeleteUrl,
  industryopportunityDeleteUrl,
  businessopportunityUpdatelogUrl,
  settingtablistUrl
} from "../../utils/apis";
import { formatDate } from "../../utils/util";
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
  // pickerList: any,
  pickerList1: any,
  formData: any,
  logData: any,
  btnLoading: boolean,
}
export default class Index extends Component<PropsType, StateType> {
  ImgUpload: any;
  constructor(props) {
    let params = getCurrentInstance().router?.params;
    super(props);
    let d = new Date();
    let date = formatDate(d, "YYYY-MM-dd ");
    this.state = {
      showLoading: false,
      isNew: false,
      visible: false,// 新建弹窗
      visible1: false,// 推进弹窗
      type: params?.type,// 行业 || 商业
      // pickerList: [],
      pickerList1: [],
      formData: {
        Name: '',
        Type: '',
        Remark: '',
        Log: [],
        Files: [],
      },
      logData: {
        ID: '',
        UserId: {
          Text: null,
          Value: null
        },
        RecordTime: date,
        isFlag: false,
        Files: [],
        Remark: '',
      },
      btnLoading: false
    };
  }
  componentDidMount() {
    // this.loadType()
    this.loadSetting()
    let params = getCurrentInstance().router?.params;
    if (params?.id == null || params?.id == 'null') {
      this.setState({ isNew: true });
    } else {
      this.loadData()
    }
  }
  // loadType = () => {
  //   let params = getCurrentInstance().router?.params;
  //   let getType = '0'
  //   if (params?.type) {
  //     getType = params.type
  //   }
  //   request(projecttypeListUrl, {}, 'POST', true).then((rsp) => {
  //     if (rsp?.Code == 0) {
  //       let newList = rsp.Data.map(obj => {
  //         // 使用解构赋值来提取name属性，然后在新的对象中使用新的属性名Name  
  //         const { Text, Value, ...rest } = obj;
  //         return { ...rest, text: Text, value: Value };
  //       });
  //       this.setState({ pickerList: newList, type: getType });
  //     }
  //   })
  // }
  loadSetting = () => {
    request(settingtablistUrl, '', 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({
          pickerList1: rsp.Data
        });
      }
    })
  }
  loadData = () => {
    let params = getCurrentInstance().router?.params;
    let thisAPI = businessopportunityDetailsUrl
    if (params?.type == '1') {
      thisAPI = industryopportunityDetailsUrl
    }
    let req = {
      id: ''
    };
    if (params?.id) {
      req.id = params.id
    }
    this.setState({ showLoading: true });
    request(thisAPI + '?id=' + params?.id, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        let logData = this.state.logData
        logData.UserId = rsp.Data.UserId
        this.setState({
          ...this.state,
          showLoading: false,
          formData: rsp.Data,
          logData
        });
      }
    })
  }
  changeFun = (e, key) => {
    let form = this.state.formData
    form[key] = e
    this.setState({
      ...this.state,
      formData: form
    })
  }
  changeFollow = (e, key) => {
    let newForm = this.state.logData
    if (key == 'RecordTime') {
      newForm[key] = e.detail.value
    } else {
      newForm[key] = e
    }
    this.setState({
      ...this.state,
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
    // setTimeout(() => {
    //   this.setState({ btnLoading: false });
    // }, 2000);
    // this.setState({ btnLoading: !this.state.btnLoading });

    let api = businessopportunityAddUrl
    let { formData } = this.state
    console.log('handleSubmit-formData>>', formData)
    if (formData.Name == "" || formData.Type == "" || formData.Remark == "") {
      Taro.showToast({ title: "请输入新建内容", icon: "none" });
      return;
    }
    formData.Files = this.fileFn(formData.Files)
    formData.id = formData.ID
    formData.Actual_UserId = formData.Actual_UserId.Value
    formData.UserId = formData.UserId.Value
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
  // 提交推进
  followSubmit = () => {
    let params = getCurrentInstance().router?.params;
    if (this.state.logData.RecordTheme == "") {
      Taro.showToast({ title: "请输入推进主题", icon: "none" });
      return;
    }
    console.log('followSubmit-logData>>', this.state)
    let api = businessopportunityUpdatelogUrl
    let req = {
      id: this.state.logData.ID,
      UserId: this.state.logData.UserId.Value,
      RecordTheme: this.state.logData.RecordTheme,
      RecordTime: this.state.logData.RecordTime,
      Effect: this.state.logData.Effect,
      FeedBack: this.state.logData.FeedBack,
      Remark: this.state.logData.Remark,
      isFlag: this.state.logData.isFlag,
      LogFiles: this.fileFn(this.state.logData.Files),
      IndustryOpportunityId: params?.id
    };
    this.setState({ showLoading: true });
    request(api, req, 'POST', true).then((rsp) => {
      console.log(rsp)
      this.setState({ showLoading: false });
      if (rsp.Code == 0) {
        Taro.showToast({ icon: "success", title: "提交成功" });
        setTimeout(() => {
          Taro.redirectTo({
            url: 'pages/chance/add?id=' + params?.id + '&type=' + params?.type,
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
        let thisAPI = businessopportunityDeleteUrl
        if (this.state.type == '1') {
          thisAPI = industryopportunityDeleteUrl
        }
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
      url: 'pages/chance/add?id=' + params?.id + '&type=' + params?.type,
    })
    this.setVisible('visible', false)
  }
  chooseLog = (key, data) => {
    console.log('chooseLog>>', key, data)
    if (key == 'change') {
      let newForm = this.state.logData
      newForm['ID'] = data.ID
      newForm['UserId'].Text = data.CreateBy
      newForm['UserId'].Value = data.UserId
      newForm['RecordTheme'] = data.RecordTheme
      newForm['RecordTime'] = data.RecordTime
      newForm['Effect'] = data.Effect
      newForm['FeedBack'] = data.FeedBack
      newForm['Remark'] = data.Remark
      newForm['Files'] = data.LogFiles
      newForm['isFlag'] = data.isFlag
      this.setState({
        logData: newForm
      })
      console.log('chooseLog>>', this.state.logData)
      this.setVisible('visible1', true)
    }
  }
  // Picker选择器
  onPickerChange(key, keySel, val) {
    let data = this.state.pickerList1[keySel][val.detail.value]
    let formData = this.state.formData;
    formData[key] = data
    this.setState({ formData });
  }
  // Picker选择器
  onPickerChange1(key, keySel, val) {
    let data = this.state.pickerList1[keySel][val.detail.value].Text
    let formData = this.state.formData;
    formData[key] = data
    this.setState({ formData });
  }
  // Picker选择器
  onPickerChange2(key, key1, keySel, val) {
    let data = this.state.pickerList1[keySel][val.detail.value]
    console.log(data)
    let formData = this.state.formData;
    formData[key] = data.Value
    formData[key1] = data.Text
    this.setState({ formData });
  }
  // Picker选择器
  onPickerFollow(key, keySel, val) {
    let data = this.state.pickerList1[keySel][val.detail.value]
    let logData = this.state.logData;
    logData[key] = data
    this.setState({ logData });
  }
  render() {
    let { formData, pickerList1, isNew, visible, visible1, logData, btnLoading } = this.state
    console.log('render-logData>>', logData)
    return (
      <>
        <ConfigProvider>
          {(formData.Name != '' || isNew) &&
            <View>
              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>基础信息</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >
                  {isNew ?
                    <Form.Item
                      label="机会名称"
                      name='Name'
                      rules={[{ required: true, message: '请输入机会名称' }]}
                    >
                      <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Name')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="机会名称"
                      name='Name'
                      rules={[{ required: true, message: '暂无机会名称' }]}
                    >
                      <View>{formData.Name}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='机会阶段'
                      name='Type'
                      rules={[
                        { required: true, message: '请输入机会阶段' },
                      ]}
                    >
                      <Picker mode='selector' range={pickerList1.projectStatic} rangeKey='Text' onChange={this.onPickerChange2.bind(this, "Type", "TypeTxt", "projectStatic")}>
                        <View className='picker'>{formData.TypeTxt ?? '请输入机会阶段'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label='机会阶段'
                      name='TypeTxt'
                      rules={[
                        { required: true, message: '暂无机会阶段' },
                      ]}
                    >
                      <Input placeholder="暂无机会阶段" type="text" readOnly />
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='机会档级'
                      name='IndustryType'
                      rules={[
                        { required: true, message: '请输入机会档级' },
                      ]}
                    >
                      <Picker mode='selector' range={pickerList1.customerRankType} rangeKey='Text' onChange={this.onPickerChange2.bind(this, "IndustryType", "IndustryTypeTxt", "customerRankType")}>
                        <View className='picker'>{formData.IndustryTypeTxt ?? '请输入机会档级'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label='机会档级'
                      name='IndustryTypeTxt'
                      rules={[
                        { required: true, message: '暂无机会档级' },
                      ]}
                    >
                      <Input placeholder="暂无机会档级" type="text" readOnly />
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='机会负责人'
                      name='UserId'
                      rules={[
                        { required: true, message: '请输入机会负责人' },
                      ]}
                    >
                      <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerChange.bind(this, "UserId", "userList")}>
                        <View className='picker'>{formData.UserId?.Text ?? '请输入机会负责人'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label='机会负责人'
                      name='UserId'
                      rules={[
                        { required: true, message: '暂无机会负责人' },
                      ]}
                    >
                      <View>{formData.UserId?.Text ?? '暂无机会负责人'}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='实际负责人'
                      name='Actual_UserId'
                      rules={[
                        { required: true, message: '请输入实际负责人' },
                      ]}
                    >
                      <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerChange.bind(this, "Actual_UserId", "userList")}>
                        <View className='picker'>{formData.Actual_UserId?.Text ?? '请输入实际负责人'}</View>
                      </Picker>
                    </Form.Item>
                    :
                    <Form.Item
                      label='实际负责人'
                      name='Actual_UserId'
                      rules={[
                        { required: true, message: '暂无实际负责人' },
                      ]}
                    >
                      <View>{formData.Actual_UserId?.Text ?? '暂无实际负责人'}</View>
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label="项目成员"
                      name='Members'
                      rules={[{ required: true, message: '请输入项目成员' }]}
                    >
                      <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Members')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label="项目成员"
                      name='Members'
                      rules={[{ required: true, message: '暂无项目成员' }]}
                    >
                      <View>{formData.Members ?? '暂无项目成员'}</View>
                    </Form.Item>
                  }
                </Form>
              </Cell>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>单位信息</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >
                  {isNew ?
                    <Form.Item
                      label='来源'
                      name='Source'
                      rules={[
                        { required: true, message: '请输入来源' },
                      ]}
                    >
                      {/* <Picker mode='selector' range={pickerList1.customerTableList} rangeKey='Text' onChange={this.onPickerChange1.bind(this, "Source", "customerTableList")}>
                        <View className='picker'>{formData.Source ?? '请输入来源'}</View>
                      </Picker> */}
                      <Input placeholder="请输入来源" type="text" onChange={e => this.changeFun(e, 'Source')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='来源'
                      name='Source'
                      rules={[
                        { required: true, message: '暂无来源' },
                      ]}
                    >
                      <Input placeholder="暂无来源" type="text" readOnly />
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='联系人'
                      name='CompanyName'
                      rules={[
                        { required: true, message: '请输入联系人' },
                      ]}
                    >
                      <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'CompanyName')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='联系人'
                      name='CompanyName'
                      rules={[
                        { required: true, message: '暂无联系人' },
                      ]}
                    >
                      <Input placeholder="暂无联系人" type="text" readOnly />
                    </Form.Item>
                  }

                  {isNew ?
                    <Form.Item
                      label='联系方式'
                      name='Phone'
                      rules={[
                        { required: true, message: '请输入联系方式' },
                      ]}
                    >
                      <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Phone')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='联系方式'
                      name='Phone'
                      rules={[
                        { required: true, message: '暂无联系方式' },
                      ]}
                    >
                      <Input placeholder="暂无联系方式" type="text" readOnly />
                    </Form.Item>
                  }
                </Form>
              </Cell>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>相关信息</View>
              <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
                <Form
                  className='form-box'
                  initialValues={formData}
                >
                  {isNew ?
                    <Form.Item
                      label='概要'
                      name='Remark'
                      rules={[
                        { required: true, message: '请输入概要' },
                      ]}
                      style={{ width: '100%' }}
                    >
                      <TextArea placeholder='请输入概要' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Remark')} />
                    </Form.Item>
                    :
                    <Form.Item
                      label='概要'
                      name='Remark'
                      rules={[
                        { required: true, message: '暂无概要' },
                      ]}
                    >
                      <View>{(formData?.Remark != null && formData?.Remark != '') ? formData?.Remark : '暂无概要'}</View>
                      {/* <TextArea placeholder='暂无概要' rows={10} onChange={e => this.changeFun(e, 'Remark')} readOnly /> */}
                    </Form.Item>
                  }

                  {isNew ? <ImgUpload
                    class=""
                    count={9}
                    title='附件'
                    onChange={this.onUpload.bind(this, 'formData')}
                    images={
                      (formData?.Files && formData?.Files?.map((x) => x)) || []
                    }
                    onRef={ref => { this.ImgUpload = ref }}
                    disabled={false}
                  />
                    :
                    formData.Files?.length > 0 && <ImgUpload
                      class=""
                      count={9}
                      title='附件'
                      onChange={this.onUpload.bind(this, 'formData')}
                      images={
                        (formData?.Files && formData?.Files?.map((x) => x)) || []
                      }
                      onRef={ref => { this.ImgUpload = ref }}
                    />
                  }
                </Form>
              </Cell >
            </View>
          }

          {/* 推进记录 */}
          {formData?.Log.length > 0 && <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>推进记录</View>}
          <Row type="flex" justify="center" style={{ marginBottom: '100px' }}>
            <Col span="20">
              <Steps direction="vertical" value={formData?.Log?.length}>
                {formData?.Log?.map((item, index) => (
                  <Step
                    className="mini"
                    key={index}
                    value={index + 1}
                    title={item.CreateTime}
                    description={
                      <>
                        <p style={{ color: '#333' }}>{item.CreateBy}</p>
                        <p style={{}}>是否已完成：{item?.isFlag ? '是' : '否'}</p>
                        <p style={{}}>概要：{item.Remark}</p>
                        {item.LogFiles?.length > 0 && <ImgUpload
                          count={9}
                          title='附件'
                          onChange={this.onUpload.bind(this, 'logData')}
                          images={
                            (item?.LogFiles && item?.LogFiles?.map((x) => x)) || []
                          }
                          onRef={ref => { this.ImgUpload = ref }}
                        />}
                        {/* <Button style={{ marginBottom: '10px' }} size="mini" onClick={() => this.chooseLog('delete', item)}>删除</Button> */}
                        <Button style={{ margin: '0 0 10px 10px' }} size="mini" type="primary" onClick={() => this.chooseLog('change', item)}>修改</Button>
                      </>
                    }
                  />
                ))}
              </Steps>
            </Col>
          </Row>
          {/* 功能按钮 */}
          {
            isNew ?
              <Row type="flex" justify="center" gutter="20" className='fixed-bottom'>
                <Col span="24">
                  <Button
                    onClick={this.handleSubmit}
                    block type="primary"
                    loading={btnLoading}
                  >
                    提交
                  </Button>
                </Col>
                {/* <Col span="8">
                <Button onClick={this.resetFun} block >
                  重置
                </Button>
              </Col> */}
              </Row>
              :
              <Row type="flex" justify="center" gutter="20" className='fixed-bottom'>
                <Col span="7">
                  <Button onClick={this.delFun} block type="default" style={{ background: '#FFF' }}>
                    删除
                  </Button>
                </Col>
                <Col span="7">
                  <Button onClick={() => this.setVisible('visible', true)} block type="primary">
                    修改
                  </Button>
                </Col>
                <Col span="7">
                  <Button onClick={() => this.setVisible('visible1', true)} block type="primary">
                    推进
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
            <View className='' style={{ fontSize: '16px', margin: '5px 24px 0' }}>基础信息</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
              <Form
                initialValues={formData}
                style={{ width: '100%' }}
              >
                <Form.Item
                  label="机会名称"
                  name='Name'
                  rules={[{ required: true, message: '请输入机会名称' }]}
                >
                  <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Name')} />
                </Form.Item>

                <Form.Item
                  label='机会阶段'
                  name='Type'
                  rules={[
                    { required: true, message: '请输入机会阶段' },
                  ]}
                >
                  <Picker mode='selector' range={pickerList1.projectStatic} rangeKey='Text' onChange={this.onPickerChange2.bind(this, "Type", "TypeTxt", "projectStatic")}>
                    <View className='picker'>{formData.TypeTxt}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label='机会档级'
                  name='IndustryType'
                  rules={[
                    { required: true, message: '请输入机会档级' },
                  ]}
                >
                  <Picker mode='selector' range={pickerList1.customerRankType} rangeKey='Text' onChange={this.onPickerChange2.bind(this, "IndustryType", "IndustryTypeTxt", "customerRankType")}>
                    <View className='picker'>{formData.IndustryTypeTxt ?? '请输入机会档级'}</View>
                  </Picker>
                </Form.Item>
                <Form.Item
                  label='机会负责人'
                  name='UserId'
                  rules={[
                    { required: true, message: '请输入机会负责人' },
                  ]}
                >
                  <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerChange.bind(this, "UserId", "userList")}>
                    <View className='picker'>{formData.UserId?.Text ?? '请输入机会负责人'}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label='实际负责人'
                  name='Actual_UserId'
                  rules={[
                    { required: true, message: '请输入实际负责人' },
                  ]}
                >
                  <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerChange.bind(this, "Actual_UserId", "userList")}>
                    <View className='picker'>{formData.Actual_UserId?.Text ?? '请输入实际负责人'}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label="项目成员"
                  name='Members'
                  rules={[{ required: true, message: '请输入项目成员' }]}
                >
                  <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Members')} />
                </Form.Item>

              </Form>
            </Cell >

            <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>单位信息</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', }}>
              <Form
                initialValues={formData}
                style={{ width: '100%' }}
              >
                <Form.Item
                  label='来源'
                  name='Source'
                  rules={[
                    { required: true, message: '请输入来源' },
                  ]}
                >
                  {/* <Picker mode='selector' range={pickerList1.customerTableList} rangeKey='Text' onChange={this.onPickerChange1.bind(this, "Source", "customerTableList")}>
                  <View className='picker'>{formData.Source ?? '请输入来源'}</View>
                </Picker> */}
                  <Input placeholder="请输入来源" type="text" onChange={e => this.changeFun(e, 'Source')} />
                </Form.Item>

                <Form.Item
                  label='联系人'
                  name='CompanyName'
                  rules={[
                    { required: true, message: '请输入联系人' },
                  ]}
                >
                  <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'CompanyName')} />
                </Form.Item>

                <Form.Item
                  label='联系方式'
                  name='Phone'
                  rules={[
                    { required: true, message: '请输入联系方式' },
                  ]}
                >
                  <Input placeholder="请输入机会名称" type="text" onChange={e => this.changeFun(e, 'Phone')} />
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
                  label='概要'
                  name='Remark'
                  rules={[
                    { required: true, message: '请输入概要' },
                  ]}
                  style={{ width: '100%' }}
                >
                  <TextArea placeholder='请输入概要' showCount maxLength={200} rows={18} onChange={e => this.changeFun(e, 'Remark')} />
                </Form.Item>

                <View className='img-box' style={{ width: 'calc(100% - 1rem)', margin: '0', boxShadow: 'none' }}>
                  <ImgUpload
                    class=""
                    count={9}
                    title='附件'
                    onChange={this.onUpload.bind(this, 'formData')}
                    images={
                      (formData.Files && formData.Files.map((x) => x)) || []
                    }
                    onRef={ref => { this.ImgUpload = ref }}
                    disabled={false}
                  />
                </View>
                <Row type="flex" justify="center" gutter="20">
                  <Col span="24">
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
            }}
            className='add-popup'
            lockScroll
            round={true}
          >
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', padding: 0, display: 'block' }}>
              <Cell.Group>
                <Cell title="推进主题" extra={
                  <Input placeholder="请输入推进主题" type="text" value={logData?.RecordTheme} onChange={e => this.changeFollow(e, 'RecordTheme')} />
                } />
                <Cell title="推进时间" extra={
                  <Picker mode='date' value={logData.RecordTime?.split(' ')[0]} onChange={e => this.changeFollow(e, 'RecordTime')}>
                    <View className='picker'>{logData.RecordTime?.split(' ')[0]}</View>
                  </Picker>
                } />
              </Cell.Group>
            </Cell>
            {/* <Form
              initialValues={logData}
              className='img-box'
            >
              <Form.Item
                label='推进主题'
                name='RecordTheme'
                rules={[
                  { required: true, message: '请输入推进主题' },
                ]}
              >
                <Input placeholder="请输入推进主题" type="text" onChange={e => this.changeFollow(e, 'RecordTheme')} />
              </Form.Item>

              <Form.Item
                label='推进时间'
                name='RecordTime'
                rules={[
                  { required: true, message: '请输入推进时间' },
                ]}
              >
                <Picker mode='date' value={logData.RecordTime?.split(' ')[0]} onChange={e => this.changeFollow(e, 'RecordTime')}>
                  <View className='picker'>{logData.RecordTime?.split(' ')[0]}</View>
                </Picker>
              </Form.Item>
            </Form> */}

            <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>如已推进，可填写实际推进情况：</View>
            <Cell className='br12box' style={{ width: 'calc(100% - 48px)', margin: '5px 24px 24px', padding: 0, display: 'block' }}>
              <Cell.Group>
                <Cell title="是否已完成" extra={
                  <RadioGroup className='nut-cell-value' style={{ display: 'block' }}>
                    <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                      <Radio className='checkbox-list__checkbox' value='true' checked={logData.isFlag} onClick={e => this.changeFollow(true, 'isFlag')}>是</Radio>
                    </Label>
                    <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                      <Radio className='checkbox-list__checkbox' value='false' checked={!logData.isFlag} onClick={e => this.changeFollow(false, 'isFlag')}>否</Radio>
                    </Label>
                  </RadioGroup>
                } />
                <Cell title="达成效果" extra={
                  <TextArea showCount maxLength={200} rows={10} value={logData?.Effect} onChange={e => this.changeFollow(e, 'Effect')} />
                } />
                <Cell title="完成反馈" extra={
                  <TextArea showCount maxLength={200} rows={10} value={logData?.FeedBack} onChange={e => this.changeFollow(e, 'FeedBack')} />
                } />
                <Cell title="概要" extra={
                  <TextArea showCount maxLength={200} rows={10} value={logData?.Remark} onChange={e => this.changeFollow(e, 'Remark')} />
                } />
                <View className='img-box' style={{ margin: '0', boxShadow: 'none' }}>
                  <ImgUpload
                    class=""
                    count={9}
                    title='附件'
                    onChange={this.onUpload.bind(this, 'logData')}
                    images={
                      (logData.Files && logData.Files.map((x) => x)) || []
                    }
                    onRef={ref => { this.ImgUpload = ref }}
                    disabled={false}
                  />
                </View>
              </Cell.Group>
            </Cell>


            {/* <Form
              initialValues={logData}
              className='img-box'
            >
              <View className='nut-cell nut-form-item' style={{ alignItems: 'flex-start' }}>
                <View className='nut-cell-title nut-form-item-label'>是否已完成</View>
                <RadioGroup className='nut-cell-value' style={{ display: 'block' }}>
                  <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                    <Radio className='checkbox-list__checkbox' value='true' checked={logData.isFlag} onClick={e => this.changeFollow(true, 'isFlag')}>是</Radio>
                  </Label>
                  <Label className='checkbox-list__label text-df radio_list' style={{ float: 'left', width: '50%' }}>
                    <Radio className='checkbox-list__checkbox' value='false' checked={!logData.isFlag} onClick={e => this.changeFollow(false, 'isFlag')}>否</Radio>
                  </Label>
                </RadioGroup>
              </View>

              <Form.Item
                label='达成效果'
                name='Effect'
                rules={[
                  { required: true, message: '请输入达成效果' },
                ]}
              >
                <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'Effect')} />
              </Form.Item>

              <Form.Item
                label='完成反馈'
                name='FeedBack'
                rules={[
                  { required: true, message: '请输入完成反馈' },
                ]}
              >
                <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'FeedBack')} />
              </Form.Item>

              <Form.Item
                label='概要'
                name='Remark'
                rules={[
                  { required: true, message: '请输入概要' },
                ]}
              >
                <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'Remark')} />
              </Form.Item>

              <View className='img-box' style={{ margin: '0', boxShadow: 'none' }}>
                <ImgUpload
                  class=""
                  count={9}
                  title='附件'
                  onChange={this.onUpload.bind(this, 'logData')}
                  images={
                    (logData.Files && logData.Files.map((x) => x)) || []
                  }
                  onRef={ref => { this.ImgUpload = ref }}
                  disabled={false}
                />
              </View>

            </Form> */}
            <Row type="flex" justify="center" gutter="20" style={{ marginBottom: '24px' }}>
              <Col span="21">
                <Button onClick={this.followSubmit} block type="primary">
                  提交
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

