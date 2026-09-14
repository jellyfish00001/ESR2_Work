import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HistoricalDataQueryRoutingModule } from './historical-data-query-routing.module';
import { HistoricalDataQueryComponent } from './historical-data-query/historical-data-query.component';
import { HistoricalDataMaintenComponent } from './components/historical-data-mainten/historical-data-mainten.component';
import { HistoricalDataApprovedComponent } from './components/historical-data-approved/historical-data-approved.component';
import { FormsModule } from '@angular/forms';
import { CardModule } from 'src/app/shared/modules/card/card.module';
import { NgZorroAntdMobileModule } from 'ng-zorro-antd-mobile';
import { TranslateModule } from '@ngx-translate/core';

@NgModule({
  declarations: [
    HistoricalDataQueryComponent,
    HistoricalDataMaintenComponent,
    HistoricalDataApprovedComponent,
  ],
  imports: [
    CommonModule,
    FormsModule,
    CardModule,
    HistoricalDataQueryRoutingModule,
    TranslateModule,
    NgZorroAntdMobileModule
  ]
})
export class HistoricalDataQueryModule { }
