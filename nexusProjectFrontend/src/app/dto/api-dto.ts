import { Currency } from "../interfaces/currency-interface";

export interface ApiDto {
  name: string;
  url: string;
  supportedCurrencies: Currency[];
}
