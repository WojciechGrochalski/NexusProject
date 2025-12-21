import { Injectable } from '@angular/core';
import { BaseHttpService } from './base-http-service';
import { HttpClient } from '@angular/common/http';
import { ConfigurationDto } from '../dto/config-dto';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ConfigurationService extends BaseHttpService {
  constructor(httpClient: HttpClient) {
    super(httpClient, 'configuration');
  }

  getConfiguration(): Observable<ConfigurationDto> {
    return this._httpClient.get<ConfigurationDto>(`${this._url}`);
  }
}
