// @IntentMergeFile()

// interface for all environment configuration
// @IntentMerge()
export interface AppEnvironment {
  identityStoreApiServiceConfig: IdentityStoreApiServiceConfig;
  identityApiConfig: IdentityApiConfig;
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

// optional overrides for IdentityApi
export interface IdentityApiServicesConfig {
  identityApi?: ServiceOverride;
}

// specific configuration for IdentityApi
export interface IdentityApiConfig extends HttpConfig {
  services?: IdentityApiServicesConfig;
}