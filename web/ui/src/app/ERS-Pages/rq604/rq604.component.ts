import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ReturnTaiwanInfo } from '../rq601/classes/data-item';
import { ReturnTaiwanTableColumn } from '../rq601/classes/table-column';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { SafeResourceUrl } from '@angular/platform-browser';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import Decimal from 'decimal.js';
import { Guid } from 'guid-typescript';
@Component({
  standalone: false,
  selector: 'app-rq604',
  templateUrl: './rq604.component.html',
  styleUrls: ['./rq604.component.scss']
})

export class RQ604Component implements OnInit {
  nzFilterOption = () => true;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  detailListTableColumn = ReturnTaiwanTableColumn;
  detailTableData: ReturnTaiwanInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  fileList: any[] = [];
  isSaveLoading = false;
  employeeList: any[] = [];
  exTotalWarning: any[] = [];
  isFinUser: boolean = false;
  rno: string;
  company: string;
  preUrl: string;
  needPaper: string = '';
  curr: string;
  showTransformButton: boolean = false;
  //入賬明細顯示權限
  hasFinance1Role: boolean = false;
  carryDetailData: any[] = [];
  cashCarryValidationResult: any = null;
  area: string = '';
  canUploadAttachment = false; // 根据签核步骤赋值
  selectedFile: File | null = null;
  supplementAttachmentList: NzUploadFile[] = [];
  signList: any[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  isCanOperableType: boolean = false;
  attachList: any[] = [];
  isSignMember: boolean = false;
  noNeedUploadFile: any[] = []; // 是否顯示上傳附件公司別清單
  showUpload: boolean = false; // 是否顯示上傳附件區塊
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: true,
  };

  /** 不含稅金額：優先使用明細；若無則依發票 */
  getDetailPriceExcludingTax(data: ReturnTaiwanInfo): number {
    if (data?.exclusiveTaxAmt != null) return data.exclusiveTaxAmt;
    const inv = data?.invList?.length === 1 ? data.invList[0] : null;
    if (inv != null) {
      const amt = inv.amount ?? (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : null);
      if (amt != null) return Number(amt);
    }
    return new Decimal(data?.appliedAmount ?? 0).toNumber();
  }
  /** 稅額：優先使用明細；若無則依發票 */
  getDetailTaxAmount(data: ReturnTaiwanInfo): number {
    if (data?.taxexpense != null) return data.taxexpense;
    const inv = data?.invList?.length === 1 ? data.invList[0] : null;
    if (inv != null && inv.taxamount != null) return Number(inv.taxamount);
    return 0;
  }
  /** 明細表「不含稅金額」「稅額」顯示格式 */
  getDetailTaxNumberFormat(data: ReturnTaiwanInfo): string {
    const curr = (data?.curr ?? '').toString().toUpperCase();
    return curr === 'NTD' ? '1.0-0' : '1.0-2';
  }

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
    private commonSrv: CommonService,
    public formatService: FormatService,
    private cdr: ChangeDetectorRef,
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

    // 取得 Appconfig 設定
    this.commonSrv.GetValueByKey('detailNoNeedUploadFile').subscribe((result) => {
      this.noNeedUploadFile = result?.split(',') || [];
    });
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };

  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) { this.message.error('Can not get user information. Please refresh the page...', { nzDuration: 6000 }); }
  }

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

  getRnoInfo() {
    this.actRoute.queryParams.subscribe((res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.infoForm.controls.rno.setValue(rno);
        this.rno = rno;
        this.getRnoRole();
        this.preUrl = data.preUrl;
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

  assembleFromData(value): void {
    let headData = value.head;
    let listData = value.detail;
    this.attachmentList = value.file;
    let summaryAtmData = value.amount;

    if (headData != null) {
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
        paymentway: headData.paymentway,
      });
      this.area = headData.area || '';
      this.noNeedUploadFile.includes(headData.company) ? this.showUpload = false : this.showUpload = true;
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
      listData.map(o => {
        let individualAffordAmt = 0;
        let companyAffordAmt = 0;
        let selfTaxAmt = 0;

        let attachList = o.fileList
          .filter((f) => f.ishead == 'N' && f.status == 'F')
          .sort((a, b) => b.item - a.item)
          .map((f) => {
            return {
              id: f.seq,
              uid: Guid.create().toString(),
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              category: f.category,
              source: '',
              originFileObj: null,
              cdate: f.cdate
            };
          });

        o.fileList.map(i => {
          i.url = this.commonSrv.changeDomain(i.url);
          i.invno = i.invoiceno;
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
          curr: o.currency,
          appliedAmount: o.amount1,
          toLocalCurrAmount: o.baseamt,
          exchangeRate: o.rate,
          expenseAttribDept: o.deptid,
          digest: o.summary,
          feeType: o.expcode,
          scenarioTypeName: o.senarioname,
          remark: o.remarks,
          disabled: false,
          whiteRemark: o.assignment,
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          senarioid: o?.scenarioid,
          senarioname: o?.scenarioname,
          invList: o.invList,
          attachList: attachList,
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
        });
        this.invoiceFileList = this.invoiceFileList.concat(o.invList).sort((a, b) => a.seq - b.seq);
      });
      this.detailTableData = this.detailTableData.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];
    }
    this.isSpinning = false;
  }

  checkInvoiceDetail(id: number): void {
    this.fileList = this.invoiceFileList.filter(o => o.seq == id);
  }

  checkAttachDetail(id: number): void {
    console.log('id', id);
    const matchedData = this.detailTableData.find((o) => o.id === id);
    console.log('matchedData', matchedData);
    this.attachList = matchedData?.attachList.filter(o => o.id === id) || [];
    console.log('detailTableData', this.attachList);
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
  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;

    // 確保陣列存在且有內容
    if (steps && steps.length > 0) {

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

  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    const isFinance1Pending = this.signList?.some(step => (step.step == ERSConstants.FlowStep.Finance1 || step.stepname == ERSConstants.FlowStep.Finance1) && step.status == ERSConstants.FormStatus.PendingApproval);
    if (isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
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
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map(o => {
        return { seq: o.id, assignment: o.whiteRemark }
      });
    }
    this.commonSrv.Approval(data, this.preUrl, null, () => {
      this.isSpinning = false;
    });
  }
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
    let totalDetailTableData = [];
    this.detailTableData.map((o) => {
      this.invoiceFileList.map((i) => {
        if (i.seq === o.id) {
          i.scenarioTypeName = o.scenarioTypeName;
          totalDetailTableData = totalDetailTableData.concat(i);
        }
      });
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
   * 是否簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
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

  print() {
    this.commonSrv.print(new Set<string>([this.rno]))
  }
}
