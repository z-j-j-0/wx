import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
import ImgUpload from "../../components/ImgUpload";
import { View, Picker } from '@tarojs/components'
import {
  ConfigProvider,
  Form,
  Input,
  Radio,
  Row,
  Col,
  Button,
  TextArea
} from "@nutui/nutui-react-taro"
import {
  businessopportunityUpdatelogdetailsUrl,
  businessopportunityUpdatelogUrl,
  settingtablistUrl,
  businessopportunityListUrl
} from "../../utils/apis";
import { formatDate } from "../../utils/util";
import { request } from "../../utils/request";
import './add.scss'

interface PropsType {
  // tabValue: number
}
interface StateType {
  showLoading: boolean,
  pickerList1: any,
  pickerList: any,
  logData: any,
  isNew: boolean,
}
export default class Index extends Component<PropsType, StateType> {
  ImgUpload: any;
  constructor(props) {
    super(props);
    let d = new Date();
    let date = formatDate(d, "YYYY-MM-dd ");
    this.state = {
      showLoading: false,
      pickerList1: [],
      pickerList: [],
      isNew: false,
      logData: {
        id: '',
        UserId: {
          Text: null,
          Value: null
        },
        RecordTime: date,
        isFlag: false,
        LogFiles: [],
        Remark: '',
      },
    };
  }
  componentDidMount() {
    this.loadSetting()
    this.loadChange()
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
          pickerList1: rsp.Data
        });
      }
    })
  }
  loadChange = () => {
    let req = {
      Page: 1,
      Limit: 200,
    };
    request(businessopportunityListUrl, req, 'POST', true).then((rsp) => {
      if (rsp?.Code == 0) {
        this.setState({
          pickerList: rsp.Data
        });
      }
    })
  }
  loadData = () => {
    let params = getCurrentInstance().router?.params;
    console.log('params>>', params)
    if (params?.id != null && params?.id != 'null') {
      let thisAPI = businessopportunityUpdatelogdetailsUrl
      let req = {
        id: params.id
      };
      this.setState({ showLoading: true });
      request(thisAPI + '?id=' + params?.id, req, 'POST', true).then((rsp) => {
        if (rsp?.Code == 0) {
          this.setState({
            showLoading: false,
            logData: rsp.Data
          });
        }
      })
    }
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
  // Picker选择器
  onPickerFollow(key, keySel, val) {
    console.log('key>>', key)
    console.log('keySel>>', keySel)
    console.log('val>>', val)
    let data = this.state.pickerList1[keySel][val.detail.value]
    let logData = this.state.logData;
    logData[key] = data
    this.setState({ logData });
  }
  // 上传附件
  onUpload = (name, data) => {
    let newForm = this.state[name]
    if (data?.length > 0) {
      newForm.LogFiles = data
      this.setState({
        ...this.state,
        [name]: newForm
      })
    } else {
      newForm.LogFiles = []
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
  // 提交推进
  followSubmit = () => {
    let params = getCurrentInstance().router?.params;
    if (this.state.logData.RecordTheme == "") {
      Taro.showToast({ title: "请输入推进主题", icon: "none" });
      return;
    }
    console.log('followSubmit-logData>>', this.state)
    let api = businessopportunityUpdatelogUrl
    // if (this.state.type == '1') {
    //   api = industryopportunityUpdatelogUrl
    // }
    let req = {
      id: this.state.logData.id.Value,
      UserId: this.state.logData.UserId.Value,
      RecordTheme: this.state.logData.RecordTheme,
      RecordTime: this.state.logData.RecordTime,
      Effect: this.state.logData.Effect,
      FeedBack: this.state.logData.FeedBack,
      Remark: this.state.logData.Remark,
      LogFiles: this.fileFn(this.state.logData.LogFiles),
      // IndustryOpportunityId: params?.id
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
  render() {
    let { logData, isNew, pickerList, pickerList1 } = this.state
    console.log('logData>>', logData)
    return (
      <>
        <ConfigProvider>
          {(logData.CreateBy != '' || isNew) &&
            <View style={{ marginBottom: '100px' }}>
              <Form
                initialValues={logData}
                className='img-box'
              >
                {isNew ?
                  <Form.Item
                    label='所属名称'
                    name='id'
                    rules={[
                      { required: true, message: '请输入所属名称' },
                    ]}
                  >
                    <Picker mode='selector' range={pickerList} rangeKey='Name' onChange={e => this.changeFollow(e, 'id')}>
                      <View className='picker'>{logData.id?.Text ?? '请输入所属名称'}</View>
                    </Picker>
                  </Form.Item>
                  :
                  <Form.Item
                    label='所属名称'
                    name='id'
                    rules={[
                      { required: true, message: '请输入所属名称' },
                    ]}
                  >
                    <View className=''>{logData.CreateBy}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label='推进人'
                    name='UserId'
                    rules={[
                      { required: true, message: '请输入推进人' },
                    ]}
                  >
                    <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerFollow.bind(this, "UserId", "userList")}>
                      <View className='picker'>{logData.UserId?.Text ?? '请输入推进人'}</View>
                    </Picker>
                  </Form.Item>
                  :
                  <Form.Item
                    label='推进人'
                    name='UserId'
                    rules={[
                      { required: true, message: '请输入推进人' },
                    ]}
                  >
                    <View className=''>{logData.CreateBy}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label='推进主题'
                    name='RecordTheme'
                    rules={[
                      { required: true, message: '请输入推进主题' },
                    ]}
                  >
                    <Input placeholder="请输入推进主题" type="text" onChange={e => this.changeFollow(e, 'RecordTheme')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label='推进主题'
                    name='RecordTheme'
                    rules={[
                      { required: true, message: '请输入推进主题' },
                    ]}
                  >
                    <View className=''>{logData.RecordTheme}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label='推进时间'
                    name='RecordTime'
                    rules={[
                      { required: true, message: '请输入推进时间' },
                    ]}
                  >
                    <Picker mode='date' onChange={e => this.changeFollow(e, 'RecordTime')}>
                      <View className='picker'>{logData.RecordTime?.split(' ')[0]}</View>
                    </Picker>
                  </Form.Item>
                  :
                  <Form.Item
                    label='推进时间'
                    name='RecordTime'
                    rules={[
                      { required: true, message: '请输入推进时间' },
                    ]}
                  >
                    <View className=''>{logData.RecordTime}</View>
                  </Form.Item>
                }
              </Form>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>如已推进，可填写实际推进情况：</View>
              <Form
                initialValues={logData}
                className='img-box'
              >
                <Form.Item
                  label='是否已完成'
                  name='isFlag'
                  rules={[
                    { required: true, message: '请选择' },
                  ]}
                >
                  <Radio.Group defaultValue={logData?.isFlag} onChange={e => this.changeFollow(e, 'isFlag')}>
                    <Radio value="true" style={{ float: 'left' }}>是</Radio>
                    <Radio value="false" style={{ float: 'left' }}>否</Radio>
                  </Radio.Group>
                </Form.Item>

                {isNew ?
                  <Form.Item
                    label='达成效果'
                    name='Effect'
                    rules={[
                      { required: true, message: '请输入达成效果' },
                    ]}
                  >
                    <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'Effect')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label='达成效果'
                    name='Effect'
                    rules={[
                      { required: true, message: '请输入达成效果' },
                    ]}
                  >
                    <View className=''>{logData.Effect}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label='完成反馈'
                    name='FeedBack'
                    rules={[
                      { required: true, message: '请输入完成反馈' },
                    ]}
                  >
                    <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'FeedBack')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label='完成反馈'
                    name='FeedBack'
                    rules={[
                      { required: true, message: '请输入完成反馈' },
                    ]}
                  >
                    <View className=''>{logData.FeedBack}</View>
                  </Form.Item>
                }

                {isNew ?
                  <Form.Item
                    label='概要'
                    name='Remark'
                    rules={[
                      { required: true, message: '请输入概要' },
                    ]}
                  >
                    <TextArea showCount maxLength={200} rows={10} onChange={e => this.changeFollow(e, 'Remark')} />
                  </Form.Item>
                  :
                  <Form.Item
                    label='概要'
                    name='Remark'
                    rules={[
                      { required: true, message: '请输入概要' },
                    ]}
                  >
                    <View className=''>{logData.Remark}</View>
                  </Form.Item>
                }

                <View className='img-box' style={{ margin: 0, fontSize: '16px' }}>
                  {isNew ?
                    <ImgUpload
                      class=""
                      count={9}
                      title='附件'
                      onChange={this.onUpload.bind(this, 'logData')}
                      images={
                        (logData.LogFiles && logData.LogFiles.map((x) => x)) || []
                      }
                      onRef={ref => { this.ImgUpload = ref }}
                      disabled={false}
                    />
                    :
                    <ImgUpload
                      class=""
                      count={9}
                      title='附件'
                      onChange={this.onUpload.bind(this, 'logData')}
                      images={
                        (logData.LogFiles && logData.LogFiles.map((x) => x)) || []
                      }
                      onRef={ref => { this.ImgUpload = ref }}
                      disabled
                    />
                  }
                </View>


              </Form>
              <Row className='fixed-bottom' type="flex" justify="center" gutter="20">
                <Col span="21">
                  <Button onClick={this.followSubmit} block type="primary">
                    提交
                  </Button>
                </Col>
              </Row>
            </View>
          }
        </ConfigProvider>
      </>
    )
  }
}

