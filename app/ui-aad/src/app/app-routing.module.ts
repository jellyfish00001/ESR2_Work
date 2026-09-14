import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginGuard } from './shared/guard/aadLogin.guard';
import { LoginComponent } from './pages/login/login.component';

const routes: Routes = [
  {
     canActivate: [LoginGuard],
    path: 'home', loadChildren: () => import('./pages/homepage/homepage.module').then(m => m.HomepageModule)
  },
  {
    path: 'login',
    component: LoginComponent
  },
  {
     canActivate: [LoginGuard],
    path: 'general-expense', loadChildren: () => import('./pages/general-expense/general-expense.module').then(m => m.GeneralExpenseModule)
  },
  {
    canActivate: [LoginGuard],
    path: 'request-schedule-maintenance', loadChildren: () => import('./pages/request-schedule-maintenance/request-schedule-maintenance.module').then(m => m.RequestScheduleMaintenanceModule)
  },
  {
    canActivate: [LoginGuard],
    path: 'historical-data-query', loadChildren: () => import('./pages/historical-data-query/historical-data-query.module').then(m => m.HistoricalDataQueryModule)
  },

  { path: '', redirectTo: "login", pathMatch: "full" },
  { path: '**', redirectTo: 'login' },


];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
