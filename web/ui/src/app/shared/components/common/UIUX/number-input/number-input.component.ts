import { Component, Input, forwardRef, HostListener, OnChanges, SimpleChanges } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { ERSConstants } from 'src/app/common/constant';
import { FormatService } from 'src/app/shared/service/format.service';

@Component({
  standalone: false,
  selector: 'app-number-input',
  templateUrl: './number-input.component.html',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => NumberInputComponent),
      multi: true
    }
  ]
})
export class NumberInputComponent implements ControlValueAccessor, OnChanges {

  /** 業務區域碼：TW / CN / US ... */
  @Input() area: string | null = ERSConstants.Area.TW;

  /** 幣別。有值時小數位數依 NTD／VND，並可在數字前顯示代碼 */
  @Input() curr?: string;

  /** 有幣別時是否在數字前顯示幣別代碼 */
  @Input() showCurrencyLabel = true;

  /**
   * 強制小數位數。未設定時：有幣別則 NTD/VND 為 0 位、其餘 2 位；無幣別則依 area。
   */
  @Input() forceFractionDigits?: number | null = null;

  /** disabled 狀態 */
  @Input() disabled = false;

  value: number | null = null;
  displayValue = '';
  disableds: boolean = false;

  private onChange: (v: number | null) => void = () => { };
  private onTouched: () => void = () => { };

  constructor(private formatService: FormatService) { }

  /* ---------- 核心： 根據 area & curr 重新 formater ---------- */

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['area'] || changes['forceFractionDigits']) {
      this.displayValue = this.format(this.value);
    }

    if (changes['curr'] || changes['showCurrencyLabel']) {
      this.displayValue = this.format(this.value);
    }

    if (changes['disabled']) {
      this.disableds = this.disabled;
    }
  }

  /* ---------- ControlValueAccessor ---------- */

  writeValue(value: number | string | null): void {
    if (typeof value === 'string') {
      this.value = this.parse(value);
    } else {
      this.value = value;
    }

    this.displayValue = this.format(this.value);
  }


  registerOnChange(fn: any): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: any): void {
    this.onTouched = fn;
  }

  /**
   * 表單 disable 時同步內部輸入框，與 [disabled] 一併生效
   */
  setDisabledState(isDisabled: boolean): void {
    this.disableds = isDisabled || this.disabled;
  }

  /* ---------- 使用者互動 ---------- */

  onInputChange(raw: string): void {
    const parsed = this.parse(raw);
    this.value = parsed;
    this.onChange(parsed);
    this.displayValue = raw;
  }

  @HostListener('focusin')
  onFocus(): void {
    this.displayValue = this.value != null ? this.value.toString() : '';
  }

  @HostListener('focusout')
  onBlur(): void {
    const digits = this.getEffectiveFractionDigits();
    // 整數模式時將 value 寫回為四捨五入後的整數，避免 focus 時又顯示原小數
    if (digits === 0 && this.value != null) {
      const rounded = Math.round(this.value);
      this.value = rounded;
      this.onChange(rounded);
    }
    // 小數模式時將 value 寫回為四捨五入到 digits 位，避免顯示與儲存不一致
    if (digits > 0 && this.value != null) {
      const factor = Math.pow(10, digits);
      const rounded = Math.round(this.value * factor) / factor;
      this.value = rounded;
      this.onChange(rounded);
    }
    this.displayValue = this.format(this.value);
    this.onTouched();
  }

  /* ---------- 格式處理 ---------- */

  private format(value: number | null): string {
    if (value == null) return '';
    const digits = this.getEffectiveFractionDigits();
    // 最多顯示 digits 位小數，整數不顯示 .00（是多少就顯示多少）
    const formattedNumber = value.toLocaleString('en-US', {
      minimumFractionDigits: 0,
      maximumFractionDigits: digits
    });

    if (this.curr && this.showCurrencyLabel) {
      return `${this.curr}: ${formattedNumber}`;
    }
    return formattedNumber;
  }

  private parse(value: string | null): number | null {
    if (!value) return null;

    const cleaned = value.replace(/[^0-9.-]/g, '');
    const parsed = Number(cleaned);

    if (isNaN(parsed)) return null;

    // 依有效小數位數：0 則四捨五入為整數；否則保留對應位數（如 2 位則 50.999 → 50.99）
    const fractionDigits = this.getEffectiveFractionDigits();
    if (fractionDigits === 0) {
      return Math.round(parsed);
    }
    const factor = Math.pow(10, fractionDigits);
    return Math.round(parsed * factor) / factor;
  }

  /** 無幣別時依 area 決定小數位數（TW/VN 整數，其他 2 位） */
  private getFractionDigits(): number {
    return this.formatService.fractionDigitsByArea(this.area);
  }

  /** 優先 forceFractionDigits；有幣別則 NTD/VND 整數、其餘 2 位；否則依 area */
  private getEffectiveFractionDigits(): number {
    if (this.forceFractionDigits != null && this.forceFractionDigits >= 0) {
      return this.forceFractionDigits;
    }
    if (this.curr) {
      return this.formatService.isNTDOrVND(this.curr) ? 0 : 2;
    }
    return this.getFractionDigits();
  }
}
