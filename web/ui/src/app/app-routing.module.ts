import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { LayoutComponent } from './layout/layout.component';
import { LoginComponent } from './pages/login/login.component';
import { LoginGuard } from './core/guard/login.guard';

const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: '',
    canActivate: [LoginGuard],
    component: LayoutComponent,
    children: [
      {
        path: '',
        redirectTo: 'ers',
        pathMatch: 'full'
      },
      {
        path: 'ers',
        loadChildren: () => import('./ERS-Pages/ERSPages.module').then(m => m.ERSPagesModule),
      }]
  },
  {
    path: '**',
    redirectTo: 'ers'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
