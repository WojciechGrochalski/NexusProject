import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/env';
import { Inject } from '@angular/core';

export abstract class BaseHttpService {
  protected _url = '';

  constructor(protected _httpClient: HttpClient, @Inject('endpoint') endpoint: string) {
    this._url = environment.apiUrl + '/' + endpoint;
  }
}
