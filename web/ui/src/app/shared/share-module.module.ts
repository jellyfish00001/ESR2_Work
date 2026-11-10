import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxEchartsModule } from 'ngx-echarts';
import { NgZorroAntdModule } from 'src/app/ng-zorro-antd.module';
import { TranslateModule } from '@ngx-translate/core';   //多语言组件引用
import { ChartOptions } from './classes';
import {
  ButtonComponent,
  ChartComponent,
  DatePickerRangeComponent,
  DatePickerRangeTitleComponent,
  DropDownComponent,
  InputComponent,
  InputTitleComponent,
  LabelComponent,
  SelectComponent,
  SelectTitleComponent,
  TableComponent,
  TitleComponent,
} from './components';
import { CommaLinebreakPipe } from './utils/comma-linebreak.pipe';
import { AbsolutenumPipe } from './utils/absolutenum.pipe';
import { CashCarryTableComponent } from './components/common/CashCarrytable/CashCarrytable.component';
import { ButtonInvoicComponent } from './components/common/button-invoic/button-invoic.component';
import { ButtonDefaultFileComponent } from './components/common/button-default-file/button-default-file.component';
import { InvoiceEditComponent } from './components/common/Invoice-edit/Invoice-edit.component';
import { CashHeadEmployeeinfoComponent } from './components/common/cash-head-employeeinfo/cash-head-employeeinfo.component';
import { FuzzySearcNameComponent } from './components/common/fuzzy-searc-name/fuzzy-searc-name.component';
import { NumberInputComponent } from './components/common/UIUX/number-input/number-input.component';
import { UploadComponent } from './components/common/UIUX/upload/upload.component';
import { FubonUploadComponent } from './components/common/fubon-upload/fubon-upload.component';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NgZorroAntdModule,
    TranslateModule,
    NgxEchartsModule.forRoot({
      echarts: () => import('echarts'),
    }),
    FubonUploadComponent,
  ],
  declarations: [
    DatePickerRangeComponent,
    CashCarryTableComponent,
    SelectComponent,
    TitleComponent,
    DatePickerRangeTitleComponent,
    SelectTitleComponent,
    ButtonComponent,
    TableComponent,
    LabelComponent,
    DropDownComponent,
    InputComponent,
    InputTitleComponent,
    ChartComponent,
    CommaLinebreakPipe,
    AbsolutenumPipe,
    ButtonInvoicComponent,
    ButtonDefaultFileComponent,
    InvoiceEditComponent,
    CashHeadEmployeeinfoComponent,
    FuzzySearcNameComponent,
    NumberInputComponent,
    UploadComponent,
  ],
  exports: [
    DatePickerRangeComponent,
    SelectComponent,
    TitleComponent,
    DatePickerRangeTitleComponent,
    SelectTitleComponent,
    ButtonComponent,
    TableComponent,
    LabelComponent,
    DropDownComponent,
    InputComponent,
    InputTitleComponent,
    ChartComponent,
    CommaLinebreakPipe,
    AbsolutenumPipe,
    CashCarryTableComponent,
    ButtonInvoicComponent,
    ButtonDefaultFileComponent,
    InvoiceEditComponent,
    CashHeadEmployeeinfoComponent,
    FuzzySearcNameComponent,
    NumberInputComponent,
    UploadComponent,
    FubonUploadComponent,
  ],
  providers: [ChartOptions],
})
export class ShareModule { }
