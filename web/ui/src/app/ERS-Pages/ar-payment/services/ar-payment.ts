import { Injectable } from '@angular/core';
import { map, Observable, shareReplay } from 'rxjs';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { ArPaymentOption, ArPaymentSlipOptions, ArPaymentSlipResponse, FubonQrPreviewItem } from '../classes/data-item';
import { TranslateService } from '@ngx-translate/core';

@Injectable({ providedIn: 'root' })
export class ArPaymentService {
  private headOptions$?: Observable<ArPaymentSlipOptions>;

  constructor(
    private service: WebApiService,
    private translate: TranslateService) {}

  /** 載入並快取 Payment Slip 共用下拉資料，供 Header 與其他 AR Payment 頁面重用。 */
  getOptions(): Observable<ArPaymentSlipOptions> {
    this.headOptions$ ??= this.service.doGet(URLConst.GetArPaymentSlipOptions, null).pipe(
      map(response => response?.body?.status === 1 ? response.body.data : this.emptyOptions()),
      shareReplay(1),
    );
    return this.headOptions$;
  }

  /** 取得可用的幣別列表。 */
  getCurrency(): Observable<string[]> {
    return this.service.doGet(URLConst.GetCurrencyList, null).pipe(
      map(res =>
        res?.status === 200
          ? (res.body ?? []).map((item: any) => item.currency)
          : []
      )
    );
  }

  /** 依本位幣與明細幣別取得匯率。 */
  getExchangeRate(ccurfrom: string, ccurto: string): Observable<number> {
    if (!ccurfrom || !ccurto || ccurfrom === ccurto) {
      return new Observable(observer => { observer.next(1); observer.complete(); });
    }
    return this.service.doGet(URLConst.GetExchangeRate, { ccurfrom, ccurto }).pipe(
      map(response => Number(response?.body ?? response) || 1),
    );
  }

  /** 依公司別整理可用的繳款類別。 */
  getPaymentTypes(company: string): Observable<Array<{ code: string; name: string }>> {
    return this.getOptions().pipe(
      map(options => options.paymentOptions
        .filter(item => !company || item.company === company)
        .map(item => ({ code: item.paymentTypeCode || '', name: this.getPaymentTypeName(item) }))
        .filter(type => !!type.code)
        .filter((type, index, list) => list.findIndex(item => item.code === type.code) === index)),
    );
  }

  /** 依公司別與繳款類別整理可用的繳款事項。 */
  getPaymentItems(company: string, paymentType: string): Observable<ArPaymentOption[]> {
    return this.getOptions().pipe(
      map(options => options.paymentOptions
        .filter(item => (!company || item.company === company) && (!paymentType || item.paymentTypeCode === paymentType))
        .map(item => ({ ...item, name: item.name }))),
    );
  }

  getPaymentMethods(company: string): Observable<Array<{ code: string; name: string }>> {
    if (!company) return new Observable(observer => { observer.next([]); observer.complete(); });
    return this.service.doGet(`${URLConst.GetArPaymentSlipMethods}`, { company }).pipe(
      map(response => response?.body?.status === 1 ? response.body.data || [] : []),
    );
  }

  /** 產生收據預覽 PNG；目前只預覽，不保存 PDF。 */
  previewReceipt(payload: ArPaymentSlipResponse): Observable<Blob> {
    return this.service.doPost(URLConst.PreviewArPaymentReceipt, payload, true);
  }

  private getPaymentTypeName(item: ArPaymentOption): string {
    switch ((this.translate.currentLang || '').toLowerCase()) {
      case 'zh_cn': return item.paymentTypeNameZhcn || item.paymentTypeNameEn || '';
      case 'zh_tw': return item.paymentTypeNameZhtw || item.paymentTypeNameEn || '';
      case 'es':
      case 'es_es': return item.paymentTypeNameEs || item.paymentTypeNameEn || '';
      default: return item.paymentTypeNameEn || '';
    }
  }

  private emptyOptions(): ArPaymentSlipOptions {
    return { companies: [], paymentOptions: [] };
  }

  getSlip(rno: string): Observable<any> {
    return this.service.doGet(`${URLConst.GetArPaymentSlip}/${encodeURIComponent(rno)}`, null);
  }

  /** 依公司別查詢廠商客戶代碼，供 Vendor 下拉使用。 */
  getCustomers(company: string, keyword = ''): Observable<any> {
    return this.service.doGet(URLConst.GetArSysPaymentItemCustomers, { company, keyword });
  }

  save(payload: any): Observable<any> {
    // 始終使用 FormData，避免 JSON 綁定失敗導致 details 為空
    return this.postFormData(URLConst.SaveArPaymentSlip, payload);
  }

  submit(payload: any): Observable<any> {
    // 始終使用 FormData，避免 JSON 綁定失敗導致 details 為空
    return this.postFormData(URLConst.SubmitArPaymentSlip, payload);
  }

  private postFormData(url: string, payload: any): Observable<any> {
    const formData = new FormData();
    
    // 添加表单数据（head, details, files 作为 JSON 字符串）
    if (payload.head) formData.append('head', JSON.stringify(payload.head));
    if (payload.details) formData.append('details', JSON.stringify(payload.details));
    if (payload.files) formData.append('files', JSON.stringify(payload.files));
    
    // 添加二进制文件
    if (payload.uploadedFiles && payload.uploadedFiles.length > 0) {
      for (let i = 0; i < payload.uploadedFiles.length; i++) {
        formData.append('uploadedFiles', payload.uploadedFiles[i]);
      }
    }
    
    return this.service.PostFormData(url, formData);
  }

  /** 根據員工ID查詢行動條碼數據 (ar_sys_barcode) */
  getBarcodeData(emplid: string): Observable<any> {
    return this.service.doGet(URLConst.GetArSysBarcodeOptions, { emplid });
  }

  /** 獲取行動條碼公告 (appconfig.BarcodeAnnouncement) */
  getBarcodeAnnouncement(): Observable<string> {
    return this.service.Post(`${URLConst.GetValueByKey}?key=BarcodeAnnouncement`, null).pipe(
      map(response => response?.body?.status === 1 ? response.body.data : ''),
    );
  }

  /** 查詢已支付的銀行單據（用於支付單據詳細編輯）。 */
  queryPaidDocuments(queryParams: any): Observable<any> {
    return this.service.doPost(URLConst.QueryPaidDocuments, queryParams);
  }

  /** 開立頁 QR 預覽 API；入參 ≤2 用 query 綁定，不建請求 DTO */
  getFubonQrPreview(amount: number, bankAccount: string): Observable<FubonQrPreviewItem[]> {
    return this.service.doGet(URLConst.PreviewArPaymentFubonQr, { amount, bank_account: bankAccount }).pipe(
      map((res: any) => (res?.status === 1 ? res.data || [] : [])),
    );
  }

  /** 查詢繳款簽核流程 */
  getApprovalFlows(rno: string): Observable<any> {
    return this.service.doGet(URLConst.ArPaymentApprovalFlows, { rno });
  }

  /** 同意當前關卡 */
  approvePayment(payload: { rno: string; comment?: string; approveremplid?: string }): Observable<any> {
    return this.service.doPost(URLConst.ArPaymentApprovalApprove, payload);
  }

  /** 駁回單據 */
  rejectPayment(payload: { rno: string; comment?: string; approveremplid?: string }): Observable<any> {
    return this.service.doPost(URLConst.ArPaymentApprovalReject, payload);
  }

  /** 返回申請人 */
  returnPayment(payload: { rno: string; comment?: string; approveremplid?: string }): Observable<any> {
    return this.service.doPost(URLConst.ArPaymentApprovalReturn, payload);
  }
}
