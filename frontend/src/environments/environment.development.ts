// In development the Angular dev server forwards /api to the API (proxy.conf.json),
// so calls stay on the same origin and the refresh-token cookie just works.
export const environment = {
  production: false,
  apiUrl: '',
};
