import { AppEnvironment } from "./environment-types";

export const environment: AppEnvironment = {
  auth: {
    authority: 'http://localhost:5001',
    clientId: 'angular-client',
    scope: 'openid profile email offline_access'
  }
};