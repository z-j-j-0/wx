import { View } from '@tarojs/components'
import { Component } from 'react'

export default class Empty extends Component {

    static options = {
        addGlobalClass: true,
    }
    render() {
        let { title } = this.props
        return (
            <View className='padding flex flex-direction align-center justify-center text-center' style={{paddingTop: '100px'}}>
                {/* <View style={{ fontSize: 64 + 'px', color: '#60ce93' }} className='cuIcon-emoji lg'> </View> */}
                <View style={{ fontSize: 12 + 'px',textAlign: 'center' }} className='text-gray' >{title || '暂无数据'}</View>
            </View>
        )
    }
}
