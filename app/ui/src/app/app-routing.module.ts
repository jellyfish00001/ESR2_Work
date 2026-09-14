import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { IdmLoginGuard } from './shared/guard/idmLogin.guard';
import { CallbackComponent } from './core/components/callback/callback.component';
import { SilentComponent } from './core/components/silent/silent.component';

const routes: Routes = [
  {
    canActivate: [IdmLoginGuard],
    canActivateChild: [IdmLoginGuard],
    path: 'home', loadChildren: () => import('./pages/homepage/homepage.module').then(m => m.HomepageModule)
  },
  // {
  //   path: 'login', loadChildren: () => import('./pages/login/login.module').then(m => m.LoginModule)
  // },
  {
    canActivate: [IdmLoginGuard],
    canActivateChild: [IdmLoginGuard],
    path: 'general-expense', loadChildren: () => import('./pages/general-expense/general-expense.module').then(m => m.GeneralExpenseModule)
  },
  {
    canActivate: [IdmLoginGuard],
    canActivateChild: [IdmLoginGuard],
    path: 'request-schedule-maintenance', loadChildren: () => import('./pages/request-schedule-maintenance/request-schedule-maintenance.module').then(m => m.RequestScheduleMaintenanceModule)
  },
  {
    canActivate: [IdmLoginGuard],
    canActivateChild: [IdmLoginGuard],
    path: 'historical-data-query', loadChildren: () => import('./pages/historical-data-query/historical-data-query.module').then(m => m.HistoricalDataQueryModule)
  },
  {
    path: 'callback',
    component: CallbackComponent,
  },
  {
    path: 'silent',
    component: SilentComponent,
  },
  { path: '', redirectTo: "/home", pathMatch: "full" },
  { path: '**', redirectTo: '' }
];

@NgModule({
  // imports: [RouterModule.forRoot(routes)],
  imports: [RouterModule.forRoot(routes, { useHash: true })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
