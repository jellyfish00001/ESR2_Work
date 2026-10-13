import { Component, EventEmitter, Input, Output, OnInit, OnChanges, SimpleChanges } from '@angular/core';
import { NzUploadFile } from 'ng-zorro-antd/upload';
import { PaymentSlipStatus } from '../../classes/data-item';
import { Observable, of } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';

@Component({ standalone: false, selector: 'app-payment-slip-footer', templateUrl: './payment-slip-footer.component.html' })
export class PaymentSlipFooterComponent implements OnInit, OnChanges {
  /** Current document status used to show or hide submit actions. */
  @Input() status: PaymentSlipStatus | string = 'temporary';
  /** Controls whether Save Draft and Submit are available. */
  @Input() editable = true;
  /** Prevents Submit until at least one detail exists. */
  @Input() hasDetails = false;
  /** File list for attachments */
  @Input() fileList: NzUploadFile[] = [];
  /** Payment slip RNO for file upload */
  @Input() rno: string = '';
  /** Whether attachment upload is allowed */
  @Input() canUploadAttachment = true;
  /** Whether current user is sign member */
  @Input() isSignMember = true;
  /** Current payment subject module code (e.g., A01 ~ A09) used for dynamic columns. */
  @Input() paymentSubjectModule = 'A01';
  
  /** Requests the parent page to persist the current draft. */
  @Output() saveDraft = new EventEmitter<void>();
  /** Requests the parent page to validate and submit the slip. */
  @Output() submit = new EventEmitter<void>();
  /** Emits when file list changes */
  @Output() fileListChange = new EventEmitter<NzUploadFile[]>();

  attachmentList: NzUploadFile[] = [];

  constructor(private commonSrv: CommonService) {}

  ngOnInit(): void {
    this.attachmentList = [...this.fileList];
  }

  ngOnChanges(changes: SimpleChanges): void {
    // 簡單地複製 fileList 到 attachmentList
    // fileList 已在父元件 applyResponse 中完整轉換，包括 originFileObj 和完整 URL
    if (changes['fileList']) {
      this.attachmentList = [...this.fileList];
    }
  }

  onFileListChange(files: NzUploadFile[], category: string): void {
    this.attachmentList = files;
    this.fileListChange.emit(files);
  }

  onFileRemove(file: NzUploadFile, category: string): void {
    this.attachmentList = this.attachmentList.filter(f => f.uid !== file.uid);
    this.fileListChange.emit(this.attachmentList);
  }

  beforeUploadHandler(category: string): (file: NzUploadFile, fileList: NzUploadFile[]) => Observable<boolean> {
    return (file: NzUploadFile, fileList: NzUploadFile[]): Observable<boolean> => {
      // 可在此添加文件验证逻辑
      return of(true);
    };
  }

  /** paymentSubjectModule = A03 顯示公告 */
  get isA03Module(): boolean {
    return this.paymentSubjectModule === 'A03';
  }
}
