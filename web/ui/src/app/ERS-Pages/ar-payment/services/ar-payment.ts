import { Injectable } from '@angular/core';
import { map, Observable, of, shareReplay, tap, catchError } from 'rxjs';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { HttpClient } from '@angular/common/http';
import { URLConst } from 'src/app/shared/const/url.const';
import { ArPaymentOption, ArPaymentSlipOptions, ArPaymentSlipResponse, FubonQrPreviewItem, ArPaymentDetailDto,ArPaymentPriviewDto } from '../classes/data-item';
import { TranslateService } from '@ngx-translate/core';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArCarryDetailSave } from '../components/ar-payment-carry-detail/classes/data-item';

@Injectable({ providedIn: 'root' })
export class ArPaymentService {
  private headOptions$?: Observable<ArPaymentSlipOptions>;

  constructor(
    private service: WebApiService,
    private http: HttpClient,
    private translate: TranslateService,
    private formatService: FormatService) {}

  /** 載入並快取 Payment Slip 共用下拉資料，供 Header 與其他 AR Payment 頁面重用。 */
  getOptions(): Observable<ArPaymentSlipOptions> {
    this.headOptions$ ??= this.service.doGet(URLConst.GetArPaymentSlipOptions, null).pipe(
      map(response => response?.body?.status === 1 ? response.body.data : this.emptyOptions()),
      shareReplay(1),
    );
    return this.headOptions$;
  }

  /** 依關鍵字與公司別模糊查詢部門（deptid／descr）。 */
  getDeptList(deptid: string, company: string): Observable<{ deptid: string; descr: string }[]> {
    return this.service.doGet(URLConst.GetDeptList, { deptid, company }).pipe(
      map(res => (res?.status === 200 && Array.isArray(res.body) ? res.body : [])),
      catchError(() => of([]))
    );
  }

  /** 清除下拉資料快取，下次 getOptions 會重新向後端查詢（頁面重新進入時使用）。 */
  clearOptionsCache(): void {
    this.headOptions$ = undefined;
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

  /** 依公司別本位幣與明細幣別取得匯率。 */
  getExchangeRateByCompany(company: string): Observable<string> {
     return this.service.doGet(URLConst.GetExchangeRateByCompany, { company }).pipe(
       map(response => {
         const value = response?.body ?? response;
         return value ? String(value) : 'NTD';
       })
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

  /** 依公司別整理可用的繳款方式。 */
  getPaymentMethods(company: string): Observable<Array<{ code: string; name: string }>> {
    if (!company) return new Observable(observer => { observer.next([]); observer.complete(); });
    return this.service.doGet(`${URLConst.GetArPaymentSlipMethods}`, { company }).pipe(
      map(response => response?.body?.status === 1 ? response.body.data || [] : []),
    );
  }

  /** 產生收據預覽 PNG；目前只預覽，不保存 PDF。 */
  previewReceipt(payload: ArPaymentPriviewDto): Observable<Blob> {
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
    return { companies: [], paymentOptions: [], fubon_bank_code: '', fubon_bank_name: '' };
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
      map((res: any) => {
        const result = res?.body?.status === 1 ? (res.body.data || []) : [];
        return result;
      }),
    );
  }

  /** 查詢繳款簽核流程 */
  getApprovalFlows(rno: string): Observable<any> {
    return this.service.doGet(URLConst.ArPaymentApprovalFlows, { rno });
  }

  /** 更新已支付狀態 */
  updateCheckStatusPaid(payload: { rno: string }): Observable<any> {
    return this.service.doGet(URLConst.UpdateCheckStatusPaid, { rno: payload.rno });
  }

  /** 同意當前關卡（可帶邀簽 inviteEmplid／inviteMethod） */
  approvePayment(payload: {
    rno: string;
    comment?: string;
    approveremplid?: string;
    inviteEmplid?: string;
    inviteMethod?: number;
  }): Observable<any> {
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

  /** 承辦二次補繳（短缺） */
  makeupPayment(payload: { rno: string; approveremplid?: string }): Observable<any> {
    return this.service.doPost(URLConst.ArPaymentApprovalMakeup, payload);
  }

  /** 查詢入賬主檔／明細與權限旗標（回 HttpResponse，取 body） */
  getCarryView(rno: string): Observable<any> {
    return this.service.doGet(URLConst.GetArCashCarryView, { rno });
  }

  /** 會計編輯／複製新增／刪除入賬明細 */
  updateCarryDetails(rno: string, save: ArCarryDetailSave): Observable<any> {
    return this.service.Post(`${URLConst.UpdateArCashCarryDetail}?rno=${encodeURIComponent(rno)}`, save);
  }

  /** 重產入賬資料（僅全部 Unposted 時允許） */
  regenerateCarry(rno: string): Observable<any> {
    return this.service.Post(`${URLConst.RegenerateArCashCarry}?rno=${encodeURIComponent(rno)}`, null);
  }

  /**
   * 載入愛心碼下拉
   */
  getCharities(): Observable<{ code: string; name: string }[]> {
    return this.service.doGet(URLConst.GetArSysBarcodeCharities, null).pipe(
      map((res) => {
        if (res && res.status === 200 && res.body != null && res.body.status === 1 && Array.isArray(res.body.data)) {
          return res.body.data.map((item: { charity_id: string; descr: string }) => ({
            code: item.charity_id,
            name: item.descr
          }));
        }
        return [];
      })
    );
  }

  /**
   * 計算明細衍生金額（本幣金額、稅前本幣金額）
   * @param detail 支付明細（會直接修改此物件）
   * @param baseCurrency 公司本位幣（如 NTD、USD 等）
   * @param isTwCompany 是否為台灣公司（決定稅前金額計算）
   * @param paymentOption 表頭所選繳款事項（取 tax_rate、tax_gl_account）
   */
  calculateDerivedAmounts(detail: ArPaymentDetailDto, baseCurrency: string, isTwCompany: boolean, paymentOption?: ArPaymentOption): void {
    const amount = Number(detail.amount || 0);
    const rate = Number(detail.exchange_rate || 1);
    const amountLcRaw = amount * rate;

    // 原幣金額依明細幣別取位，只有本幣金額依公司本位幣
    detail.amount = this.formatService.roundMoneyByCurrency(amount, detail.currency || baseCurrency);

    // 計算本幣金額（根據幣別自動選擇四捨五入規則）
    detail.amount_lc = this.formatService.roundMoneyByCurrency(amountLcRaw, baseCurrency);

    // 稅前金額：TW 公司 amount ÷ (1 + tax_rate) 取整；其他公司僅在繳款事項有稅金科目時計算，小數位數同請款幣別，否則為 0
    const taxRate = Number(paymentOption?.tax_rate || 0);
    const divisor = 1 + taxRate;
    if (isTwCompany) {
      detail.amount_before_tax_lc = Math.round((detail.amount || 0) / divisor);
    } else if (paymentOption?.tax_gl_account?.trim()) {
      detail.amount_before_tax_lc = this.formatService.roundMoneyByCurrency(
        (detail.amount || 0) / divisor,
        detail.currency || baseCurrency
      );
    } else {
      detail.amount_before_tax_lc = amount;
    }

    // 處理 actual_amount（可能為純數值或逗號分隔的多個金額，含千分位與換行格式化）
    // 後端會直接傳回  string 因富邦有可能會有多個金額以逗號分隔，需自行處理千分位與換行格式化
    if (detail.actual_amount) {
      if (typeof detail.actual_amount === 'string' && detail.actual_amount.includes(',')) {
        // 逗號分隔的多個金額：分割、轉換、千分位格式化、用換行重組
        detail.actual_amount = detail.actual_amount
          .split(',')
          .map(val => {
            const num = Number(val.trim());
            const rounded = this.formatService.roundMoneyByCurrency(num, baseCurrency);
            return rounded.toLocaleString('en-US');
          })
          .join('\n');
      } else if (typeof detail.actual_amount === 'string') {
        // 純數值：套用四捨五入 + 千分位格式化
        const num = Number(detail.actual_amount);
        if (!isNaN(num)) {
          const rounded = this.formatService.roundMoneyByCurrency(num, baseCurrency);
          detail.actual_amount = rounded.toLocaleString('en-US');
        }
      }
    }
  }
}
