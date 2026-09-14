import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { RequestScheduleMaintenanceComponent } from './request-schedule-maintenance/request-schedule-maintenance.component';
import { ScheduleAssembleApprovedComponent } from './components/schedule-assemble-approved/schedule-assemble-approved.component';
import { ScheduleAssembleMaintenComponent } from './components/schedule-assemble-mainten/schedule-assemble-mainten.component';

const routes: Routes = [
  {
    path: '', component: RequestScheduleMaintenanceComponent,
    children: [
      {
        path: '',redirectTo: 'schedule-assemble-maintenance',pathMatch: 'full'
      },
      {
        path: 'schedule-assemble-maintenance',
        component: ScheduleAssembleMaintenComponent
      },
      {
        path: 'schedule-assemble-approved/:tag',
        component: ScheduleAssembleApprovedComponent
      }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class RequestScheduleMaintenanceRoutingModule { }
