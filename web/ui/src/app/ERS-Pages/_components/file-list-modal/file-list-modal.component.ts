import { Component, EventEmitter, Input, OnInit, Output, ViewChild } from '@angular/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { UntypedFormBuilder } from '@angular/forms';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { InvoiceInfo } from '../../add-invoices/classes/data-item';
import { InvoiceFormFieldComponent } from '../../add-invoices/invoice-form-field/invoice-form-field.component';
import { lastValueFrom } from 'rxjs';
import { NzModalService } from "ng-zorro-antd/modal";
import { OcrResultModalComponent } from './ocr-result-modal/ocr-result-modal.component';

@Component({
  standalone: false,
  selector: 'file-list-modal',
  templateUrl: './file-list-modal.component.html',
  styles: [
    `.diff-warning {
      color:rgb(255, 0, 0, 1);
      margin-left: 4px;
      font-size: 14px;
      vertical-align: middle;
    }`
  ]
})
export class FileListModalComponent implements OnInit {
  @Input() fileList: any[] = [];
  @Input() fileCategory: string = '';
  @Input() linkName: any = this.translate.instant('invoice-detail');
  @Input() pageKey: string = '';
  @Output() filterFileList = new EventEmitter();
  @Output() modifiedInvList = new EventEmitter();
  @ViewChild('viewFormField') viewFormField: InvoiceFormFieldComponent;
  showPicList: boolean = false;
  showEditModel: boolean = false;
  editForm: any = [];
  isSaveLoading: boolean = false;

  hasDiff: any = {}

  totalAmount: string = '0.00';

  constructor(
    private commonSrv: CommonService,
    private modal: NzModalService,
    public translate: TranslateService,
    private message: NzMessageService,
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private EnvironmentconfigService: EnvironmentconfigService,
  ) { }

  //isPool: boolean = false;//是否從發票池來

  ngOnInit(): void {
  }

  openPicFile(preview: any, name: any): void {
    const img = new window.Image();
    img.src = preview;
    const newWin = window.open('');
    newWin.document.write(img.outerHTML);
    newWin.document.title = name;
    newWin.document.close();
  }
  handlePicCancel(): void {
    this.showPicList = false;
  }

  async getDetail(): Promise<void> {
    // 觸發父組件更新 fileList（通過 filterFileList 事件）
    // 使用方式：
    // 1. 使用 filterFileList 事件：父組件在事件處理中更新 fileList（如 rq101, rq104, rq404 等）
    // 2. 直接綁定：父組件直接綁定 [fileList]（如 rq204a），不依賴此事件
    this.filterFileList.emit();

    // 等待 Angular 變更檢測完成，確保 @Input() fileList 已更新
    // 對於使用 filterFileList 事件的組件，這是必要的（確保父組件有時間更新 fileList）
    // 對於直接綁定的組件，這個等待不會造成問題，只是多等一個 tick
    await new Promise(resolve => setTimeout(resolve, 0));

    // 處理檔案列表
    this.fileList.map(async o => {
      o.display = ['image/jpeg', 'image/png', 'image/bmp', 'application/pdf'].indexOf(o.type) !== -1;
      o.name = o.name ? o.name : o.filename;
      if (o.url == '...') {
        if (o.type.indexOf('image') !== -1) {
          if (!o.preview) { o.preview = await this.commonSrv.getPicBase64(o.originFileObj!); }
        }
        else if (!o.safeUrl) {
          o.safeUrl = this.commonSrv.getFileUrl(o.originFileObj);
        }
      }
      else {
        o.safeUrl = o.url;
        o.category = o.category;
        o.invno = o.invno || o.invoiceno;
      }
    });

    if (this.fileList[0]?.ocrid) {
      await this.getInvoiceOcrResult(this.fileList[0]?.ocrid);
    }

    if (this.fileList[0]?.existPool) {
    }

    if (this.fileList.length > 0) {
      this.totalAmount = Number(this.fileList.reduce((sum, item) => sum + (item.oamount || 0), 0)).toFixed(2).replace(/\.?0+$/, '');
    }

    if (this.fileList[0] && this.originalOcrResult) {
      this.hasDiff = {};
      const item = this.fileList[0];
      const ocr = this.originalOcrResult;

      const same = (a: any, b: any) =>
        (a?.toString().trim().toUpperCase() || '') === (b?.toString().trim().toUpperCase() || '');

      this.hasDiff = {
        invno: !same(item.invno || item.invoiceNo, ocr.invno),
        amount: !same(item.amount, ocr.amount),
        taxamount: !same(item.taxamount, ocr.taxamount),
        oamount: !same(item.oamount, ocr.oamount),
        salestaxno: !same(item.collectionNo || item.sellerTaxId, ocr.salestaxno)
      };
    }
  }

  async openModal() {
    await this.getDetail();
    this.showPicList = true;
  }

  showTips(): void {
    this.message.info(this.translate.instant('tips-no-electronic-file'), { nzDuration: 5000 });
  }

  editRow(data: any) {
    this.editForm = this.fb.group({
      id: [data.id],
      amount: [data.amount],
      invno: [data.invno],
      oamount: [data.baseamt],
      taxamount: [data.taxamount],
      paymentNo: [data.sellerTaxId]
    });
    this.editForm.controls.amount.disable();
    this.showEditModel = true;
  }

  handleCancel(): void {
    this.showEditModel = false;
  }

  handleOk() {
    this.fileList.map(o => {
      if (o.id === this.editForm.controls.id.value) {
        o.invno = this.editForm.controls.invno.value;
        o.oamount = this.editForm.controls.oamount.value;
        o.taxamount = this.editForm.controls.taxamount.value;
        o.paymentNo = this.editForm.controls.paymentNo.value;
      }
    })
    this.modifiedInvList.emit(this.fileList);
    this.showEditModel = false;
    return;

    if (!(this.editForm.controls.invno.value || '')) {
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    let param = {
      id: this.editForm.controls.id.value,
      invno: this.editForm.controls.invno.value,
      oamount: this.editForm.controls.oamount.value,
      taxamount: this.editForm.controls.taxamount.value,
      sellerTaxId: this.editForm.controls.paymentNo.value,
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.UpdateInvoice,
      param
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          //更新成功后刷新资料

        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };

  /**
   * 显示OCR结果模态窗口
   */
  originalOcrResult: InvoiceInfo = null; // 存储原始OCR结果
  async showOcrResult(item: any) {
    let ocrId = item?.ocrid ?? '';
    if (!ocrId) {
      this.message.error(this.translate.instant('fileNotExists'));
      return;
    }
    if (ocrId) {
      // 调用API获取OCR识别结果
      if (!this.originalOcrResult || this.originalOcrResult.ocrid !== ocrId) {
        await this.getInvoiceOcrResult(ocrId);
      }
      if (this.originalOcrResult) {
        this.modal.create({
          nzTitle: this.translate.instant('viewOcrResult'),
          nzContent: OcrResultModalComponent,
          nzData: {
            invoiceData: this.originalOcrResult
          },
          nzBodyStyle: {
            'max-height': '80vh',
            'min-width': '480px',
            'overflow-y': 'auto',
            'background-color': '#f9f9f9'
          },
          nzFooter: null,
          nzMaskClosable: true
        });
      }
      /*this.Service.doGet(URLConst.GetOcrResult + `?ocrid=${ocrId}`, null).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1 && res.body.data) {
            this.originalOcrResult = res.body.data;
            //使用setTimeout 确保在组件加载后设置表单数据
            setTimeout(() => {
              this.modal.create({
                nzTitle: this.translate.instant('viewOcrResult'),
                nzContent: OcrResultModalComponent,
                nzData: {
                  invoiceData: this.originalOcrResult
                },
                nzBodyStyle: {
                  'max-height': '80vh',
                  'min-width': '480px',
                  'overflow-y': 'auto',
                  'background-color': '#f9f9f9'
                },
                nzFooter: null,
                nzMaskClosable: true
              });
            });
          }
          else { this.message.error(res.body.message); }
        } else { this.message.error(res.message); }
      },
      );*/
    }
  }
  /**
   * 转换表单数据中的日期字段为Date类型
   */
  prepareFormData(data: any): any {
    const formData = { ...data };

    //转换所有日期字段，nz-date-picker要绑定Date类型，如果绑定string类型会报错
    const dateFields = ['invdate', 'cdate', 'mdate']; // 所有日期字段

    for (const field of dateFields) {
      if (formData[field] && typeof formData[field] === 'string') {
        try {
          formData[field] = new Date(formData[field]);
        } catch (e) {
          formData[field] = null;
        }
      }
    }
    return formData;
  }

  async getInvoiceOcrResult(ocrId: string) {
    if (!ocrId) return;

    try {
      const res = await lastValueFrom(
        this.Service.doGet(URLConst.GetOcrResult + `?ocrid=${ocrId}`, null)
      );
      if (res?.status === 200 && res.body?.status === 1 && res.body.data) {
        this.originalOcrResult = res.body.data;
      } else {
        console.warn(this.translate.instant('fileNotExists'));
      }
    } catch (error: any) {
      this.message.error('OCR Result: ', error);
    }
  }

  hasOcrDiff(field: 'invno' | 'amount' | 'taxamount' | 'oamount' | 'salestaxno', item: any): boolean {
    if (!this.originalOcrResult)
      this.getInvoiceOcrResult(item?.ocrid);


    const fileValue = this.getFileValue(field, item);
    const ocrValue = this.getOcrValue(field);

    // 字串比對前後去空白 + 轉大寫，比較準
    const normalize = (v: any) => v?.toString().trim().toUpperCase() || '';

    return normalize(fileValue) !== normalize(ocrValue);
  }

  getFileValue(field: string, item: any): any {
    switch (field) {
      case 'invno': return item.invno || item.invoiceNo;
      case 'amount': return item.amount;
      case 'taxamount': return item.taxamount;
      case 'oamount': return item.oamount;
      case 'salestaxno': return item.collectionNo || item.sellerTaxId;
      default: return '';
    }
  }

  getOcrValue(field: string): any {
    switch (field) {
      case 'invno': return this.originalOcrResult?.invno;
      case 'amount': return this.originalOcrResult?.amount;
      case 'taxamount': return this.originalOcrResult?.taxamount;
      case 'oamount': return this.originalOcrResult?.oamount;
      case 'salestaxno': return this.originalOcrResult?.salestaxno;
      default: return '';
    }
  }

  getOcrTooltip(field: string): string {
    if (!this.originalOcrResult) return '';
    const value = this.getOcrValue(field);
    return value ? `OCR 原值：${value}` : 'OCR 無此欄位資料';
  }
}
