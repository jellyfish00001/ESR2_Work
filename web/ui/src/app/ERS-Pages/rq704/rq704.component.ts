import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, } from 'ng-zorro-antd/upload';
import { SalaryInfo } from '../rq704/classes/data-item';
import { SalaryTableColumn } from '../rq704/classes/table-column';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { Observable, Observer } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { SafeResourceUrl } from '@angular/platform-browser';
import { AuthService } from 'src/app/shared/service/auth.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ERSConstants } from 'src/app/common/constant';
import { TableColumnModel } from 'src/app/shared/models';
import { firstValueFrom } from 'rxjs';
import Decimal from 'decimal.js';
@Component({
  standalone: false,
  selector: 'app-rq704',
  templateUrl: './rq704.component.html',
  styleUrls: ['./rq704.component.scss'],
})
export class RQ704Component implements OnInit {
  nzFilterOption = () => true;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  detailListTableColumn = SalaryTableColumn;
  /** 明細表欄位（TW 地區隱藏銀行欄） */
  get displayDetailListTableColumns(): TableColumnModel[] {
    if (this.area === ERSConstants.Area.TW) {
      return this.detailListTableColumn.filter((col) => col.columnKey !== 'bank');
    }
    return this.detailListTableColumn;
  }
  detailTableData: SalaryInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  fileList: any[] = [];
  isSaveLoading = false;
  employeeList: any[] = [];
  isFinUser: boolean = false;
  isApplicant: boolean = true;
  rno: string;
  preUrl: string;
  needPaper: string = '';
  showTransformButton: boolean = false;
  previewImage: string | undefined = '';
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: true,
  };
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  inputDown: boolean = true;
  currency: string = 'RMB';
  ForexCurrency: string = 'RMB'
  canShowCheckbox: boolean = false;
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  hasFinance1Role: boolean = false;
  company: string;
  carryDetailData: any[] = [];
  cashCarryValidationResult: any = null;
  area: string = '';
  canEditAmount: boolean = false; // CN地區且當前簽核人是申請人時可編輯金額
  canEditAttachment: boolean = false; // CN地區且為申請人簽核時可編輯附件
  isFinance1Pending: boolean = false;
  canEditAmountArea: boolean = false;
  canEditSummaryAmount: boolean = false;
  exchangeRateMap: Map<number, number> = new Map(); // 存儲每個明細的匯率
  /** 金額已改動但尚未按「儲存 */
  detailPaymentAmountsDirty = false;
  isCanOperableType: boolean = false;
  canUploadAttachment = false; // 根据签核步骤赋值
  isSaveAttachmentLoading = false; // 保存附件按鈕 loading
  selectedFile: File | null = null;
  supplementAttachmentList: NzUploadFile[] = [];
  signList: any[] = [];
  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    private commonSrv: CommonService,
    private cdr: ChangeDetectorRef,

  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.infoForm = this.fb.group({
      companyCode: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      projectCode: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      forexamount: [{ value: 0, disabled: true }],
      actualPayment: [{ value: 0, disabled: true }],
      inviteColleague: [null],
      inviteType: [null],
      comment: [null],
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
   * 數字格式化顯示（千分位）
   */
  formatter = this.formatService.numberFormatter;
  /**
   * 數字解析函數，移除千分位符號，將顯示值轉換回數字
   */
  parser = this.formatService.formatNumberParser;
  /**
   * 實際金額輸入框時處理
   */
  focusOnInputNumber(id) {
    if (!!id) {
      let rowData = this.detailTableData.filter((o) => o.id == id)[0];
      if (!rowData) {
        return;
      }
      if (rowData.actualAmount == 0) {
        rowData.actualAmount = '';
        this.detailTableData = [...this.detailTableData];
      }
      this.inputDown = false;
    }
  }
  /**
   * 檢查實際金額是否合法
   */
  checkActualAmount(id) {
    if (!!id) {
      let rowData = this.detailTableData.filter((o) => o.id == id)[0];
      if (!rowData) {
        return;
      }
      // 統一為數字（可能為字串或空字串，來自輸入或 nzParser）
      rowData.actualAmount = Number(rowData.actualAmount);
      this.detailTableData = [...this.detailTableData];
      if (rowData.actualAmount > rowData.appliedAmount) {
        this.message.error(
          this.translate.instant('can-not-exceed-applied-amount')
        );
        rowData.actualAmount = rowData.appliedAmount;
        this.detailTableData = [...this.detailTableData];
        return;
      }
      let actualTotal = 0;
      this.detailTableData.forEach((o) => {
        actualTotal += Number(o.actualAmount);
      });
      actualTotal = Number(actualTotal.toFixed(2));
      this.infoForm.controls.actualPayment.reset(actualTotal);
      setTimeout(() => {
        this.inputDown = true;
      }, 500); // 防止修改完数额后未进行blur，便直接点击同意导致来不及显示检查提示便送单了
    }
  }

  /**
   * 明細檢核：申請金額 × 匯率（折算本位幣）須 ≥ 支付金額
   * 比對前依本位幣取整
   */
  private validateAppliedCoversPaymentAmount(): string[] {
    const validationErrors: string[] = [];
    this.detailTableData.forEach((item, index) => {
      const appliedAmount = Number(item.appliedAmount);
      const exchangeRate = this.exchangeRateMap.get(item.id) || item.exchangeRate || 1;
      const paymentAmount = Number(item.actualAmount);
      const convertedRaw = appliedAmount * exchangeRate;
      const convertedAmount = this.formatService.roundMoneyByCurrency(convertedRaw, this.currency);
      const roundedPayment = this.formatService.roundMoneyByCurrency(paymentAmount, this.currency);

      if (convertedAmount < roundedPayment) {
        validationErrors.push(
          this.commonSrv.FormatString(
            this.translate.instant('rq704-applied-exchange-must-cover-payment'),
            String(index + 1),
            exchangeRate.toFixed(4)
          )
        );
      }
    });
    return validationErrors;
  }

  /**
   * 获取用户信息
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
   * 检查是否为申请人
   */
  checkIsAppliacant() {
    this.Service.doGet(
      URLConst.CheckIsApplicant + `?rno=${this.rno}`,
      null
    ).subscribe((res) => {
      if (!!res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.isApplicant = res.body.data == 1;
          this.updateCanEditAmount();
          this.updateCanEditAttachment();
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else if (res?.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 获取单据信息
   */
  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.infoForm.controls.rno.setValue(rno);
        this.rno = rno;
        this.checkIsAppliacant();
        this.preUrl = data.preUrl;
        // 获取单据信息
        this.Service.Post(
          this.EnvironmentconfigService.authConfig.ersUrl +
          URLConst.GetFormData,
          { rno: rno }
        ).subscribe({
          next: (res) => {
            if (res != null && res.status === 200 && !!res.body) {
              if (res.body.status == 1) {
                this.assembleFromData(res.body.data);
                return;
              }
              this.message.error(res.body.message, { nzDuration: 6000 });
              this.isSpinning = false;
              return;
            }
            this.message.error(
              res?.message ?? this.translate.instant('server-error'),
              { nzDuration: 6000 }
            );
            this.isSpinning = false;
          },
          error: (err) => {
            this.message.error(err?.message ?? this.translate.instant('server-error'), { nzDuration: 6000 });
            this.isSpinning = false;
          }
        });
        return;
      }
      // query param 不完整時避免遮罩卡住
      this.isSpinning = false;
    });
  }
  /**
   * 组装单据数据
   */
  async assembleFromData(value): Promise<void> {
    let headData = value.head;
    let listData = value.detail;
    let attachmentList = value.file;
    let summaryAtmData = value.amount;

    if (headData != null) {
      this.needPaper = headData?.needPaper ?? '';
      this.company = headData.company;
      this.infoForm.patchValue({
        companyCode: headData.company,
        expenseProject: headData.dtype,
        rno: headData.rno,
        projectCode: headData.projectcode,
        applicantEmplid: headData.payeeId,
        applicantName: headData.payeename,
      });
      this.area = headData.area || '';
      this.updateCanEditAmountArea();
      this.updateCanEditAmount();
      this.updateCanEditAttachment();
      this.updateCanEditSummaryAmount();
    }

    if (summaryAtmData != null) {
      this.infoForm.controls.totalAmt.setValue(summaryAtmData.actamt);
      this.infoForm.controls.actualPayment.setValue(summaryAtmData.actamt);
      this.currency = summaryAtmData.currency; // 本位幣
      this.ForexCurrency = summaryAtmData.forex && summaryAtmData.forex.trim() !== ''  // 外幣
        ? summaryAtmData.forex
        : summaryAtmData.currency;
      this.infoForm.controls.forexamount.setValue(
        summaryAtmData.forexamount != null && summaryAtmData.forexamount !== '' && summaryAtmData.forexamount != 0
          ? summaryAtmData.forexamount
          : summaryAtmData.amount
      );
    }

    if (listData != null) {
      // 使用 Promise.all 來並行處理摘要組裝
      const digestPromises = listData.map(async (o) => {
        // 組合摘要參數
        const param = {
          feeDate: formatDateOnly(o.rdate),
          summary: o.summary, // 薪資所屬期（年月）
          scenarioTypeName: o.senarioname, // 報銷情景
          digest: o.remarks, // 用戶填寫摘要
          payname: o.bank, // 匯款方式（現金／銀行別）
          company: o.company ?? this.company, // 公司別
          companycode: o.companycode, // 公司別代碼
        };

        try {
          // 呼叫摘要組裝 API
          const digestRes = await firstValueFrom(
            this.Service.Post(URLConst.AssembleDigest, param)
          );
          const fullDigest = (digestRes && digestRes.status === 200 && digestRes.body.status == 1)
            ? digestRes.body.data
            : o.remarks; // 如果 API 失敗，使用原始備註

          // 使用後端返回的匯率，如果沒有則計算（如果幣別不同）
          let exchangeRate = o.rate || 1;
          if (!o.rate && o.currency !== this.currency) {
            try {
              exchangeRate = await this.commonSrv.calculateExchangeRate(o.currency, this.currency);
            } catch (error) {
              console.error('計算匯率失敗:', error);
              exchangeRate = 1;
            }
          }
          this.exchangeRateMap.set(o.seq, exchangeRate);

          return {
            seq: o.seq,
            id: o.seq,
            sceneCode: o.expcode,
            scenarioTypeName: o.senarioname,
            expenseAttribDept: o.deptid,
            costdeptid: o.costdeptid,
            company: o.companycode,
            feeDate: formatDateOnly(o.rdate),
            salaryMonth: o.summary,
            curr: o.currency,
            appliedAmount: Number(o.amount1),
            actualAmount: Number(o.baseamt),
            bank: o.bank,
            digest: fullDigest, // 使用組裝後的摘要
            requestPayment: o.paytyp,
            requestPaymentName: o.payname,
            disabled: false,
            exchangeRate: exchangeRate,
            originalAppliedAmount: o.amount1, // 保存原始申請金額
            vendorName: o.vendorCodeName,
          };
        } catch (error) {
          console.error('摘要組裝失敗:', error);
          // 返回 null，後續會被過濾掉
          return null;
        }
      });

      // 等待所有摘要組裝完成
      const processedData = await Promise.all(digestPromises);
      this.detailTableData = processedData.filter(item => item != null);

      // 組裝文件
      attachmentList.map((o) => {
        this.attachmentList.push({
          uid: o.id,
          name: o.filename,
          filename: o.tofn,
          status: 'done',
          rno: o.rno,
          url: this.commonSrv.changeDomain(o.url),
          type: o.filetype,
          isWayTwo: o.isDeanWay,
        });
      });

      this.detailTableData = this.detailTableData.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];
      this.attachmentList = [...this.attachmentList];
    }

    this.detailPaymentAmountsDirty = false;
    this.infoForm?.markAsPristine();

    this.isSpinning = false;
    // CN 地區且為申請人簽核時需載入 originFileObj 以支援附件編輯
    if (this.isApplicant) {
      Promise.all(
        this.attachmentList.map(async (o) => {
          o.originFileObj = await this.commonSrv.getFileData(
            o.url,
            o.filename ?? o.name,
            o.type
          );
          if (!o.url || o.url === '...') o.url = '...';
        })
      ).then(() => {
        this.attachmentList = [...this.attachmentList];
        this.cdr.markForCheck();
      });
    }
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

    // 申請金額總計
    let appliedAmount = new Decimal(this.infoForm.controls.forexamount.value);

    // 實際報銷總計金額
    let actualAmount = new Decimal(this.infoForm.controls.actualPayment.value);

    let isAmountMatch = false;
    // 如果地區是 VN 申請幣別是 USD
    if (this.area == ERSConstants.Area.VN && this.ForexCurrency == 'USD') {
      // 比較金額外部或本位幣是否與報銷金額相等（比較到小數第二位）
      isAmountMatch = total31Amount.toDecimalPlaces(2).equals(appliedAmount.toDecimalPlaces(2)) ||
        totalLocal31Amount.toDecimalPlaces(2).equals(appliedAmount.toDecimalPlaces(2));
    }
    else{
      // 比較金額外部或本位幣是否與報銷金額相等（比較到小數第二位）
      isAmountMatch = total31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2)) ||
        totalLocal31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2));
    }

    if (!isAmountMatch) {
      this.message.error(this.translate.instant('cash-carry-detail-31-amount-not-match'));
      return false;
    }

    return true;
  }
  /**
   * 同意
   */
  async approve(data: any): Promise<void> {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    const isFinance1Pending = this.signList?.some(step => (step.step == ERSConstants.FlowStep.Finance1 || step.stepname == ERSConstants.FlowStep.Finance1) && step.status == ERSConstants.FormStatus.PendingApproval);
    if (isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
      this.message.error(this.translate.instant('missing-accounting-details'));
      this.isSpinning = false;
      return;
    }
    // 若有入帳明細需檢核金額，且實際報銷總計／明細支付金額已改未存檔，則不允許同意
    if (this.carryDetailData?.length > 0) {
      if (this.infoForm.controls.actualPayment.dirty) {
        this.message.error(this.translate.instant('save-actual-amount-before-approve'));
        this.isSpinning = false;
        return;
      }
      if (this.detailPaymentAmountsDirty) {
        this.message.error(this.translate.instant('save-actual-amount-before-approve'));
        this.isSpinning = false;
        return;
      }
    }
    // 判断finance1签核人时linetext长度
    const invalid = this.carryDetailData.some(item => item.linetext && item.linetext.length > 50);
    if (this.isFinUser && invalid) {
      this.message.error(this.translate.instant('linetext-length-limit'));
      this.isSpinning = false;
      return;
    }

    const validationErrors = this.validateAppliedCoversPaymentAmount();
    if (validationErrors.length > 0) {
      this.message.error(validationErrors.join('\n'), { nzDuration: 6000 });
      this.isSpinning = false;
      return;
    }

    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      this.isSpinning = false;
      return;
    }

    const formData = new FormData();
    // 判断是否选择了Way2
    let way2Selected = false;
    if (this.canShowCheckbox && this.isSignMember) {
      const selectedIds = this.attachmentList
        .filter(item => item.isWayTwo)
        .map(item => ({
          id: item.uid,
          name: item.name,
          rno: item.rno,
          url: item.url,
        }));
      way2Selected = selectedIds.length > 0;
      if (selectedIds.length > 0) {
        const saveResult = await this.saveWayTwo(selectedIds);
        if (!saveResult.success) {
          this.message.error(saveResult.message);
          this.isSpinning = false;
          this.isSaveLoading = false;
          return;
        }
      }
    }
    // 将way2Selected加到data对象中
    data.isWay2 = way2Selected;

    if (this.isApplicant) {
      let fileInfo = this.attachmentList.map((o) => {
        let indx = 0;
        return {
          rno: this.rno,
          seq: 0,
          item: indx++,
          filetype: o.type,
          filename: o.name,
          ishead: 'Y',
          key: o.uid,
        };
      });
      formData.append('file', JSON.stringify(fileInfo));
      this.attachmentList.forEach((file: any) => {
        formData.append(file.uid, file.originFileObj);
      });
    }
    formData.append('sign', JSON.stringify(data));

    data['amount'] = {
      actamt: this.infoForm.controls.actualPayment.value,
    };
    data['detail'] = this.detailTableData.map((o) => ({
      seq: o.id,
      amount: Number(o.actualAmount),
    }));


    this.commonSrv.Approval(data, this.preUrl, null, () => {
      this.isSpinning = false;
    });
  }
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

  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }
  /**
   * 判斷當前簽核狀態 (Finance 1)
   */
  updateCheckboxState(state: boolean): void {
    this.canShowCheckbox = state;
  }
  /**
   * 判斷當前簽核人與使用者
   */
  isSignMemberChange(state: boolean): void {
    this.isSignMember = state;
    this.updateCanEditAmount();
    this.updateCanEditAttachment();
    this.updateCanEditSummaryAmount();
  }
  /**
   * 是否顯示按鈕
   */
  handleShowResendButtonChange(showResend: boolean): void {
    this.showResendButton = showResend;
  }
  /**
   * 更新是否可以編輯金額的狀態
   */
  updateCanEditAmount(): void {
    // CN地區且當前簽核人是申請人時可編輯金額，但排除公司別WAEK
    this.canEditAmount = this.isApplicant
      && this.isSignMember
      && this.area === ERSConstants.Area.CN
      && this.company !== 'WAEK';
  }
  /**
   * 更新是否可以編輯附件的狀態
   */
  updateCanEditAttachment(): void {
    // CN地區且為申請人簽核時，與 canEditAmount 條件相同但變數獨立
    this.canEditAttachment = this.isApplicant
      && this.isSignMember
      && this.area === ERSConstants.Area.CN
      && this.company !== 'WAEK';
  }

  private updateCanEditAmountArea(): void {
    // 地區可由 Finance1 修正實際金額
    this.canEditAmountArea = (
      this.area === ERSConstants.Area.TW
    );
  }

  private updateCanEditSummaryAmount(): void {
    this.canEditSummaryAmount = !!(this.isSignMember && this.isFinance1Pending && this.canEditAmountArea);
    const ctrl = this.infoForm?.controls?.actualPayment;
    if (!ctrl) return;
    if (this.canEditSummaryAmount) {
      ctrl.enable({ emitEvent: false });
    } else {
      ctrl.disable({ emitEvent: false });
    }
  }

  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    if (!this.canEditSummaryAmount) {
      this.message.error(this.translate.instant('no-permission-to-edit'), { nzDuration: 6000 });
      return;
    }

    this.isSpinning = true;

    // totalAmt 與 actualPayment 顯示/送出一致
    const actamt = this.infoForm.controls.actualPayment.value;
    this.infoForm.controls.totalAmt.patchValue(actamt, { emitEvent: false });

    const cashAmountDto = {
      rno: this.rno,
      amount: this.infoForm.controls.totalAmt.value,
      actamt: actamt,
      cuser: this.userInfo?.emplid,
    };

    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashAmount,
      cashAmountDto
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          // 避免 approve 時誤用未存檔的表單值檢核
          this.infoForm.controls.actualPayment.markAsPristine();
          this.infoForm.controls.totalAmt.markAsPristine();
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
   * 當支付金額改變時，更新總金額
   */
  onPaymentAmountChange(data: SalaryInfo): void {
    if (!data || !this.canEditAmount) {
      return;
    }

    // 確保 actualAmount 為數字（nzParser 可能回傳字串；編輯時為數字、送出時為數字、顯示由 formatter 做千分位）
    const num = Number(data.actualAmount);
    data.actualAmount = Number.isNaN(num) ? 0 : num;

    this.detailPaymentAmountsDirty = true;

    // 更新總金額
    this.updateTotalAmount();
  }
  /**
   * 更新總金額
   */
  updateTotalAmount(): void {
    let actualTotal = 0;
    this.detailTableData.forEach((o) => {
      actualTotal += Number(o.actualAmount);
    });
    actualTotal = Number(actualTotal.toFixed(2));

    // 使用 patchValue 確保值被正確更新，即使控制項被禁用
    this.infoForm.controls.actualPayment.patchValue(actualTotal, { emitEvent: true });
    this.infoForm.controls.totalAmt.patchValue(actualTotal, { emitEvent: true });
  }
  /**
   * 保存明細金額修改
   */
  async saveDetailAmounts(): Promise<void> {
    if (!this.canEditAmount) {
      this.message.error(this.translate.instant('no-permission-to-edit'), { nzDuration: 6000 });
      return;
    }

    const validationErrors = this.validateAppliedCoversPaymentAmount();
    if (validationErrors.length > 0) {
      this.message.error(validationErrors.join('\n'), { nzDuration: 6000 });
      return;
    }

    this.isSpinning = true;
    this.isSaveLoading = true;

    // 準備要保存的明細數據（保存 actualAmount 作為支付金額；送出時一律為數字）
    const detailList = this.detailTableData.map(item => ({
      seq: item.id,
      amount1: Number(item.appliedAmount),
      baseamt: Number(item.actualAmount),
    }));

    // 使用 FormData 發送數據
    const formData = new FormData();
    formData.append('rno', this.rno);
    formData.append('detail', JSON.stringify(detailList));

    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashXDetailAmounts,
      formData
    ).subscribe((res) => {
      if (res && res.status == 200 && res.body.status == 1) {
        this.message.success(this.translate.instant('save-successfully'));
        // 更新原始申請金額與支付金額顯示
        this.detailTableData.forEach(item => {
          item.originalAppliedAmount = item.appliedAmount;
        });
        this.updateTotalAmount();
        this.detailPaymentAmountsDirty = false;
        this.infoForm.controls.actualPayment.markAsPristine();
        this.infoForm.controls.totalAmt.markAsPristine();
      } else {
        this.message.error(
          this.translate.instant('save-failed'),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    }, (error) => {
      this.message.error(
        this.translate.instant('save-failed'),
        { nzDuration: 6000 }
      );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }
  /**
 * 是否顯示 Way2 勾選框（需 canShowCheckbox && isSignMember 且 地區不是 CN）
 */
  get showDeanWayCheckbox(): boolean {
    return this.canShowCheckbox && this.isSignMember && this.area !== ERSConstants.Area.CN;
  }
  /**
   * 勾選框狀態變換
   */
  toggleDeanWay(item: any): void {
    item.isWayTwo = !item.isWayTwo;
  }
  /**
   * 儲存附件 (Way 2 TW)
   */
  async saveWayTwo(dataDetail: any): Promise<{ success: boolean; message: string }> {
    const selectedIds = dataDetail
    const queryParam = {
      pageIndex: 1,
      pageSize: 10,
      data: {
        selectedIds,
        companyCode: this.company,
        applicantEmplid: this.infoForm.controls.applicantEmplid.value
      },
    };

    try {
      const res: any = await this.Service.Post(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateFileWay,
        queryParam
      ).toPromise();
      if(res.body.status === 1) {
        return { success: true, message: '' };
      } else {
        return { success: false, message: res.body.message };
      }
    } catch (error) {
      return { success: false, message: error };
    }
  }

  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;
    if (steps && steps.length > 0) {
      // Finance 1 步驟並狀態為待簽核
      const currentStep = steps.find(
        step => (step.step == ERSConstants.FlowStep.Finance1 &&
          step.status == ERSConstants.FormStatus.PendingApproval) ||
          (step.step == ERSConstants.FlowStep.Finance1ReverseResend &&
          step.status == ERSConstants.FormStatus.PendingApproval)
      );
      this.isFinance1Pending = !!currentStep;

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
      this.canUploadAttachment = false;
      this.isFinance1Pending = false;
    }

    this.updateCanEditSummaryAmount();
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

  /**
   * 主附件列表上傳前校驗
   */
  beforeAttachmentUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      const uploadedFile = this.attachmentList.filter(
        (o) => (o.originFileObj?.name ?? o.name) === (file.originFileObj?.name ?? file.name)
      );
      const allow = uploadedFile.length === 0;
      if (!allow) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj?.name ?? uploadedFile[0].name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      }
      observer.next(allow);
      observer.complete();
    });
  };

  /**
   * 主附件列表變更
   */
  handleAttachmentChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      return file;
    });
    this.attachmentList = fileList;
  }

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
   * 保存主附件列表
   */
  saveAttachment(): void {
    if (!this.canEditAttachment) {
      this.message.error(this.translate.instant('no-permission-to-edit'), { nzDuration: 6000 });
      return;
    }
    const formData = new FormData();
    formData.append('rno', this.rno);
    const fileInfo = this.attachmentList.map((o, idx) => ({
      rno: this.rno,
      seq: 0,
      item: idx,
      filetype: o.type,
      filename: o.name,
      ishead: 'Y',
      key: o.uid,
    }));
    formData.append('file', JSON.stringify(fileInfo));
    this.attachmentList.forEach((file: any) => {
      if (file.originFileObj) {
        formData.append(file.uid, file.originFileObj);
      }
    });
    this.isSaveAttachmentLoading = true;
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashXHeadFile,
      formData
    ).subscribe(
      (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
        } else {
          this.message.error(
            res?.body?.message ?? this.translate.instant('save-failed'),
            { nzDuration: 6000 }
          );
        }
        this.isSaveAttachmentLoading = false;
      },
      () => {
        this.message.error(this.translate.instant('save-failed'), { nzDuration: 6000 });
        this.isSaveAttachmentLoading = false;
      }
    );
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

  print(){
    this.commonSrv.print(new Set<string>([this.rno]))
  }

}
