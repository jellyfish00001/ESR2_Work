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
import { format } from 'date-fns';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { TableColumnModel } from 'src/app/shared/models';
import { ERSConstants } from 'src/app/common/constant';
import { ArPaymentService } from '../../services/ar-payment';
import { ArApprovalFlowDto } from '../../classes/data-item';
import {
  ArPaymentSignActionPayload,
  ArSignFlowRow,
  ArSignLogRow,
} from './classes/data-item';
import { ArSignFlowTableColumn, ArSignLogTableColumn } from './classes/table-column';

/**
 * 繳款獨立簽核區（同意／駁回／返回；不共用請款 sign-off）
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

  /** 簽核動作成功後通知父層重載 */
  @Output() signed = new EventEmitter<void>();
  /** 是否為當前待簽人 */
  @Output() isSignMemberChange = new EventEmitter<boolean>();

  readonly tagColors = RNO_STATUS_TAG_COLORS;
  readonly commentMaxLength = 500;

  signForm: UntypedFormGroup;
  isLoadingFlows = false;
  isSubmitting = false;
  isSignMember = false;
  isCommentRequired = false;

  signLogTableData: ArSignLogRow[] = [];
  signTableData: ArSignFlowRow[] = [];

  readonly signLogColumns: TableColumnModel[] = ArSignLogTableColumn;
  readonly signFlowColumns: TableColumnModel[] = ArSignFlowTableColumn;

  constructor(
    private fb: UntypedFormBuilder,
    private arPayment: ArPaymentService,
    private message: NzMessageService,
    private translate: TranslateService,
  ) {}

  /** 初始化表單 */
  ngOnInit(): void {
    this.signForm = this.fb.group({
      comment: [null, [Validators.maxLength(this.commentMaxLength)]],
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
          this.setSignMember(false);
          return;
        }
        this.applyFlows(Array.isArray(data) ? data : []);
      },
      error: () => {
        this.message.error(this.translate.instant('operate-failed'));
        this.signLogTableData = [];
        this.signTableData = [];
        this.setSignMember(false);
      },
      complete: () => {
        this.isLoadingFlows = false;
      },
    });
  }

  /** 同意 */
  handleApprove(): void {
    this.submitAction('approve');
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

  /** 返回申請人 */
  handleReturn(): void {
    const comment = (this.signForm.get('comment')?.value || '').toString().trim();
    if (!comment) {
      this.isCommentRequired = true;
      this.message.warning(this.translate.instant('reject-placeholder'));
      return;
    }
    this.submitAction('return');
  }

  /**
   * 將 API flows 拆成簽核紀錄與簽核流程
   */
  private applyFlows(flows: ArApprovalFlowDto[]): void {
    const pending = ERSConstants.FormStatus.PendingApproval;
    const future = ERSConstants.FormStatus.FutureApproval;

    const openRows = flows
      .filter((f) => this.isStatus(f.status, pending) || this.isStatus(f.status, future))
      .sort((a, b) => Number(a.order || a.step || 0) - Number(b.order || b.step || 0));

    const doneRows = flows
      .filter((f) => !this.isStatus(f.status, pending) && !this.isStatus(f.status, future))
      .sort((a, b) => Number(a.order || a.step || 0) - Number(b.order || b.step || 0));

    this.signTableData = openRows.map((f) => ({
      step: f.stepname || String(f.step || ''),
      signUser: f.assignedname || f.aassignedemplid || '',
      deptid: f.assigneddeptid || '',
      status: f.status || '',
      company: f.company || '',
    }));

    this.signLogTableData = doneRows.map((f) => ({
      step: f.stepname || String(f.step || ''),
      signUser: f.approvername || f.approveremplid || '',
      signDate: this.formatDate(f.approvedate),
      status: f.status || '',
      remark: f.comment || '',
    }));

    const pendingFlows = openRows.filter((f) => this.isStatus(f.status, pending));
    const member = pendingFlows.some((f) => this.isAssignee(f.aassignedemplid, this.currentEmplid));
    this.setSignMember(member);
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
        this.signForm.patchValue({ comment: null });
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
}
