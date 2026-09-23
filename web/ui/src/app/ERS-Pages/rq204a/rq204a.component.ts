import { Component, OnDestroy, OnInit, ChangeDetectorRef, ViewChild } from '@angular/core';
import { UntypedFormBuilder } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
import { SafeResourceUrl } from '@angular/platform-browser';
import { SignOffTemplateComponent } from '../_components/sign-off/sign-off.component';
import Decimal from 'decimal.js';
import { FormatService } from 'src/app/shared/service/format.service';
@Component({
  standalone: false,
  selector: 'app-rq204a',
  templateUrl: './rq204a.component.html',
  styleUrls: ['./rq204a.component.scss']
})

export class RQ204AComponent implements OnInit, OnDestroy {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    private cdr: ChangeDetectorRef,
    private formatService: FormatService,
  ) { }

  rno: string;
  totalExTipModal: boolean = false;
  isSaveLoading: boolean = false;
  exTotalWarning: any[] = [];
  showInvoiceList: boolean = false;
  exSummaryData: ExceptionSummary[] = [];
  isFinUser: boolean = false;
  fileList: NzUploadFile[] = [];
  isSpinning = false;
  preUrl: string;
  needPaper: string = '';
  showTransformButton: boolean = false;
  checkAccountFinished: boolean = false;
  showCarryDetail: boolean = false;
  company: string;
  userInfo: any;
  isCanOperableType: boolean = false;
  // 簽核成員與 Finance1 流程
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  isFinance1Pending: boolean = false;
  // 稅損金額
  selfLossAmount: number = 0;
  companyLossAmount: number = 0;
  area: string = '';
  canEditAmountArea: boolean = false;
  // 入賬明細驗證與資料
  cashCarryValidationResult: any = null;
  carryDetailData: any[] = [];
  /** 用於禁用發票編輯 */
  postedCarryItemSeqSet = new Set<number>();
  // 發票編輯
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  // 子元件傳出的金額資料
  formAmountData: { actualAmt: number, actualExpenseAmt: number } = { actualAmt: 0, actualExpenseAmt: 0 };
  // 新增超支警告相關屬性
  showOverspendingWarning: boolean = false;
  overspendingMessage: string = '';
  // 表單資料
  headForm: any = null;
  shouldReload: boolean = false;
  canUploadAttachment = false; // 根据签核步骤赋值
  selectedFile: File | null = null;
  supplementAttachmentList: NzUploadFile[] = [];
  signList: any[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: true,
  };


  async ngOnInit() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.rno = rno;
        this.preUrl = data.preUrl;
      }
    });
    let res = await this.checkIsFinUser();
    this.isFinUser = res.body.data;
    this.checkAccountFinished = true;
    this.userInfo = this.commonSrv.getUserInfo;
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.showCarryDetail = hasPermission;
    });
    this.previewImage = '';
    this.previewVisible = false;

  }

  ngOnDestroy() { }
  /**
   * 接收 rq201a-form 表單資料
   */
  onFormDataReceived(formData: any): void {
    // 更新表單資料
    this.headForm = formData;
    // 赋值needPaper
    this.needPaper = formData?.value?.needPaper ?? '';
    // 檢查超支警告
    this.checkOverspendingWarning();
  }
  /**
   * 檢查是否需要顯示超支警告
   */
  checkOverspendingWarning(): void {
    if (!this.headForm) return;
    //  rq201a-form 相關金額資料
    const totalBudget = this.headForm?.controls?.totalBudget?.value || 0;
    const actualAmt = this.headForm?.controls?.actualAmt?.value || 0;
    const exceededAmt = this.headForm?.controls?.exceededAmt?.value || 0;
    const curr = this.headForm?.controls?.basecurr?.value || '';
    //实际金额的币别
    const actualAmtCurr = this.headForm?.controls?.actualAmtCurr?.value || 0;
    // 有超支
    if (exceededAmt > 0) {
      this.showOverspendingWarning = true;
      this.overspendingMessage = this.commonSrv.FormatString(
        this.translate.instant('Overspendingwarning'),
        totalBudget.toLocaleString() + ' ' + curr,
        actualAmt.toLocaleString() + ' ' + actualAmtCurr,
        exceededAmt.toLocaleString() + ' ' + curr
      );
    } else {
      this.showOverspendingWarning = false;
      this.overspendingMessage = '';
    }
  }
  /**
   * 取得使用者角色
   */
  async getRnoRole() {
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsAccount, null).subscribe(res => {
      if (!!res && res.status === 200 && !!res.body) {
        if (res.body.status != 1) {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
        else {
          this.isFinUser = res.body.data;
          this.showTransformButton = res.body.data == 1;
        }
      }
      else if (res?.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 檢查是否為財務角色
   */
  async checkIsFinUser(): Promise<any> {
    return firstValueFrom(
      this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsAccount, null)
    );
  }
  /**
   * 顯示異常總額彈窗
   */
  getTotalExTips(value): void {
    this.exTotalWarning = value;
  }
  /**
   * 取得異常摘要資料
   */
  getExSummaryData(value): void {
    this.exSummaryData = value;
  }
  /**
   * 取得上傳檔案資訊
   */
  getFileData(value): void {
    this.fileList = value;
  }
  /**
   * 顯示發票明細
   */
  checkInvoiceDetail(): void {
    this.showInvoiceList = !this.showInvoiceList;
  }
  /**
   * 檢查是否有發票號碼
   */
  hasInvoiceNo(): boolean {
    if (!this.fileList || this.fileList.length === 0) {
      return false;
    }
    return this.fileList.some(inv => {
      const invno = inv.invno || '';
      return invno && invno.trim() !== '';
    });
  }

  /**
   * 發票編輯
   */
  editInvoice(): void {
    // rq204a 的發票清單以整體 fileList 呈現，直接帶入
    this.currentEditRowId = 0; // 單一清單，僅用於控制狀態
    this.currentInvoiceList = (this.fileList || []).map(inv => ({
      id: inv.id,
      sellertaxid: inv.sellerTaxId || '',
      invno: inv.invno || '',
      invdate: inv.invdate || '',
      ...inv
    }));
    this.showInvoiceEditModal = true;
  }
  /**
   * 發票編輯彈窗
   */
  handleInvoiceEditVisibleChange(visible: boolean): void {
    this.showInvoiceEditModal = visible;
    if (!visible) {
      this.currentInvoiceList = [];
      this.currentEditRowId = null;
    }
  }
  /**
   * 發票編輯保存
   */
  handleInvoiceEditSaved(updatedInvoices: any[]): void {
    if (this.currentEditRowId !== null) {
      const ids = new Set(updatedInvoices.map(x => x.id));
      this.fileList = (this.fileList || []).map(x => {
        if (ids.has(x.id)) {
          const newer = updatedInvoices.find(u => u.id === x.id);
          return {
            ...x,
            sellerTaxId: newer.sellerTaxId,
            collectionNo: newer.collectionNo,
            paymentNo: newer.paymentNo,
            unifycode: newer.unifycode,
            invno: newer.invno,
            invdate: newer.invdate,
            rdate: newer.rdate
          };
        }
        return x;
      });
      this.message.success(this.translate.instant('save-successfully'));

      // 重新載入簽核流程以取得最新的流程和簽核意見
      if (this.signOffComponent) {
        this.signOffComponent.refreshSignLog();
      }
    }
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
    this.showInvoiceEditModal = false;
  }
  /**
   * 發票編輯取消
   */
  handleInvoiceEditCancel(): void {
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }
  /**
   * 是否簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
  }
  /**
   * 是否顯示按鈕
   */
  handleShowResendButtonChange(showResend: boolean): void {
    this.showResendButton = showResend;
  }
  /**
   * 是否為簽核步驟（Finance1）
   */
  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;
    if (steps && steps.length > 0) {
      // 找 "Finance 1" 步驟並狀態為待簽核
      const currentStep = steps.find(
        step => (step.step == ERSConstants.FlowStep.Finance1 &&
          step.status == ERSConstants.FormStatus.PendingApproval) ||
          (step.step == ERSConstants.FlowStep.Finance1ReverseResend &&
          step.status == ERSConstants.FormStatus.PendingApproval)
      );
      this.isFinance1Pending = !!currentStep;
      // 判断是否有 ReverseReturnApplicant 步骤
      if (Array.isArray(steps) && steps.some(item => item.step === ERSConstants.FlowStep.ReverseReturnApplicant && item.status === ERSConstants.FormStatus.PendingApproval)) {

        this.canUploadAttachment = true;
      } else {
        this.canUploadAttachment = false;
      }

      // 財務入帳後後返回需要可以修正附件功能
      if (Array.isArray(steps) && steps.some(item => item.step === ERSConstants.FlowStep.ApplicantSupplement && item.status === ERSConstants.FormStatus.PendingApproval)) {
        this.canUploadAttachment = true;
      } else {
        this.canUploadAttachment = false;
      }

    } else {
      this.isFinance1Pending = false;
      this.canUploadAttachment = false;
    }
  }
  /**
   * 檢查簽核流程中是否有 Finance 1 步驟且不是 future_approval 狀態
   * @returns {boolean} 如果有任何 Finance 1 步驟不是 future_approval，返回 true
   */
  hasFinance1NotFutureApproval(): boolean {
    if (!this.signList || !Array.isArray(this.signList) || this.signList.length === 0) {
      return false;
    }
    // 查找所有 Finance 1 步驟
    const finance1Steps = this.signList.filter(
      step => step.step === ERSConstants.FlowStep.Finance1 || step.stepname === ERSConstants.FlowStep.Finance1
    );
    // 只要有一個不是 future_approval 就返回 true
    return finance1Steps.some(
      step => step.status !== ERSConstants.FormStatus.FutureApproval
    );
  }
  /**
   * 入賬明細驗證
   */
  handleCashCarryValidation(validation: any): void {
    this.cashCarryValidationResult = validation || { isValid: true };
  }
  /**
   * 入賬明細資料
   */
  handleCashCarryDataChange(data: any[]): void {
    this.carryDetailData = data || [];
    const posted = (this.carryDetailData || [])
      .filter((r: any) => r?.post_status === 'Posted')
      .map((r: any) => Number(r?.CarryItem))
      .filter((n: any) => Number.isFinite(n));
    this.postedCarryItemSeqSet = new Set<number>(posted);
  }

  /** 若入賬明細存在 Posted 且 CarryItem 對應此 seq，則禁止編輯發票  */
  canEditInvoiceByCarryStatusForList(): boolean {
    // rq204a 的發票清單來源為 fileList（由子元件回傳）
    const list = (this.fileList || []) as any[];
    if (list.length === 0) return true;
    return !list.some((inv: any) => {
      const seq = Number(inv?.seq ?? inv?.id);
      return Number.isFinite(seq) && this.postedCarryItemSeqSet.has(seq);
    });
  }
  /**
   * 接收子元件傳出的金額資料
   */
  handleAmountDataChange(amountData: { actualAmt: number, actualExpenseAmt: number }): void {
    this.formAmountData = amountData;
  }
  /**
   * 驗證入帳31/39（扣除21）的金額和單據實際申請金額是否相同
   * @returns {boolean} 驗證通過返回 true，否則返回 false
   */
  private validateAmountIsCorrect(): boolean {

    // 如果沒有入帳明細，不需要驗證
    if (!this.carryDetailData || this.carryDetailData.length === 0) {
      return true;
    }

    // 驗證入賬明細
    const validation = this.cashCarryValidationResult;
    if (!validation || !validation.isValid) {
      this.message.error(validation?.errorMessage || this.translate.instant('amount-is-not-correct'));
      return false;
    }

    // 驗證入賬明細31/39分錄總和（扣除21）與實際報銷金額是否一致
    const carryDetail31Data = (this.carryDetailData || []).filter(item => item.postkey === '31' || item.postkey === '39');
    if (carryDetail31Data.length === 0) {
      // 如果沒有31分錄，不需要驗證
      return true;
    }

    const carryDetail21Data = (this.carryDetailData || []).filter(item => item.postkey === '21');

    const sumActAmt = (items: any[], field: 'actamt1' | 'actamt2') =>
      items.reduce((sum, item) => sum.plus(new Decimal(item[field] || 0)), new Decimal(0));

    // 外幣 - 31/39 合計減去 21 合計
    const total31Amount = sumActAmt(carryDetail31Data, 'actamt1').minus(sumActAmt(carryDetail21Data, 'actamt1'));

    // 本位幣 - 31/39 合計減去 21 合計
    const totalLocal31Amount = sumActAmt(carryDetail31Data, 'actamt2').minus(sumActAmt(carryDetail21Data, 'actamt2'));

    // 實際報銷總計金額 - 使用 Decimal.js 進行精確計算
    const actualAmount = new Decimal(this.formAmountData.actualExpenseAmt || 0);

    // 比較金額外部或本位幣是否與報銷金額相等（比較到小數第二位）
    const isAmountMatch = total31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2)) ||
      totalLocal31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2));

    if (!isAmountMatch) {
      this.message.error(this.translate.instant('cash-carry-detail-31-amount-not-match'));
      return false;
    }

    return true;
  }
  /**
   * 保存實際金額
   */
  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    const baseCurrency = this.headForm?.controls?.basecurr?.value ?? 'NTD';
    const documentCurrency = this.headForm?.controls?.curr?.value ?? baseCurrency;
    // 組合要傳送的參數；amount 依原幣、actamt 依本位幣取整
    const dto = {
      rno: this.rno,
      amount: this.formatService.roundMoneyByCurrency(Number(this.formAmountData.actualAmt), documentCurrency),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.formAmountData.actualExpenseAmt), baseCurrency),
      cuser: this.userInfo?.emplid
    };

    this.isSpinning = true;
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashAmount, dto)
      .subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body?.status === 1) {
            this.message.success(this.translate.instant('save-successfully'));
            // 重新載入簽核流程以取得最新的流程和簽核意見
            if (this.signOffComponent) {
              this.signOffComponent.refreshSignLog();
            }
          } else {
            this.message.error(res.body?.message || this.translate.instant('save-failed'));
          }
          this.isSpinning = false;
        },
        error: (err) => {
          this.message.error(err.message || this.translate.instant('server-error'));
          this.isSpinning = false;
        }
      });
  }
  /**
   * 同意
   */
  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    if (this.isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
      this.message.error(this.translate.instant('missing-accounting-details'));
      this.isSpinning = false;
      return;
    }
    // 判断finance1签核人时linetext长度
    const invalid = this.carryDetailData.some(item => item.linetext && item.linetext.length > 50);
    if (this.isFinUser && invalid) {
      this.message.error(this.translate.instant('linetext-length-limit'));
      this.isSpinning = false;
      return;
    }

    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      this.isSpinning = false;
      return;
    }

    // 檢查超支警告
    this.checkOverspendingWarning();

    if (this.isFinUser) {
      this.exSummaryData.map(o => {
        data.detail?.push({ seq: 1, assignment: o.whiteRemark })
      });
    }
    this.commonSrv.Approval(data, this.preUrl, null, () => {
      this.isSpinning = false;
    });
  }
  /**
   * 駁回
   */
  reject(data: ApprovalParams): void {
    this.isSpinning = true;
    if(!this.isCanOperableType)
    {
      this.commonSrv.Reject(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    } else {
      this.commonSrv.OperableTypeReject(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    }
  }

  /**
  * 重新簽核
  */
  review(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Review(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  /**
 * sign-off 傳來的「返回」事件
 */
  return(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.exSummaryData.map((o) => {
        return {
          seq: 1,
          assignment: o.whiteRemark,
        };
      });
    }
    if(!this.isCanOperableType)
    {
      this.commonSrv.Return(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    } else {
      this.commonSrv.OperableTypeReturn(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    }
  }

  /**
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }

  /**
   * 轉單
   */
  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      this.exSummaryData.map(o => {
        data.detail.push({ seq: 1, assignment: o.whiteRemark })
      });
    }
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }
  /**
   * 取得公司別
   */
  getCompany(value): void {
    this.company = value;
  }
  getArea(value): void {
    this.area = value;
    // 設定地區編輯權限 - TW 或 MY 地區可以編輯
    this.canEditAmountArea = (
      this.area == ERSConstants.Area.TW ||
       this.area == ERSConstants.Area.MY ||
       this.area == ERSConstants.Area.SG ||
       this.area == ERSConstants.Area.PH
      );
  }

  // 上传前校验，直接对asupplementAttachmentList操作
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile = this.supplementAttachmentList.filter(
        (o) => o.originFileObj?.name == file.name
      );
      let upload = uploadedFile.length == 0;
      if (!upload) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj?.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      }
      observer.next(upload);
      observer.complete();
    });
  };

  // 上传文件，只操作supplementAttachmentList
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      return file;
    });
    this.supplementAttachmentList = fileList;
  }


  /**
   * 檔案預覽（圖片或 PDF）
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    } else if (file.type.indexOf('application/pdf') !== -1) {
      file.safeUrl = this.commonSrv.getFileUrl(file.originFileObj);
      this.frameSrc = file.safeUrl;
      this.drawerVisible = true;
    } else {
      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);
    }
  };

  handleCashFile(data: any){
    this.supplementAttachmentList = data;
  }
  /**
   * 手动上传所有补资料附件（点击按钮时调用）
   */
  async uploadAllFiles() {
    if (!this.supplementAttachmentList || this.supplementAttachmentList.length === 0) {
      this.message.warning('请选择要上传的文件');
      return;
    }
    for (const file of this.supplementAttachmentList) {
      if (!file.originFileObj) continue;
      const formData = new FormData();
      formData.append('file', file.originFileObj);
      formData.append('rno', this.rno);
      // 如有需要可加formData.append('user', this.userInfo?.userName || '');
      try {
        await firstValueFrom(
          this.Service.Post(
            this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SupplementFile,
            formData
          )
        );
      } catch (err) {
        this.message.error('上传失败: ' + (file.name || ''));
      }
    }
    this.message.success('上传成功');
    // 通知子元件觸發 reload
    this.shouldReload = true;

    this.supplementAttachmentList = [];
    this.cdr.markForCheck();
  }

  beforeUploadHandler(listName: 'supplementAttachmentList' | 'attachList') {
    return (file: NzUploadFile, fileList: NzUploadFile[]) => {
      const targetList = listName === 'supplementAttachmentList' ? this.supplementAttachmentList : this.supplementAttachmentList;

      return new Observable((observer: Observer<boolean>) => {
        // 設定檔案是否可重複
        const uploadedFile = targetList.find((existingFile) => existingFile.name === file.name);
        const canUpload = !uploadedFile;

        // 重複文件的錯誤處理
        if (!canUpload) {
          this.errorMessage('has-been-uploaded-that', [
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name,
          ]);
        }

        observer.next(canUpload); // 是否允许上传
        observer.complete();
      });
    };
  }

    // 文件列表变更事件处理 (Head)
  onFileListChange(updatedFiles: NzUploadFile[], listName: 'supplementAttachmentList' | 'attachList'): void {
    if (listName === 'supplementAttachmentList') {
      this.supplementAttachmentList = updatedFiles; // 更新主檔案列表
    }
  }

  // 文件移除事件处理 (Head)
  onFileRemove(file: NzUploadFile, listName: 'supplementAttachmentList' | 'attachList'): void {
    if (listName === 'supplementAttachmentList') {
      this.supplementAttachmentList = this.supplementAttachmentList.filter((item) => item.uid !== file.uid);
    }
  }

  /*
  ** 錯誤警示
  */
  errorMessage(error: string, dynamicParams: any[] = []): void {
    const formattedMessage = dynamicParams.length
      ? this.commonSrv.FormatString(this.translate.instant(error), ...dynamicParams)
      : this.translate.instant(error);

    this.message.error(formattedMessage, { nzDuration: 6000 });
    this.isSpinning = false
  }

  print(){
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }
}

export interface ExceptionSummary {
  selfAffordAmt: number;
  companyAffordAmt: number;
  whiteRemark: string;
  company: string;
}
