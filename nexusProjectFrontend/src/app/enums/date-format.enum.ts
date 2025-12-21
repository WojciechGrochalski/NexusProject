export enum DateFormatEnum {
  YearMonthDay = 'YearMonthDay',
  DayMonthYear = 'DayMonthYear',
  MonthDayYear = 'MonthDayYear',
}

export const dateFormatTypeMapping: Record<string, string> = {
  YearMonthDay: "yyyy-MM-dd",
  DayMonthYear: "dd-MM-yyyy",
  MonthDayYear: "M-d-yyyy",
};
