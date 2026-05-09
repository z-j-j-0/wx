import { request } from '@utils/request'

const createAction = function (options) {
  let { url, req, method, type } = options
  return (dispatch) => {
    return request(url, req, method).then(rsp => {
      if (rsp.Code == 0) {
        dispatch({ type, payload: rsp.Data })
      } else {
        dispatch({ type, payload: null })
      }
      return rsp
    })
  }
}
export default createAction;