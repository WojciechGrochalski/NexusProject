import { CalculatedTableDto } from "./calculated-table-dto";

export interface CalculatedCurrency {
  maxAskValue: number;
  minAskValue: number;
  avgAskValue: number;
  table: CalculatedTableDto[];
}
