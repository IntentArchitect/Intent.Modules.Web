// @IntentMergeFile()
import { IntentIgnoreBody, IntentMerge, IntentIgnore } from './../../intent/intent.decorators';
import { WeatherApi } from "./../../service-proxies/proxies/weather-api";
import { ProductsApi } from "./../../service-proxies/proxies/products-api";
import { Component, OnInit } from "@angular/core";
import { finalize } from "rxjs";

@IntentMerge()
@Component({
  selector: 'app-proxy-demo-page',
  standalone: true,
  templateUrl: 'proxy-demo-page.component.html',
  styleUrls: ['proxy-demo-page.component.scss'],
})
export class ProxyDemoPageComponent implements OnInit {
  serviceErrors = {
    loadForecastError: null as string | null,
    saveObservationError: null as string | null,
    countProductsError: null as string | null
  };
  isLoading = false;
  // @IntentMerge
  constructor(private readonly weatherApi: WeatherApi, private readonly productsApi: ProductsApi) {
  }

  @IntentMerge()
  ngOnInit(): void {
  }

  @IntentIgnoreBody()
  countProducts(): number {
    throw new Error('Not implemented');
  }

  @IntentIgnoreBody()
  loadForecast(city: string): void {
    this.weatherApi.getForecast(city, 3).subscribe({
      next: (forecast) => console.info('Forecast', forecast),
      error: (err) => console.error('Failed to load the forecast', err),
    });
  }

  @IntentIgnoreBody()
  saveObservation(): void {
    this.weatherApi.submitObservation({ city: 'Cape Town', temperatureC: 21, observedAt: new Date() }).subscribe({
      error: (err) => console.error('Failed to submit the observation', err),
    });
  }
}