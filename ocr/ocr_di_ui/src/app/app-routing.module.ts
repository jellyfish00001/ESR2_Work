import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginGuard } from './shared/guard/login-guard';

const routes: Routes = [
  {
    path: 'portal-login',
    loadChildren: () => import('./layout/portal-login/portal-login.module').then(m => m.PortalLoginModule)
  },
  {
    path: 'main',
    loadChildren: () => import('./pages/main-page/main-page-routing.module').then(m => m.MainPageRoutingModule),canActivate: [LoginGuard]
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'main',
  },
  {
    path: '**',
    redirectTo: 'main',
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
