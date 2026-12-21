// @IntentMergeFile()

// interface for all environment configuration
// @IntentMerge()
export interface AppEnvironment {
  identityStoreApiServiceConfig: IdentityStoreApiServiceConfig;
}

// base config for http service proxies
export interface HttpConfig {
  baseUrl: string;
  retries?: number;
  timeoutMs?: number;
}

// interface allows for overrides per service
export interface ServiceOverride {
  baseUrl?: string;
  retries?: number;
  timeoutMs?: number;
}

// optional overrides for IdentityStoreApiService
export interface IdentityStoreApiServiceServicesConfig {
  identityService?: ServiceOverride;
  notesService?: ServiceOverride;
}

// specific configuration for IdentityStoreApiService
export interface IdentityStoreApiServiceConfig extends HttpConfig {
  services?: IdentityStoreApiServiceServicesConfig;
}
