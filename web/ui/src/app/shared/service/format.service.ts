import { Injectable } from '@angular/core';
import { FormGroup } from '@angular/forms';
import Decimal from 'decimal.js';
import { ERSConstants } from 'src/app/common/constant';

// 定义通用格式化函数
@Injectable({
  providedIn: 'root',
})
export class FormatService {
  /**
   * 格式化日期
   */
  static formatDate(value: any, isDateOnly: boolean = false): string {
    if (!value) return '';

    const date = new Date(value);
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    if (isDateOnly) {
      return `${year}-${month}-${day}`;
    }

    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');
    return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
  }

  /**
   * 格式化日期（yyyy-MM-dd）
   */
  static formatDateOnly(value: any): string {
    return FormatService.formatDate(value, true);
  }

  /**
   * 格式化日期時間（yyyy-MM-dd HH:mm:ss）
   */
  static formatDateTime(value: any): string {
    return FormatService.formatDate(value);
  }

  /**
   * 判斷是否為 NTD 幣別
   */
  isNTDOrVND(currency: string): boolean {
    return currency == 'NTD' || currency == 'VND';
  }
  /**
   * 依「幣別規則」將金額四捨五入到正確的小數位數
   */
  roundMoneyByCurrency(value: number, currency: string): number {
    if (this.isNTDOrVND(currency)) {
      return Math.round(value);
    }
    return new Decimal(value).toDecimalPlaces(2, Decimal.ROUND_HALF_UP).toNumber();
  }
  /**
   * 使用者輸入/欄位連動計算後，想確保「畫面顯示」與「送出 payload」一致（避免顯示已取整但表單值仍帶小數）
   */
  roundFormControlMoneyByCurrency(form: FormGroup, controlName: string, currency: string): void {
    const ctrl = form.get(controlName);
    if (!ctrl) return;
    const value = ctrl.value;
    if (value === null || value === undefined || value === '') return;
    ctrl.setValue(this.roundMoneyByCurrency(Number(value), currency), { emitEvent: false });
  }
  /**
   * 讓 NTD 顯示整數、非 NTD 顯示 2 位小數
   * 回傳值：
   * - NTD → `'1.0-0'`
   * - 非 NTD → `'1.0-2'`
   */
  numberPipeFormatByCurrency(currency: string): string {
    return this.isNTDOrVND(currency) ? '1.0-0' : '1.0-2';
  }

  /**
   * 無幣別時依地區決定小數位數（TW／VN 為 0，其餘為 2）
   */
  fractionDigitsByArea(area: string | null | undefined): number {
    if (area === ERSConstants.Area.TW || area === ERSConstants.Area.VN) {
      return 0;
    }
    return 2;
  }

  // Format 方法——千分位显示 + 精度配置
  format(value: number | null | undefined, precision: number = 2): string {
    if (value !== undefined && value !== null) {
      return value.toLocaleString(undefined, { minimumFractionDigits: precision });
    }
    return '';
  }

    // Parse 方法——用户输入解析，移除千分位符号
  parse(value: string): number | undefined {
    const parsedValue = value.replace(/,/g, ''); // 移除逗号
    const result = Number(parsedValue); // 转换成数字
    return isNaN(result) ? undefined : result; // 返回 undefined 如果无法解析
  }

  public roundFormControlValue(form: FormGroup, controlName: string, digits: number = 0) {
    const ctrl = form.get(controlName);
    if (ctrl) {
      const value = ctrl.value;
      if (value !== null && value !== undefined && value !== '') {
        const rounded = Number(value);
        const fixed = Number(rounded.toFixed(digits));
        ctrl.setValue(fixed, { emitEvent: false });
      }
    }
  }

  public parseThousandAmount(value: string): number | null {
    if (value == null || value === '') return null;
    const parsed = value.replace(/,/g, '');
    const result = parsed ? Number(parsed) : null;
    console.log('[parseThousandAmount] 输入:', value, '去逗号后:', parsed, '结果:', result);
    return result;
  }
  /**
   * 数字格式化显示千分位
   * @param value 输入值（数字或字符串）
   * @param selectedArea 地区（可选，默认为 TW）
   * @returns 格式化后的字符串
   */
  public formatThousandAmount(value: number | string, selectedArea: string = 'TW'): string {
    console.log('[formatThousandAmount] 输入:', value, 'selectedArea:', selectedArea);
    if (value === undefined || value === null) {
      return '';
    }
    if (typeof value === 'number') {
      const result = value.toLocaleString();
      console.log('[formatThousandAmount] 非TW地区结果:', result);
      return result;
    }
    if (typeof value === 'string') {
      const parsedValue = Number(value);
      const result = isNaN(parsedValue) ? '' : parsedValue.toLocaleString();
      console.log('[formatThousandAmount] 非TW地区字符串结果:', result);
      return result;
    }
    return '';
  }
  /**
   * 取小數點兩位數
   */
  formatNumber(value: any, options: { isInteger?: boolean } = {}): string {
    if (value === null || value === undefined) return '';
    const numericValue = parseFloat(value);
    const formatterOptions = options.isInteger
      ? {}
      : {
        minimumFractionDigits: numericValue % 1 !== 0 ? 2 : 0,
        maximumFractionDigits: 2
      };
    return new Intl.NumberFormat('en-US', formatterOptions).format(
      options.isInteger ? Math.round(numericValue) : numericValue
    );
  }
  /**
   * 取整數 (四舍五入)
   */
  formatNumberRoundedInteger(value: any): string {
    if (value === null || value === undefined) return '';
    const numericValue = parseFloat(value);
    const roundedValue = Math.round(numericValue);
    return new Intl.NumberFormat('en-US', {}).format(roundedValue);
  }
  /**
   * 數字解析函數，移除幣別和千分位符號，將顯示值轉換回數字
   */
  formatNumberParser = (value: string): string => {
    if (!value) {
      return '';
    }
    let cleanValue = value.replace(/^[A-Z]{3}:\s*/, '');
    // 移除千分位逗號
    cleanValue = cleanValue.replace(/,/g, '');
    return cleanValue;
  };
  /**
   * 數字格式化顯示（千分位）
   * 用於 nz-input-number 的 nzFormatter 屬性
   */
  numberFormatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return value.toLocaleString();
    }
    return '';
  };
  /**
   * 將任何輸入值安全轉為 Decimal（空值/非數字視為 0）。
   * 字串會先移除千分位逗號再轉換，適用於金額計算。
   */
  toDecimal(value: any): Decimal {
    if (value === null || value === undefined || value === '') {
      return new Decimal(0);
    }
    try {
      const normalized = typeof value === 'string' ? value.replace(/,/g, '') : value;
      return new Decimal(normalized);
    } catch {
      return new Decimal(0);
    }
  }
  /**
   * 格式化金额，添加千分位分隔符
   */
  formatAmountWithThousandsSeparator(amount) {
    // 转换金额为字符串
    var amountStr = amount.toString();

    // 检查是否存在小数部分
    var decimalSeparatorIndex = amountStr.indexOf(".");
    var hasDecimal = decimalSeparatorIndex !== -1;

    // 获取整数部分
    var integerPart = hasDecimal ? amountStr.substr(0, decimalSeparatorIndex) : amountStr;

    // 格式化整数部分，添加千分位分隔符
    integerPart = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    // 如果存在小数部分，则拼接整数部分和小数部分
    var formattedAmount = hasDecimal
      ? integerPart + amountStr.substr(decimalSeparatorIndex)
      : integerPart;

    return formattedAmount;
  }
}
