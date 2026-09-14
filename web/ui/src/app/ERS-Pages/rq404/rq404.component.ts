import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, FormControl, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from 'ng-zorro-antd/upload';
import { TableColumnModel } from 'src/app/shared/models';
import { AdvanceFundInfo } from './classes/data-item';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { ExpenseTableColumn } from './classes/table-column';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
import { convertToAsiaTime, dateToString2, formatDateOnly } from 'src/app/shared/service/date';
import { SafeResourceUrl } from '@angular/platform-browser';

@Component({
  standalone: false,
  selector: 'app-rq404',
  templateUrl: './rq404.component.html',
  styleUrls: ['./rq404.component.scss']
})

export class RQ404Component implements OnInit {
  AdvanceTableColumn = ExpenseTableColumn;

  nzFilterOption = () => true;
  rno: string;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  detailListTableColumn = this.AdvanceTableColumn;
  detailTableData: AdvanceFundInfo[] = [];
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
  preUrl: string
  needPaper: string = '';
  showTransformButton: boolean = false;
  curr: string = '';
  company: string = '';
  // 入賬明細相關屬性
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
  isSignMember: boolean = false;
  isCanOperableType: boolean = false;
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
      projectCode: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      payeeEmplid: [{ value: null, disabled: true }],
      payeeName: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }]
    });
    this.getEmployeeInfo();
    this.getRnoInfo();
    this.checkIsAccount();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.hasFinance1Role = hasPermission;
    });
    this.previewImage = '';
    this.previewVisible = false;
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };

  // 使用者基本資料
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) { this.message.error('Can not get user information. Please refresh the page...', { nzDuration: 6000 }); }
  }

  //  */
  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;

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

  // 判斷是否為會計人員
  checkIsAccount(): void {
    this.commonSrv.CheckIsAccount().subscribe({
      next: (isFinUser: number) => {
        this.isFinUser = isFinUser === 1;
        this.showTransformButton = isFinUser === 1;
      },
      error: (err) => {
        this.message.error(err.message, { nzDuration: 6000 });
      }
    });
  }


  // 获取单据信息
  getRnoInfo(): void {
    this.actRoute.queryParams.subscribe(params => {
      const data = params?.data ? JSON.parse(params.data) : null;
      const rno = data?.rno ? this.crypto.decrypt(data.rno) : null;

      if (!rno) return;

      this.infoForm.controls.rno.setValue(rno);
      this.rno = rno;

      this.commonSrv.getRnoInfo(rno).subscribe({
        next: (formData) => {
          this.assembleFromData(formData);
        },
        error: (err) => {
          this.message.error(err.message, { nzDuration: 6000 });
        }
      });
    });
  }

  // 組裝表單數據
  assembleFromData(value): void {
    let headData = value.head;
    let listData = value.detail;
    this.attachmentList = value.file;
    let summaryAtmData = value.amount;
    if (headData != null) {
      this.needPaper = headData?.needPaper ?? '';
      this.infoForm.controls.companyCode.setValue(headData.company);
      this.infoForm.controls.expenseProject.setValue(headData.dtype);
      this.infoForm.controls.projectCode.setValue(headData.projectcode);
      this.infoForm.controls.applicantEmplid.setValue(headData.cuser);
      this.infoForm.controls.applicantName.setValue(headData.cname);
      this.infoForm.controls.payeeEmplid.setValue(headData.payeeId);
      this.infoForm.controls.payeeName.setValue(headData.payeename);
      this.infoForm.controls.dept.setValue(headData.deptid);
      this.curr = headData.currency;
      this.company = headData.company;
      this.area = headData.area || '';
    }
    if (summaryAtmData != null) {
      this.infoForm.controls.totalAmt.setValue(summaryAtmData.amount);
      this.infoForm.controls.actualAmt.setValue(summaryAtmData.actamt);
    }

    if (listData != null) {
      listData.map(o => {
        this.detailTableData.push({
          seq: o.seq,
          id: o.seq,
          scenarioTypeName: o.senarioname,
          advanceScene: o.expcode,
          requiredPaymentDate: formatDateOnly(o.rdate),
          digest: o.summary,
          advanceDate: dateToString2(convertToAsiaTime(new Date(o.revsdate), false)),
          requestPaymentName: o.payname,
          requestPayment: o.paytyp,
          curr: o.currency,
          appliedAmt: o.amount1,
          toLocalAmt: o.baseamt,
          exchangeRate: o.rate,
          remark: o.remarks,
          fileCategory: o.fileList.length > 0 ? o.fileList[0].category : null,
          fileList: o.fileList,
          disabled: false,
        });
      });
      this.detailTableData = this.detailTableData.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];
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

    this.isSpinning = false;
  }

  checkInvoiceDetail(id: number): void {
    let rowData = this.detailTableData.filter(o => o.id == id);
    if (rowData.length > 0)
      this.fileList = rowData[0].fileList;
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
   * 是否簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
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

  formatter = (value: number | null | undefined): string => {
    if (value !== undefined && value !== null) {
      return `${this.curr}: ${value.toLocaleString()}`;
    } else {
      return `${this.curr}:`;
    }
  };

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
