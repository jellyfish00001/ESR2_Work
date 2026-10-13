import { Component, Injector } from '@angular/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { ArFinancePendingListBaseComponent } from '../ar-finance-pending-list-base.component';

/**
 * 待簽核入賬清單（Post Review）
 */
@Component({
  standalone: false,
  selector: 'app-ar-finance-pending-account-list',
  templateUrl: '../ar-finance-pending-list.component.html',
  styleUrls: ['../ar-finance-pending-list.component.scss']
})
export class ArFinancePendingAccountListComponent extends ArFinancePendingListBaseComponent {
  protected readonly queryListUrl = URLConst.QueryArFinancePendingAccountPostReviewList;

  constructor(
    injector: Injector,
    modal: NzModalService
  ) {
    super(injector, modal);
  }
}
