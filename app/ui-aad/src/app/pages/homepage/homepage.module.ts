import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { HomepageRoutingModule } from './homepage-routing.module';
import { HomepageComponent } from './homepage/homepage.component';
import { NgZorroAntdMobileModule } from 'ng-zorro-antd-mobile';
import { TranslateModule } from '@ngx-translate/core';


@NgModule({
  declarations: [
    HomepageComponent
  ],
  imports: [
    CommonModule,
    HomepageRoutingModule,
    NgZorroAntdMobileModule,
    TranslateModule,
  ]
})
export class HomepageModule { }
