import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { concatMap, Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

@Component({ standalone: false, 

  selector: 'app-authority-type-maintain',
  templateUrl: './authority-type-maintain.component.html',
  styleUrl: './authority-type-maintain.component.less'
})
export class AuthorityTypeMaintainComponent implements OnInit {

  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};
  // menuInfo =history.state.info;
  menuInfo: any;
  //  全局提醒
  tablecontent = {
    confirm: '', //確定
    cancel: '', // 取消
    delete: '', //刪除
    addSuccess: '', //新增成功"
    addFailure: '', //新增失敗"
    querySuccess: '', //查詢成功
    queryFailure: '', //查詢失敗
    queryError: '', //查詢錯誤
    queryDatanull: '', //查詢數據為空
    isDelete: '', //確定要刪除該行數據麼？
    deleting: '', //正在刪除中
    successDelete: '', //刪除成功,
    failureDelete: '', //刪除失敗,
    dataNotExist: '', //數據不存在
    loading: '', //正在刪除中
  }

  // 文本
  content = {
    deleteFailureMessage: '刪除失敗',
    addFailureMessage: '創建的資料已存在'
  }
  contentGroup = [
    {
      tag: 'input',
      title: '權限類型',
      identify: 'permissionstype',
      value: '',
      placeholder: 'Please enter permissionstype',
    }
  ]
  btnGroup = {
    isShow: true,
    content: [
      {
        title: '新增',
        type: 'add',
      },
      {
        title: '查詢',
        type: 'query',
      }
    ]
  }
  selectedIds: string = ''; // 選中当前行的Id
  selectedData: any = []; // 選中的數據
  isLoading: boolean = true;
  listOfDataToTable: any = []; // table綁定的數據
  listOfData: Array<any> = [];
  headerArray: Array<any> = [
    { title: '權限類型' },
  ];
  headerWidth: Array<string> = [
    '180px',
  ];
  // 表格操作按鈕
  operationalArray: Array<any> = [
    { title: '刪除', icon: 'delete', color: 'red', visible: true },
  ];
  // 新modal
  isVisibleMain: boolean = false;
  newModalTitle: string = '新增'; // 模态框标题
  newMainModalData: Array<any> = [
    {
      tag: 'input',
      required: true,
      title: '權限類型',
      value: '',
      disabled: false,
      identify: 'permissionstype',
      placeholder: '請輸入',
      alertMsg: '必填未填',
    }
  ]

  parentData = '';  //未使用变量
  // routerSubscription: Subscription | undefined;
  constructor(
    private api: ApiService,
    private message: NzMessageService,
    private modal: NzModalService,
    private translate: TranslateService,
    private messageService: NzMessageService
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
    this.translate.get('authority.AU01').subscribe((res) => {
      this.trans = res;
      this.translateInit();
    });
  }
  translateInit() {
    this.content.addFailureMessage = this.trans['addFailureMessage'];
    // 搜尋
    this.contentGroup[0].title = this.trans['title'];
    this.contentGroup[0].placeholder = this.trans['pleaseEnter'];
    // 按鈕
    this.btnGroup.content[0].title = this.trans['add'];
    this.btnGroup.content[1].title = this.trans['search'];
    // 新增modal
    this.newModalTitle = this.trans['add'];
    this.newMainModalData[0].title = this.trans['title'];
    this.newMainModalData[0].placeholder = this.trans['pleaseEnter'];
    this.newMainModalData[0].alertMsg = this.trans['required'];

    // 表格
    this.headerArray[0].title = this.trans['permissionstype'];
    // 表格操作按鈕
    this.operationalArray[0].title = this.trans['delete'];
    // 全局提醒
    this.tablecontent.addSuccess = this.trans['addSuccess'];
    this.tablecontent.addFailure = this.trans['addFailure'];
    this.tablecontent.delete = this.trans['delete'];
    this.tablecontent.isDelete = this.trans['isDelete'];
    this.tablecontent.confirm = this.trans['confirm'];
    this.tablecontent.cancel = this.trans['cancel'];
    this.tablecontent.successDelete = this.trans['successDelete'];
    this.tablecontent.failureDelete = this.trans['failureDelete'];

    this.tablecontent.querySuccess = this.trans['querySuccess'];
    this.tablecontent.queryFailure = this.trans['queryFailure'];
    this.tablecontent.queryError = this.trans['queryError'];
    this.tablecontent.queryDatanull = this.trans['queryDatanull'];
  }

  public menuInfos() {
    this.operationalArray = [];
    this.btnGroup.content = [];
    let menuInfo = history.state.info; // 在 ngOnInit 中获取
    localStorage.setItem('menuInfo', JSON.stringify(menuInfo));
    const storedMenuInfo = localStorage.getItem('menuInfo');
    if (history.state.info) {
      this.menuInfo = history.state.info; // 从 state 中获取数据
    } else if (storedMenuInfo) {
      this.menuInfo = JSON.parse(storedMenuInfo); // 从 localStorage 获取数据
    } else {
      this.menuInfo = { view: true };      // 设置默认值
    }
    const sortedKeys = Object.keys(this.menuInfo).sort((a, b) => a.localeCompare(b));
    this.menuInfo = sortedKeys.reduce((acc: any, key) => {
      acc[key] = this.menuInfo[key];
      return acc;
    }, {});
    Object.keys(this.menuInfo).forEach(key => {
      if (this.menuInfo[key]) {
        switch (key) {
          case 'add':
            this.btnGroup.content.push({ title: this.trans['add'], type: 'add' });
            break;
          case 'view':
            this.btnGroup.content.push({ title: this.trans['search'], type: 'query' });
            break;
          case 'delete':
            this.operationalArray.push({ title: '刪除', icon: 'delete', color: 'red', visible: true });
            break;
          default:
            break;
        }
      }
    });
  }

  async ngOnInit() {
    this.menuInfos();
    await this.initData();
  }
  ngOnDestroy() {
    localStorage.removeItem('menuInfo'); // 可选
  }
  // 點擊新增時從common-select組件中獲取modal的值
  newOpenModal(): void {
    this.isVisibleMain = true;
  }
  // 监听modal状态变化
  isVisibleModalValue(event: boolean) {
    this.isVisibleMain = event;
  }
  // 接收modal新增数据
  async sendMainData(event: any) {
    const params = {
      permissions_type: event.permissionstype,
      create_user: localStorage.getItem('userEmpno') || ''
    }
    console.log('接收的新增数据', params);
    await this.addOne(params);
  }
  // 新增服务
  async addOne(data: any) {
    console.log('新增数据', data);
    await this.api.addAuthority$Json(data)
      .then(async (data: any) => {
        if (data && data.code == 200) {
          //新增成功提醒
          this.message.create('success', `${this.trans['addSuccess']}`);
          await this.initData();
        } else {
          //新增失敗
          if (data.code == 999) {
            this.message.create('error', `${this.trans['addFailure']}-${data.message} `);
          } else {
           // this.messageService.handleResponseCode(data.code);
          }
        }
      });
  }

  // common-select组件点击查询传递过来的数据
  async query(data?: any) {
    // console.log('queryData', data);
    this.queryData(data[0].value);
  }
  // 查询服务
  async queryData(params?: any) {
    this.isLoading = true;
    try {
      const data = await this.api.getAuthority$Json(params)
      //console.log('查询返回数据', data);
      if (data && data.code == 200) {
        //新增成功提醒
        if (data.body.length == 0) {
          this.message.create('warning', this.trans['queryDatanull']);
        }
        else {
          this.message.create('success', this.trans['querySuccess']);
          this.getTableBindingData(data.body)
        }
      } else {
        //新增失敗
        this.message.create('error', this.trans['queryError']);
      }
    } catch (error) {
      console.log(error);
    }
    finally {
      this.isLoading = false;
    }
  }

  async optionalTagData(event: any) {
    // console.log('点击删除接受的emit', event);
    // 保存选中行的数据
    this.selectedIds = event.data.id;
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.listOfData.filter(
      (item: any) => item.id === event.data.id
    );

    switch (String(event.optionalTag).trim()) {
      case 'edit':
        await this.updateOne(this.selectedIds);
        break;
      case 'delete':
        await this.deleteOne(this.selectedIds);
        break;
      default:
        break;
    }
  }
  /**
   * 刪除單條
   */
  async deleteOne(id: string) {
    //是否刪除彈框
    this.modal.confirm({
      nzTitle: `<i>${this.trans['delete']}</i>`,
      nzContent: `<b>${this.trans['isDelete']}</b>`,
      nzOkText: `${this.trans['confirm']}`,
      nzCancelText: `${this.trans['cancel']}`,
      nzOnOk: async () => {
        await this.api.deleteAuthority$Json(id)
          .then(async (data: any) => {
            if (data && data.code == 200) {
              //刪除成功提醒
              this.message
                .loading(`${this.trans['deleting']}`, { nzDuration: 1000 })
                .onClose!.pipe(
                  concatMap(() => this.message.success(this.trans['successDelete'], { nzDuration: 800 }).onClose!),
                )
                .subscribe(async () => {
                  await this.initData();
                });
            } else {
              //刪除失敗
              this.message.create('error', this.trans['failureDelete']);
            }
          });
      },
    });
  }
  // 更新--不存在更新按钮
  updateOne(id: string) {
    this.modal.confirm({
      nzTitle: '提示',
      nzContent: '是否编辑',
      nzOnOk: () => {
        this.parentData = id;
        this.isVisibleMain = true;
      }
    });
  }
  /**
   * 初始化数据文
   */
  async initData() {
    this.isLoading = true;
    try {
      this.listOfData = [];
      this.listOfDataToTable = [];
      // const innitData = (await this.api.getAuthority$Json()).body;
      const data = await this.api.getAuthority$Json();
      if (data && data.code == 200) {
        if (data.body.length == 0) {
          this.message.create('warning', this.trans['noResult']);
        } else {
          this.listOfDataToTable = data.body;
          this.getTableBindingData(this.listOfDataToTable);
        }
        //新增成功提醒
      } else {
        this.message.create('error', JSON.stringify(data));
      }
    } catch (error) {
      this.message.create('error', this.trans['serviceError']);
    }
    finally {
      this.isLoading = false;
    }
  }
  /**
   * api返回的数据转换为table需要格式
   */
  getTableBindingData(listdata: any[]) {
    this.listOfData = listdata.map((item: any) => {
      return {
        id: item.id,
        permissionstype: item.permissions_type,
      };
    });
  }
}

