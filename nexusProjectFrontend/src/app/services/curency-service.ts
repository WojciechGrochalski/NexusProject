import { Injectable } from '@angular/core';
import { BaseHttpService } from './base-http-service';
import { HttpClient } from '@angular/common/http';
import { CalculateCurrencyCommand } from '../dto/calculate-currency-command-dto';
import { CalculatedCurrency } from '../dto/calculated-currency';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CurrencyService extends BaseHttpService {
  constructor(httpClient: HttpClient) {
    super(httpClient, 'currency');
  }

  calculateCurrency(command: CalculateCurrencyCommand): Observable<CalculatedCurrency> {
    return this._httpClient.post<CalculatedCurrency>(`${this._url}`, command);
  }
}
