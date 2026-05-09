import { Component } from 'react'
import Taro, { getCurrentInstance } from "@tarojs/taro";
import ImgUpload from "../../components/ImgUpload";
import {
  View,
  Picker,
  Label,
  RadioGroup,
  Radio,
} from '@tarojs/components'
import {
  ConfigProvider,
  Form,
  Input,
  // Radio,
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
  isLoad: boolean,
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
      isLoad: false,
      logData: {
        IndustryOpportunityId: {
          Text: null,
          Value: null
        },
        UserId: {
          Text: null,
          Value: null
        },
        ID: null,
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
    this.loadData()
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
          let newData = this.state.logData
          newData.ID = rsp.Data.ID
          newData.IndustryOpportunityId.Text = rsp.Data.IndustryOpportunity?.Name
          newData.IndustryOpportunityId.Value = rsp.Data.IndustryOpportunity?.IndustryOpportunityId
          newData.UserId.Value = rsp.Data.UserId
          newData.UserId.Text = rsp.Data.User?.Name
          newData.RecordTime = rsp.Data.RecordTime
          newData.RecordTheme = rsp.Data.RecordTheme
          newData.isFlag = rsp.Data.isFlag ?? false
          newData.Effect = rsp.Data.Effect
          newData.FeedBack = rsp.Data.FeedBack
          newData.Remark = rsp.Data.Remark
          newData.LogFiles = rsp.Data.LogFiles
          this.setState({
            showLoading: false,
            logData: newData,
            isLoad: true,
          });
        }
      })
    } else {
      this.setState({
        isLoad: true,
      });
    }
  }
  changeFollow = (e, key) => {
    let newForm = this.state.logData
    if (key == 'RecordTime') {
      newForm[key] = e.detail.value
    } else if (key == 'IndustryOpportunityId') {
      newForm[key].Value = this.state.pickerList[e.detail.value].ID
      newForm[key].Text = this.state.pickerList[e.detail.value].Name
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
    let req = {
      UserId: this.state.logData.UserId.Value,
      RecordTheme: this.state.logData.RecordTheme,
      RecordTime: this.state.logData.RecordTime,
      Effect: this.state.logData.Effect,
      FeedBack: this.state.logData.FeedBack,
      Remark: this.state.logData.Remark,
      isFlag: this.state.logData.isFlag,
      LogFiles: this.fileFn(this.state.logData.LogFiles),
      IndustryOpportunityId: this.state.logData.IndustryOpportunityId.Value
    };
    if (params?.id != null && params?.id != 'null') {
      req.id = params.id
    }
    this.setState({ showLoading: true });
    request(api, req, 'POST', true).then((rsp) => {
      console.log(rsp)
      this.setState({ showLoading: false });
      if (rsp.Code == 0) {
        Taro.showToast({ icon: "success", title: "提交成功" });
        setTimeout(() => {
          Taro.redirectTo({
            url: 'pages/chance/record',
          })
        }, 1000);
      }
    })
  }
  render() {
    let { logData, pickerList, pickerList1, isLoad } = this.state
    console.log('logData>>', logData)
    return (
      <>
        <ConfigProvider>
          {isLoad &&
            <View style={{ marginBottom: '100px' }}>
              <Form
                initialValues={logData}
                className='img-box'
              >
                <Form.Item
                  label='所属名称'
                  name='IndustryOpportunityId'
                  rules={[
                    { required: true, message: '请输入所属名称' },
                  ]}
                >
                  <Picker
                    mode='selector'
                    range={pickerList}
                    rangeKey='Name'
                    onChange={e => this.changeFollow(e, 'IndustryOpportunityId')}
                  >
                    <View className='picker'>{logData.IndustryOpportunityId?.Text ?? '请输入所属名称'}</View>
                  </Picker>
                </Form.Item>

                <Form.Item
                  label='推进人'
                  name='UserId'
                  rules={[
                    { required: true, message: '请输入推进人' },
                  ]}
                >
                  <Picker mode='selector' range={pickerList1.userList} rangeKey='Text' onChange={this.onPickerFollow.bind(this, "UserId", "userList")}>
                    {logData.CreateBy ?
                      <View className='picker'>{logData.CreateBy}</View>
                      :
                      <View className='picker'>{logData.UserId?.Text ?? '请输入推进人'}</View>
                    }
                  </Picker>
                </Form.Item>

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
                  <Picker mode='date' onChange={e => this.changeFollow(e, 'RecordTime')}>
                    <View className='picker'>{logData.RecordTime?.split(' ')[0]}</View>
                  </Picker>
                </Form.Item>
              </Form>

              <View className='' style={{ fontSize: '16px', margin: '0 24px' }}>如已推进，可填写实际推进情况：</View>
              <Form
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

                <View className='img-box' style={{ margin: 0, fontSize: '16px' }}>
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
                </View>

              </Form>
              <Row className='fixed-bottom' type="flex" justify="center" gutter="20">
                <Col span="21">
                  <Button onClick={this.followSubmit} block type="primary">
                    提交
                  </Button>
                </Col>
              </Row>
            </View >
          }
        </ConfigProvider>
      </>
    )
  }
}

