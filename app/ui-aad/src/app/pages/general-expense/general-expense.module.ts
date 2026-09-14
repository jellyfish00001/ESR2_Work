import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { GeneralExpenseRoutingModule } from './general-expense-routing.module';
import { GeneralExpenseComponent } from './general-expense/general-expense.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CardModule } from 'src/app/shared/modules/card/card.module';
import { TranslateModule } from '@ngx-translate/core';
import { NgZorroAntdMobileModule } from 'ng-zorro-antd-mobile';

@NgModule({
  declarations: [
    GeneralExpenseComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    CardModule,
    TranslateModule,
    NgZorroAntdMobileModule,
    GeneralExpenseRoutingModule
  ]
})
export class GeneralExpenseModule { }
