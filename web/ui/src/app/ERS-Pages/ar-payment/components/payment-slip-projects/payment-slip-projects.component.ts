import { Component, Input } from '@angular/core';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArPaymentProjectDto } from '../../classes/data-item';
import { arPaymentProjectDetailTableColumns } from '../../classes/table-column';

@Component({
  standalone: false,
  selector: 'app-payment-slip-projects',
  templateUrl: './payment-slip-projects.component.html',
  styleUrls: ['./payment-slip-projects.component.scss']
})
export class PaymentSlipProjectsComponent {
  /** Payment project allocation details to display */
  @Input() paymentProjects: ArPaymentProjectDto[] = [];

  /** 是否顯示分攤區：由父層以 payment_type 代碼 AR04 且分攤列數 > 1 決定 */
  @Input() shouldShow = true;

  /** Document mode: determines if the section is editable */
  @Input() editable = true;

  /** 分攤金額依公司本位幣取位 */
  @Input() baseCurrency = 'NTD';

  visibleColumns = arPaymentProjectDetailTableColumns;

  constructor(public formatService: FormatService) {}
}
