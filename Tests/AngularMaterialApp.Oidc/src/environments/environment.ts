import { AppEnvironment } from "./environment-types";

export const environment: AppEnvironment = {
  auth: {
    authority: 'https://localhost:5001',
    clientId: 'angular-client',
    scope: 'openid profile email offline_access'
  },
  dotNetBackEndServiceServiceConfig: { 
    baseUrl: 'https://localhost:44312/'
  }
};
