// @IntentMergeFile()

// interface for all environment configuration
// @IntentMerge()
export interface AppEnvironment {
  productStoreApiServiceConfig: ProductStoreApiServiceConfig;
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

// optional overrides for ProductStoreApiService
export interface ProductStoreApiServiceServicesConfig {
  productsService?: ServiceOverride;
}

// specific configuration for ProductStoreApiService
export interface ProductStoreApiServiceConfig extends HttpConfig {
  services?: ProductStoreApiServiceServicesConfig;
}
