import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HistoricalDataQueryComponent } from './historical-data-query/historical-data-query.component';
import { HistoricalDataApprovedComponent } from './components/historical-data-approved/historical-data-approved.component';
import { HistoricalDataMaintenComponent } from './components/historical-data-mainten/historical-data-mainten.component';

const routes: Routes = [
  {
    path:'',component:HistoricalDataQueryComponent,
    children: [
      {
        path: '',redirectTo: 'historical-data-mainten',pathMatch: 'full'
      },
      {
        path: 'historical-data-mainten',
        component: HistoricalDataMaintenComponent
      },
      {
        path: 'historical-data-approved/:tag',
        component: HistoricalDataApprovedComponent
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class HistoricalDataQueryRoutingModule { }
