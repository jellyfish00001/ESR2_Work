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

  /**
   * 關閉彈窗
   */
  handleCancel(): void {
    this.visibleChange.emit(false);
  }

  /**
   * 表單儲存成功後關閉彈窗
   */
  onFormSaved(): void {
    this.visibleChange.emit(false);
  }
}
