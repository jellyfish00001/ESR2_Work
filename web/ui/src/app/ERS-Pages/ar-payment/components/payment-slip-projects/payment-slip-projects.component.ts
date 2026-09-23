import { Component, Input } from '@angular/core';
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

  /** Controls whether the payment project section is shown. Determined by payment_type = AR04 and project count > 1 */
  @Input() shouldShow = true;

  /** Document mode: determines if the section is editable */
  @Input() editable = true;

  visibleColumns = arPaymentProjectDetailTableColumns;
}
