import { Component, Input } from '@angular/core';
import { DetailTableColumn } from "src/app/ERS-Pages/my-invoices/classes/table-column";
import { InvoiceInfo } from "src/app/ERS-Pages/add-invoices/classes/data-item";

@Component({
  standalone: false,
  selector: 'app-button-invoic',
  templateUrl: './button-invoic.component.html',
  styleUrls: ['./button-invoic.component.scss'],
})
export class ButtonInvoicComponent {

  @Input() invoiceDetailList: any[] = [];  // 父元件傳入的發票明細列表

  // 表格數據和欄位配置
  detailListTableColumn = DetailTableColumn;
  detailTableData: InvoiceInfo[] = [];

  // 動態視窗控制
  showModal: boolean = false;

  //預覽檔案
  previewVisible = false;
  previewImage: string | undefined = '';

  // 開啟模態窗的按鈕
  onButtonClick() {
    this.prepareTableData();
    this.showModal = true;
  }

  // 關閉模態窗
  handleCancel() {
    this.showModal = false;
  }

  // 整理傳入的數據，準備渲染表格
  prepareTableData() {
    this.detailTableData = this.invoiceDetailList.map((detail) => {
      return {
        ...detail,
      };
    });
  }

  previewImageModal(url: string) {
    this.previewImage = url;
    this.previewVisible = true;
  }
}
