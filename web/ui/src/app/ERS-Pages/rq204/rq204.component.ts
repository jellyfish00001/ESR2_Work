import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ExpensesInfo } from './classes/data-item';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { format } from 'date-fns';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ExpensesTableColumn } from './classes/table-column';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { LocalDateTimeService } from 'src/app/shared/service/localDateTime.service';
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, } from 'ng-zorro-antd/upload';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { SignOffTemplateComponent } from '../_components/sign-off/sign-off.component';
import Decimal from 'decimal.js';


@Component({
  standalone: false,
  selector: 'app-rq204',
  templateUrl: './rq204.component.html',
  styleUrls: ['./rq204.component.scss']
})

export class RQ204Component implements OnInit {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;
  nzFilterOption = () => true;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  isCanOperableType: boolean = false;
  detailListTableColumn = ExpensesTableColumn;
  // 依 area 條件過濾實際要顯示明細欄位（TW 隱藏 actualAmt）
  get visibleDetailListTableColumn() {
    const hiddenColumnKeys: string[] = [];
    if (this.area === 'TW') {
      hiddenColumnKeys.push('actualAmt');
    }
    if (hiddenColumnKeys.length === 0) return this.detailListTableColumn;
    return this.detailListTableColumn.filter(
      (col) => !hiddenColumnKeys.includes(col.columnKey)
    );
  }
  /** TW 時是否隱藏「含稅總金額」*/
  get showInvoiceTaxColumns(): boolean {
    return this.area !== 'TW';
  }
  /** 不含稅金額：優先使用明細；若無則依發票 */
  getDetailPriceExcludingTax(data: ExpensesInfo): number {
    if (data?.exclusiveTaxAmt != null) return data.exclusiveTaxAmt;
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null) {
      const amt = inv.amount ?? (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : null);
      if (amt != null) return Number(amt);
    }
    return new Decimal(data?.appliedAmount ?? 0).toNumber();
  }
  /** 稅額：優先使用明細；若無則依發票 */
  getDetailTaxAmount(data: ExpensesInfo): number {
    if (data?.taxexpense != null) return data.taxexpense;
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null && inv.taxamount != null) return Number(inv.taxamount);
    return 0;
  }
  /** 明細表「不含稅金額」「稅額」顯示格式：NTD 為整數，非 NTD 為有小數再顯示最多兩位 */
  getDetailTaxNumberFormat(data: ExpensesInfo): string {
    return this.formatService.numberPipeFormatByCurrency(data?.curr);
  }
  detailTableData: ExpensesInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  fileList: any[] = [];
  employeeList: any[] = [];
  exTotalWarning: any[] = [];
  isFinUser: boolean = false;
  selfLossAmount: number = 0;
  companyLossAmount: number = 0;
  rno: string;
  company: string;
  preUrl: string;
  needPaper: string = '';
  showTransformButton: boolean = false;
  paymentWayList: any[] = [];
  hasFinance1Role: boolean = false;
  // 簽核成員與流程階段
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  isFinance1Pending: boolean = false;
  // 發票編輯用
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  // 入賬明細驗證
  cashCarryValidationResult: any = null;
  carryDetailData: any[] = [];
  /** 用於禁用發票編輯 */
  postedCarryItemSeqSet = new Set<number>();
  curr: string = '';
  area: string = '';
  canEditAmountArea: boolean = false;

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

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public commonSrv: CommonService,
    public formatService: FormatService,
    private cdr: ChangeDetectorRef,
    private localDateTimeService: LocalDateTimeService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.infoForm = this.fb.group({
      applicantEmplid: [{ value: null, disabled: true }],
      cname: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      companyCode: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: true }],
      payeeId: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: true }],
      projectCode: [{ value: null, disabled: true }],
      paymentway: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualExpenseAmt: [{ value: 0, disabled: true }],
      actualPayment: [0],
      inviteColleague: [null],
      inviteType: [null],
      comment: [null],
      paymentWay: [{ value: null, disabled: true }],
      borrowedAmount: [{ value: 0, disabled: true }],
    });
    this.getEmployeeInfo();
    this.getRnoInfo();
    this.getPaymentList();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.hasFinance1Role = hasPermission;
    });
  }
  /**
   * ng-zorro 表單自動提示的翻譯配置
   */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
  /**
   * 使用者資訊
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) { this.message.error('Can not get user information. Please refresh the page...', { nzDuration: 6000 }); }
  }
  /**
   * 取得單據角色
   */
  getRnoRole() {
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
   * 是否為簽核成員（由 sign-off 子元件輸出）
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
   * 簽核流程（由 sign-off 子元件輸出）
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
   * 是否顯示入賬明細列表
   */
  showCarryDetail(): boolean {
    // 如果沒有 Finance 1 角色，則不顯示入帳明細
    if (!this.hasFinance1Role) {
      return false;
    }
    // 如果簽核流程為空，則不顯示入帳明細
    if (!this.signList || !Array.isArray(this.signList) || this.signList.length == 0) {
      return false;
    }
    // 查找所有 Finance 1 步驟
    const finance1Steps = this.signList.filter(
      step => step.step == ERSConstants.FlowStep.Finance1 || step.stepname == ERSConstants.FlowStep.Finance1
    );
    // 只要有一個不是 future_approval 就返回 true
    const isToFinance1 = finance1Steps.some(
      step => step.status !== ERSConstants.FormStatus.FutureApproval
    );

    // 有些step會用,區分多個signUser，需要拆分後比對
    // 以 , 或 ; 拆成單一簽核人（格式：userId/UserName）
    const signUserArray = this.signList
      .map(step => step.signUser.split(/[,;]/).map(s => s.trim()))
      .flat()
      .filter(s => s.length > 0);
    const signUserIdArray = signUserArray.map(signUser => signUser.split('/')[0].trim());
    const isRnoSignUser = signUserIdArray.some(signUserId => this.userInfo?.alluserid?.includes(signUserId));

    // 有簽到會計一 & 是該單據Signer且有會計角色，才顯示入帳明細
    return isToFinance1 && isRnoSignUser;
  }
  /**
   * 當前簽核人且流程在 Finance 1 待簽核，允許編輯實際支付金額
   */
  private amountIsEdit(): void {
    if (this.isSignMember && this.isFinance1Pending && this.canEditAmountArea) {
      this.infoForm.controls.actualPayment.enable();
    } else {
      this.infoForm.controls.actualPayment.disable();
    }
  }
  /**
   * 保存實際支付金額
   */
  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    this.isSpinning = true;
    const dto = {
      rno: this.rno,
      amount: this.infoForm.controls.totalAmt.value,
      actamt: this.infoForm.controls.actualPayment.value,
      cuser: this.userInfo?.emplid
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashAmount,
      dto
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          // 標記實際支付金額已寫入 DB，避免 approve 時誤用未存檔的表單值檢核
          this.infoForm.controls.actualPayment.markAsPristine();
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
   * 取得單據資訊
   */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.infoForm.controls.rno.setValue(rno);
        this.rno = rno;
        this.getRnoRole();
        this.preUrl = data.preUrl;
        // 获取单据信息
        this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormData, { rno: rno }).subscribe(res => {
          if (res != null && res.status === 200 && !!res.body) {
            if (res.body.status == 1) {
              this.assembleFromData(res.body.data);
              this.cdr.detectChanges();
            }
            else { this.message.error(res.body.message, { nzDuration: 6000 }); }
          }
          else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
        });
      }
    });
  }
  /**
   * 組裝單據資訊
   */
  assembleFromData(value): void {
    let headData = value.head;
    let listData = value.detail;
    this.attachmentList = value.file;
    let summaryAtmData = value.amount;

    if (headData != null) {
      this.infoForm.controls.borrowedAmount.setValue(headData.amount);
      this.needPaper = headData?.needPaper ?? '';
      this.company = headData.company;
      this.curr = headData.currency;
      this.infoForm.patchValue({
        applicantEmplid: headData.cuser,
        cname: headData.cname,
        dept: headData.deptid,
        companyCode: headData.company,
        ext: headData.ext,
        payeeId: headData.payeeId,
        applicantName: headData.payeename,
        rno: headData.rno,
        expenseProject: headData.dtype,
        projectCode: headData.projectcode,
        paymentway: headData.paymentway
      });

      // 單獨處理 'paymentway'
      this.commonSrv.getDataDictionaryByDetail(headData.paymentway, ERSConstants.DataDictionary.PaymentMethod).subscribe(
        (data) => {
          let localizedPaymentName = null;

          if (data) {
            localizedPaymentName = this.commonSrv.getLocalizedName(
              data.name,
              data.nameZhcn,
              data.nameZhtw,
              data.nameEs,
              data.nameVn,
              data.nameCz
            );
          }

          // 如果語系處理後的 Result 為 NULL，使用 headData.paymentname
          const finalPaymentway = localizedPaymentName || headData.paymentname;

          // 單獨更新表單 'paymentway'
          this.infoForm.patchValue({
            paymentway: finalPaymentway,
          });
        },
      );
    }

    if (summaryAtmData != null) {
      this.infoForm.controls.totalAmt.setValue(summaryAtmData.amount);
      this.infoForm.controls.actualExpenseAmt.setValue(summaryAtmData.actamt);
      this.infoForm.controls.actualPayment.setValue(summaryAtmData.actamt);
    }
    this.attachmentList.map(async (o) => {
      o.id = o.id,
        o.uid = o.id,
        o.name = o.filename,
        o.status = 'done',
        o.url = this.commonSrv.changeDomain(o.url),
        o.type = o.filetype,
        o.originFileObj = await this.commonSrv.getFileData(o.url, o.filename, o.type);
    });
    if (listData != null) {
      if (listData?.[0]?.expDigest) {
        this.exTotalWarning.push(listData?.[0].expDigest);
      }
      listData.map(o => {
        let individualAffordAmt = 0;
        let companyAffordAmt = 0;
        let selfTaxAmt = 0;
        o.fileList.map(i => {
          i.url = this.commonSrv.changeDomain(i.url); // 将 i.url 修改为新的域名
          i.invno = i.invoiceno; // 添加 invno 属性
          return i;
        })
        o.invList.map(i => {
          if (i.undertaker == 'self') {
            individualAffordAmt += Number(i.amount);
            selfTaxAmt += Number(i.taxloss);
          }
          else if (i.undertaker == 'company') {
            companyAffordAmt += Number(i.amount);
          }
          if (i.expcode != null && i.expcode != '') {
            this.exTotalWarning.push(i.expcode);
          }
        });
        this.detailTableData.push({
          seq: o.seq,
          id: o.seq,
          feeDate: formatDateOnly(o.rdate),
          entertainObject: o.object,
          accompany: o.keep,
          remark: o.remarks,
          digest: o.summary,
          expenseAttribDept: o.deptid,
          curr: o.currency,
          appliedAmount: o.amount1,
          toLocalCurrAmount: o.baseamt,
          exchangeRate: o.rate,
          selfAffordAmt: individualAffordAmt,
          companyAffordAmt: companyAffordAmt,
          whiteRemark: o.assignment,
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          advanceRno: o.advancerno,
          advanceAmount: o.advanceamount,
          senarioname: o.senarioname,
          invoiceDetailList: o.invList,
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
        });
        this.invoiceFileList = this.invoiceFileList.concat(o.invList).sort((a, b) => a.item - b.item);
      });
      // 計算稅損金額
      this.selfLossAmount = this.detailTableData.reduce((sum, item) => sum + item.selfTaxAmt, 0);
      this.companyLossAmount = this.detailTableData.reduce((sum, item) => sum + item.companyAffordAmt, 0);
      // 報銷情境排序
      this.detailTableData = this.detailTableData.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];
    }
    this.area = headData.area;
    // 設定地區編輯權限 - TW 或 MY 地區可以編輯
    this.canEditAmountArea = (
      this.area == ERSConstants.Area.TW ||
      this.area == ERSConstants.Area.MY ||
      this.area == ERSConstants.Area.SG ||
      this.area == ERSConstants.Area.PH
    );
    // 是否可以編輯實際報銷金額
    this.amountIsEdit();
    this.isSpinning = false;
  }
  /**
   * 取得發票資訊
   */
  checkInvoiceDetail(id: number): void {
    this.fileList = this.invoiceFileList.filter(o => o.seq == id);
  }

  /**
   * 查看發票圖片
   */
  viewInvoiceImage(id: number): void {
    this.fileList = this.invoiceFileList.filter(o => o.seq == id);

    if (this.fileList.length > 0) {
      this.fileList.forEach(item => {
        if (item.fileurl?.toString().length > 0) {
          const fileName = (item?.filename ?? item?.name ?? item?.invno ?? '').toString().trim();
          void this.commonSrv.openFileWithHeicDirectDownload(item.fileurl, fileName);
        }
        else
          this.message.warning(this.translate.instant('fileNotExists'), { nzDuration: 6000 });
      });
    }
    else {
      this.message.warning(
        this.translate.instant('fileNotExists'),
        { nzDuration: 6000 }
      );
    }
  }

  /**
   * 檢查該明細是否有發票號碼
   */
  hasInvoiceNo(data: any): boolean {
    const list = (this.invoiceFileList || []).filter(i => i.seq == data.id);
    if (!list || list.length === 0) {
      return false;
    }
    return list.some(inv => {
      const invno = inv.invno || inv.invoiceid || '';
      return invno && invno.trim() !== '';
    });
  }

  /**
   * 編輯發票
   */
  editInvoice(data: any): void {
    this.currentEditRowId = data.id;
    const list = (this.invoiceFileList || []).filter(i => i.seq == data.id);
    this.currentInvoiceList = list.map(inv => ({
      id: inv.id,
      sellertaxid: inv.sellerTaxId || '',
      invno: inv.invno || '',
      invdate: inv.invdate || '',
      ...inv
    }));
    this.showInvoiceEditModal = true;
  }
  /**
   * 發票編輯彈窗顯示/隱藏
   */
  handleInvoiceEditVisibleChange(visible: boolean): void {
    this.showInvoiceEditModal = visible;
    if (!visible) {
      this.currentInvoiceList = [];
      this.currentEditRowId = null;
    }
  }
  /**
   * 發票批量儲存成功後，更新前端快取
   */
  handleInvoiceEditSaved(updatedInvoices: any[]): void {
    if (this.currentEditRowId !== null) {
      // 更新內存中的 invoiceFileList
      const ids = new Set(updatedInvoices.map(x => x.id));
      const mergeOneInvoice = (inv: any) => {
        if (!ids.has(inv.id)) {
          return inv;
        }
        const newer = updatedInvoices.find(u => u.id === inv.id);
        return {
          ...inv,
          sellerTaxId: newer.sellerTaxId,
          sellertaxid: newer.sellertaxid,
          collectionNo: newer.collectionNo,
          paymentNo: newer.paymentNo,
          unifycode: newer.unifycode,
          invno: newer.invno,
          invdate: newer.invdate,
          rdate: newer.rdate
        };
      };
      this.invoiceFileList = (this.invoiceFileList || []).map(mergeOneInvoice);
      if (updatedInvoices.length > 0 && this.currentEditRowId != null) {
        const firstInv = updatedInvoices[0];
        this.detailTableData = (this.detailTableData || []).map(row => {
          if (row.id !== this.currentEditRowId) {
            return row;
          }
          let feeDateNext = row.feeDate;
          if (firstInv != null && firstInv.invdate != null) {
            feeDateNext = dateToString2(convertToAsiaTime(new Date(firstInv.invdate), false));
          }
          let unifyNext = row.unifycode;
          if (firstInv != null && firstInv.unifycode != null) {
            unifyNext = firstInv.unifycode;
          }
          return {
            ...row,
            feeDate: feeDateNext,
            unifycode: unifyNext,
            // 明細表「賣方稅號」綁定 invoiceDetailList[].collectionNo，須與 invoiceFileList 一併更新
            invoiceDetailList: (row.invoiceDetailList || []).map(mergeOneInvoice)
          };
        });
      }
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
   * 發票編輯彈窗取消
   */
  handleInvoiceEditCancel(): void {
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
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

    // 驗證入賬明細31/39分錄總和（扣除21）與實際支付金額是否一致
    const carryDetail31Data = this.carryDetailData.filter(item => item.postkey === '31' || item.postkey === '39');
    if (carryDetail31Data.length === 0) {
      // 如果沒有31分錄，不需要驗證
      return true;
    }

    const carryDetail21Data = this.carryDetailData.filter(item => item.postkey === '21');

    const sumActAmt = (items: any[], field: 'actamt1' | 'actamt2') =>
      items.reduce((sum, item) => sum.plus(new Decimal(item[field] || 0)), new Decimal(0));

    // 外幣 - 31/39 合計減去 21 合計
    const total31Amount = sumActAmt(carryDetail31Data, 'actamt1').minus(sumActAmt(carryDetail21Data, 'actamt1'));

    // 本位幣 - 31/39 合計減去 21 合計
    const totalLocal31Amount = sumActAmt(carryDetail31Data, 'actamt2').minus(sumActAmt(carryDetail21Data, 'actamt2'));

    // 實際報銷總計金額 - 使用 Decimal.js 進行精確計算
    const actualAmount = new Decimal(this.infoForm.controls.actualPayment.value || 0);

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
   * 批准
   */
  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    if (this.isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
      this.message.error(this.translate.instant('missing-accounting-details'));
      this.isSpinning = false;
      return;
    }
    // 若有入帳明細需檢核金額，且實際支付金額已修改未存檔，則不允許批准（避免檢核用表單值但 DB 仍為舊值）
    if (this.carryDetailData?.length > 0 && this.infoForm.controls.actualPayment.dirty) {
      this.message.error(this.translate.instant('save-actual-amount-before-approve'));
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
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map(o => {
        return { seq: o.id, assignment: o.whiteRemark }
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
    if (!this.isCanOperableType) {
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
 * sign-off 傳來的「返回」事件
 */
  return(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.whiteRemark
        };
      });
    }

    if (!this.isCanOperableType) {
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
   * 轉換
   */
  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map(o => {
        return { seq: o.id, assignment: o.whiteRemark }
      });
    }
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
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
   * 取得支付方式列表
   */
  getPaymentList() {
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: { category: 'payment_method' },
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.QueryDataDictionary,
      queryParam
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.paymentWayList = res.body.data;
      }
    });
  }

  /**
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }

  /**
   * 入賬明細資料
   */
  handleCashCarryDataChange(data: any[]): void {
    this.carryDetailData = data;
    const posted = (this.carryDetailData || [])
      .filter((r: any) => r?.post_status === 'Posted')
      .map((r: any) => Number(r?.CarryItem))
      .filter((n: any) => Number.isFinite(n));
    this.postedCarryItemSeqSet = new Set<number>(posted);
  }

  /** 若入賬明細存在 Posted 且 CarryItem 對應此 seq，則禁止編輯發票  */
  canEditInvoiceByCarryStatus(detailRow: any): boolean {
    const seq = Number(detailRow?.id ?? detailRow?.seq);
    if (!Number.isFinite(seq)) return true;
    return !this.postedCarryItemSeqSet.has(seq);
  }
  /**
   * 入賬明細驗證
   */
  handleCashCarryValidation(validation: any): void {
    this.cashCarryValidationResult = validation;
  }

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return `${this.curr}: ${value.toLocaleString()}`;
    } else {
      return `${this.curr}:`;
    }
  };

  /**
   * 數字解析函數（使用格式化服務）
   */
  parser = this.formatService.formatNumberParser;

  DownloadInvs() {
    let totalDetailTableData: any[] = [];
    this.detailTableData.forEach((o) => {
      const files = this.invoiceFileList.filter((i) => i.seq === o.seq);
      files.forEach((i) => {
        i.scenarioTypeName = o.senarioname;
      });
      totalDetailTableData = totalDetailTableData.concat(files);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }


  // 上传前校验，直接对attachmentList和supplementAttachmentList操作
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
    this.supplementAttachmentList = [];
    this.cdr.markForCheck();
  }

  // 判斷 input 輸入框是否可編輯
  get isEditEnabled(): boolean {
    // 預設為 false，如果條件未完全符合（完全匹配），直接返回 false
    if (!this.isSignMember || !this.isFinance1Pending || !this.canEditAmountArea) {
      return false;
    }
    return true; // 如果條件完全匹配，返回 true
  }

  beforeUploadHandler(listName: 'attachmentList' | 'attachList') {
    return (file: NzUploadFile, fileList: NzUploadFile[]) => {
      const targetList = listName === 'attachmentList' ? this.attachmentList : this.attachmentList;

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
  onFileListChange(updatedFiles: NzUploadFile[], listName: 'attachmentList' | 'attachList'): void {
    if (listName === 'attachmentList') {
      this.attachmentList = updatedFiles; // 更新主檔案列表
    }
  }

  // 文件移除事件处理 (Head)
  onFileRemove(file: NzUploadFile, listName: 'attachmentList' | 'attachList'): void {
    if (listName === 'attachmentList') {
      this.attachmentList = this.attachmentList.filter((item) => item.uid !== file.uid);
      console.log('Head Upload:', file);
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

  print() {
    this.commonSrv.print(new Set<string>([this.rno]))
  }

}
