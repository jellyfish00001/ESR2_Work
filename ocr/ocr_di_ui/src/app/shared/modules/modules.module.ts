import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CommonComponent } from './select/common/common.component';
import { NgZorroShareModule } from './ng-zorro-share/ng-zorro-share.module';
import { FormsModule } from '@angular/forms';
import { EditTableComponent } from './select/edit-table/edit-table.component';
import { NormalSelectComponent } from './select/normal-select/normal-select.component';
import { BaseModalComponent } from './base-modal/base-modal.component';
import { PageModalComponent } from './page-modal/page-modal.component';



@NgModule({
  declarations: [CommonComponent,EditTableComponent,NormalSelectComponent,BaseModalComponent,
    PageModalComponent
  ],
  imports: [
    CommonModule,
    NgZorroShareModule,
    FormsModule
  ],
  exports: [
    CommonComponent,EditTableComponent,NormalSelectComponent,BaseModalComponent,PageModalComponent
  ],
})
export class ModulesModule { }
