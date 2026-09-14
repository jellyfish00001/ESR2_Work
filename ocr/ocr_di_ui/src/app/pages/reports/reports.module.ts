import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ReportsRoutingModule } from './reports-routing.module';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { FormsModule } from '@angular/forms';
import { ViewModule } from 'src/app/shared/component/view/view.module';
import { ReportsComponent } from './reports.component';
import { AnalysisResultQueryComponent } from './analysis-result-report/analysis-result-query/analysis-result-query.component';
import { AnalysisResultReportComponent } from './analysis-result-report/analysis-result-report.component';



@NgModule({
  declarations: [ReportsComponent,AnalysisResultQueryComponent,AnalysisResultReportComponent],
  imports: [
    CommonModule,
    ReportsRoutingModule,
    RouterModule,
    TranslateModule,
    NgZorroShareModule,
    FormsModule,
    ViewModule,
  ],exports: [RouterModule]
})
export class ReportsModule { }
