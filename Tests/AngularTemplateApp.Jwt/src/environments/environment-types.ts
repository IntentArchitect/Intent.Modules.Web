// @IntentMergeFile()

// interface for all environment configuration
// @IntentMerge()
export interface AppEnvironment {
  auth: AuthEnvironmentConfig;
}

// sign-in against an ASP.NET Core Identity API (MapIdentityApi)
export interface AuthEnvironmentConfig {
  apiBaseUrl: string;
}
