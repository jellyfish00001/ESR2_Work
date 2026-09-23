import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { AuthorityRoutingModule } from './authority-routing.module';
import { AuthorityTypeMaintainComponent } from './authority-type-maintain/authority-type-maintain.component';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { TranslateModule } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AuthorityComponent } from './authority.component';
import { ViewModule } from 'src/app/shared/component/view/view.module';
import { ModulesModule } from 'src/app/shared/modules/modules.module';
import { InternalAuthorityComponent } from './internal-authority/internal-authority.component';
import { PagePermissionsComponent } from './page-permissions/page-permissions.component';


@NgModule({
  declarations: [AuthorityComponent, AuthorityTypeMaintainComponent,
    InternalAuthorityComponent,PagePermissionsComponent
  ],
  imports: [
    CommonModule,
    RouterModule,
    AuthorityRoutingModule,
    NgZorroShareModule,
    TranslateModule,
    FormsModule,
    ViewModule,
    ModulesModule
  ],
  exports: [RouterModule]
})
export class AuthorityModule { }
