import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class DateHelperService {
  private timezone = 'Asia/Kolkata';
  private financialYearStart = 4; // April

  /**
   * Convert UTC date to local timezone
   */
  toLocalDateTime(utcDate: Date | string): Date {
    const date = typeof utcDate === 'string' ? new Date(utcDate) : utcDate;
    return new Date(date.getTime());
  }

  /**
   * Convert local datetime to UTC
   */
  toUTCDateTime(localDate: Date): Date {
    return new Date(localDate.getTime());
  }

  /**
   * Format date with specified format
   */
  formatDate(date: Date | null, format: string = 'dd/MM/yyyy'): string {
    if (!date) return '';
    
    const d = new Date(date);
    const day = String(d.getDate()).padStart(2, '0');
    const month = String(d.getMonth() + 1).padStart(2, '0');
    const year = d.getFullYear();

    return format
      .replace('dd', day)
      .replace('MM', month)
      .replace('yyyy', String(year));
  }

  /**
   * Get financial year (April to March)
   */
  getFinancialYear(date: Date): string {
    const year = date.getFullYear();
    const month = date.getMonth() + 1;

    const startYear = month >= this.financialYearStart ? year : year - 1;
    const endYear = startYear + 1;

    return `${startYear}-${endYear}`;
  }

  /**
   * Get current financial year
   */
  getCurrentFinancialYear(): string {
    return this.getFinancialYear(new Date());
  }

  /**
   * Calculate working days between two dates (excluding weekends and holidays)
   */
  getWorkingDays(startDate: Date, endDate: Date, holidays: Date[] = []): number {
    let count = 0;
    const current = new Date(startDate);

    while (current <= endDate) {
      const dayOfWeek = current.getDay();
      const isWeekend = dayOfWeek === 0 || dayOfWeek === 6;
      const isHoliday = holidays.some(h => 
        h.toDateString() === current.toDateString()
      );

      if (!isWeekend && !isHoliday) {
        count++;
      }

      current.setDate(current.getDate() + 1);
    }

    return count;
  }

  /**
   * Get days difference
   */
  getDaysDifference(startDate: Date, endDate: Date): number {
    const oneDay = 24 * 60 * 60 * 1000;
    return Math.round((endDate.getTime() - startDate.getTime()) / oneDay);
  }

  /**
   * Add days to date
   */
  addDays(date: Date, days: number): Date {
    const result = new Date(date);
    result.setDate(result.getDate() + days);
    return result;
  }

  /**
   * Get start of month
   */
  getStartOfMonth(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth(), 1);
  }

  /**
   * Get end of month
   */
  getEndOfMonth(date: Date): Date {
    return new Date(date.getFullYear(), date.getMonth() + 1, 0);
  }

  /**
   * Check if date is in past
   */
  isPast(date: Date): boolean {
    return date < new Date();
  }

  /**
   * Check if date is in future
   */
  isFuture(date: Date): boolean {
    return date > new Date();
  }

  /**
   * Check if date is today
   */
  isToday(date: Date): boolean {
    const today = new Date();
    return date.toDateString() === today.toDateString();
  }
}
