import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { RequestScheduleMaintenanceRoutingModule } from './request-schedule-maintenance-routing.module';
import { RequestScheduleMaintenanceComponent } from './request-schedule-maintenance/request-schedule-maintenance.component';
import { ScheduleAssembleMaintenComponent } from './components/schedule-assemble-mainten/schedule-assemble-mainten.component';
import { ScheduleAssembleApprovedComponent } from './components/schedule-assemble-approved/schedule-assemble-approved.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CardModule } from 'src/app/shared/modules/card/card.module';
import { NgZorroAntdMobileModule } from 'ng-zorro-antd-mobile';
import { TranslateModule } from '@ngx-translate/core';


@NgModule({
  declarations: [
    RequestScheduleMaintenanceComponent,
    ScheduleAssembleMaintenComponent,
    ScheduleAssembleApprovedComponent,
  ],
  imports: [
    CommonModule,
    RequestScheduleMaintenanceRoutingModule,
    FormsModule,
    ReactiveFormsModule,
    CardModule,
    TranslateModule,
    NgZorroAntdMobileModule
  ]
})
export class RequestScheduleMaintenanceModule { }
