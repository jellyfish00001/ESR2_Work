import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ClientidMaintainRoutingModule } from './clientid-maintain-routing.module';
import { QueryComponent } from './query/query.component';
import { AddComponent } from './add/add.component';
import { EditComponent } from './edit/edit.component';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';


@NgModule({
  declarations: [QueryComponent,AddComponent,EditComponent],
  imports: [
    CommonModule,
    ClientidMaintainRoutingModule,
    NgZorroShareModule,
    FormsModule,
    RouterModule
  ] , exports: [QueryComponent,AddComponent,EditComponent]
})
export class ClientidMaintainModule { }
