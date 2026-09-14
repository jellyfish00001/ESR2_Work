import { Component, Input, Output, EventEmitter, OnChanges, SimpleChanges } from '@angular/core';
import { UntypedFormArray, UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { InvoiceEditData, InvoiceEditResponse } from './classes/data-item';
import { InvoiceEditTableColumn } from './classes/table-column';
import { TableColumnModel } from 'src/app/shared/models';

/**
 * 發票批量編輯共用元件
 * 支援多筆發票資料的表格編輯
 */
@Component({
  standalone: false,
  selector: 'app-invoice-edit',
  templateUrl: './Invoice-edit.component.html',
  styleUrls: ['./Invoice-edit.component.scss']
})
export class InvoiceEditComponent implements OnChanges {
  /** 是否顯示編輯彈窗 */
  @Input() visible: boolean = false;
  /** 發票資料陣列（可包含任意屬性） */
  @Input() invoiceList: any[] = [];
  /** 彈窗標題 */
  @Input() title: string = 'edit-invoice-info';
  /** 彈窗寬度 */
  @Input() modalWidth: number = 900;
  /** 是否為唯讀模式 */
  @Input() readOnly: boolean = false;
  /** 彈窗顯示/隱藏狀態變更事件 */
  @Output() visibleChange = new EventEmitter<boolean>();
  /** 儲存成功事件，回傳更新後的資料陣列 */
  @Output() onSaved = new EventEmitter<any[]>();
  /** 取消編輯事件 */
  @Output() onCancel = new EventEmitter<void>();
  /** 表單群組 */
  editForm: UntypedFormGroup;
  /** 載入狀態 */
  isLoading = false;
  /** 表格欄位定義 */
  invoiceTableColumn: TableColumnModel[] = InvoiceEditTableColumn;
  /** 表格資料 */
  tableData: any[] = [];

  constructor(
    private fb: UntypedFormBuilder,
    public translate: TranslateService,
    private message: NzMessageService,
    private service: WebApiService,
    private environmentConfig: EnvironmentconfigService
  ) {
    this.initForm();
  }

  ngOnChanges(changes: SimpleChanges): void {
    // 當 visible 變為 true 且有資料時，載入表單資料
    if (changes['visible'] && changes['visible'].currentValue && this.invoiceList?.length) {
      this.loadFormData();
    }

    // 當 invoiceList 變更時，重新載入表單資料
    if (changes['invoiceList'] && changes['invoiceList'].currentValue) {
      this.loadFormData();
    }
  }

  /**
   * 初始化表單
   */
  private initForm(): void {
    this.editForm = this.fb.group({
      invoices: this.fb.array([])
    });
  }
  /**
   * 取得發票表單陣列
   */
  get invoicesFormArray(): UntypedFormArray {
    return this.editForm.get('invoices') as UntypedFormArray;
  }
  /**
   * 載入表單資料
   */
  private loadFormData(): void {
    if (!this.invoiceList?.length) return;

    // 清空現有表單陣列
    while (this.invoicesFormArray.length !== 0) {
      this.invoicesFormArray.removeAt(0);
    }

    // 複製資料並建立表單
    this.tableData = [...this.invoiceList];

    // 為每筆發票建立表單群組
    this.tableData.forEach(invoice => {
      const invoiceFormGroup = this.createInvoiceFormGroup(invoice);
      this.invoicesFormArray.push(invoiceFormGroup);
    });

    // 如果是唯讀模式，禁用表單
    if (this.readOnly) {
      this.editForm.disable();
    }
  }
  /**
   * 賣方稅號：表單 sellertaxid 與 sellerTaxId
   */
  private resolveSellerTaxId(source: {
    sellertaxid?: string;
    sellerTaxId?: string;
  } | null | undefined): string {
    if (!source) {
      return '';
    }
    if (source.sellertaxid != null && String(source.sellertaxid).trim() !== '') {
      return String(source.sellertaxid).trim();
    }
    if (source.sellerTaxId != null && String(source.sellerTaxId).trim() !== '') {
      return String(source.sellerTaxId).trim();
    }
    return '';
  }

  /**
   * 費用日期：有 rdate 則用 rdate，否則用 invdate
   */
  private resolveSyncedRdate(source: { rdate?: unknown; invdate?: unknown } | null | undefined): unknown {
    if (!source) {
      return undefined;
    }
    if (source.rdate !== undefined && source.rdate !== null) {
      return source.rdate;
    }
    return source.invdate;
  }

  /**
   * 建立單一發票的表單群組
   */
  private createInvoiceFormGroup(invoice: any): UntypedFormGroup {
    const isReceipt = !invoice.invno && !!invoice.invoiceid; // 判斷是否為收據

    return this.fb.group({
      sellertaxid: [invoice.sellertaxid || ''],
      invno: [{value: (invoice.invno || ''), disabled: isReceipt}, isReceipt ? [] : [Validators.required]],
      invdate: [invoice.invdate || '', [Validators.required]]
    });
  }
  /**
   * 處理確定按鈕點擊
   */
  handleOk(): void {
    this.saveInvoiceData();
  }
  /**
   * 處理取消按鈕點擊
   */
  handleCancel(): void {
    this.visible = false;
    this.visibleChange.emit(false);
    this.onCancel.emit();
    this.resetForm();
  }
  /**
   * 儲存發票資料
   */
  private saveInvoiceData(): void {
    this.isLoading = true;

    const formData = this.editForm.getRawValue();
    const updateDataList: any[] = [];

    formData.invoices.forEach((formInvoice: any, index: number) => {
      const originalData = this.tableData[index];
      const trimmedSellerTax = this.resolveSellerTaxId({
        sellertaxid: formInvoice.sellertaxid,
        sellerTaxId: formInvoice.sellerTaxId
      });
      const invDate = formInvoice.invdate;
      const syncedRdate = this.resolveSyncedRdate({ invdate: invDate });
      const updatedInvoice = {
        ...originalData, // 保留原始資料的所有屬性
        sellertaxid: trimmedSellerTax,
        sellerTaxId: trimmedSellerTax,
        collectionNo: trimmedSellerTax,
        paymentNo: trimmedSellerTax,
        unifycode: trimmedSellerTax,
        invno: formInvoice.invno.trim(),
        invdate: invDate,
        rdate: syncedRdate
      };
      updateDataList.push(updatedInvoice);
    });
    console.log('[rq204a invoice-edit] UpdateInvoice request body:', updateDataList);

    // 呼叫 API 批量更新發票資料
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.UpdateInvoice,
      updateDataList
    ).subscribe({
      next: (response: InvoiceEditResponse) => {
        this.isLoading = false;

        if (response && response.status === 200) {
          this.message.success(this.translate.instant('save-successfully'));

          // 發出儲存成功事件，傳回更新後的資料
          this.onSaved.emit(updateDataList);

          // 關閉彈窗
          this.visible = false;
          this.visibleChange.emit(false);
          this.resetForm();
        } else {
          this.message.error(response?.message || this.translate.instant('save-failed'));
        }
      },
      error: (error) => {
        this.isLoading = false;
        console.error('批量更新發票資料失敗:', error);
        this.message.error(error.message || this.translate.instant('server-error'));
      }
    });
  }
  /**
   * 重置表單
   */
  private resetForm(): void {
    while (this.invoicesFormArray.length !== 0) {
      this.invoicesFormArray.removeAt(0);
    }
    this.tableData = [];
  }
}
