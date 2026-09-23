import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PortalLoginRoutingModule } from './portal-login-routing.module';
import { PortalLoginComponent } from './portal-login.component';
import { NzAlertModule } from 'ng-zorro-antd/alert';
import { NzSpinModule } from 'ng-zorro-antd/spin';


@NgModule({
  declarations: [PortalLoginComponent],
  imports: [
    CommonModule,
    PortalLoginRoutingModule,
    NzAlertModule, NzSpinModule
  ],
  exports: [PortalLoginComponent]
})
export class PortalLoginModule { }
