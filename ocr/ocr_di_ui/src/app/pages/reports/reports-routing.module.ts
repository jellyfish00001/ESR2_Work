import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReportsComponent } from './reports.component';
import { AnalysisResultReportComponent } from './analysis-result-report/analysis-result-report.component';

const routes: Routes = [
  {path: '', component: ReportsComponent,
    children: [
      {path:'analysis-result-report', component: AnalysisResultReportComponent},
      //{path:'confidence-analysis-report', component: CompaseModelMaintainComponent}
    ]
  },

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ReportsRoutingModule { }
