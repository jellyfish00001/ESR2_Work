import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzDatePickerComponent } from 'ng-zorro-antd/date-picker';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-common-select',
  templateUrl: './common.component.html',
  styleUrl: './common.component.less'
})
export class CommonComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};
  showButton = true;
  dinnerList: any = [];
  objectKey = Object.keys;
  @Input('contentSelect') contentSelect: Array<any> = [];
  @Input('btnSelect') btnSelect: any = {};
  @Input('exportLoading') exportLoading = false;
  @Output() sendSelectData = new EventEmitter<any>();
  @Output() dataChange = new EventEmitter<any>();
  @Output() upOrdownOrtempChange: EventEmitter<any> = new EventEmitter();
  isVisibleModal = false;
  /**
 * 监听弹出视窗状态的变化
 */
  @Output() showModalIsVisible: EventEmitter<any> = new EventEmitter<any>();
  @Output() userIdChange = new EventEmitter<any>();
  index: any;
  contentMessage = {
    "jobidmessage": '工號不存在'
  }
  @ViewChild('endDatePicker') endDatePicker!: NzDatePickerComponent;
  constructor(
    private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService) {
    this.languageTranslate();
    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.trans = res;
      this.translateInit();
    });
  }
  translateInit() {
    this.contentMessage.jobidmessage = this.trans['jobidmessage'];
  }
  ngOnInit() {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['contentSelect']) {
      this.contentSelect = changes['contentSelect'].currentValue;
    }
    if (changes['btnSelect']) {
      this.btnSelect = changes['btnSelect'].currentValue;
    }
  }

  bindDataChange(event: any, identify: string, subData: any) {
    this.dataChange.emit({ event, identify, subData });
  }
  bindChange(event: any, index: any, identify: string, subData: any) {
    if (event.includes('ALL')) {
      // 如果选中了 "ALL"，将只保留 "ALL" 并清除其他选择
      this.contentSelect[index].value = ['ALL'];
    } else {
      // 如果选中了其他项，确保 "ALL" 不在选项中
      this.contentSelect[index].value = event;
    }
  }

  // 回车
  onEnterSearch(event: any) {
    this.query();
  }
  query() {
    console.log('條件結果\n', this.contentSelect);
  }
  yearOnChange(result: Date): void {
    console.log('yearOnChange: ', result);
  }

  // 日期选择事件
  dateOnChange(result: Date): void {
    // console.log('onChange: ', result);
  }
  // 日期选择區間事件
  rangeOnChange(result: Date, identify: any, subData: any): void {
    // this.dateChange.emit({ result, identify, subData });
  }
  disabledStartDate = (startValue: Date): boolean => {

    let endValue = this.contentSelect.find(item => item.identify === 'enddate')?.value;
    if (!startValue || !endValue) {
      return false;
    }
    return startValue.getTime() > endValue.getTime();

  };

  disabledEndDate = (endValue: Date): boolean => {
    // console.log('endValue2', endValue);
    // let startValue = this.contentSelect[3].value;
    // if (!endValue || !startValue) {
    //   return false;
    // }
    // return endValue.getTime() <= startValue.getTime();

    let startValue = this.contentSelect.find(item => item.identify === 'startdate')?.value;
    if (!endValue || !startValue) {
      return false;
    }
    const maxEndDate = new Date(startValue);
    maxEndDate.setDate(maxEndDate.getDate() + 35); // 设置最大结束日期为开始日期后的35天
    return endValue.getTime() > maxEndDate.getTime() || endValue.getTime() < startValue.getTime();

  };

  handleStartOpenChange(open: boolean): void {
    if (!open) {
      this.endDatePicker.open();
    }
    // console.log('handleStartOpenChange', open);
  }

  handleEndOpenChange(open: boolean): void {
    // console.log('handleEndOpenChange', open);
  }
  onInputChange(identify: string, value?: any) {
    // console.log('onInputChange ====\n');
    // this.inputChange.emit({ identify, value });
  }

  addAgent() {
    this.isVisibleModal = true;
    this.showModalIsVisible.emit(this.isVisibleModal);
  }
  queryData() {
    this.sendSelectData.emit(this.contentSelect);
  }
  searchCard() {

  }
 
  async selectNameInfo(event: any, index: any, identify: string, subData: any,) {
    try {
      const selectedItem = this.dinnerList.find((item: any) => item.diner_no === event);
      if (selectedItem) {
        this.contentSelect[3].username = "DinerNO:" + selectedItem.diner_no + ",CardID:" + selectedItem.card_no;
      }
      
    }
    catch (error) {
      console.log(error);
    }

}


  // 下载数据
  downData() {
    const data = {
      type: 'download',
      content: this.contentSelect
    };
    this.upOrdownOrtempChange.emit(data);
  }
  // 上传数据
  uploadData() {
    const data = {
      type: 'upload',
      content: this.contentSelect,
    };
    this.upOrdownOrtempChange.emit(data);
  }

  // 批量刪除
  batchremove() {
    const data = {
      type: 'batchremove',
      content: this.contentSelect,
    };
    this.upOrdownOrtempChange.emit(data);
  }


  // 下载模板
  downTemplate() {
    const data = {
      type: 'downtemp',
      content: this.contentSelect
    };
    this.upOrdownOrtempChange.emit(data);
  }
}

