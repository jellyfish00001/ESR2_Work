import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { SignPreviewList } from './classes/data-item';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { SignPreviewTableColumn } from './classes/table-column';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';
@Component({
  standalone: false,
  selector: 'sign-preview',
  templateUrl: './sign-preview.component.html',
  styleUrls: ['./sign-preview.component.scss']
})
export class SignPreviewTemplateComponent implements OnChanges {
  @Input() signPreviewList: SignPreviewList[] = [];
  @Output() signPreviewListChange = new EventEmitter<SignPreviewList[]>();

  signPreviewTableColumn = SignPreviewTableColumn;
  readonly tagColors = RNO_STATUS_TAG_COLORS;

  nzFilterOption = () => true;

  constructor(
    private readonly service: WebApiService,
    private readonly message: NzMessageService,
    private readonly translate: TranslateService,
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['signPreviewList']) {
      this.refreshSignStatuses();
    }
  }

  isSystemStep(item: SignPreviewList): boolean {
    return !item?.isCustomAddSign;
  }

  canInviteSign(index: number): boolean {
    if (index < 0 || index >= this.signPreviewList.length) {
      return false;
    }

    const finance1Index = this.getFinance1Index();
    if (finance1Index < 0) {
      return false;
    }

    return index < finance1Index;
  }

  openAddSignerModal(index: number, position: 'before' | 'after'): void {
    if (!this.canInviteSign(index)) {
      return;
    }

    const anchorRow = this.signPreviewList[index];
    const insertIndex = position === 'before' ? index : index + 1;
    const nextStep = Number(anchorRow.step) + (position === 'before' ? 0 : 1);
    const nextOrder = Number(anchorRow.order) + (position === 'before' ? 0 : 1);

    this.shiftStepsAfterIndex(insertIndex, 1);

    const newRow: SignPreviewList = {
      ...anchorRow,
      step: nextStep,
      stepname: '',
      approveremplid: '',
      approvername: '',
      approverdeptid: '',
      aassignedemplid: '',
      assignedname: '',
      assigneddeptid: '',
      status: 'future_approval',
      isCustomAddSign: true,
      addSignPosition: position,
      isInlineEditing: true,
      order: nextOrder,
      signerOptions: [],
    };

    this.signPreviewList.splice(insertIndex, 0, newRow);
    this.refreshSignStatuses();
    this.syncSignPreviewList();
  }

  onSignerSearch(row: SignPreviewList, keyword: string): void {
    if (!row?.isCustomAddSign) {
      return;
    }

    const emplid = (keyword || '').trim();
    if (!emplid) {
      row.signerOptions = [];
      this.syncSignPreviewList();
      return;
    }

    this.service.doGet(`${URLConst.QueryEmployeeInfos}?keyword=${encodeURIComponent(emplid)}`, null)
      .subscribe({
        next: (res: any) => {
          row.signerOptions = res?.body?.data || [];
          this.syncSignPreviewList();
        }, error: () => {
          this.message.error(this.translate.instant('sign-preview.query-signer-failed'));
        }
      });
  }

  onSignerSelected(row: SignPreviewList, emplid: string): void {
    if (!row?.isCustomAddSign) {
      return;
    }

    row.aassignedemplid = emplid || '';
    if (!emplid) {
      row.assignedname = '';
      row.assigneddeptid = '';
      this.syncSignPreviewList();
      return;
    }

    const selected = (row.signerOptions || []).find(item => item.emplid === emplid);
    if (!selected) {
      return;
    }

    row.assignedname = selected.nameA || selected.name || selected.cname || '';
    row.assigneddeptid = selected.deptid || selected.costdeptid || '';
    row.isInlineEditing = false;
    this.syncSignPreviewList();
  }

  onStepNameBlur(row: SignPreviewList): void {
    if (!row?.isCustomAddSign) {
      return;
    }

    row.stepname = this.normalizeInvitedStepName(row.stepname);
    this.syncSignPreviewList();
  }

  onStepNameFocus(row: SignPreviewList): void {
    if (!row?.isCustomAddSign) {
      return;
    }

    row.stepname = this.stripInvitedStepSuffix(row.stepname);
    this.syncSignPreviewList();
  }

  removeCustomStep(index: number): void {
    if (index < 0 || index >= this.signPreviewList.length) {
      return;
    }
    if (!this.signPreviewList[index].isCustomAddSign) {
      return;
    }

    this.signPreviewList.splice(index, 1);
    this.shiftStepsAfterIndex(index, -1);
    this.refreshSignStatuses();
    this.syncSignPreviewList();
  }

  closeAddSignerModal(): void {
    // Inline mode no longer uses modal.
  }

  prepareForSubmit(): boolean {
    this.signPreviewList.forEach((row) => {
      if (!row?.isCustomAddSign) {
        return;
      }

      row.stepname = this.normalizeInvitedStepName(row.stepname);
    });

    if (!this.validateCustomStepsRequired()) {
      this.syncSignPreviewList();
      return false;
    }

    this.refreshSignStatuses();

    this.syncSignPreviewList();
    return true;
  }

  private shiftStepsAfterIndex(startIndex: number, delta: number): void {
    if (!delta) {
      return;
    }

    for (let index = startIndex; index < this.signPreviewList.length; index++) {
      const item = this.signPreviewList[index];
      item.step = Number(item.step) + delta;
      item.order = Number(item.order) + delta;
    }
  }

  private getFinance1Index(): number {
    return this.signPreviewList.findIndex(item => this.isFinance1Step(item?.stepname));
  }

  private isFinance1Step(stepName: string): boolean {
    const normalized = (stepName || '').replace(/\s/g, '').toLowerCase();
    return normalized === 'finance1' || normalized.includes('finance1confirm');
  }

  private normalizeInvitedStepName(stepName: string): string {
    const base = this.stripInvitedStepSuffix(stepName).trim();
    if (!base) {
      return '';
    }

    return `${base}${this.getInvitedStepSuffix()}`;
  }

  private stripInvitedStepSuffix(stepName: string): string {
    const value = (stepName || '').trim();
    if (!value) {
      return '';
    }

    const invitedStepSuffix = this.getInvitedStepSuffix();
    if (value.endsWith(invitedStepSuffix)) {
      return value.slice(0, value.length - invitedStepSuffix.length).trim();
    }

    return value;
  }

  private getInvitedStepSuffix(): string {
    return '(Applicant Invited)';
  }

  private refreshSignStatuses(): void {
    if (!this.signPreviewList || this.signPreviewList.length === 0) {
      return;
    }

    const stepSequence: string[] = [];
    const stepRowsMap = new Map<string, SignPreviewList[]>();

    this.signPreviewList.forEach((item) => {
      if (!item) {
        return;
      }

      const stepKey = this.getStepKey(item.step);
      if (!stepRowsMap.has(stepKey)) {
        stepRowsMap.set(stepKey, []);
        stepSequence.push(stepKey);
      }

      stepRowsMap.get(stepKey)!.push(item);
    });

    const firstNonApprovedStep = stepSequence.find((stepKey) => {
      const rows = stepRowsMap.get(stepKey) || [];
      return rows.some((row) => !this.isApprovedStatus(row?.status));
    });

    stepSequence.forEach((stepKey) => {
      const rows = stepRowsMap.get(stepKey) || [];
      let nextStatus = 'future_approval';
      if (stepKey === firstNonApprovedStep) {
        nextStatus = 'pending_approval';
      }

      rows.forEach((row) => {
        if (this.isApprovedStatus(row?.status)) {
          return;
        }

        row.status = nextStatus;
      });
    });
  }

  private getStepKey(step: number | string): string {
    const numericStep = Number(step);
    if (Number.isNaN(numericStep)) {
      return String(step ?? '');
    }

    return String(numericStep);
  }

  private isApprovedStatus(status: string): boolean {
    return (status || '').toLowerCase() === 'approved';
  }

  private validateCustomStepsRequired(): boolean {
    for (let index = 0; index < this.signPreviewList.length; index++) {
      const row = this.signPreviewList[index];
      if (!row?.isCustomAddSign) {
        continue;
      }

      const stepName = this.stripInvitedStepSuffix(row.stepname).trim();
      const assignedEmplid = (row.aassignedemplid || '').trim();

      if (!stepName || !assignedEmplid) {
        this.message.error(this.translate.instant('sign-preview.required-error', {
          step: index + 1,
        }));
        return false;
      }
    }

    return true;
  }

  private syncSignPreviewList(): void {
    this.signPreviewList = [...this.signPreviewList];
    this.signPreviewListChange.emit(this.signPreviewList);
  }

}
