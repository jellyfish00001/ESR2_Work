import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { concatMap, Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';
import { MatomoService } from 'src/app/shared/service/matomoservice/matomo.service';
import { MessageService } from 'src/app/shared/service/message.service';
@Component({ standalone: false, 

  selector: 'app-page-permissions',
  templateUrl: './page-permissions.component.html',
  styleUrls: ['./page-permissions.component.less']
})
export class PagePermissionsComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};

  // input值
  content = {
    permission: '', // 權限類型
    pageid: '', // 條碼編號
    pleaseEnter: {
      permission: '',
      pageid: ''
    }, // 請輸入
    required: '', // 必填未填
    addAgent: '',
    search: '',
    deleteFailureMessage: '',
    addFailureMessage: '',
  }
  data: any = {
    permission: '',
    pageid: '',
  }

  permissionTypeArray: Array<any> = []  // 权限类别
  pageIdArray: Array<any> = []  // 页面ID
  pageIdAllArray: Array<any> = []  // All页面ID

  selectedIds: string = ''; // 選中当前行的Id
  selectedData: any = []; // 選中的數據
  isLoading: boolean = true;
  listOfDataToTable: any = []; // table过度數據处理用的变量名
  listOfData: Array<any> = [];

  headerArray: Array<any> = [
    { title: '頁面ID' },
    { title: '權限類型' },
    { title: '持有功能', operate: 'checkbox' }, //operate: 'checkbox'
  ];
  headerWidth: Array<string> = [
    '180px',
  ];
  // 表格操作按鈕
  operationalArray: Array<any> = [
    { title: '編輯', icon: 'edit', color: 'blue', visible: true },
    { title: '刪除', icon: 'delete', color: 'red', visible: true },
  ];
  isVisiblePageModal: boolean = false; // 新增页面权限模态框
  modalTitle: string = '新增'; // 模态框标题
  parentData: any = {// 新增---- 父组件传递给子组件的数据
    pageid: "",
    permissionstype: '',
    view: 0,
    add: 0,
    edit: 0,
    delete: 0,
    download: 0,
    holdfunction: [
      { label: '查詢', value: '查询', checked: false, values: 0 },
      { label: '新增', value: '新增', checked: false, values: 0 },
      { label: '編輯', value: '编辑', checked: false, values: 0 },
      { label: '刪除', value: '删除', checked: false, values: 0 },
      { label: '下載', value: '下载', checked: false, values: 0 }
    ]
  };

  editPageModal: boolean = false; // 编辑页面权限模态框
  editmodalTitle: string = '編輯'; // 模态框标题
  parentEditData: any = {}; // 修改时---父组件传递给子组件的数据
  menuInfo: any;
  constructor(private api: ApiService, private message: NzMessageService, 
    private modal: NzModalService, private translate: TranslateService,
    private messageService: MessageService, private matomoService: MatomoService) {
    // 初始化
    this.languageTranslate();
    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
    this.matomoService.trackPageView('/page-permissions', '頁面權限維護');
  }
  // 多語言翻譯
  languageTranslate() {
    this.translate.get('authority.AU03').subscribe((res: any) => {
      this.trans = res;
      this.translateInit();
    });
  }
  translateInit() {
    this.content.permission = this.trans['title'];
    this.content.pageid = this.trans['pageid'];
    this.content.pleaseEnter.permission = this.trans['pleaseSelect'];
    this.content.addFailureMessage = this.trans['addFailureMessage'];
    this.content.pleaseEnter.pageid = this.trans['pleaseSelectId'];
    this.content.required = this.trans['required'];
    this.content.addAgent = this.trans['add'];
    this.content.search = this.trans['search'];
    this.content.deleteFailureMessage = this.trans['failureDelete'];
    this.modalTitle = this.trans['add'];
    this.editmodalTitle = this.trans['edit'];
    this.headerArray[0].title = this.trans['pageid'];
    this.headerArray[1].title = this.trans['permissiontype'];
    this.headerArray[2].title = this.trans['holdfunction'];
    this.parentData.holdfunction[0].label = this.trans['view'];
    this.parentData.holdfunction[1].label = this.trans['add'];
    this.parentData.holdfunction[2].label = this.trans['edit'];
    this.parentData.holdfunction[3].label = this.trans['delete'];
    this.parentData.holdfunction[4].label = this.trans['download'];
    this.listOfData.forEach((item: any) => {
      item.holdfunction[0].label = this.trans['view'];
      item.holdfunction[1].label = this.trans['add'];
      item.holdfunction[2].label = this.trans['edit'];
      item.holdfunction[3].label = this.trans['delete'];
      item.holdfunction[4].label = this.trans['download'];
    });
    this.listOfDataToTable.forEach((item: any) => {
      item.holdfunction[0].label = this.trans['view'];
      item.holdfunction[1].label = this.trans['add'];
      item.holdfunction[2].label = this.trans['edit'];
      item.holdfunction[3].label = this.trans['delete'];
      item.holdfunction[4].label = this.trans['download'];
    });
  }
  public menuInfos() {
    this.operationalArray = [];
    // this.btnGroup.content = [];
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
    const { add, ...rest } = this.menuInfo; // 分离 add 属性
    this.menuInfo = { add, ...rest }; // 重新组合对象
    Object.keys(this.menuInfo).forEach(key => {
      if (this.menuInfo[key]) {
        switch (key) {
          case 'add':
            break;
          case 'view':
            break;
          case 'download':
            break;
          case 'delete':
            this.operationalArray.push({ title: '刪除', icon: 'delete', color: 'red', visible: true });
            break;
          case 'edit':
            this.operationalArray.push({ title: '編輯', icon: 'edit', color: 'blue', visible: true });
            break;
          default:
            break;
        }
      }
    });
  }


  async ngOnInit() {
    this.menuInfos();
    await Promise.all([
      console.log('getPermissionType'),
      this.getPermissionType(),
      console.log('initData'),
      this.initData(),
      console.log('getPageId'),
      this.getPageId()
    ]);
  }

  ngOnDestroy() {
    localStorage.removeItem('menuInfo'); // 可选
  }
  // 接收modal新增状态
  isVisibleModalValue(visible: boolean) {
    this.isVisiblePageModal = visible;
  }
  // 接收modal编辑状态
  editModalValue(visible: boolean) {
    this.editPageModal = visible;
  }
  // 接收modal传过来的-新增-数据
  async sendPageData(data: any) {
    let params = {
      page_id: data.pageid,
      permissions_type: data.permissionstype,
      page_path: data.pagepath,
      icon: data.icon,
      seq: data.seq,
      view: data.view,
      add: data.add,
      edit: data.edit,
      delete: data.delete,
      download: data.download,
      create_user: localStorage.getItem('userEmpno')
    }
    await this.addOne(params);
  }

  // 接收modal传过来的 -编辑-数据
  async sendPageEditData(data: any) {
    let params = {
      id: this.selectedIds,
      pageid: data.pageid,
      permissionstype: data.permissionstype,
      pagepath: data.pagepath,
      icon: data.icon,
      seq: data.seq,
      view: data.view,
      add: data.add,
      edit: data.edit,
      delete: data.delete,
      download: data.download,
      create_user: localStorage.getItem('userEmpno')
    }
    await this.updateOne(params);
  }

  // 接收table传过来的操作按钮数据以及按钮类别
  async optionalTagData(event: any) {
    // 保存选中行的id
    this.selectedIds = event.data.id;
    //  保存选中行的数据，用于编辑传给modal
    this.selectedData = this.listOfDataToTable.filter(
      (item: any) => item.id === event.data.id
    ).map((item: any) => {
      return {
        ...item,
        view: item.holdfunction.find((item: any) => item.value === '查询').values,
        add: item.holdfunction.find((item: any) => item.value === '新增').values,
        edit: item.holdfunction.find((item: any) => item.value === '编辑').values,
        delete: item.holdfunction.find((item: any) => item.value === '删除').values,
        download: item.holdfunction.find((item: any) => item.value === '下载').values,
      };
    });
    switch (String(event.optionalTag).trim()) {
      case 'edit':
        this.editPageModal = true;
        this.editmodalTitle = this.trans['edit'];
        this.parentEditData = this.selectedData[0];
        break;
      case 'delete':
        await this.deleteOne(this.selectedIds);
        break;
      default:
        break;
    }
  }

  // 新增按钮
  addAgent() {
    this.isVisiblePageModal = true;
    this.modalTitle = this.trans['add'];
    // this.parentData = this.parentData;
    this.parentData = { ...this.parentData};
  }
  /**
   * 新增單條
   */
  async addOne(data: any) {
    await this.api.addPage$Json(data)
      .then(async (data: any) => {
        if (data && data.code == 200) {
          //新增成功提醒
          await this.initData();
          this.message.create('success', this.trans['addSuccess']);
        } else {
          //新增失敗
          if (data.code == 999) {
            this.message.create('error', `${this.trans['addFailure']}-${data.message} `);
          }else{
            this.messageService.handleResponseCode(data.code);
          }
          // this.message.create('error', `${this.trans['addFailure']}-${this.content.addFailureMessage} `);
        }
      });
  }

  // 更新
  async updateOne(data: any) {
    this.isLoading = true;
    await this.api.updatePage$Json(data).then(async (res: any) => {
      if (res && res.code == 200) {
        this.isLoading = false;
        await this.queryData({ pageid: data.pageid, permission: data.permissionstype });
        this.message.create('success', this.trans['editSuccess']);
      } else {
        this.isLoading = false;
        if (res.code == 999) {
          this.message.create('error', `${this.trans['editFailure']}-${res.message} `);
        }else{
          this.messageService.handleResponseCode(res.code);
        }
        // this.message.create('error', `${this.trans['editFailure']}-${res.message} `);
        await this.initData();
      }
    })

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
        await this.api.deletePage$Json(id)
          .then(async (data: any) => {
            if (data && data.code == 200) {
              //刪除成功提醒
              this.message
                .loading(this.trans['deleting'], { nzDuration: 1000 })
                .onClose!.pipe(
                  concatMap(() => this.message.success(this.trans['successDelete'], { nzDuration: 800 }).onClose!),
                )
                .subscribe(async () => {
                  await this.initData();
                });
            } else {
              //刪除失敗
              this.message.create('error', this.content.deleteFailureMessage);
            }
          });
      },
    });
  }
  /**
   * 查询
   */
  async queryData(data: any) {
    this.isLoading = true;
    console.log('查询page参数', data);
    await this.api.initOrgetPage$Json(data).then((data: any) => {
      if (data && data.code == 200) {
        //查询成功提醒
        this.isLoading = false;
        if (data.body.length == 0) {
          this.message.create('warning', this.trans['queryDatanull']);
        } else {
          this.getTableBindingData(data.body);
        }
      } else {
        this.isLoading = false;
        this.message.create('error', this.trans['queryError']);
      }
    });

  }

  /**
   * 初始化数据文
   */
  async initData(data?: any) {
    this.isLoading = true;
    try {
      this.listOfData = [];
      this.listOfDataToTable = [];
      console.log('initOrgetPage data', data);
      const res = await this.api.initOrgetPage$Json(data);
      if (res && res.code == 200) {
        this.isLoading = false;
        const innitData = res.body;
        this.getTableBindingData(res.body);
      } else {
        this.message.create('error', this.trans['noValidResponse']);
      }
    } catch (error) {
      this.message.create('error',this.trans['serviceError'] );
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
        pageid: item.page_id,
        permissionstype: item.permissions_type,
        holdfunction: [
          { label: this.trans['view'], value: '查询', checked: item.view === 1, values: item.view },
          { label: this.trans['add'], value: '新增', checked: item.add === 1, values: item.add },
          { label: this.trans['edit'], value: '编辑', checked: item.edit === 1, values: item.edit },
          { label: this.trans['delete'], value: '删除', checked: item.delete === 1, values: item.delete },
          { label: this.trans['download'], value: '下载', checked: item.download === 1, values: item.download }
        ]
      };
    });
    this.listOfDataToTable = listdata.map((item: any) => {
      return {
        id: item.id,
        pageid: item.pageid,
        pagepath: item.pagepath,
        permissionstype: item.permissionstype,
        holdfunction: [
          { label: this.trans['view'], value: '查询', checked: item.view === 1, values: item.view },
          { label: this.trans['add'], value: '新增', checked: item.add === 1, values: item.add },
          { label: this.trans['edit'], value: '编辑', checked: item.edit === 1, values: item.edit },
          { label: this.trans['delete'], value: '删除', checked: item.delete === 1, values: item.delete },
          { label: this.trans['download'], value: '下载', checked: item.download === 1, values: item.download }
        ]
      };
    });

  }
  // 处理查询数据
  selectTableBindingData(listdata: any[]) {
    this.listOfData = listdata.map((item: any) => {
      return {
        id: item.id,
        pageid: item.pageid,
        permissionstype: item.permissionstype,
        holdfunction: item.holdfunction
      };
    });
  }


  // 获取模态中权限类别数据
  async getPermissionType() {
    const { body } = await this.api.getAuthority$Json();
    this.permissionTypeArray = body.map((item: any) => {
      return {
        label: item.permissionstype,
        value: item.permissionsvalue
      };
    });
    // this.permissionTypeArray.unshift({
    //   label: `All`,
    //   value: `*`
    // })
  }

  // 獲取已維護頁面ID
  async getPageId() {
    const { body } = await this.api.initOrgetPageId$Json();
    this.pageIdArray = body.map((item: any) => {
      return {
        label: item.page_id,
        value: item.page_id
      };
    });
  }

}
