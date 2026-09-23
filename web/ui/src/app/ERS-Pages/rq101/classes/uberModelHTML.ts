import { Component, Input } from '@angular/core';
import { formatDateOnly } from 'src/app/shared/service/date';

@Component({
  standalone: false,
  selector: 'app-transaction-modal',
  template: `
    <table style="width: 100%; border: 1px solid #ccc; border-collapse: collapse;">
      <thead>
        <tr>
          <th style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'rno'|translate}}</th>
          <th style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'col.applied-amount'|translate}}</th>
          <th style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'payee-name'|translate}}</th>
          <th style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'state'|translate}}</th>
          <th style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'traveltime'|translate}}</th>
          <th style="width: 200px; padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'departure'|translate}}</th>
          <th style="width: 200px; padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{'destination'|translate}}</th>
        </tr>
      </thead>
      <tbody>
        <tr *ngFor="let rno of rnoList">
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center">{{ rno.id }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ rno.amount }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ rno.payeename }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ rno.status }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ formatRdate(rno.rdate) }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ rno.origin }}</td>
          <td style="padding: 5px 10px 5px 10px; border: 1px solid #ccc; text-align: center;">{{ rno.destination }}</td>
        </tr>
      </tbody>
    </table>
  `,
})
export class TransactionModalComponent  {
  @Input() rnoList: any[] = [];

  formatRdate(value: unknown): string {
    if (value == null) {
      return '';
    }
    return formatDateOnly(value as string | Date) ?? '';
  }

  ngOnInit() {
    console.log('Received data in TransactionModalComponent:', this.rnoList);
  }
}
