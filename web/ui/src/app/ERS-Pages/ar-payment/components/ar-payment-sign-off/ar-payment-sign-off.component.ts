import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
} from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { format } from 'date-fns';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { TableColumnModel } from 'src/app/shared/models';
import { ERSConstants } from 'src/app/common/constant';
import { CommonService } from 'src/app/shared/service/common.service';
import { ArPaymentService } from '../../services/ar-payment';
import { ArApprovalFlowDto } from '../../classes/data-item';
import {
  ArPaymentSignActionPayload,
  ArSignFlowRow,
  ArSignLogRow,
} from './classes/data-item';
import { ArSignFlowTableColumn, ArSignLogTableColumn } from './classes/table-column';

/**
 * 繳款獨立簽核區（同意／駁回／返回／邀簽；UI 對齊請款 sign-off）
 */
@Component({
  standalone: false,
  selector: 'app-ar-payment-sign-off',
  templateUrl: './ar-payment-sign-off.component.html',
  styleUrls: ['./ar-payment-sign-off.component.scss'],
})
export class ArPaymentSignOffComponent implements OnInit, OnChanges {
  /** 單號 */
  @Input() rno = '';
  /** 目前使用者工號（換身後） */
  @Input() currentEmplid = '';
  /** 父層 loading */
  @Input() isSignLoading = false;
  /** 父層重載單據後遞增，觸發重新拉 flows */
  @Input() refreshKey = 0;
  /** 繳款狀態（現金 Fund 同意確認用） */
  @Input() paymentStatus = '';
  /** 繳款方式（現金 Fund 同意確認用） */
  @Input() paymentMethod = '';
  /** 任一明細為 Shortfall（父層 ar-payment-slip 傳入；補繳鈕） */
  @Input() hasShortfall = false;

  /** 簽核動作成功後通知父層重載 */
  @Output() signed = new EventEmitter<void>();
  /** 是否為當前待簽人 */
  @Output() isSignMemberChange = new EventEmitter<boolean>();
  /** 當前 PendingApproval 的單筆流程；無待簽流程時為 undefined */
  @Output() currentPendingFlowChange = new EventEmitter<ArApprovalFlowDto | undefined>();

  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly commentMaxLength = 500;
  /** 返回鈕本期隱藏；handleReturn／API 保留 */
  readonly showReturnButton = false;
  /** AR 無 Applicant Supplement／Reverse Return；待簽人可邀簽 */
  readonly isCanInvite = true;
  /** nz-select server search 不過濾（對齊請款） */
  readonly nzFilterOption = (): boolean => true;
  /** 邀簽關狀態（ERSConstants.FormStatus 未定義） */
  private readonly invitedStatus = 'invited';
  /** 承辦二次關名稱（對齊 ERSConsts.FinanceSignType.PersonInCharge2nd） */
  private readonly personInCharge2ndStep = 'Person In Charge 2nd';

  signForm: UntypedFormGroup;
  isLoadingFlows = false;
  isSubmitting = false;
  isSignMember = false;
  /** 當前 PendingApproval 的單筆流程（由 applyFlows 擷取） */
  currentPendingFlow?: ArApprovalFlowDto;
  isCommentRequired = false;
  /** 目前待簽關是否為承辦二次 */
  isPendingPic2 = false;
  employeeList: any[] = [];

  signLogTableData: ArSignLogRow[] = [];
  signTableData: ArSignFlowRow[] = [];

  readonly signLogColumns: TableColumnModel[] = ArSignLogTableColumn;
  readonly signFlowColumns: TableColumnModel[] = ArSignFlowTableColumn;

  constructor(
    private fb: UntypedFormBuilder,
    private arPayment: ArPaymentService,
    private commonSrv: CommonService,
    private message: NzMessageService,
    private modal: NzModalService,
    private translate: TranslateService,
  ) {}

  /** 初始化表單 */
  ngOnInit(): void {
    this.signForm = this.fb.group({
      comment: [null, [Validators.maxLength(this.commentMaxLength)]],
      inviteColleague: [null],
      inviteType: [null],
    });
    if (this.rno) {
      this.loadFlows();
    }
  }

  /** rno／換身／父層重載時更新流程 */
  ngOnChanges(changes: SimpleChanges): void {
    if (changes['rno'] && !changes['rno'].firstChange && this.rno) {
      this.loadFlows();
    }
    if (changes['currentEmplid'] && !changes['currentEmplid'].firstChange) {
      this.refreshSignMemberFromTable();
    }
    if (changes['refreshKey'] && !changes['refreshKey'].firstChange && this.rno) {
      this.loadFlows();
    }
  }

  get busy(): boolean {
    return this.isSignLoading || this.isSubmitting || this.isLoadingFlows;
  }

  /** PIC2 待簽人且明細含 Shortfall 時顯示補繳 */
  get showMakeupButton(): boolean {
    return this.isSignMember && this.isPendingPic2 && this.hasShortfall;
  }

  /** 載入簽核流程並拆成紀錄／待簽表 */
  loadFlows(): void {
    if (!this.rno) {
      return;
    }
    this.isLoadingFlows = true;
    this.arPayment.getApprovalFlows(this.rno).subscribe({
      next: (res) => {
        const ok = res?.body?.status === 1 || res?.status === 1;
        const data = (res?.body?.data ?? res?.data ?? []) as ArApprovalFlowDto[];
        if (!ok) {
          this.message.error(res?.body?.message || res?.message || this.translate.instant('operate-failed'));
          this.signLogTableData = [];
          this.signTableData = [];
          this.setCurrentPendingFlow(undefined);
          this.isPendingPic2 = false;
          this.setSignMember(false);
          return;
        }
        this.applyFlows(Array.isArray(data) ? data : []);
      },
      error: () => {
        this.message.error(this.translate.instant('operate-failed'));
        this.signLogTableData = [];
        this.signTableData = [];
        this.setCurrentPendingFlow(undefined);
        this.isPendingPic2 = false;
        this.setSignMember(false);
      },
      complete: () => {
        this.isLoadingFlows = false;
      },
    });
  }

  /** 邀簽同仁搜尋（對齊請款 getManagerList） */
  getEmployeeList(value: string): void {
    this.commonSrv.getManagerList(value).subscribe((res) => {
      this.employeeList = Array.isArray(res) ? [...res] : [];
    });
  }

  /** 同意（含邀簽檢核） */
  handleApprove(): void {
    if (!this.checkInviteParam()) {
      return;
    }
    if (this.isUnpaidAtFundStep) {
      this.modal.confirm({
        nzClassName: 'ar-payment-approve-confirm',
        nzTitle: this.translate.instant('ar-payment-sign-unpaid-fund-confirm'),
        nzClosable: false,
        nzOkText: this.translate.instant('confirm'),
        nzCancelText: this.translate.instant('cancel'),
        nzOnOk: () => {
          // 不等待也不處理回應，與同意動作同時送出
          this.arPayment.updateCheckStatusPaid({ rno: this.rno }).subscribe({ error: () => {} });
          this.submitAction('approve');
        },
      });
      return;
    }
    this.submitAction('approve');
  }

  /** [現金支付] 未繳款且當前待簽步驟為 Fund：同意前需二次確認 */
  private get isUnpaidAtFundStep(): boolean {
    return this.isStatus(this.paymentStatus, 'Unpaid')
      && this.paymentMethod === 'CASH'
      && this.isStatus(this.currentPendingFlow?.stepname?.trim(), ERSConstants.FlowStep.Fund);
  }

  /** 駁回前檢核意見 */
  checkCommentBeforeAction(visible: boolean): void {
    if (!visible) {
      return;
    }
    const comment = (this.signForm.get('comment')?.value || '').toString().trim();
    this.isCommentRequired = !comment;
    if (!comment) {
      this.message.warning(this.translate.instant('reject-placeholder'));
    }
  }

  /** 駁回 */
  handleReject(): void {
    const comment = (this.signForm.get('comment')?.value || '').toString().trim();
    if (!comment) {
      this.isCommentRequired = true;
      this.message.warning(this.translate.instant('reject-placeholder'));
      return;
    }
    this.submitAction('reject');
  }

  /** 返回申請人（本期 UI 隱藏；邏輯保留） */
  handleReturn(): void {
    const comment = (this.signForm.get('comment')?.value || '').toString().trim();
    if (!comment) {
      this.isCommentRequired = true;
      this.message.warning(this.translate.instant('reject-placeholder'));
      return;
    }
    this.submitAction('return');
  }

  /** 補繳（後端固定意見；不需填 comment） */
  handleMakeup(): void {
    if (!this.rno || !this.isSignMember || !this.showMakeupButton || this.isSubmitting) {
      return;
    }
    this.isSubmitting = true;
    this.arPayment
      .makeupPayment({
        rno: this.rno,
        approveremplid: this.currentEmplid || undefined,
      })
      .subscribe({
        next: (res) => {
          const ok = res?.body?.status === 1 || res?.status === 1;
          if (!ok) {
            this.message.error(res?.body?.message || res?.message || this.translate.instant('operate-failed'));
            return;
          }
          this.message.success(this.translate.instant('operate-successfully'));
          this.signForm.patchValue({
            comment: null,
            inviteColleague: null,
            inviteType: null,
          });
          this.isCommentRequired = false;
          this.signed.emit();
        },
        error: () => this.message.error(this.translate.instant('operate-failed')),
        complete: () => {
          this.isSubmitting = false;
        },
      });
  }

  /**
   * 流程列排序（對齊請款 GetCurrentApprovalFlowList；Invite Before 同 step 時靠 nextflowid 排前）
   */
  private compareFlowOrder(a: ArApprovalFlowDto, b: ArApprovalFlowDto): number {
    const orderA = Number(a.order ?? a.step ?? 0);
    const orderB = Number(b.order ?? b.step ?? 0);
    if (orderA !== orderB) {
      return orderA - orderB;
    }
    const stepA = Number(a.step ?? 0);
    const stepB = Number(b.step ?? 0);
    if (stepA !== stepB) {
      return stepA - stepB;
    }
    const emptyGuid = '00000000-0000-0000-0000-000000000000';
    const nextA = a.nextflowid && String(a.nextflowid) !== emptyGuid ? 1 : 0;
    const nextB = b.nextflowid && String(b.nextflowid) !== emptyGuid ? 1 : 0;
    if (nextA !== nextB) {
      return nextB - nextA;
    }
    return 0;
  }

  /**
   * 歷史列排序（對齊請款 GetHistoryApprovalFlow：先簽核時間再 step）
   */
  private compareHistoryOrder(a: ArApprovalFlowDto, b: ArApprovalFlowDto): number {
    const timeA = a.approvedate ? new Date(a.approvedate).getTime() : 0;
    const timeB = b.approvedate ? new Date(b.approvedate).getTime() : 0;
    if (timeA !== timeB) {
      return timeA - timeB;
    }
    return Number(a.step ?? 0) - Number(b.step ?? 0);
  }

  /**
   * 將 API flows 拆成簽核紀錄（歷史）與簽核流程（最新一輪完整流程）
   */
  private applyFlows(flows: ArApprovalFlowDto[]): void {
    const pending = ERSConstants.FormStatus.PendingApproval;
    const returned = ERSConstants.FormStatus.Returned;
    const historyStatuses = [
      returned,
      ERSConstants.FormStatus.Approved,
      ERSConstants.FormStatus.Rejected,
      ERSConstants.FormStatus.Canceled,
      this.invitedStatus,
    ];

    const maxCount = flows.reduce((max, f) => Math.max(max, Number(f.count ?? 0)), 0);
    const currentRows = flows
      .filter((f) => Number(f.count ?? 0) === maxCount)
      .filter((f) => !this.isStatus(f.status, this.invitedStatus) && !this.isStatus(f.status, returned))
      .sort((a, b) => this.compareFlowOrder(a, b));

    const doneRows = flows
      .filter((f) => historyStatuses.some((s) => this.isStatus(f.status, s)))
      .sort((a, b) => this.compareHistoryOrder(a, b));

    this.signTableData = currentRows.map((f) => ({
      step: f.stepname || String(f.step || ''),
      signUser: this.formatAssigneeDisplay(f.aassignedemplid, f.assignedname),
      deptid: f.assigneddeptid || '',
      status: f.status || '',
    }));

    this.signLogTableData = doneRows.map((f) => ({
      step: f.stepname || String(f.step || ''),
      signUser: this.formatApproverDisplay(f.approveremplid, f.approvername),
      signDate: this.formatDate(f.approvedate),
      status: f.status || '',
      remark: f.comment || '',
    }));

    const pendingFlows = currentRows.filter((f) => this.isStatus(f.status, pending));
    const member = pendingFlows.some((f) => this.isAssignee(f.aassignedemplid, this.currentEmplid));
    // 單筆當前待簽流程：優先取指派給目前使用者的，否則取排序後第一筆（現金 Fund 確認依賴此欄）
    this.setCurrentPendingFlow(
      pendingFlows.find((f) => this.isAssignee(f.aassignedemplid, this.currentEmplid)) ?? pendingFlows[0],
    );
    this.isPendingPic2 = pendingFlows.some(
      (f) =>
        this.isAssignee(f.aassignedemplid, this.currentEmplid)
        && String(f.stepname || '').trim() === this.personInCharge2ndStep,
    );
    this.setSignMember(member);
  }

  /** 更新當前待簽流程並通知父層 */
  private setCurrentPendingFlow(flow: ArApprovalFlowDto | undefined): void {
    this.currentPendingFlow = flow;
    this.currentPendingFlowChange.emit(flow);
  }

  /** 僅依 currentEmplid 重算是否待簽人 */
  private refreshSignMemberFromTable(): void {
    if (this.rno) {
      this.loadFlows();
      return;
    }
    this.setSignMember(false);
  }

  /**
   * 選了邀簽人則必須選之前／之後（對齊請款 checkParam）
   */
  private checkInviteParam(): boolean {
    const colleague = this.signForm.controls.inviteColleague?.value;
    const inviteType = this.signForm.controls.inviteType?.value;
    if (colleague != null && inviteType == null) {
      this.message.error(this.translate.instant('choose-invitation-type'));
      return false;
    }
    return true;
  }

  /**
   * 送出同意／駁回／返回
   */
  private submitAction(action: 'approve' | 'reject' | 'return'): void {
    if (!this.rno || !this.isSignMember || this.isSubmitting) {
      return;
    }
    const comment = (this.signForm.get('comment')?.value || '').toString().trim();
    const payload: ArPaymentSignActionPayload = {
      rno: this.rno,
      comment,
      approveremplid: this.currentEmplid || undefined,
    };

    if (action === 'approve') {
      const inviteEmplid = this.signForm.controls.inviteColleague?.value;
      const inviteMethod = this.signForm.controls.inviteType?.value;
      if (inviteEmplid != null && inviteEmplid !== '') {
        payload.inviteEmplid = String(inviteEmplid);
      }
      if (inviteMethod != null && inviteMethod !== '') {
        payload.inviteMethod = Number(inviteMethod);
      }
    }

    this.isSubmitting = true;

    let request$;
    if (action === 'approve') {
      request$ = this.arPayment.approvePayment(payload);
    } else if (action === 'reject') {
      request$ = this.arPayment.rejectPayment(payload);
    } else {
      request$ = this.arPayment.returnPayment(payload);
    }

    request$.subscribe({
      next: (res) => {
        const ok = res?.body?.status === 1 || res?.status === 1;
        if (!ok) {
          this.message.error(res?.body?.message || res?.message || this.translate.instant('operate-failed'));
          return;
        }
        this.message.success(this.translate.instant('operate-successfully'));
        this.signForm.patchValue({
          comment: null,
          inviteColleague: null,
          inviteType: null,
        });
        this.isCommentRequired = false;
        this.signed.emit();
      },
      error: () => this.message.error(this.translate.instant('operate-failed')),
      complete: () => {
        this.isSubmitting = false;
      },
    });
  }

  /**
   * 更新 isSignMember 並通知父層
   */
  private setSignMember(value: boolean): void {
    this.isSignMember = value;
    this.isSignMemberChange.emit(value);
  }

  /**
   * 狀態字串比對（忽略大小寫）
   */
  private isStatus(actual: string | undefined, expected: string): boolean {
    return String(actual || '').toLowerCase() === String(expected || '').toLowerCase();
  }

  /**
   * 判斷工號是否在指派清單（; 或 , 分隔）
   */
  private isAssignee(assigned: string | undefined, emplid: string): boolean {
    if (!assigned || !emplid) {
      return false;
    }
    const id = emplid.trim().toLowerCase();
    return String(assigned)
      .split(/[;,]/)
      .map((s) => s.trim().toLowerCase())
      .filter(Boolean)
      .includes(id);
  }

  /**
   * 格式化簽核時間
   */
  private formatDate(value: string | Date | undefined): string {
    if (!value) {
      return '';
    }
    try {
      return format(new Date(value), 'yyyy/MM/dd HH:mm');
    } catch {
      return String(value);
    }
  }

  /**
   * 簽核流程：工號/姓名（多人以 ; 分隔；對齊請款 GetCurrentFlowList）
   */
  private formatAssigneeDisplay(emplids: string | undefined, names: string | undefined): string {
    const ids = String(emplids || '')
      .split(';')
      .map((s) => s.trim())
      .filter(Boolean);
    const nameList = String(names || '')
      .split(';')
      .map((s) => s.trim());

    if (ids.length === 0) {
      return String(names || '').trim();
    }

    if (ids.length === 1) {
      const name = nameList[0] || String(names || '').trim();
      if (name) {
        return `${ids[0]}/${name}`;
      }
      return ids[0];
    }

    return ids
      .map((id, i) => {
        const name = nameList[i] || '';
        if (name) {
          return `${id}/${name}`;
        }
        return id;
      })
      .join(';');
  }

  /**
   * 簽核紀錄：工號/姓名（對齊請款 GetSignLog）
   */
  private formatApproverDisplay(emplid: string | undefined, name: string | undefined): string {
    const id = String(emplid || '').trim();
    const displayName = String(name || '').trim();
    if (id && displayName) {
      return `${id}/${displayName}`;
    }
    return id || displayName;
  }
}
