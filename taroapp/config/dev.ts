module.exports = {
  env: {
    NODE_ENV: '"development"'
  },
  defineConstants: {
  },
  mini: {},
  h5: {
    devServer: {
      https: true,
      host: 'localhost',
      port: 10086,
      proxy: {
        '/api': {//接口访问路径
          target: 'https://xmglxt.a.2009xc.com',  // 服务端域名
          changeOrigin: true
        }
      }
    },
  }
}
