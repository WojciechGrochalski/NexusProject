import { CurrencySortOrderEnum } from '../enums/currency-sort-order.enum';
import { DateFormatEnum } from '../enums/date-format.enum';
import { ApiDto } from './api-dto';

export interface ConfigurationDto {
  apis: ApiDto[];
  dateFormat: DateFormatEnum;
  currencySortOrder: CurrencySortOrderEnum;
}
