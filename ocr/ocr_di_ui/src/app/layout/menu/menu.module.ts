import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { MenuComponent } from './menu.component';
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [MenuComponent],
  imports: [
    CommonModule,
    NgZorroShareModule,
    RouterModule
  ],
  exports: [MenuComponent],
})
export class MenuModule { }
