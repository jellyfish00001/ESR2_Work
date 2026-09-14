import { Component, EventEmitter, Input, OnInit, Output, SimpleChanges } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from '../../service/api.service';

@Component({ standalone: false, 

  selector: 'app-page-modal',
  templateUrl: './page-modal.component.html',
  styleUrl: './page-modal.component.less'
})
export class PageModalComponent implements OnInit {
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
  @Output() sendModalIsVisible: EventEmitter<any> = new EventEmitter<any>();
  /**
   * 確認事件,返回表数据
   */
  @Output() sendPageData = new EventEmitter<any>();
  /**
   * 视窗宽度
   */
  @Input('nzWidth') nzWidth: string = '600px';
  /**
   * 视窗头部标题
   */
  @Input('modalTitle') modalTitle!: string;

  /**
   * 维护表單
   */
  @Input() inputData: any = {
    pageid: "",
    permissionstype: '',
    pagepath: '',
    icon: '',
    seq: 0,
    view: 0,
    add: 0,
    edit: 0,
    delete: 0,
    download: 0,
    holdfunction: [
      { label: '查询', value: '查询', checked: false, values: 0 },
      { label: '新增', value: '新增', checked: false, values: 0 },
      { label: '编辑', value: '编辑', checked: false, values: 0 },
      { label: '删除', value: '删除', checked: false, values: 0 },
      { label: '下载', value: '下载', checked: false, values: 0 }
    ]
  };
  // 过渡Data变量
  inputDataCopy: any = {
    pageid: "",
    permissionstype: '',
    pagepath: '',
    icon: '',
    seq: 0,
    view: 0,
    add: 0,
    edit: 0,
    delete: 0,
    download: 0,
    holdfunction: [
      { label: '查询', value: '查询', checked: false, values: 0 },
      { label: '新增', value: '新增', checked: false, values: 0 },
      { label: '编辑', value: '编辑', checked: false, values: 0 },
      { label: '删除', value: '删除', checked: false, values: 0 },
      { label: '下载', value: '下载', checked: false, values: 0 }
    ]
  }

  // 新增/编辑按钮组显示
  @Input() isVisibleOperateButton: boolean = true;

  // 权限类别
  permissionTypeArray: Array<any> = [];
  // 所有頁面ID
  pageIdAllArray: Array<any> = [];

  // 控制input&select提示信息显示
  alerSelectStatus = false;
  alertPageidStatus = false;

  constructor(private api: ApiService, private translate: TranslateService) {
     // 初始化語言
     this.languageTranslate();
     // 多語言按鈕被切換時觸發
     this.translate.onLangChange
       .pipe(takeUntil(this.destroy$))
       .subscribe((curLang) => {
         this.languageTranslate();
       });
   }
   languageTranslate() {
    this.translate.get('authority.AU03').subscribe((res) => {
      this.trans = res;
      // console.log('多語言切換結果\n', res);
      // this.translateInit();
    });
  }

  async ngOnInit() {
    await Promise.all([
      this.getPermissionType(),
      this.getAllPageId()
    ]);
    this.inputDataCopy = JSON.parse(JSON.stringify(this.inputData));
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes['inputData']) {
      this.inputDataCopy = JSON.parse(JSON.stringify(changes['inputData'].currentValue));
    }
  }

  // 获取模态中权限类别数据
  async getPermissionType() {
    const { body } = await this.api.getAuthority$Json();
    //console.log('获取权限类别数据', body);
    this.permissionTypeArray = body.map((item: any) => {
      return {
        label: item.permissions_type,
        value: item.permissions_value
      };
    });
    // this.permissionTypeArray.unshift({
    //   label: `All`,
    //   value: `*`
    // })
  }

  // 所有頁面ID
  async getAllPageId() {
    const { body } = await this.api.initOrgetAllPageId$Json();
    this.pageIdAllArray = body.map((item: any) => {
      return {
        label: item.page_id,
        value: item.page_path,
        seq: item.page_order,
        icon: item.page_icon
      };
    });
  }
  // 新增
  addHandleOk(): void {
    this.checkFillStatus();
  }
  addCancel(): void {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
    this.alertPageidStatus = false;
    this.alerSelectStatus = false;
    this.inputDataCopy = {
      pageid: "",
      permissionstype: '',
      pagepath: '',
      icon: '',
      seq: 0,
      view: 0,
      add: 0,
      edit: 0,
      delete: 0,
      download: 0,
      holdfunction: [
        { label: '查询', value: '查询', checked: false, values: 0 },
        { label: '新增', value: '新增', checked: false, values: 0 },
        { label: '编辑', value: '编辑', checked: false, values: 0 },
        { label: '删除', value: '删除', checked: false, values: 0 },
        { label: '下载', value: '下载', checked: false, values: 0 }
      ]
    };
  }
  // 编辑
  editHandleOk() {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
    this.sendPageData.emit(this.inputDataCopy);
  }
  editCancel(): void {
    this.isVisibleModal = false;
    this.sendModalIsVisible.emit(this.isVisibleModal);
  }

  handleInput(event: any) {
    // console.log(event, 'event');
    const selectedOption = this.pageIdAllArray.find(option => option.value === event);
    if (selectedOption) {
      this.inputDataCopy.pageid = selectedOption.label;
      this.inputDataCopy.seq = selectedOption.seq;
      this.inputDataCopy.icon = selectedOption.icon;
    }
    this.alertPageidStatus = false;
  }
  handleSelectChange(event: any) {
    this.alerSelectStatus = false;
    this.alertPageidStatus = false;
  }

  // 复选框-改变事件
  checkChange(event: any) {
    const labelValueMap: any = {
      '查询': 'view',
      '新增': 'add',
      '编辑': 'edit',
      '删除': 'delete',
      '下载': 'download'
    };
    event.forEach((item: { value: number; checked: any; label: any; }, index: any) => {
      if (item.checked) {
        this.inputDataCopy.holdfunction.forEach((element: { label: any; value: any; values: number; }) => {
          if (element.value === item.value) {
            element.values = 1;
          }
        });
        // this.inputDataCopy.holdfunction[index].values = 1;
        if (labelValueMap.hasOwnProperty(item.value)) {
          this.inputDataCopy[labelValueMap[item.value]] = 1;
        }
      } else {
        this.inputDataCopy.holdfunction.forEach((ele: { label: any; value: any; values: number; }) => {
          if (ele.value === item.value) {
            ele.values = 0;
          }
        });
        if (labelValueMap.hasOwnProperty(item.value)) {
          this.inputDataCopy[labelValueMap[item.value]] = 0;
        }
        // this.inputDataCopy.holdfunction[index].values = 0;
      }
    });
  }


  checkFillStatus() {
    if ((this.inputDataCopy.permissionstype === '' || this.inputDataCopy.permissionstype === undefined || this.inputDataCopy.permissionstype === null) &&
      (this.inputDataCopy.pageid === '' || this.inputDataCopy.pageid === undefined || this.inputDataCopy.pageid === null)) {
      // 属性的值为空
      this.alerSelectStatus = true;
      this.alertPageidStatus = true;
    } else if (this.inputDataCopy.permissionstype === '' || this.inputDataCopy.permissionstype === undefined || this.inputDataCopy.permissionstype === null) {
      this.alerSelectStatus = true;
      this.alertPageidStatus = false;
    } else if (this.inputDataCopy.pageid === '' || this.inputDataCopy.pageid === undefined || this.inputDataCopy.pageid === null) {
      this.alertPageidStatus = true;
      this.alerSelectStatus = false;
    } else {
      this.isVisibleModal = false;
      this.sendModalIsVisible.emit(this.isVisibleModal);
      this.sendPageData.emit(this.inputDataCopy);
      this.alertPageidStatus = false;
      this.alerSelectStatus = false;
      this.inputDataCopy = {
        pageid: "",
        permissionstype: '',
        pagepath: '',
        icon: '',
        seq: 0,
        view: 0,
        add: 0,
        edit: 0,
        delete: 0,
        download: 0,
        holdfunction: [
          { label: '查询', value: '查询', checked: false, values: 0 },
          { label: '新增', value: '新增', checked: false, values: 0 },
          { label: '编辑', value: '编辑', checked: false, values: 0 },
          { label: '删除', value: '删除', checked: false, values: 0 },
          { label: '下载', value: '下载', checked: false, values: 0 }
        ]
      };
    }
  }

}
