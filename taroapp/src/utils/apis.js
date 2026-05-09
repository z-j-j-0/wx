const baseUrl = process.env.NODE_ENV == 'development' ? 'https://wzxcx.a.2009xc.com' : 'https://wzxcx.a.2009xc.com'
// const baseUrl = process.env.NODE_ENV == 'development' ? 'https://xunchi.a.2009xc.com' : 'https://xunchi.a.2009xc.com'

export { baseUrl }

// 公众号
export const loginUrl = '/api/user/login'
export const wxLoginUrl = '/api/user/wxlogin'
export const wxBangdingUrl = '/api/user/wxbangding'
export const wechatAppLoginUrl = '/api/common/creatempauthurl'
// 商务机会
export const businessopportunityListUrl = '/api/company/businessopportunity/list'
export const businessopportunityDetailsUrl = '/api/company/businessopportunity/details'
export const businessopportunityAddUrl = '/api/company/businessopportunity/doadd'
export const businessopportunityDeleteUrl = '/api/company/businessopportunity/delete'
export const businessopportunityUpdatelogUrl = '/api/company/businessopportunity/updatelog'
export const businessopportunityListlogUrl = '/api/company/businessopportunity/listlog' // 推进记录
export const businessopportunityUpdatelogdetailsUrl = '/api/company/businessopportunity/updatelogdetails' // 推进记录详情
// 行业机会
export const industryopportunityListUrl = '/api/company/industryopportunity/list'
export const industryopportunityDetailsUrl = '/api/company/industryopportunity/details'
export const industryopportunityAddUrl = '/api/company/industryopportunity/doadd'
export const industryopportunityDeleteUrl = '/api/company/industryopportunity/delete'
export const industryopportunityUpdatelogUrl = '/api/company/industryopportunity/updatelog'
export const industryopportunityUpdatelogdetailsUrl = '/api/company/industryopportunity/updatelogdetails'

export const projecttypeListUrl = '/api/company/industryopportunity/projecttypelist'

export const settingtablistUrl = '/api/setting/settingtablist'
// 客户管理
export const customerListUrl = '/api/company/customertableapi/list'
export const customerDetailsUrl = '/api/company/customertableapi/details'
export const customerDeleteUrl = '/api/company/customertableapi/delete'
export const customerDoaddUrl = '/api/company/customertableapi/doadd'

// 单位管理
export const companyinfoListUrl = '/api/companyinfo/dolist'
export const companyinfoDetailsUrl = '/api/companyinfo/dodetails'
export const companyinfoDeleteUrl = '/api/companyinfo/dodelete'
export const companyinfoDoaddUrl = '/api/companyinfo/doadd'

// 拜访管理
export const customerVisitListUrl = '/api/company/customervisitstableapi/list'
export const customerVisitDetailsUrl = '/api/company/customervisitstableapi/details'
export const customerVisitDeleteUrl = '/api/company/customervisitstableapi/delete'
export const customerVisitDoaddUrl = '/api/company/customervisitstableapi/doadd'

// 待办
export const dodaibanUrl = '/api/home/homedaibanapi/dodaiban'
export const dodaibanlistUrl = '/api/home/homedaibanapi/dodaibanlist'
export const dodaiUrl = '/api/home/homedaibanapi/dodai'

// 活动抢购
export const activityListUrl = '/api/ProjectManagerApi/Activity/List'
export const activityDetailUrl = '/api/ProjectManagerApi/Activity/Detail'
export const activityGrabUrl = '/api/ProjectManagerApi/Activity/Grab'
export const activityFavoriteUrl = '/api/ProjectManagerApi/Activity/Favorite'
export const activityMyFavoritesUrl = '/api/ProjectManagerApi/Activity/MyFavorites'
export const activityMyGrabsUrl = '/api/ProjectManagerApi/Activity/MyGrabs'

// 微信小程序登录
export const wxMiniAppLoginUrl = '/api/ProjectManagerApi/UserLogin/WxMiniAppLogin'
export const bindPhoneUrl = '/api/ProjectManagerApi/UserLogin/BindPhone'



export const userSettingsUrl = '/api/user/wxlogin'
// export const wechatAppLoginUrl = '/api/user/wxlogin/?url='
export const userInfoUrl = ''
export const createAuthUrl = ''
// 文件管理
export const uploadUrl = '/api/common/Upload'
export const imageUrl = '/api/common/GetFile?width=480&id='
export const fileUrl = '/api/common/GetFile?id='
// 下载附件
export const downloadUrl = '/api/common/DownloadTempFile'
export const DownloadFileUrl = '/api/_file/DownloadFile/'

export const getDistance = function (lat1, lng1, lat2, lng2) {
  var radLat1 = lat1 * Math.PI / 180.0;
  var radLat2 = lat2 * Math.PI / 180.0;
  var a = radLat1 - radLat2;
  var b = lng1 * Math.PI / 180.0 - lng2 * Math.PI / 180.0;
  var s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) +
    Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)));
  s = s * 6378137;// EARTH_RADIUS;
  s = Math.round(s * 10000) / 10000;
  return s;
}

