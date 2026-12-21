export interface LoginRequestDto {
  email: string;
  password: string;
  twoFactorCode: string | null;
  twoFactorRecoveryCode: string | null;
}
