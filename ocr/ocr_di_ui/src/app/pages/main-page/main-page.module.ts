import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { MainPageRoutingModule } from './main-page-routing.module';
import { MainPageComponent } from './main-page.component';
import { HeaderModule } from "../../layout/header/header.module";
import { FormsModule } from '@angular/forms';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { MenuModule } from "../../layout/menu/menu.module";
import { provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';

@NgModule({
  declarations: [MainPageComponent],
  imports: [
    CommonModule,
    FormsModule,
    MainPageRoutingModule,
    HeaderModule,
    MenuModule,
    NgZorroShareModule
],providers: [provideHttpClient(withInterceptorsFromDi())],
  exports: [MainPageComponent]
})
export class MainPageModule { }
