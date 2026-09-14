import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MainPageComponent } from './main-page.component';

const routes: Routes = [
  { path: '', component: MainPageComponent, 
    children: [
      {
        path:'authority',loadChildren: () => import('../authority/authority.module').then(m => m.AuthorityModule)
      },
      {
        path: 'datamaintain', loadChildren: () => import('../data-maintenance/data-maintenance.module').then(m => m.DataMaintenanceModule)
      },
      {
        path:'menu', loadChildren: () => import('../../layout/menu/menu.module').then(m => m.MenuModule)
      },
      {
        path:'reports', loadChildren: () => import('../reports/reports.module').then(m => m.ReportsModule)
      }

    ]
  }
];
@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class MainPageRoutingModule { }
