import { Component, OnInit, Injector, ChangeDetectorRef, ViewChild } from '@angular/core';
import { URLConst } from 'src/app/shared/const/url.const';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { ExcelTableColumn } from '../rq801/classes/table-column';
import { Cash5ExcelDto } from '../rq801/classes/data-item';
import { BaseComponent } from 'src/app/ERS-Pages/base.component';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { SafeResourceUrl } from '@angular/platform-browser';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { SignOffTemplateComponent } from '../_components/sign-off/sign-off.component';
import { CashCarryTableComponent } from '../../shared/components/common/CashCarrytable/CashCarrytable.component'
import Decimal from 'decimal.js';
import { tr } from 'date-fns/locale';
@Component({
  standalone: false,
  selector: 'app-rq804',
  templateUrl: './rq804.component.html',
  styleUrls: ['./rq804.component.scss'],
})

export class RQ804Component extends BaseComponent implements OnInit {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;
  @ViewChild(CashCarryTableComponent) CashCarryTableComponent!: CashCarryTableComponent; // 獲取子元件的實例

  nzFilterOption = () => true;
  preUrl: string;
  needPaper: string = '';
  company: string;
  isSpinning: boolean = false;
  //本位幣
  baseCurrency: string = '';
  // 表單數據
  detailListTableColumn = ExcelTableColumn;
  detailTableData: Cash5ExcelDto[] = [];
  IinvoiceDataList: any[] = [];
  allFileList: any[] = [];
  carryDetailByFile: any[] = [];
  // 元件控制
  editloading = false;
  showModal = false;
  isSaveLoading = false;
  isRepostLoading = false;
  isFinUser: boolean = false;
  showTransformButton: boolean = false;
  canShowCheckbox: boolean = false;
  isCarryDetailByFile: boolean = false;

  // 簽核成員與流程階段
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  isFinance1Pending: boolean = false;
  isCanOperableType: boolean = false;

  // 發票編輯相關屬性
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  // 入賬明細相關屬性
  carryDetailData: any[] = [];
  cashCarryValidationResult: any = null;
  hasFinance1Role: boolean = false;
  // 報銷類型:
  reimbursementList: any[] = [];
  expensetype: boolean = true;
  forex: string = '';
  attachmentList: any[] = [];
  //匯率
  rate: number = 1;

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };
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
  selectedAttachments: any[] = []; // 存储需要的附件数据
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: true,
  };
  constructor(
    private formatService: FormatService,
    protected injector: Injector,
    private cdr: ChangeDetectorRef,
    private authService: AuthService) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = true;
    this.infoForm = this.fb.group({
      companyCode: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }],
      requestAmount: [{ value: 0, disabled: true }],
      deductionAmount: [{ value: 0, disabled: true }],
      actualReimbursementAmount: [{ value: 0, disabled: true }],
      vendor: [{ value: null, disabled: true }],
      paymentdate: [{ value: null, disabled: true }],
    });

    this.getEmployeeInfo();
    this.checkIsAccount();

    this.commonSrv.GetValueByKey('CreatCarryDetailByFile').subscribe((result) => {
      this.carryDetailByFile = result?.split(',') || [];
    });

    this.getRnoInfo().subscribe(formData => {
      if (formData) {
        this.assembleFromData(formData);
      } else {
        console.log('No form data or an error occurred.');
      }
    });

    // 檢查入賬明細顯示
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.hasFinance1Role = hasPermission;
    });

    // 報銷類型
    this.commonSrv.getDataDictionaryTypeList(ERSConstants.DataDictionary.reimbursement).subscribe(
      (data) => {
        this.reimbursementList = data;
      }
    );
  }
  /**
   * 是否為簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
    console.log("isSignMember" + this.isSignMember)
    this.amountIsEdit();
  }
  /**
   * 是否顯示按鈕
   */
  handleShowResendButtonChange(showResend: boolean): void {
    this.showResendButton = showResend;
  }
  /**
   * 簽核流程
   */
  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;

    // 確保陣列存在且有內容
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
        this.supplementAttachmentList = this.attachmentList;
      } else {
        this.canUploadAttachment = false;
        this.supplementAttachmentList = [];
      }

      // 財務入帳後後返回需要可以修正附件功能
      if (Array.isArray(steps) && steps.some(item => item.step === ERSConstants.FlowStep.ApplicantSupplement && item.status === ERSConstants.FormStatus.PendingApproval)) {
        this.canUploadAttachment = true;
        this.supplementAttachmentList = this.attachmentList;
      } else {
        this.canUploadAttachment = false;
        this.supplementAttachmentList = [];
      }

    } else {
      this.isFinance1Pending = false;
      this.canUploadAttachment = false;
    }
    // 更新欄位編輯狀態
    this.amountIsEdit();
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
    // 有些step會用;區分多個signUser，需要拆分後比對
    // 以 , 或 ; 拆成單一簽核人（格式：userId/UserName）
    const signUserArray = this.signList
      .map(step => step.signUser.split(/[,;]/).map(s => s.trim()))
      .flat()
      .filter(s => s.length > 0);
    const signUserIdArray = signUserArray.map(signUser => signUser.split('/')[0].trim());
    // 單據所有簽核步驟ID，看user是否為該單據簽何人之一
    const isRnoSignUser = signUserIdArray.some(signUserId => this.userInfo?.alluserid?.includes(signUserId));
    // 有簽到會計一 & 是該單據Signer且有會計角色，才顯示入帳明細
    return isToFinance1 && isRnoSignUser;
  }
  /**
   * 當前簽核人且流程在 Finance 1 待簽核，實際報銷金額欄位可編輯
   */
  private amountIsEdit(): void {
    if (this.isSignMember && this.isFinance1Pending && this.canEditAmountArea) {
      this.infoForm.controls.actualReimbursementAmount.enable();
    } else {
      this.infoForm.controls.actualReimbursementAmount.disable();
    }
  }
  /**
   * 存實際報銷金額
   */
  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    this.isSpinning = true;
    const requestAmount = this.infoForm.controls.requestAmount.value;
    const actualReimbursementAmount = this.infoForm.controls.actualReimbursementAmount.value;
    const convertedAmount = this.formatService.roundMoneyByCurrency(Number(requestAmount) * this.rate, this.baseCurrency);
    const convertedActamt = this.formatService.roundMoneyByCurrency(Number(actualReimbursementAmount) * this.rate, this.baseCurrency);

    const cashAmountDto = {
      rno: this.rno,
      amount: convertedAmount,
      actamt: convertedActamt,
      cuser: this.userInfo?.emplid,
      forex: this.currency,
      // forexamount：外幣申請金額（不隨實際調整而改）
      forexamount: this.formatService.roundMoneyByCurrency(Number(requestAmount), this.currency),
      // forexactamt：外幣實際金額（可隨實際調整而改）
      forexactamt: this.formatService.roundMoneyByCurrency(Number(actualReimbursementAmount), this.currency),
    };

    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.UpdateCashAmount,
      cashAmountDto
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          // 標記實際報銷金額已寫入 DB，避免 approve 時誤用未存檔的表單值檢核
          this.infoForm.controls.actualReimbursementAmount.markAsPristine();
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
   * 編輯發票
   */
  editInvoice(): void {
    // 設定當前編輯ID
    this.currentEditRowId = 0;
    // 準備發票資料
    this.currentInvoiceList = (this.IinvoiceDataList || []).map(invoice => ({
      id: invoice.id,
      sellertaxid: invoice.sellerTaxId || invoice.paymentNo || '',
      invno: invoice.invno || invoice.invoiceNo || '',
      invdate: invoice.invdate || '',
      // 保留原始資料的其他屬性
      ...invoice
    }));
    // 顯示編輯彈窗
    this.showInvoiceEditModal = true;
  }
  /**
   * 入賬明細變更
   */
  handleCashCarryDataChange(data: any[]): void {
    this.carryDetailData = data || [];
  }
  /**
   * 入賬明細驗證
   */
  handleCashCarryValidation(validation: any): void {
    this.cashCarryValidationResult = validation || { isValid: true };
  }
  /**
   * 組裝表單數據
   */
  assembleFromData(value): void {
    this.isSpinning = true;
    let headData = value.head;
    let listData = value.detail;
    let summaryAtmData = value.amount;
    this.attachmentList = value.file;

    this.allFileList = value.file;
    this.IinvoiceDataList = value.invList;
    this.infoForm.controls.rno.setValue(this.rno);
    // Header 申请人信息
    if (headData != null) {
      this.company = headData.company;
      this.infoForm.controls.companyCode.setValue(headData.company);
      this.infoForm.controls.expenseProject.setValue(headData.dtype);
      this.infoForm.controls.applicantEmplid.setValue(headData.payeeId);
      this.infoForm.controls.applicantName.setValue(headData.payeename);
      this.infoForm.controls.dept.setValue(headData.deptid);
      this.infoForm.controls.paymentdate.setValue(headData.paymentdate);

      this.needPaper = headData?.needPaper ?? '';

      if (headData.expensetype == ERSConstants.Expensetype.vendor) {
        this.getVendorDetail(headData.vendor);
      }
      else {
        this.expensetype = false;
        const reimbursementName = this.reimbursementList.find(
          (item) => item.value === headData.expensetype
        );
        const localizedName = reimbursementName
          ? this.commonSrv.getLocalizedName(
            reimbursementName.name,
            reimbursementName.nameZhcn,
            reimbursementName.nameZhtw,
            reimbursementName.nameEs,
            reimbursementName.nameVn,
            reimbursementName.nameCz
          )
          : headData.expensetype;

        this.infoForm.controls.vendor.setValue(localizedName);
      }
    }

    // 報銷明細
    if (listData != null) {
      listData.map(o => {
        const projectCode = o.pjcodeDto?.code || '';
        const projectDesc = o.pjcodeDto?.description || '';

        this.detailTableData.push({
          id: o.id,
          rno: o.rno,
          senarioid: o.senarioid,
          senarioname: o.senarioname,
          deptid: o.deptid,
          expname: o.expname,
          agentemplid: o.agentemplid,
          unifycode: o.unifycode,
          summary: o.summary,
          requestrno: o.requestrno,
          invoice: o.invoice,
          rdate: o.rdate,
          pretaxamount: o.pretaxamount,
          importtax: o.importtax,
          taxexpense: o.taxexpense,
          amount1: o.amount1,
          taxbaseamount: o.taxbaseamount,
          expcode: o.expcode,
          tradePromotionFee: o.tradePromotionFee,
          acctcode: o.acctcode,
          whiteRemark: o.assignment,
          currency: o.currency,
          rate: o.rate,
          assignment: o.assignment,
          projectcode: projectCode,
          projectcodeDisplay: projectCode && projectDesc ? `${projectCode}-${projectDesc}` : '',
          baseamt: o.baseamt,
          basecurr: o.basecurr,
          requirespaperattachment: false,
          requiresinvoice: false,
          requiresattachment: false,
          attachmentname: '',
          attachmentnotice: '',
        });
      });

      this.detailTableData = this.detailTableData?.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];
    }

    this.isCarryDetailByFile = this.detailTableData
      .filter(data => data.expcode)
      .some(data =>
        this.carryDetailByFile
          .map(file => file.trim().toLowerCase())
          .includes(data.expcode.trim().toLowerCase())
      );

    const firstRate = this.detailTableData?.[0]?.rate;
    // 報銷金額
    if (summaryAtmData != null) {
      this.rate = firstRate || 1;

      // 申請金額，保留 2 位小數
      const convertedAmount = parseFloat((summaryAtmData.amount / this.rate).toFixed(2));
      this.infoForm.controls.requestAmount.setValue(summaryAtmData.forexamount);

      // 實際報銷金額
      const forexActAmt = (summaryAtmData.forexactamt != null && summaryAtmData.forexactamt !== '' && summaryAtmData.forexactamt != 0)
        ? summaryAtmData.forexactamt
        : summaryAtmData.forexamount;
      this.infoForm.controls.actualReimbursementAmount.setValue(forexActAmt);
      this.currency = summaryAtmData.forex;
      this.forex = summaryAtmData.forex;
      // 本位幣判斷外幣時顯示小數
      this.baseCurrency = this.detailTableData?.[0]?.basecurr ?? this.currency ?? '';
    }


    this.area = headData.area;
    this.attachmentList.map(async (o) => {
      o.id = o.id,
        o.uid = o.id,
        o.name = o.filename,
        o.status = 'done',
        o.url = this.commonSrv.changeDomain(o.url),
        o.type = o.filetype,
        o.originFileObj = await this.commonSrv.getFileData(o.url, o.filename, o.type);
    });

    // 設定地區編輯權限 - TW 或 MY 地區可以編輯
    this.canEditAmountArea = (
      this.area == ERSConstants.Area.TW ||
      this.area == ERSConstants.Area.MY ||
      this.area == ERSConstants.Area.SG ||
      this.area == ERSConstants.Area.PH
    );
    // 是否可以編輯實際報銷金額
    this.amountIsEdit();

    console.log(this.attachmentList);
    this.isSpinning = false;
  }

  /**
   * 取得廠商完整資訊
   */
  getVendorDetail(vendor: string): void {
    this.service.doGet(`${this.environmentConfig.authConfig.ersUrl + URLConst.GetVendorDetailByNo}/${vendor}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.infoForm.controls.vendor.setValue(res.body.data?.venderCode + "-" + res.body.data?.venderName);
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

    // 驗證入賬明細31/39分錄總和（扣除21）與請款金額是否一致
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
    const actualAmount = new Decimal(this.infoForm.controls.actualReimbursementAmount.value || 0);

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
   * 簽核
   */
  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    if (this.isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
      this.message.error(this.translate.instant('missing-accounting-details'));
      this.isSpinning = false;
      return;
    }
    // 若有入帳明細需檢核金額，且實際報銷金額已修改未存檔，則不允許批准（避免檢核用表單值但 DB 仍為舊值）
    if (this.carryDetailData?.length > 0 && this.infoForm.controls.actualReimbursementAmount.dirty) {
      this.message.error(this.translate.instant('save-actual-amount-before-approve'));
      this.isSpinning = false;
      return;
    }
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      this.isSpinning = false;
      return;
    }
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.whiteRemark,
          taxexpense: o.taxexpense,
        };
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
    debugger;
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
  * 重新簽核
  */
  review(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Review(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }


  /**
   * 轉交
   */
  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.whiteRemark,
          taxexpense: o.taxexpense,
        };
      });
    }
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }
  /**
   * 會計備註
   */
  editRow(id: number): void {
    this.showModal = true;
  }
  /**
   * 取消
   */
  handleCancel() {
    this.showModal = false;
    this.editloading = false;
  }
  /**
   * 確定
   */
  handleOk() {
    if (this.editForm.controls.expenseAmt.value === null || !this.editForm.controls.accountingRemarks.value) {
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    let param = {
      id: this.editForm.controls.id.value,
      remarks: this.editForm.controls.accountingRemarks.value,
    };

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.UpdateCashDetailRemark, param
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.showModal = false;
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

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return `${this.currency}: ${value}`;
    } else {
      return `${this.currency}:`;
    }
  };

  /**
   * 數字解析函數（使用格式化服務）
   */
  parser = this.formatService.formatNumberParser;


  // 上传前校验 阻擋重複檔名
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
          this.service.Post(
            this.environmentConfig.authConfig.ersUrl + URLConst.SupplementFile,
            formData
          )
        );
      } catch (err) {
        this.message.error('上传失败: ' + (file.name || ''));
      }
    }
    this.message.success('上传成功');
    this.reloadCashFile(this.rno);
    this.supplementAttachmentList = [];
    this.cdr.markForCheck();
  }

  /**
   * 勾選框狀態變換
   */
  toggleDeanWay(item: any): void {
    item.isForAccounting = !item.isForAccounting;
  }

  /**
   * 判斷當前簽核狀態 (Finance 1)
   */
  updateCheckboxState(state: boolean): void {
    this.canShowCheckbox = state;
  }

  /**
   * 重新抓取附件
   */
  reloadCashFile(rno: string): void {
    this.commonSrv.getCashFile(rno).subscribe((data: any[]) => {
      this.attachmentList = data;
      this.attachmentList.map(i => i.url = this.commonSrv.changeDomain(i.url));
      this.attachmentList = [...this.attachmentList];
    });
  }

  /**
   * 是否顯示 Way2 勾選框
   */
  get showDeanWayCheckbox(): boolean {
    return this.canShowCheckbox && this.isSignMember && this.isCarryDetailByFile;
  }

  /**
   * 入帳清單明細是否為空（用於控制「依據附件產生入帳清單」按鈕與附件勾選的顯示）
   */
  get isCarryDetailEmpty(): boolean {
    return !this.carryDetailData || this.carryDetailData.length === 0;
  }

  /**
   * 是否為外幣
   */
  get isForeignCurrencyDisplay(): boolean {
    return !!(this.currency && this.baseCurrency && this.currency !== this.baseCurrency);
  }

  /**
   * 確認報銷情景是否需依照附件產入帳明細（非同步：結果寫入 this.isCarryDetailByFile，訂閱回調後才會有正確值）
   */
  CreatCarryDetailByFile(): boolean {
    // 取得 Appconfig 設定
    let matchResult = false; // 用來儲存是否有匹配的結果

    this.commonSrv.GetValueByKey('CreatCarryDetailByFile').subscribe((result: string) => {
      // 将服务端返回的字符串转换为数组
      this.carryDetailByFile = result?.split(',') || [];

      // 判斷是否存在匹配
      matchResult = this.detailTableData.some(data =>
        this.carryDetailByFile.includes(data.senarioid)
      );
    });
    return matchResult;
  }

  /**
   * 確認報銷情景是否需依照附件產入帳明細
   */
  CarryDetailByFile(): void {
    this.isRepostLoading = true;
    console.log(this.attachmentList);
    const selectedIds = this.attachmentList
      .filter(item => item.isForAccounting)
      .map(item => ({
        id: item.id,
        name: item.filename,
        rno: item.rno,
        url: item.url
      }));

    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: {
        selectedIds,
        companyCode: this.company
      },
    };

    // 后端 URL
    const url = `${this.environmentConfig.authConfig.ersUrl}${URLConst.CashCarryHeadAndDetailByFile}`;

    // 发送请求
    this.service.Post(url, queryParam).subscribe(
      (res) => {
        this.isRepostLoading = false;
        if (res && res.status === 200 && res.body) {
          if (res.body.status === 1) {
            this.message.success(res.body.message);
            this.CashCarryTableComponent.getCashCarryDetailData();
          } else {
            this.message.error(res.body.message);
          }
        } else {
          this.message.error(this.translate.instant('server-error'));
        }
      },
      (error) => {
        this.isRepostLoading = false;
        this.message.error(this.translate.instant('operate-failed'));
      }
    );
  }

  /**
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }


  isSubmitButtonDisabled(): boolean {
    return !this.attachmentList.some(item => item.isForAccounting);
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
