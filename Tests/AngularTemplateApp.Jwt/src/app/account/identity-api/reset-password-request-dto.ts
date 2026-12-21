export interface ResetPasswordRequestDto {
  email: string;
  resetCode: string;
  newPassword: string;
}
