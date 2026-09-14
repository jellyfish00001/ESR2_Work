import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-add-formatting',
  templateUrl: './add-formatting.component.html',
  styleUrl: './add-formatting.component.less'
})
export class AddFormattingComponent implements OnInit {
  destroy$ = new Subject();
  trans: any = {};
  model: string = '';
  sourceName: string = '';
  targetName: string = '';
  rule: string = '';
  splitBy: string = '';
  numberOfSplit: string = '';
  sourceFormat: string = '';
  targetFormat: string = '';
  stringLength: string = '';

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
  @Input('modelFields') modelFields: Array<any> = [];

  @Output() addData = new EventEmitter<any>();

  rulelist: Array<{ label: string; value: string }> = [];
  modelList: Array<{ label: string; value: string }> = [];
  sourceNameList: Array<{ label: string; value: string }> = [];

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
      await this.initComponents();
    await this.initDataRuleList();
  }
  async ngOnChanges(changes: SimpleChanges)  {
    await this.initComponents();
    if (changes['modelFields'] && changes['modelFields'].currentValue) {
      //將 modelFields 中的 model 提取出來並去除重複，並設置 modelList
      this.modelList = Array.from(new Set(this.modelFields.map(field => field.model)))
        .map(model => ({ label: model, value: model }));
    }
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


  submitForm(): void {
    // 提交表单逻辑
    /*console.log('Form submitted with:', {
      model: this.model,
      sourceName: this.sourceName,
      targetName: this.targetName,
      rule: this.rule,
      splitBy: this.splitBy,
      numberOfSplit: this.numberOfSplit,
      sourceFormat: this.sourceFormat,
      targetFormat: this.targetFormat,
      stringLength: this.stringLength.toString()
    });*/
  }


  async initDataRuleList() {
    let res: any = await this.api.getRuleList$Json();
    if (res && res.code === 200) {
      for (let i = 0; i < res.body.length; i++) {
        this.rulelist.push({ label: res.body[i].rule_name + "." + res.body[i].description, value: res.body[i].rule_name });
      }
    }
  }

  bindDataChange(data: any) {
    this.rule = data;
    this.ruleChange(data);
  }

  bindModelChange(data: any) {
    this.model = data;
    //篩選出 modelFields 中符合 model 的項目，將 sourceName 提取出來並去除重複，並設置 sourceNameList
    this.sourceNameList = Array.from(new Set(this.modelFields.filter(field => field.model === this.model)
      .map(field => field.sourceName)))
      .map(sourceName => ({ label: sourceName, value: sourceName }));
  }

  // 右上角 X 关闭
  handleCancel(): void {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  newCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  // 新增-确定
  handleNewOk() {
     if (this.model == '' || this.sourceName == '' || this.targetName == '' || this.rule == '') {
      this.message.create('error', 'Please input all the fields');
    } else if ((this.rule == 'Assign' || this.rule=='Date' || this.rule=='Preppend'
      || this.rule == 'Append' || this.rule == 'Multiplication') && this.targetFormat == '') {
      this.message.create('error', 'Please input target format');
    }
    else if (this.rule == 'Replace' && (this.sourceFormat == '' || this.targetFormat == '')) {
      this.message.create('error', 'Please input source format and target format');
    }
    else if (this.rule == 'Split' && (this.splitBy == '' || this.numberOfSplit == '')) {
      this.message.create('error', 'Please input split by and number of split');
    }
    else if ((this.rule=='Left' || this.rule=='Right' || this.rule=='Round') && this.stringLength == '') {
      this.message.create('error', 'Please input string length');
    } else {
      this.addData.emit({
        model: this.model, sourceName: this.sourceName, targetName: this.targetName,
        rule: this.rule, splitBy: this.splitBy, numberOfSplit: this.numberOfSplit,
        sourceFormat: this.sourceFormat, targetFormat: this.targetFormat, stringLength: this.stringLength.toString()
      });
    }
  }
  editCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  handleEditOk() {
    if (this.model == '' || this.sourceName == '' || this.targetName == '' || this.rule == '') {
      this.message.create('error', 'Please input all the fields');
    } else if ((this.rule == 'Assign' || this.rule=='Date' || this.rule=='Preppend'
      || this.rule == 'Append' || this.rule == 'Multiplication') && this.targetFormat == '') {
      this.message.create('error', 'Please input target format');
    }
    else if (this.rule == 'Replace' && (this.sourceFormat == '' || this.targetFormat == '')) {
      this.message.create('error', 'Please input source format and target format');
    }
    else if (this.rule == 'Split' && (this.splitBy == '' || this.numberOfSplit == '')) {
      this.message.create('error', 'Please input split by and number of split');
    }
    else if ((this.rule=='Left' || this.rule=='Right' || this.rule=='Round') && this.stringLength == '') {
      this.message.create('error', 'Please input string length');
    } else {
      this.addData.emit({
        model: this.model, sourceName: this.sourceName, targetName: this.targetName,
        rule: this.rule, splitBy: this.splitBy, numberOfSplit: this.numberOfSplit,
        sourceFormat: this.sourceFormat, targetFormat: this.targetFormat, stringLength: this.stringLength.toString()
      });
    }
  }

  ruleChange(event: any) {
    if (event == 'Split') {
      this.componentVisible.splitBy = true;
      this.componentVisible.numberOfSplit = true;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = false;
      this.componentVisible.stringLength = false;
    }
    else if (event == 'Assign' || event=='Date' || event=='Preppend'
      || event == 'Append'  || event == 'Multiplication') {
      this.componentVisible.splitBy = false;  
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = true;
      this.componentVisible.stringLength = false;
    }
    else if (event == 'Left' || event == 'Right' || event == 'Round') {
      this.componentVisible.splitBy = false;
      this.componentVisible.numberOfSplit = false;
      this.componentVisible.sourceFormat = false;
      this.componentVisible.targetFormat = false;
      this.componentVisible.stringLength = true;
    }
    else if( event == 'Replace'){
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
   async initComponents(){
      this.model = '';
      this.sourceName = '';
      this.targetName = '';
      this.rule = '';
      this.splitBy = '';
      this.numberOfSplit = '';
      this.sourceFormat = '';
      this.targetFormat = '';
      this.stringLength = '';
    }


}
