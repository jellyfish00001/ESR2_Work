import { Component, Injector } from '@angular/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { ArFinancePendingListBaseComponent } from '../ar-finance-pending-list-base.component';

/**
 * 待簽核 Reverse 清單（Reverse Review）
 */
@Component({
  standalone: false,
  selector: 'app-ar-finance-pending-reverse-list',
  templateUrl: '../ar-finance-pending-list.component.html',
  styleUrls: ['../ar-finance-pending-list.component.scss']
})
export class ArFinancePendingReverseListComponent extends ArFinancePendingListBaseComponent {
  protected readonly queryListUrl = URLConst.QueryArFinancePendingAccountReverseList;

  constructor(
    injector: Injector,
    modal: NzModalService
  ) {
    super(injector, modal);
  }
}
