import { Component, Input } from '@angular/core';
import { UntypedFormGroup } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { CommonService } from 'src/app/shared/service/common.service';

@Component({
  standalone: false,
  selector: 'app-cash-head-employeeinfo',
  templateUrl: './cash-head-employeeinfo.component.html',
  styleUrls: ['./cash-head-employeeinfo.component.scss']
})
export class CashHeadEmployeeinfoComponent  {
  @Input() showExtraField: boolean = false; // 客製化欄位新增
  @Input() infoForm: UntypedFormGroup;

  constructor(
    public translate: TranslateService,
    public commonSrv: CommonService
  ) {}

    autoTips: Record<string, Record<string, string>> = {
      default: {
        required: this.translate.instant('can-not-be-null'),
      },
    };
}
