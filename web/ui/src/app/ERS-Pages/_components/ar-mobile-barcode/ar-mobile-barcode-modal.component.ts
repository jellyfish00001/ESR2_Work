import { Component, EventEmitter, Input, Output } from '@angular/core';

/**
 * 手機條碼主檔彈窗包裝
 */
@Component({
  standalone: false,
  selector: 'app-ar-mobile-barcode-modal',
  templateUrl: './ar-mobile-barcode-modal.component.html'
})
export class ArMobileBarcodeModalComponent {
  /** 是否顯示彈窗 */
  @Input() visible = false;
  /** 彈窗顯示／隱藏狀態變更 */
  @Output() visibleChange = new EventEmitter<boolean>();
  /** 表單儲存成功並傳出資料 */
  @Output() formSaved = new EventEmitter<any>();

  screenWidth = window.innerWidth < 900 ? window.innerWidth * 0.9 + 'px' : '900px';

  /**
   * 關閉彈窗
   */
  handleCancel(): void {
    this.visibleChange.emit(false);
  }

  /**
   * 表單儲存成功後關閉彈窗 並傳出資料
   */
  onFormSaved(formData: any): void {
    this.formSaved.emit(formData);
    this.visibleChange.emit(false);
  }
}
