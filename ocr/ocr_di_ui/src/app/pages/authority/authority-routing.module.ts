import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthorityComponent } from './authority.component';
import { AuthorityTypeMaintainComponent } from './authority-type-maintain/authority-type-maintain.component';
import { InternalAuthorityComponent } from './internal-authority/internal-authority.component';
import { PagePermissionsComponent } from './page-permissions/page-permissions.component';

const routes: Routes = [
  { path: '', component: AuthorityComponent, 
      children: [
            {path:'authority-type', component: AuthorityTypeMaintainComponent},
            {path:'internal-authority', component: InternalAuthorityComponent},
            {path:'page-permissions', component: PagePermissionsComponent},
           // {path:'authority-person', component: }
          ]
    }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AuthorityRoutingModule { }
