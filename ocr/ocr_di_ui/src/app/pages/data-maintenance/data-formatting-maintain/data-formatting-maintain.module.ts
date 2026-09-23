import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EditFormattingComponent } from './edit-formatting/edit-formatting.component';
import { AddFormattingComponent } from './add-formatting/add-formatting.component';
import { QueryFormattingComponent } from './query-formatting/query-formatting.component';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NgZorroShareModule } from 'src/app/shared/modules/ng-zorro-share/ng-zorro-share.module';
import { CompaseModelMaintainRoutingModule } from '../compase-model-maintain/compase-model-maintain-routing.module';



@NgModule({
  declarations: [EditFormattingComponent,
    AddFormattingComponent,
    QueryFormattingComponent
  ],
  imports: [
    CommonModule,
    CompaseModelMaintainRoutingModule,
    NgZorroShareModule,
    FormsModule,
    RouterModule
  ],
  exports: [EditFormattingComponent,
    AddFormattingComponent,
    QueryFormattingComponent
  ]
})
export class DataFormattingMaintainModule { }
