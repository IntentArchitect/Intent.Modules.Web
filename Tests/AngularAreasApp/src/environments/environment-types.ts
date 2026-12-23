// @IntentMergeFile()

// interface for all environment configuration
// @IntentMerge()
export interface AppEnvironment {
  auth: AuthEnvironmentConfig;
}

// sign-in at an OpenID Connect provider (Authorization Code with PKCE)
export interface AuthEnvironmentConfig {
  authority: string;
  clientId: string;
  redirectUrl?: string;
  scope: string;
}