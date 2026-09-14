import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderNavbarComponent } from './header-navbar/header-navbar.component';
import { DelectPopoverComponent } from './delect-popover/delect-popover.component';
import { MessageTipComponent } from './message-tip/message-tip.component';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { NgZorroAntdMobileModule } from 'ng-zorro-antd-mobile';
import { SignatureComponent } from './signature/signature.component';
import { DataStatusMsgComponent } from './data-status-msg/data-status-msg.component';



@NgModule({
  declarations: [
    HeaderNavbarComponent,
    DelectPopoverComponent,
    MessageTipComponent,
    SignatureComponent,
    DataStatusMsgComponent
  ],
  imports: [
    CommonModule,
    FormsModule,
    TranslateModule,
    NgZorroAntdMobileModule
  ],
  exports: [HeaderNavbarComponent, DelectPopoverComponent,MessageTipComponent,SignatureComponent,DataStatusMsgComponent]

})
export class CardModule { }
