import { Component, Input, OnInit, Output, EventEmitter, ChangeDetectorRef, ViewChild, ElementRef } from '@angular/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { TranslateService } from '@ngx-translate/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TableColumnModel } from 'src/app/shared/models';
import { format } from 'date-fns';
import { URLConst } from 'src/app/shared/const/url.const';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { ApprovalParams, SignList, SignLogList, Accountant } from './classes/data-item';
import { Observable, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { FinDetailListTableColumn, SignLogTableColumn, SignTableColumn } from './classes/table-column';
import { NzModalService } from 'ng-zorro-antd/modal';
import { AuthService } from 'src/app/shared/service/auth.service';
import { ERSConstants } from 'src/app/common/constant';
@Component({
  standalone: false,
  selector: 'sign-off',
  templateUrl: './sign-off.component.html',
  styleUrls: ['./sign-off.component.scss']
})
export class SignOffTemplateComponent implements OnInit {
  @Input() rno: string = '';
  @Input() showExModal: boolean = true;
  @Input() showSignPaperForm: boolean = true;
  @Input() exTotalWarning = [];
  @Input() applicationReason: string = '';
  @Input() showApplicationReason: boolean = true;
  @Input() isFinUser: boolean = false;
  @Input() actionButtonName: string = this.translate.instant('transfor-form');
  @Input() showTransformButton: boolean = false;
  @Input() showPrintButton: boolean = true;
  @Input() needPaper: string;
  @Input() isUberSign: boolean = false;
  // 超支警告
  @Input() showOverspendingWarning: boolean = false;
  @Input() overspendingMessage: string = '';
  // 表單資料
  @Output() approve = new EventEmitter<ApprovalParams>();
  @Output() reject = new EventEmitter<ApprovalParams>();
  @Output() transform = new EventEmitter<ApprovalParams>();
  @Output() isSignMemberChange = new EventEmitter<boolean>();
  @Output() showResendButtonChange = new EventEmitter<boolean>();
  @Output() signStepsChange = new EventEmitter<any[]>();
  @Output() checkboxState = new EventEmitter<boolean>();
  @Output() return = new EventEmitter<ApprovalParams>();
  @Output() review = new EventEmitter<ApprovalParams>();
  @Output() operableType: EventEmitter<boolean> = new EventEmitter<boolean>(); // 定义输出事件

  // 內部狀態變量
  private _internalLoading: boolean = false;
  private _isSignLoadingFromParent: boolean = false;

  // 使用 setter/getter 模式，優先使用父組件的值
  @Input() set isSignLoading(value: boolean) {
    // 當父組件傳入值時，更新狀態
    // 如果父組件傳入 false，則清除內部狀態，讓父組件完全控制
    if (value === false) {
      this._internalLoading = false;
    }
    this._isSignLoadingFromParent = value;
  }

  get isSignLoading(): boolean {
    // 父層 loading 與元件內部 loading 任一為 true 都應顯示遮罩
    // 避免回轉返回由元件內直接呼叫 API 時，父層 loading 未開啟而可重複點擊
    return !!this._isSignLoadingFromParent || this._internalLoading;
  }

  readonly tagColors = RNO_STATUS_TAG_COLORS;
  signForm: UntypedFormGroup;
  employeeList: any[] = [];
  checked = false;
  company: string;
  isDownloadLoading: boolean = false;
  totalExTipModal: boolean = false;
  showModal: boolean = false;
  isHoliday: boolean = false;
  showResendButton: boolean = false;
  holidayDes: string = '';
  isCommentRequired: boolean = false;
  popconfirmVisible: boolean = false;
  screenHeight: any;
  screenWidth: any;
  isAccount1: boolean = false;
  isGeneralAffair: boolean = true;
  signTableData: SignList[] = [];
  FinDetailTableData: Accountant[] = [];
  signLogTableData: SignLogList[] = [];
  SignLogTableColumn: TableColumnModel[] = SignLogTableColumn;
  SignTableColumn: TableColumnModel[] = SignTableColumn;
  FinDetailListTableColumn: TableColumnModel[] = FinDetailListTableColumn;
  signPara: ApprovalParams = {
    rno: "",
    inviteMethod: 0,
    inviteEmplid: "",
    comment: "",
    approverEmplid: '',
    paperSign: false
  };
  selectAccountant = new Set<string>();
  isSignMember = true;
  isPaperSignMember = false;
  canShowCheckbox: boolean = false;
  overspendingModal: boolean = false;
  showTransform: boolean = false;
  // 当前步骤名
  currentStepName: string = '';
  // 当前是否为ReverseReturnApplicant
  isReverseReturnApplicant: boolean = false;
  reversereturn: boolean = false;
  reverseReject: boolean = false;
  reverseReturnButton: boolean = false;
  // 財務可操作類型
  isCanOperableType: boolean = false;
  CanReturn: boolean = false;
  CanReject: boolean = false;
  CanReturnAndReject: boolean = false;
  CanReturnAndReview : boolean = false;
  isApplicantSupplement: boolean = false;
  isCanInvite: boolean = true;

  @ViewChild('commentInput') commentInput: ElementRef;

  nzFilterOption = () => true;
  constructor(
    private fb: UntypedFormBuilder,
    private commonSrv: CommonService,
    private translate: TranslateService,
    private message: NzMessageService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private Service: WebApiService,
    private cdr: ChangeDetectorRef,
    private modal: NzModalService,
    private authService: AuthService,
  ) { }

  async ngOnInit() {
    this.signForm = this.fb.group({
      inviteColleague: [null],
      inviteType: [null],
      comment: [null],
      signPaperForm: [false]
    });
    await this.CheckIsSignMember(this.rno);
    await this.CanOperableType(this.rno);
    // 先执行API调用
    this.checkIsAccount1(this.rno).subscribe(isAccount => {
      // 确保视图已更新
      setTimeout(() => {
        // 强制触发另一次变更检测
        this.cdr.detectChanges();
      }, 0);
    });

    this.checkisGeneralAffair(this.rno).subscribe(isAccount => {
      // 确保视图已更新
      setTimeout(() => {
        // 强制触发另一次变更检测
        this.cdr.detectChanges();
      }, 0);
    });

    this.GetSignLog(this.rno);
    this.CheckIsPaperSignMember(this.rno);
    this.checkIsHoliday(this.rno);
    this.checkCashCarryDetailStatus(this.rno);
    this.loadApplicationReason();
  }

  /**
   * 讀取申請原因：若父層未傳入，則以 rno 直接向後端取得 head.applicationReason
   */
  private loadApplicationReason(): void {
    if (!!this.applicationReason || !this.rno) {
      return;
    }

    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormData,
      { rno: this.rno }
    ).subscribe((res) => {
      if (res?.status === 200 && res?.body?.status === 1 && res?.body?.data?.head) {
        this.applicationReason = res.body.data.head.applicationReason || '';
      }
    });
  }
  /**
   * 自動提示
   */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
  /**
   * 取得員工列表
   */
  getEmployeeList(value) {
    this.commonSrv.getManagerList(value).subscribe(res => {
      this.employeeList = res;
      this.employeeList = [...this.employeeList];
    });
  }
  /**
   * 檢查參數
   */
  checkParam(): boolean {
    if (this.signForm.controls.inviteColleague.value != null && this.signForm.controls.inviteType.value == null) {
      this.message.error(this.translate.instant('choose-invitation-type'));
      // 如果父組件沒有綁定，清除內部狀態
      if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
        this._internalLoading = false;
      }
      return false;
    }
    return true;
  }
  /**
   * 重新載入簽核流程（公開方法，供父組件呼叫）
   */
  public refreshSignLog(): void {
    if (this.rno) {
      // 清空現有資料
      this.signTableData = [];
      this.signLogTableData = [];
      // 重新載入
      this.GetSignLog(this.rno);
    }
  }
  /**
   * 取得簽核紀錄
   */
  GetSignLog(rno): void {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetHistoryFlow + `?rno=${rno}`, {}).subscribe(res => {
      if (res.body?.status == 1 && res.body?.data) {
        res.body.data.map(i => {
          this.signLogTableData.push({
            step: i.stepname,
            signUser: i.approveremplid + '/' + i.approvername,
            signDate: format(new Date(i.approvedate), 'yyyy/MM/dd HH:mm:ss'),
            status: i.status,
            remark: i.comment
          })
        });
        this.signLogTableData = [...this.signLogTableData];
      }
    });
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCurrentFlowList + `?rno=${rno}`, {}).subscribe(res => {
      if (res.body?.status == 1 && res.body?.data) {
        // 取得當前使用者資訊
        const currentUser = this.commonSrv.getUserInfo;
        const currentUserEmplid = currentUser?.emplid?.toUpperCase();

        res.body.data.map(i => {
          this.signTableData.push({
            step: i.stepname,
            signUser: i.aassignedemplid,
            status: i.status,
            deptid: i.assigneddeptid,
            company: i.company
          });
        });
        this.signTableData = [...this.signTableData];
        if (this.signTableData.length > 0) {
          this.company = this.signTableData[0].company;
          //判断是否显示转单按钮
          // 判斷是顯示英里
          this.commonSrv.CheckAppconfigByCompany('no_forward_company', this.signTableData[0].company).subscribe((result) => {
            this.showTransform = !result;
          });
        }

        const currentStep = this.signTableData.find(item => item.status === ERSConstants.FormStatus.PendingApproval);
        if (currentStep) {
          this.currentStepName = currentStep.step;
          // 当前步骤==ReverseReturnApplicant，只显示同意按钮
          this.isReverseReturnApplicant = currentStep.step !== ERSConstants.FlowStep.ReverseReturnApplicant;
          //當前步驟是申請人
          this.isCanInvite = (currentStep.step !== ERSConstants.FlowStep.ApplicantSupplement && currentStep.step !== ERSConstants.FlowStep.ReverseReturnApplicant);
        } else {
          this.currentStepName = '';
          this.isReverseReturnApplicant = false;
        }
        // 2.当前步骤如果回转重抛，只显示同意按钮，和（allreverse显示驳回和返回按钮，part只有显示返回）按钮
        // 判断签核流程记录中是否有Finance1AllReverseReturn的step，以此判断是否全部回转，
        this.reversereturn =
          this.signTableData.some(item => item.step === ERSConstants.FlowStep.Finance1ReverseReturn)
          && this.currentStepName === ERSConstants.FlowStep.Finance1ReverseResend;

        //控制回转的返回按钮，不管部分回转还是全部回转都要显示
        this.reverseReturnButton =
          this.signTableData.some(item => (item.step === ERSConstants.FlowStep.Finance1ReverseReturn || item.step === ERSConstants.FlowStep.Finance1AllReverseReturn))
          && this.currentStepName === ERSConstants.FlowStep.Finance1ReverseResend;

        // 確認狀態為會計初審狀態
        this.canShowCheckbox = this.signTableData.some(
          obj => (obj.step == ERSConstants.FlowStep.Finance1 ||
            obj.step == ERSConstants.FlowStep.Finance1Confirm ||
            obj.step == ERSConstants.FlowStep.Finance1ReverseResend
          )
            && obj.status == ERSConstants.FormStatus.PendingApproval
        );

        // 載入當前簽核人的 comment
        if (currentUserEmplid && res.body.data) {
          const currentUserFlow = res.body.data.find((flow: any) => {
            // 比對狀態為待簽核的流程
            if (flow.status !== ERSConstants.FormStatus.PendingApproval) {
              return false;
            }
            // aassignedemplid 可能包含多個工號，用分號分隔，格式可能是 "emplid1/name1;emplid2/name2" 或 "emplid1;emplid2"
            if (flow.aassignedemplid) {
              // 先按分號分割，然後提取每個部分的工號（在斜線之前的部分）
              const assignedEmplids = flow.aassignedemplid.split(';').map((item: string) => {
                // 如果有斜線，取斜線前的部分；否則取整個字串
                const emplidPart = item.split('/')[0].trim().toUpperCase();
                return emplidPart;
              });
              return assignedEmplids.includes(currentUserEmplid);
            }
            return false;
          });

          if (currentUserFlow && currentUserFlow.comment) {
            this.signForm.controls.comment.setValue(currentUserFlow.comment);
          }
        }

        this.checkboxState.emit(this.canShowCheckbox);
        this.signStepsChange.emit(this.signTableData);
      }
    });
  }
  /**
   * 回转返回
   */
  handleReverseReturnOk(): void {
    // 已在 loading 時不允許重複觸發
    if (this.isSignLoading) return;

    // 這支 API 由元件內呼叫，因此需用內部 loading 立即鎖定按鈕
    this._internalLoading = true;

    const commentValue = this.signForm.controls.comment.value;
    if (!commentValue || commentValue.trim() === '') {
      this.message.warning(this.translate.instant('input-reject-reason'));
      this._internalLoading = false;
      return;
    }
    const payload = {
      rno: this.rno,
      comment: commentValue
    };
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.ReverseReturnApi, payload)
      .subscribe({
        next: (res) => {
          if (res && res.status === 200 && res.body != null) {
            if (res.body.status == 1) {
              this.message.success(this.translate.instant('ReturnSucess'));
              // 回轉返回成功後刷新簽核資訊，避免畫面停留舊狀態
              window.location.reload();
            } else {
              this.message.error(res.body.message);
            }
          }
          this._internalLoading = false;
        },
        error: () => {
          this._internalLoading = false;
        }
      });

  }


  // 使用nz-popconfirm后不再需要显示确认框的方法
  // 现在直接在popconfirm的nzOnConfirm事件中调用handleReject方法

  checkCommentBeforeReject(visible: boolean): void {
    // 当popconfirm即将显示时，检查意见是否已填写
    if (visible) {
      const commentValue = this.signForm.controls.comment.value;
      if (commentValue == null || commentValue.trim() === '') {
        // 如果意见未填写，阻止popconfirm显示，高亮输入框并聚焦
        this.popconfirmVisible = false;
        this.isCommentRequired = true;
        // 设置聚焦
        setTimeout(() => {
          this.commentInput.nativeElement.focus();
        }, 100);
        // 显示错误信息
        this.message.error(this.translate.instant('input-reject-reason'));
        return;
      }
      // 意见已填写，允许显示popconfirm
      this.popconfirmVisible = true;
      this.isCommentRequired = false;
    } else {
      // popconfirm关闭时重置状态
      this.popconfirmVisible = false;
    }
  }
  /**
   * 駁回
   */
  handleReject(status: boolean = false): void {
    // 执行驳回操作前再次检查评论是否已填写（安全检查）
    if (this.signForm.controls.comment.value == null || this.signForm.controls.comment.value.trim() == "") {
      this.message.error(this.translate.instant('input-reject-reason'));
      this.isCommentRequired = true;
      setTimeout(() => {
        this.commentInput.nativeElement.focus();
      }, 100);
      // 如果父組件沒有綁定，清除內部狀態
      if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
        this._internalLoading = false;
      }
      return;
    }

    this.isCommentRequired = false;
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.reject.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }
  /**
   * 返回
   */
  handleReturn(): void {
    // 执行驳回操作前再次检查评论是否已填写（安全检查）
    if (this.signForm.controls.comment.value == null || this.signForm.controls.comment.value.trim() == "") {
      this.message.error(this.translate.instant('input-reject-reason'));
      this.isCommentRequired = true;
      setTimeout(() => {
        this.commentInput.nativeElement.focus();
      }, 100);
      // 如果父組件沒有綁定，清除內部狀態
      if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
        this._internalLoading = false;
      }
      return;
    }

    this.isCommentRequired = false;
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.return.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }

  /**
   * 重新簽核入帳主管
   */
  handleReview(): void {
    // 执行驳回操作前再次检查评论是否已填写（安全检查）
    if (this.signForm.controls.comment.value == null || this.signForm.controls.comment.value.trim() == "") {
      this.message.error(this.translate.instant('input-reject-reason'));
      this.isCommentRequired = true;
      setTimeout(() => {
        this.commentInput.nativeElement.focus();
      }, 100);
      // 如果父組件沒有綁定，清除內部狀態
      if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
        this._internalLoading = false;
      }
      return;
    }

    this.isCommentRequired = false;
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.review.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }

  /**
   * 同意
   */
  handleApprove(): void {
    if (!this.checkParam()) return;
    // 是否顯示超支警告
    if (this.showOverspendingWarning && this.overspendingMessage) {
      this.overspendingModal = true;
      return;
    }

    if (this.showExModal && this.exTotalWarning.length > 0) this.totalExTipModal = true;
    else {
      // 只有在父組件沒有傳入值時，才使用內部狀態
      // 父組件會在 approve 方法開始時設置 isSpinning = true
      // 所以這裡不需要設置，讓父組件控制
      // 但如果父組件沒有綁定，則設置內部狀態作為備用
      if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
        this._internalLoading = true;
      }
      this.SetParams();
      this.approve.emit(this.signPara);
      // 注意：不要在這裡設置回 false
      // 如果驗證失敗，父組件會設置 isSpinning = false
      // setter 會接收這個值並清除內部狀態
    }
  }
  /**
   * 超支警告確認
   */
  approveWithOverspendingWarning(): void {
    this.overspendingModal = false;
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.approve.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }
  /**
   * 超支警告取消
   */
  cancelOverspendingWarning(): void {
    this.overspendingModal = false;
  }
  /**
   * 轉單
   */
  handleTransform(): void {
    this.showModal = true;
    this.FinDetailTableData = []; // 清空数组，防止数据重复
    this.selectAccountant.clear(); // 清空已选项
    this.GetAccountant();
  }

  handleResend(): void {
    this.showModal = true;
  }

  /**
   * 列印
   */
  handlePrint(): void {
    this.Service.Post(URLConst.Printing, [this.rno]).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        var wind = window.open('');
        wind.document.body.innerHTML = res.body.data;
        wind.print();
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 })
      }
    });
  }
  /**
   * 檢查是否為會計1
   */
  checkIsAccount1(rno: string): Observable<boolean> {
    this.cdr.detectChanges();
    return this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.isisaccountant1 + `?rno=${rno}`, {}).pipe(
      map(res => {
        let isAccount = false;

        if (!!res && res.status === 200 && !!res.body) {
          if (res.status == 200) {
            isAccount = res.body;
          }
        }
        this.isAccount1 = isAccount;
        this.cdr.detectChanges();

        return isAccount;
      }),
      catchError(error => {
        // 发生错误时设置为false
        this.isAccount1 = false;
        this.cdr.detectChanges();

        return of(false);
      })
    );
  }

  /**
   * 檢查是否為會計1
   */
  checkisGeneralAffair(rno: string): Observable<boolean> {
    this.cdr.detectChanges();
    return this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.isGeneralAffair + `?rno=${rno}`, {}).pipe(
      map(res => {
        let isAccount = false;

        if (!!res && res.status === 200 && !!res.body) {
          if (res.status == 200) {
            isAccount = res.body;
          }
        }
        this.isGeneralAffair = isAccount;
        this.cdr.detectChanges();

        return isAccount;
      }),
      catchError(error => {
        // 发生错误时设置为false
        this.isGeneralAffair = false;
        this.cdr.detectChanges();

        return of(false);
      })
    );
  }

  /**
   * 同意確認
   */
  approveConfirm(): void {
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.approve.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
    this.totalExTipModal = false;
  }
  /**
   * 設定參數
   */
  SetParams(): void {
    if (this.signForm.controls.comment.value != null) {
      this.signPara.comment = this.signForm.controls.comment.value;
    }
    if (this.signForm.controls.inviteType.value != null) {
      this.signPara.inviteMethod = this.signForm.controls.inviteType.value;
    }
    if (this.signForm.controls.inviteColleague.value != null) {
      this.signPara.inviteEmplid = this.signForm.controls.inviteColleague.value;
    }
    if (this.signForm.controls.signPaperForm.value != null) {
      this.signPara.paperSign = this.signForm.controls.signPaperForm.value;
    }
    this.signPara.rno = this.rno;

    // 添加选中的会计人员ID到signPara对象
    if (this.selectAccountant.size > 0) {
      const selectedId = Array.from(this.selectAccountant)[0];
      const selectedAccountant = this.FinDetailTableData.find(item => item.Id === selectedId);
      if (selectedAccountant) {
        this.signPara['toEmplid1'] = selectedAccountant.rv1;
        this.signPara['toEmplid2'] = selectedAccountant.rv2;
        this.signPara['toEmplid3'] = selectedAccountant.rv3;
      }
    }
  }
  /**
   * 取得會計人員
   */
  GetAccountant(): void {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFinReviewApi + `?company=${this.company}`, null).subscribe((res) => {
      if (res && res.status === 200) {
        var data = res.body;
        if (data.status == 1) {
          data.data.map(i => {
            this.FinDetailTableData.push({
              Id: i.id,
              companyCode: i.company,
              fincategory: i.category,
              plant: i.plant,
              rv1: i.ref1,
              rv2: i.ref2,
              rv3: i.ref3
            })
          });
          this.FinDetailTableData = [...this.FinDetailTableData];
        } else {
          this.message.error(data.message, { nzDuration: 6000 });
        }
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 取消
   */
  handleCancel(): void {
    this.showModal = false;
  }
  /**
   * 確認
   */
  handleOk(): void {
    if (this.selectAccountant.size != 1) {
      this.message.warning(this.translate.instant('only-select-one'));
      return;
    }
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.transform.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }

  /**
   * 確認
   */
  handleReturnOk(): void {
    if (this.selectAccountant.size != 1) {
      this.message.warning(this.translate.instant('only-select-one'));
      return;
    }
    // 如果父組件沒有綁定，設置內部狀態
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = true;
    }
    this.SetParams();
    this.transform.emit(this.signPara);
    // 如果父組件沒有綁定，才設置內部狀態
    // 否則讓父組件控制
    if (this._isSignLoadingFromParent === undefined || this._isSignLoadingFromParent === null) {
      this._internalLoading = false;
    }
  }
  /**
   * 選中項目
   */
  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /**
   * 更新選中項目
   */
  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.selectAccountant.clear();
      this.selectAccountant.add(id);
    } else {
      this.selectAccountant.delete(id);
    }
  }
  /**
   * 刷新選中狀態
   */
  refreshCheckedStatus(): void {
    this.checked = this.FinDetailTableData.every(({ Id }) => this.selectAccountant.has(Id));
  }
  /**
   * 裝飾行
   */
  DecorateLine(item: string): string {
    return (this.exTotalWarning.indexOf(item) + 1) + '. ' + item;
  }
  /**
   * 下載
   */
  download() {
    if (this.rno != null) {
      this.isDownloadLoading = true;
      this.Service.doPost(URLConst.DownloadInvoiceList + `?rno=${this.rno}`, null, true).subscribe((res) => {
        this.commonSrv.downloadFlow(res, `${this.translate.instant('Report')}-${format(new Date(), 'yyyyMMdd')}.xlsx`);
        this.isDownloadLoading = false;
      });
    }
  }

  /**
   * 檢查是否為簽核成員
   */
  async CheckIsSignMember(rno: string) {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsSignMember + `?rno=${rno}`, null).toPromise().then((res) => {
      if (res && res.body != null) {
        this.isSignMember = res.body;
        this.isSignMemberChange.emit(this.isSignMember);
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }

  /**
   * 判斷財務可操作類型
   */
  async CanOperableType(rno: string) {
    this.Service
      .doGet(
        this.EnvironmentconfigService.authConfig.ersUrl +
        URLConst.CanOperableType +
        `?rno=${rno}`,
        null
      )
      .subscribe(
        (res) => {
          // 確保 res 和 res.body 存在
          if (res && res.body != null) {
            if (res.body?.data != null && res.body?.data !== "") {
              //先注释掉，不影响上PRD
              this.isCanOperableType = true;
              this.CanReturn = res.body?.data === ERSConstants.operableType.CanReturn;
              this.CanReject = res.body?.data === ERSConstants.operableType.CanReject;
              this.CanReturnAndReject = res.body?.data === ERSConstants.operableType.CanReturnAndReject;
              this.CanReturnAndReview = res.body?.data === ERSConstants.operableType.CanReturnAndReview;
              this.operableType.emit(this.isCanOperableType);
            }
          } else {
            this.message.error(res.message, { nzDuration: 6000 });
          }
        },
        (error) => {
          console.error(error);
          this.message.error("An error occurred while checking operable type.", {
            nzDuration: 6000,
          });
        }
      );
  }

  checkCashCarryDetailStatus(rno: string)
  {
    this.commonSrv.checkRejectPermission(rno).subscribe(res => {
      this.reverseReject = res;
    });
  }

  /**
   * 檢查是否為紙本簽核成員
   */
  CheckIsPaperSignMember(rno: string) {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsPaperSignMember + `?rno=${rno}`, null).subscribe((res) => {
      if (res && res.body != null) {
        this.isPaperSignMember = res.body;
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 檢查是否為假日
   */
  checkIsHoliday(rno: string) {
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.checkAreaAndHoliday + `?rno=${rno}`, null).subscribe((res) => {
      if (res && res.body != null) {
        if (res.body.data == null || res.body.data.length === 0 || res.body.data == "") {
          this.isHoliday = false;
        } else {
          this.isHoliday = true;
          this.holidayDes = res.body.data;
        }
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }

  /**
  * 檢查是否可以重新抛送（單據已關閉 且 是 Finance2 角色）
  */
  async CheckIsPostFailandFinance2(rno: string) {
    const userInfo = this.commonSrv.getUserInfo;
    const alluserid = (userInfo?.alluserid || []).join(',');
    this.Service.doGet(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.CheckIsPostFailandFinance2 + `?rno=${rno}&alluserid=${encodeURIComponent(alluserid)}`, null).toPromise().then((res) => {
      if (res && res.body != null) {
        this.showResendButton = res.body;
        this.showResendButtonChange.emit(this.showResendButton);
      }
      else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
}
