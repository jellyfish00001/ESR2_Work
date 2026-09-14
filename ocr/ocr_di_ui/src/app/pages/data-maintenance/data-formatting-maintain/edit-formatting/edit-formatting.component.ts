import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-edit-formatting',
  templateUrl: './edit-formatting.component.html',
  styleUrl: './edit-formatting.component.less'
})
export class EditFormattingComponent implements OnInit {
  destroy$ = new Subject();
  trans: any = {};
  /*model: string = '';
  sourceName: string = '';
  targetName: string = '';
  rule: string = '';
  splitBy: string = '';
  numberOfSplit: string = '';
  sourceFormat: string = '';
  targetFormat: string = '';
  stringLength: string = '';*/

  datas: any = {
    id: '',
    model: '',
    sourceName: '',
    targetName: '',
    rule: '',
    splitBy: '',
    numberOfSplit: '',
    sourceFormat: '',
    targetFormat: '',
    stringLength: ''
  };

  componentVisible: any = {
    splitBy: false,
    numberOfSplit: false,
    sourceFormat: false,
    targetFormat: false,
    stringLength: false
  };
  /**
    * 弹出视窗状态
    */
  @Input('isVisibleModal') isVisibleModal: boolean = false;

  /**
   * 监听弹出视窗状态的变化
   */
  @Output() sendModalIsVisible: EventEmitter<boolean> = new EventEmitter<boolean>();
  /**
 * 视窗宽度
 */
  @Input('nzWidth') nzWidth: string = '500px';
  /**
   * 视窗头部标题
   */
  @Input('modalTitle') modalTitle!: string;
  @Input('subDataArray') subDataArray: Array<any> = [];
  @Input() isVisibleOperateButton: boolean = true;

  @Output() addData = new EventEmitter<any>();

  rulelist: Array<{ label: string; value: string }> = [];

  constructor(private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService,
  ) { }

  async ngOnInit(): Promise<void> {
    // 初始化逻辑可以在这里添加
    // 初始化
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
    // this.content.deleteFailureMessage = this.trans['failureDelete'];
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['subDataArray'] && this.subDataArray && this.subDataArray.length > 0) {
      this.datas = { ...this.subDataArray[0] };
      console.log('subDataArray changed', this.datas);
    }
    this.initComponentVisible();
  }


  submitForm(): void {
    // 提交表单逻辑
    console.log('Form submitted with:', {
      id: this.datas.id,
      model: this.datas.model,
      sourceName: this.datas.sourceName,
      targetName: this.datas.targetName,
      rule: this.datas.rule,
      splitBy: this.datas.splitBy,
      numberOfSplit: this.datas.numberOfSplit,
      sourceFormat: this.datas.sourceFormat,
      targetFormat: this.datas.targetFormat,
      stringLength: this.datas.stringLength.toString()
    });
  }


  // 右上角 X 关闭
  handleCancel(): void {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  editCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  handleEditOk() {
     if (this.datas.model == '' || this.datas.sourceName == '' || this.datas.targetName == '' || this.datas.rule == '') {
      this.message.create('error', 'Please input all the fields');
    } else if ((this.datas.rule == 'Assign' || this.datas.rule=='Date' || this.datas.rule=='Preppend'
      || this.datas.rule == 'Append' || this.datas.rule == 'Multiplication') && this.datas.targetFormat == '') {
      this.message.create('error', 'Please input target format');
    }
    else if (this.datas.rule == 'Replace' && (this.datas.sourceFormat == '' || this.datas.targetFormat == '')) {
      this.message.create('error', 'Please input source format and target format');
    }
    else if (this.datas.rule == 'Split' && (this.datas.splitBy == '' || this.datas.numberOfSplit == '')) {
      this.message.create('error', 'Please input split by and number of split');
    }
    else if ((this.datas.rule=='Left' || this.datas.rule=='Right' || this.datas.rule=='Round') && this.datas.stringLength == '') {
      this.message.create('error', 'Please input string length');
    } else {
    this.addData.emit({
      id: this.datas.id,
      model: this.datas.model, sourceName: this.datas.sourceName,
      targetName: this.datas.targetName, rule: this.datas.rule,
      splitBy: this.datas.splitBy, numberOfSplit: this.datas.numberOfSplit,
      sourceFormat: this.datas.sourceFormat, targetFormat: this.datas.targetFormat,
      stringLength: this.datas.stringLength.toString()
    });
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }
  }

  initComponentVisible() {
    console.log('initComponentVisible this.datas.rule', this.datas.rule);
    if (this.datas.rule == 'Split') {
      this.componentVisible.splitBy = true;
      this.componentVisible.numberOfSplit = true;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = false;
      this.componentVisible.stringLength = false;
    }
    else if (this.datas.rule == 'Assign' || this.datas.rule=='Date' || this.datas.rule=='Preppend'
      || this.datas.rule == 'Append'  || this.datas.rule == 'Multiplication') {
      this.componentVisible.splitBy = false;  
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = true;
      this.componentVisible.stringLength = false;
    }
    else if (this.datas.rule == 'Left' || this.datas.rule == 'Right' || this.datas.rule == 'Round') {
      this.componentVisible.splitBy = false;
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = false;
      this.componentVisible.stringLength = true;
    }
    else if( this.datas.rule == 'Replace'){
      this.componentVisible.splitBy = false;
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = true;
      this.componentVisible.targetFormat = true;
      this.componentVisible.stringLength = false;
    }
    else {
      this.componentVisible.splitBy = false;
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = false;
      this.componentVisible.stringLength = false;
    }
  }

}
