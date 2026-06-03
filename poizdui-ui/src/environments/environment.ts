import { secrets } from './environment.secrets';

export const environment = {
  apiBaseUrl: 'https://localhost:7046',
  identityServerBaseUrl: 'http://localhost:5113',
  paypalClientId: secrets.paypalClientId
};
