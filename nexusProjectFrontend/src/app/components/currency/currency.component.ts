import { Component, OnInit, ViewChild } from '@angular/core';
import { catchError, Observable, of, switchMap, tap } from 'rxjs';
import { ConfigurationService } from '../../services/configuration-service';
import { CurrencyService } from '../../services/curency-service';
import { ConfigurationDto } from '../../dto/config-dto';
import { FormsModule, NgForm } from '@angular/forms';
import { CalculateCurrencyCommand } from '../../dto/calculate-currency-command-dto';
import { ApiDto } from '../../dto/api-dto';
import { CalculatedCurrency } from '../../dto/calculated-currency';
import { DateFormatEnum, dateFormatTypeMapping } from '../../enums/date-format.enum';
import { CommonModule } from '@angular/common';
import { ErrorService } from '../../services/error-service';
import { ToastrService } from '../../services/toastr-service';

const SHARED_IMPORTS = [CommonModule, FormsModule];

@Component({
  selector: 'app-currency',
  templateUrl: './currency.component.html',
  styleUrls: ['./currency.component.scss'],
  imports: [...SHARED_IMPORTS],
})
export class CurrencyComponent implements OnInit {
  @ViewChild('currencyForm', { static: false }) currencyForm!: NgForm;

  dateFormatEnum = DateFormatEnum;
  configuration$: Observable<ConfigurationDto> | undefined;
  calculatedCurrency$!: Observable<CalculatedCurrency | null>;
  selectedApi!: ApiDto;
  currencyACode: string = '';
  currencyBCode: string = '';
  startDate: string = new Date().toISOString().split('T')[0];
  endDate: string = new Date().toISOString().split('T')[0];

  constructor(
    private configurationService: ConfigurationService,
    private currencyService: CurrencyService,
    private errorService: ErrorService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.configuration$ = this.configurationService.getConfiguration().pipe(
      tap((config) => {
        if (config.apis && config.apis.length > 0) {
          this.selectedApi = config.apis[0];
        }
      })
    );
  }

  getDateFormat(value: DateFormatEnum): string {
    return dateFormatTypeMapping[value];
  }

  getCalculatedCurrency() {
    if (!this.currencyForm || this.currencyForm.invalid) {
      return;
    }
    const requestData: CalculateCurrencyCommand = {
      currencyACode: this.currencyACode,
      currencyBCode: this.currencyBCode,
      startDate: this.startDate,
      endDate: this.endDate,
      url: this.selectedApi.url,
    };

    this.calculatedCurrency$ = this.currencyService.calculateCurrency(requestData).pipe(
      tap(() => {
          this.toastr.show('Currency rates were retrieved successfully.', 'success');
      }),
      catchError((e) => {
        this.errorService.handleError(e.error);
        return of(null);
      })
    );
  }
}
