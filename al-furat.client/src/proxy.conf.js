const { env } = require('process');

const useLocalData = /^true$/i.test(env.USE_LOCAL_DATA || '');

if (useLocalData) {
  module.exports = [];
  return;
}

function resolveTarget() {
  const fromAspire =
    env['services__api__https__0'] ||
    env['services__api__http__0'];

  const fromAspNet = (env.ASPNETCORE_HTTPS_URLS || env.ASPNETCORE_URLS || '')
    .split(';')
    .find((u) => u && u.startsWith('http'));

  const fallback = 'https://localhost:5001';

  const url = fromAspire || fromAspNet || fallback;

  try {
    new URL(url);
    return url;
  } catch {
    return fallback;
  }
}

const target = resolveTarget();

const PROXY_CONFIG = [
  {
    context: ['/api'],
    target,
    secure: false,
    changeOrigin: true,
  },
];

module.exports = PROXY_CONFIG;
