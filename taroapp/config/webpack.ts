module.exports = {
  webpackChain(chain) {
    // Remove the default ProgressPlugin that has incompatible options
    chain.plugins.delete('progress-plugin');
  }
};
