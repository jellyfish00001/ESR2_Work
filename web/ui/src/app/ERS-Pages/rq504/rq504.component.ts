import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { ExpenseTableColumn, ExpenseTableColumnMX, OvertimeMealExpenseTableColumn, DriveFuelExpenseTableColumn, DetailTableColumn } from '../rq501/classes/table-column';
import { ExceptionDetail, GeneralExpenseInfo } from '../rq501/classes/data-item';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
import { dateToString2, convertToAsiaTime, formatDateOnly } from 'src/app/shared/service/date';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, } from 'ng-zorro-antd/upload';
import { SignOffTemplateComponent } from '../_components/sign-off/sign-off.component';
import Decimal from 'decimal.js';

@Component({
  standalone: false,
  selector: 'app-rq504',
  templateUrl: './rq504.component.html',
  styleUrls: ['./rq504.component.scss'],
})
export class RQ504Component implements OnInit {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;
  nzFilterOption = () => true;
  rno: string;
  company: string;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  detailListTableColumn = ExpenseTableColumn;
  detailListTableColumnMX = ExpenseTableColumnMX;
  detailTableData: GeneralExpenseInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  attachList: any[] = [];
  isSaveLoading = false;
  employeeList: any[] = [];
  exTotalWarning: any[] = [];
  isFinUser: boolean = false;
  type: string = null;
  preUrl: string;
  needPaper: string = '';
  showTransformButton: boolean = false;
  currency: string = '';
  // 簽核成員與流程階段
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  isFinance1Pending: boolean = false;
  // 發票編輯相關屬性
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  // 入賬明細相關屬性
  hasFinance1Role: boolean = false;
  carryDetailData: any[] = [];
  /** 用於禁用發票編輯 */
  postedCarryItemSeqSet = new Set<number>();
  cashCarryValidationResult: any = null;
  area: string = '';
  canEditAmountArea: boolean = false;
  //Check Appconfig company
  isSmartERS: boolean = false;
  invoiceDetailList: any[] = [];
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
  invoiceListTableColumn = DetailTableColumn;
  detailTableShowData: ExceptionDetail[] = [];
  isCanOperableType: boolean = false;

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    public formatService: FormatService,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    private commonSrv: CommonService,
    private cdr: ChangeDetectorRef,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.infoForm = this.fb.group({
      companyCode: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: true }],
      projectCode: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      scene: [{ value: null, disabled: true }],
      fileCategory: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }],
      borrowedAmount: [{ value: 0, disabled: true }],
    });
    this.getEmployeeInfo();
    this.getRnoInfo();
    // 檢查入賬明細顯示權限
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.hasFinance1Role = hasPermission;
    });

  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };
  /**
   * 獲取當前用戶信息
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
  }
  /**
   * 獲取RNO角色
   * 根據角色決定是否顯示轉交按鈕和啟用實際金額輸入框
   */
  getRnoRole() {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.CheckIsAccount,
      null
    ).subscribe((res) => {
      if (!!res && res.status === 200 && !!res.body) {
        if (res.body.status != 1) {
          this.message.error(res.body.message, { nzDuration: 6000 });
        } else {
          this.isFinUser = res.body.data;
          this.showTransformButton = res.body.data == 1;
        }
      } else if (res?.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 取單據信息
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
        this.Service.Post(
          this.EnvironmentconfigService.authConfig.ersUrl +
          URLConst.GetFormData,
          { rno: rno }
        ).subscribe((res) => {
          if (res != null && res.status === 200 && !!res.body) {
            if (res.body.status == 1) {
              this.assembleFromData(res.body.data);
              this.getSceneList();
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
    });
  }
  /**
   * 組裝數據
   */
  async assembleFromData(value): Promise<void> {
    let headData = value.head;
    let listData = value.detail;
    let allFileList = value.file;
    let invoiceDetailList = value.invList;
    this.invoiceDetailList = value.invList;
    let summaryAtmData = value.amount;
    let detailTableData = value.invList;
    // 刷新表格
    this.detailTableShowData = [...detailTableData];
    if (headData != null) {
      this.infoForm.controls.borrowedAmount.setValue(headData.amount);
      this.needPaper = headData?.needPaper ?? '';
      this.company = headData.company; // 設定 company 屬性

      this.commonSrv.CheckAppconfigByCompany('SmartERS', this.company).subscribe((result) => {
        this.isSmartERS = result;
      });

      // 使用 patchValue 方法來設定所有欄位值，包括 disabled 的欄位
      this.infoForm.patchValue({
        companyCode: headData.company,
        expenseProject: headData.dtype,
        projectCode: headData.projectcode,
        applicantEmplid: headData.payeeId,
        applicantName: headData.payeename,
        dept: headData.deptid,
        ext: headData.ext,
      });
    }

    if (summaryAtmData != null) {
      this.infoForm.controls.totalAmt.setValue(summaryAtmData.amount);
      this.infoForm.controls.actualAmt.setValue(summaryAtmData.actamt);
      this.currency = summaryAtmData.currency;
    }

    this.attachmentList = await Promise.all( allFileList
        .filter((f) => f.ishead === 'Y' && f.status === 'F')
        .map(async (o) => ({
          ...o,
          id: o.id,
          uid: o.id,
          name: o.filename,
          status: o.status,
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
          originFileObj: await this.commonSrv.getFileData(
            o.url,
            o.filename,
            o.filetype
          )
        }))
    );

    if (listData != null) {
      this.infoForm.controls.scene.setValue(listData[0].senarioname);
      this.invoiceFileList = allFileList
        .filter((f) => f.ishead == 'Y' && f.status == 'I')
        .sort((a, b) => b.item - a.item)
        .map((f) => {
          return {
            id: f.seq,
            uid: f.item.toString(),
            name: f.filename,
            filename: f.tofn,
            status: 'done',
            url: this.commonSrv.changeDomain(f.url),
            type: f.filetype,
            originFileObj: null,
            category: f.category,
            invoiceno: f.invoiceno,
          };
        });

      listData.map((o) => {
        this.detailTableData.push({
          seq: o.seq,
          attribDept: o.deptid,
          startingPlace: o.location,
          cityOnBusiness: o.city,
          feeDate: formatDateOnly(o.rdate),
          carType: o.cartype,
          carTypeName: null,
          kil: o.journey,
          digest: o.summary,
          startingTime: format(new Date(o.gotime), 'HH:mm'),
          backTime: format(new Date(o.backtime), 'HH:mm'),
          curr: o.currency,
          expenseAmt: o.amount1,
          exchangeRate: o.rate,
          toLocalAmt: o.baseamt,
          id: o.seq,
          disabled: false,
          payeeId: o.payeeid,
          payeeName: o.payeename,
          payeeDeptid: o.payeedeptid,
          bankName: o.bank,
          whiteRemark: o.assignment,
          taxexpense: o.taxexpense,
          invoice: o.invoice,
          retentionIVA: o.retentionIVA,
          retentionISR: o.retentionISR,
          invoiceDetailList: o.invlist,
          advanceRno: o.advancerno,
          advanceAmount: o.advanceamount,
          advanceCurrency: o.advanceccy,
          senarioname: o.senarioname,
          selectedUser: o.payeeid,
        });
      });
      let index = 1;
      invoiceDetailList.map((o) => {
        if (o.expcode != null && o.expcode != '') {
          this.exTotalWarning.push(index++ + '. ' + o.expcode);
        }
      });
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
   * 入賬明細變更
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
    const list = (this.invoiceFileList || []) as any[];
    if (list.length === 0) return true;
    return !list.some((inv: any) => {
      const seq = Number(inv?.seq ?? inv?.id);
      return Number.isFinite(seq) && this.postedCarryItemSeqSet.has(seq);
    });
  }
  /**
   * 入賬明細驗證
   */
  handleCashCarryValidation(validation: any): void {
    this.cashCarryValidationResult = validation || { isValid: true };
  }
  /**
   * 根據報銷情景設置類型
   */
  async getSceneList() {
    if (this.detailTableData.length > 0) {
      const res = await this.getSenarioById(this.infoForm.controls.scene.value);
      let scene: any = res?.body?.data;
      this.infoForm.controls.scene.setValue(scene.senarioname);
      if (scene.expcategory == 0) {
        this.type = 'default';
        this.detailListTableColumn = ExpenseTableColumn;
      } else if (scene.expcategory == 1) {
        this.type = 'overtimeMeal';
        this.detailListTableColumn = OvertimeMealExpenseTableColumn;
      } else {
        this.type = 'drive';
        this.getCarType();
        this.detailListTableColumn = DriveFuelExpenseTableColumn;
      }
    }
  }
  /**
   * 根據情景ID獲取情景信息
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }
  /**
   *  根據公司代碼設置車輛類型
   */
  getCarType() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCarTypeList,
      { company: this.infoForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          var carTypeList = res.body.data;
          if (this.detailTableData.length > 0) {
            this.detailTableData
              .filter((o) => o.carTypeName == null)
              .map((o) => {
                o.carTypeName = carTypeList.filter(
                  (f) => f.type == o.carType
                )[0]?.name;
              });
          }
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
   * 顯示無電子檔案提示。
   */
  showNoElectronicFileTips(): void {
    this.message.info(this.translate.instant('tips-no-electronic-file'), {
      nzDuration: 5000,
    });
  }
  /**
   * 同意簽核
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
    if (this.carryDetailData?.length > 0 && this.infoForm.controls.actualAmt.dirty) {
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
   * 拒絕簽核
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
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }

  /**
   * 轉交簽核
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
   * 是否為簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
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
   * 當前簽核人且流程在 Finance 1 待簽核，實際金額欄位可編輯
   */
  private amountIsEdit(): void {
    if (this.isSignMember && this.isFinance1Pending && this.canEditAmountArea) {
      this.infoForm.controls.actualAmt.enable();
    } else {
      this.infoForm.controls.actualAmt.disable();
    }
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

    // 驗證入賬明細31/39分錄總和（扣除21）與總金額是否一致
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
    const actualAmount = new Decimal(this.infoForm.controls.actualAmt.value || 0);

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
   * 存實際報銷金額
   */
  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    this.isSpinning = true;
    const cashAmountDto = {
      rno: this.rno,
      amount: this.infoForm.controls.totalAmt.value,
      actamt: this.infoForm.controls.actualAmt.value,
      cuser: this.userInfo?.emplid,
    };

    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashAmount,
      cashAmountDto
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          // 標記實際報銷金額已寫入 DB，避免 approve 時誤用未存檔的表單值檢核
          this.infoForm.controls.actualAmt.markAsPristine();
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
   * 檢查是否有發票號碼
   */
  hasInvoiceNo(): boolean {
    if (!this.invoiceFileList || this.invoiceFileList.length === 0) {
      return false;
    }
    return this.invoiceFileList.some(invoice => {
      const invno = invoice.invno || invoice.invoiceNo || invoice.invoiceno || '';
      return invno && invno.trim() !== '';
    });
  }

  /**
   * 編輯發票
   */
  editInvoice(): void {
    // 設定當前編輯ID
    this.currentEditRowId = 0;
    // 準備發票資料，從 invoiceFileList 轉換
    this.currentInvoiceList = (this.invoiceFileList || []).map(invoice => ({
      id: invoice.id,
      sellertaxid: invoice.sellerTaxId || invoice.paymentNo || '',
      invno: invoice.invno || invoice.invoiceNo || invoice.invoiceno || '',
      invdate: invoice.invdate || '',
      // 保留原始資料的其他屬性
      ...invoice
    }));
    // 顯示彈窗
    this.showInvoiceEditModal = true;
  }
  /**
   * 發票編輯彈窗顯示
   */
  handleInvoiceEditVisibleChange(visible: boolean): void {
    this.showInvoiceEditModal = visible;
    if (!visible) {
      this.currentInvoiceList = [];
      this.currentEditRowId = null;
    }
  }
  /**
   * 發票編輯儲存
   */
  handleInvoiceEditSaved(updatedInvoices: any[]): void {
    if (this.currentEditRowId !== null) {
      // 更新 invoiceFileList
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
          invno: newer.invno,
          invoiceNo: newer.invno,
          invoiceno: newer.invno,
          invdate: newer.invdate,
          rdate: newer.rdate,
          unifycode: newer.unifycode
        };
      };
      this.invoiceFileList = (this.invoiceFileList || []).map(mergeOneInvoice);
      // 簽核頁上方發票清單與明細內嵌 invList 皆須同步賣方稅號等欄位
      this.invoiceDetailList = (this.invoiceDetailList || []).map(mergeOneInvoice);

      let toApply = updatedInvoices;
      if (toApply == null) {
        toApply = [];
      }
      toApply.forEach(u => {
        if (u.seq == null || u.invdate == null) {
          return;
        }
        this.detailTableData = (this.detailTableData || []).map(row => {
          if (row.id !== u.seq) {
            return row;
          }
          return {
            ...row,
            feeDate: dateToString2(convertToAsiaTime(new Date(u.invdate), false)),
            unifycode: u.unifycode,
            invoiceDetailList: (row.invoiceDetailList || []).map(mergeOneInvoice)
          };
        });
      });

      this.message.success(this.translate.instant('save-successfully'));

      // 重新載入簽核流程以取得最新的流程和簽核意見
      if (this.signOffComponent) {
        this.signOffComponent.refreshSignLog();
      }
    }
    // 重置狀態
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }
  /**
   * 發票編輯取消
   */
  handleInvoiceEditCancel(): void {
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return `${this.currency}: ${value.toLocaleString()}`;
    } else {
      return `${this.currency}:`;
    }
  };

  DownloadInvs() {
    let totalDetailTableData = [];

    this.invoiceDetailList?.map((i) => {
      i.scenarioTypeName = this.detailTableData[0]?.senarioname;
      totalDetailTableData = totalDetailTableData.concat(i);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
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
    this.reloadCashFile(this.rno);
    this.supplementAttachmentList = [];
    this.cdr.markForCheck();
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

  beforeUploadHandler(listName: 'attachmentList' | 'attachList') {
    return (file: NzUploadFile, fileList: NzUploadFile[]) => {
      const targetList = listName === 'attachmentList' ? this.attachmentList : this.attachList;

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
    } else if (listName === 'attachList') {
      this.attachList = updatedFiles; // 更新一般附件列表
    }
  }

  // 文件移除事件处理 (Head)
  onFileRemove(file: NzUploadFile, listName: 'attachmentList' | 'attachList'): void {
    if (listName === 'attachmentList') {
      this.attachmentList = this.attachmentList.filter((item) => item.uid !== file.uid);
    } else if (listName === 'attachList') {
      this.attachList = this.attachList.filter((item) => item.uid !== file.uid);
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
    this.commonSrv.print(new Set<string>([this.rno]))
  }

}
