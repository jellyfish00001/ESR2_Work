import { Component, EventEmitter, Input, OnInit, Output, QueryList, SimpleChanges, ViewChild, ViewChildren } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { NormalSelectComponent } from '../select/normal-select/normal-select.component';
import { ApiService } from '../../service/api.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';

@Component({ standalone: false, 

  selector: 'app-base-modal',
  templateUrl: './base-modal.component.html',
  styleUrl: './base-modal.component.less'
})
export class BaseModalComponent implements OnInit {

  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};

  /**
     * 弹出视窗状态
     */
  @Input('isVisibleModal') isVisibleModal: boolean = false;
  /**
   * 监听弹出视窗状态的变化
   */
  @Output() sendModalIsVisible: EventEmitter<boolean> = new EventEmitter<boolean>();
  /**
   * 確認事件,返回表数据
   */
  @Output() sendSiteData = new EventEmitter<any>();
  /**
   * 视窗宽度
   */
  @Input('nzWidth') nzWidths: string = '500px';
  /**
   * 视窗头部标题
   */
  @Input('modalTitle') modalTitle!: string;

  // 过渡權限類型变量
  selectPermissionsCopy: any = '';

  // 新增/编辑按钮组显示
  @Input() isVisibleOperateButton: boolean = true;


  // app-normal-select ----組件參數
  @Input('subDataArray') subDataArray: Array<any> = [];
  @ViewChild('normalSelect') normalSelectComponent!: NormalSelectComponent;  //读取的是组件的实例 只有一个实例的情况下用它
  @ViewChildren('card') cards!: QueryList<any>;//读取的是组件的dom元素 QueryList是一个集合 有多个实例的情况下用它
  // 过度数据
  subDataCopy: Array<any> = [];

  // -----------------------------------------------------------------------------------------------
  //在父組件控制 modal 是否消失, 默認false 封裝modal自己消失
  @Input('patrolIsTag') patrolIsTag: boolean = false;
  // 收集點擊新增的數據,儅dataArray的長度等於subDataArray的長度即認爲數據全部填上
  dataArray: Array<any> = [];

  contentMessage = {
    "jobidmessage":'工號不存在'
  }

  constructor(
    private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService,
  ) {
    // 初始化語言
    this.languageTranslate();
      // 多語言按鈕被切換時觸發
      this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  // 多語言翻譯
  languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.trans = res;
      this.translateInit();
    });
  }
  translateInit() {
    this.contentMessage.jobidmessage = this.trans['jobidmessage'];
  }

  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges): void {
    // console.log(changes);
    if (changes['subDataArray'] && changes['subDataArray'].currentValue) {
      this.subDataArray = changes['subDataArray'].currentValue;

    }
  }

  // 右上角 X 关闭
  handleCancels(): void {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  // 新增-取消
  newCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }
  // 新增-确定
  handleNewOk() {
    // 遍历所有子组件，可以对每一个进行操作
    // this.cards.forEach(select => {
    //   console.log(select);
    //   console.log(select.subDataCopy);
    //   this.getSelectData(select.subDataCopy);
    // });

    this.cards.toArray().forEach((res) => res.checkFillStatus());
  }
  editCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }
  handleEditOk() {
    this.cards.toArray().forEach((res) => res.checkFillStatus());
  }
  permissionsSelect(event: any) {
    this.selectPermissionsCopy = event.event;
  }

  // 根據工號查詢個人信息
  async emplidDataChange(id: any) {
    try {
      const res = await this.api.getInternal$Json(id);
      if (!res.body || res.body.length === 0) {
        console.error('Response body is empty or does not contain expected data.');
        this.message.create('error', this.trans['jobidmessage']);
        return;
      }
      const resData = res.body[0];
      this.subDataArray.forEach((item) => {
        switch (item.identify) {
          case 'emplid':
            item.value = resData.emplid;
            break;
          case 'namec':
            item.value = resData.name;
            break;
          case 'namee':
            item.value = resData.name_a;
            break;
          case 'mailid':
            item.value = resData.email_address_a;
            break;
          case 'deptid':
            item.value = resData.deptid;
            break;
          case 'permissionstype':
            item.value = this.selectPermissionsCopy;
            break;
        }
      });
      this.subDataArray = JSON.parse(JSON.stringify(this.subDataArray));
    }
    catch (error) {
      console.log(error);
    }
  }
  cardData(data: any) {
    this.dataArray = [];
    // console.log('cardData', data);
    this.dataArray.push(...data);
    if (this.dataArray.length === this.subDataArray.length) {
      this.getSelectData(this.dataArray);
      if (!this.patrolIsTag) {
        this.isVisibleModal = false;
        this.sendModalIsVisible.emit(this.isVisibleModal);
      }
    }
  }
  // 確定处理确定后的数据 传递给父组件---site-maintain
  getSelectData(subData: any) {
    // console.log('getSelectData', subData);
    const dataObject = subData.reduce((obj: any, item: any) => {
      obj[item.identify] = item.value;
      return obj;
    }, {});
    this.sendSiteData.emit(dataObject);
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }
}

