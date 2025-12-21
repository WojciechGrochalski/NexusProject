export class CalculateCurrencyCommand {
  currencyACode: string;
  currencyBCode: string;
  startDate: string;
  endDate: string;
  url: string;

  constructor(
    currencyACode: string,
    currencyBCode: string,
    startDate: string,
    endDate: string,
    url: string
  ) {
    this.currencyACode = currencyACode;
    this.currencyBCode = currencyBCode;
    this.startDate = startDate;
    this.endDate = endDate;
    this.url = url;
  }
}
