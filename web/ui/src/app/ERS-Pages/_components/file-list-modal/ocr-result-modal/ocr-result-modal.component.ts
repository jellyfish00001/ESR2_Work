import { Component, Input, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InvoiceInfo } from 'src/app/ERS-Pages/add-invoices/classes/data-item';
import { NzDescriptionsModule } from 'ng-zorro-antd/descriptions';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzGridModule } from 'ng-zorro-antd/grid';
import { TranslateModule } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { NzModalRef, NZ_MODAL_DATA } from 'ng-zorro-antd/modal';
import { TranslateService } from '@ngx-translate/core';
@Component({
  selector: 'app-ocr-result-modal',
  templateUrl: './ocr-result-modal.component.html',
  imports: [
    CommonModule,
    TranslateModule,
    NzDescriptionsModule,
    NzTagModule
  ],
  standalone: true,
  styleUrls: ['./ocr-result-modal.component.scss']
})
export class OcrResultModalComponent {
  readonly data: InvoiceInfo = inject(NZ_MODAL_DATA).invoiceData;

  constructor(
    private modal: NzModalService,
  ){
  }
}
