import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { DataMaintenanceComponent } from './data-maintenance.component';
import { ClientidMaintainComponent } from './clientid-maintain/clientid-maintain.component';
import { CompaseModelMaintainComponent } from './compase-model-maintain/compase-model-maintain.component';
import { DataFormattingMaintainComponent } from './data-formatting-maintain/data-formatting-maintain.component';

const routes: Routes = [
  {path: '', component: DataMaintenanceComponent,
    children: [
      {path:'clientid-maintain', component: ClientidMaintainComponent},
      {path:'compose-model-maintain', component: CompaseModelMaintainComponent},
      {path: 'data-formatting-maintain',component: DataFormattingMaintainComponent},
    ]
  },

];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class DataMaintenanceRoutingModule { }
