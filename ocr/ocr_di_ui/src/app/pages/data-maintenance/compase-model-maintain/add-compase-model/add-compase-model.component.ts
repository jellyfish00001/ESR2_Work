import { ChangeDetectorRef, Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-add-compase-model',
  templateUrl: './add-compase-model.component.html',
  styleUrl: './add-compase-model.component.less'
})
export class AddCompaseModelComponent implements OnInit {

  region= ''; 
  client_id='';
  com_model_id='';
  ocr_endpoint='';
  ocr_key='';
  clientid='';
  inv_type='';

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
 * 视窗宽度
 */
  @Input('nzWidth') nzWidth: string = '500px';
  /**
   * 视窗头部标题
   */
  @Input('modalTitle') modalTitle!: string;
  @Input('subDataArray') subDataArray: Array<any> = [];

  @Output() addData = new EventEmitter<any>();
  /**
* 维护表單
*/
  @Input() inputData: string = '';
  // 过渡Data变量
  inputDataCopy: any = '';
  // @Input('showPagination') showPagination: boolean = true;
  // 新增/编辑按钮组显示
  @Input() isVisibleOperateButton: boolean = true;
  alerSelectStatus = false;
  alertPageidStatus = false;
  permissionTypeArray = [
    {
      label: 'View',
      value: 'View'
    }
  ]

  // 过度数据
  subDataCopy: Array<any> = [];

  // 收集點擊確新增、定后,循環的數據,儅dataArray的長度等於subDataArray的長度即認爲數據全部填上
  dataArray: Array<any> = [];

  base64String: any
  constructor(private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService,
    private cdr: ChangeDetectorRef // 注入 ChangeDetectorRef
  ) {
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




  ngOnInit() {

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
    if(this.region == '' || this.com_model_id == '' || this.ocr_endpoint == '' || this.ocr_key == '' || this.clientid == '' || this.inv_type == ''){
      this.message.create('error', 'Please input all the fields');
    }else{
      this.addData.emit({ region: this.region, inv_type: this.inv_type, com_model_id: this.com_model_id,
        ocr_endpoint: this.ocr_endpoint, ocr_key: this.ocr_key, client_id: this.clientid });
    }
  }
  editCancel() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  handleEditOk() {
    if(this.region == '' || this.com_model_id == '' || this.ocr_endpoint == '' || this.ocr_key == '' || this.clientid == '' || this.inv_type == ''){
      this.message.create('error', 'Please input all the fields');
    }else{
      this.addData.emit({ region: this.region, inv_type: this.inv_type, com_model_id: this.com_model_id,
        ocr_endpoint: this.ocr_endpoint, ocr_key: this.ocr_key, client_id: this.clientid });
    }
  }

}
