import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { CompaseModelMaintainRoutingModule } from './compase-model-maintain-routing.module';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AddCompaseModelComponent } from './add-compase-model/add-compase-model.component';

@NgModule({
  declarations: [],
  imports: [
    CommonModule,
    CompaseModelMaintainRoutingModule,
    NgZorroShareModule,
    FormsModule,
    RouterModule
  ],bootstrap: [],
  exports: []
})
export class CompaseModelMaintainModule { }
