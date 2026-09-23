import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { DataMaintenanceRoutingModule } from './data-maintenance-routing.module';
import { TranslateModule } from '@ngx-translate/core';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { ClientidMaintainComponent } from './clientid-maintain/clientid-maintain.component';
import { CompaseModelMaintainComponent } from './compase-model-maintain/compase-model-maintain.component';
import { RouterModule } from '@angular/router';
import { DataMaintenanceComponent } from './data-maintenance.component';
import { FormsModule } from '@angular/forms';
import { ViewModule } from 'src/app/shared/component/view/view.module';
import { ClientidMaintainModule } from "./clientid-maintain/clientid-maintain.module";
import { CompaseModelMaintainModule } from "./compase-model-maintain/compase-model-maintain.module";
import { QueryCompaseModelComponent } from './compase-model-maintain/query-compase-model/query-compase-model.component';
import { AddCompaseModelComponent } from './compase-model-maintain/add-compase-model/add-compase-model.component';
import { AddResultCompaseModelComponent } from './compase-model-maintain/add-result-compase-model/add-result-compase-model.component';


@NgModule({
  declarations: [DataMaintenanceComponent,ClientidMaintainComponent,CompaseModelMaintainComponent,QueryCompaseModelComponent,AddCompaseModelComponent,
    AddResultCompaseModelComponent
  ],
  imports: [
    CommonModule,
    RouterModule,
    DataMaintenanceRoutingModule,
    TranslateModule,
    NgZorroShareModule,
    FormsModule,
    ViewModule,
    ClientidMaintainModule,
    CompaseModelMaintainModule
],
  exports: [RouterModule]
})
export class DataMaintenanceModule { }
