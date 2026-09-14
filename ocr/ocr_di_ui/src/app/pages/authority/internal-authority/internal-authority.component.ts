import { Component, OnInit } from '@angular/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalService } from 'ng-zorro-antd/modal';
import { Subject, Subscription, concatMap, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';
import { TranslateService } from '@ngx-translate/core';
import { MessageService } from 'src/app/shared/service/message.service';
import { MatomoService } from 'src/app/shared/service/matomoservice/matomo.service';
@Component({ standalone: false, 

  selector: 'app-internal-authority',
  templateUrl: './internal-authority.component.html',
  styleUrls: ['./internal-authority.component.less']
})
export class InternalAuthorityComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};

  content = {
    deleteFailureMessage: '刪除失敗',
    addFailureMessage: '創建的資料已存在',
  }
  // input值
  // permission: string = '';
  data: any = {
    permission: '',
    userid: '',
  }
  contentGroup = [
    {
      tag: 'selectObj',
      title: '權限類型',
      identify: 'permissionstype',
      value: '',
      placeholder: 'Please enter permissionstype',
      data: []
    },
    {
      tag: 'input',
      title: '工號',
      identify: 'emplid',
      value: '',
      placeholder: 'Please enter emplid',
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
  selectedData: any = []; // 選中行的數據
  isLoading: boolean = true;
  listOfDataToTable: any = []; // table过度數據处理用的变量名
  listOfData: Array<any> = [];
  headerArray: Array<any> = [
    { title: '權限類型' },
    { title: '工號' },
    { title: 'C_姓名' },
    { title: 'E_姓名' },
    { title: '郵件' },
    { title: '部門' }
  ];
  headerWidth: Array<string> = [];
  // 表格操作按鈕
  operationalArray: Array<any> = [
    // { title: '编辑', icon: 'edit', color: 'blue', visible: true },
    { title: '刪除', icon: 'delete', color: 'red', visible: true },
  ];

  // modal
  isVisibleInternal: boolean = false;
  modalTitle = '新增';
  newAuthorityModalData: Array<any> = []

  permissionTypeArray: any = [];
  menuInfo: any;
  constructor(private api: ApiService, private translate: TranslateService, 
    private message: NzMessageService, private modal: NzModalService, 
    private messageService: MessageService, private matomoService: MatomoService) {
    this.languageTranslate();
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
    this.matomoService.trackPageView('/internal-authority', '內部權限維護');
  }
  languageTranslate() {
    this.translate.get('authority.AU02').subscribe((res) => {
      this.trans = res;
      this.translateInit();
    });
  }
  translateInit() {
    // 其他多國語係
    this.content.deleteFailureMessage = this.trans['failureDelete'];
    this.content.addFailureMessage = this.trans['addFailureMessage'];
    this.contentGroup[0].title = this.trans['permissiontype'];
    this.contentGroup[0].placeholder = this.trans['pleaseSelect'];
    this.contentGroup[1].title = this.trans['emplid'];
    this.contentGroup[1].placeholder = this.trans['pleaseEnter'];
    this.btnGroup.content[0].title = this.trans['add'];
    this.btnGroup.content[1].title = this.trans['search'];
    this.operationalArray[0].title = this.trans['delete'];
    this.modalTitle = this.trans['add'];
    this.headerArray[0].title = this.trans['permissiontype'];
    this.headerArray[1].title = this.trans['emplid'];
    this.headerArray[2].title = this.trans['cname'];
    this.headerArray[3].title = this.trans['ename'];
    this.headerArray[4].title = this.trans['mail'];
    this.headerArray[5].title = this.trans['department'];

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
    await this.getPermissionType();
    await this.initData();
  }

  ngOnDestroy() {
    localStorage.removeItem('menuInfo'); // 可选
  }
  // common-select組件中獲取modal的值
  newOpenModal() {
    const permissionTypeArray = this.permissionTypeArray.slice();
    this.isVisibleInternal = true;
    this.newAuthorityModalData = [
      {
        tag: 'inputCard',
        identify: 'emplid',
        required: true,
        disabled: false,
        value: '',
        title: this.trans['emplid'],
        placeholder: this.trans['pleaseEnter'],
        alertMsg: this.trans['required'],
      },
      {
        tag: 'selectObj',
        identify: 'permissionstype',
        required: true,
        disabled: false,
        value: '',
        title: this.trans['permissiontype'],
        placeholder: this.trans['pleaseSelect'],
        alertMsg: this.trans['required'],
        data: permissionTypeArray
      },
      {
        tag: 'input',
        identify: 'namec',
        required: true,
        disabled: true,
        value: '',
        title: this.trans['cname'],
        placeholder: this.trans['pleaseEnter'],
        alertMsg: this.trans['required'],
      },
      {
        tag: 'input',
        required: true,
        title: this.trans['ename'],
        identify: 'namee',
        value: '',
        disabled: true,
        placeholder: this.trans['pleaseEnter'],
        alertMsg: this.trans['required'],
      },
      {
        tag: 'input',
        required: true,
        title: this.trans['mail'],
        identify: 'mailid',
        value: '',
        disabled: true,
        placeholder: this.trans['pleaseEnter'],
        alertMsg: this.trans['required'],
      },
      {
        tag: 'input',
        required: true,
        title: this.trans['department'],
        identify: 'deptid',
        value: '',
        disabled: true,
        placeholder: this.trans['pleaseEnter'],
        alertMsg: this.trans['required'],
      }
    ]
  }

  // 接收modal状态返回的值
  isVisibleModalValue(e: boolean) {
    this.isVisibleInternal = e;
  }


  // 接受新增返回数据
  async sendInternalData(event: any) {
    // console.log('新增返回数据', event);
    const postData = {
      site: '',
      permissions_type: event.permissionstype,
      empl_id: event.emplid,
      name_c: event.namec,
      name_e: event.namee,
      mail_id: event.mailid,
      dept_id: event.deptid,
      create_user: localStorage.getItem('userEmpno'),
    }
    await this.addOne(postData);
  }

  /**
 * 新增單條
 */
  async addOne(data: any) {
    await this.api.addInternal$Json(data)
      .then(async (data: any) => {
        // console.log(data);
        if (data && data.code == 200) {
          //新增成功提醒
          this.message.create('success', this.trans['addSuccess']);
          await this.initData();
        } else {
          //新增失敗
          if (data.code == 999) {
            this.message.create('error', `${this.trans['addFailure']}-${data.message} `);
          } else {
            this.messageService.handleResponseCode(data.code);
          }
          // this.message.create('error', `${this.trans['addFailure']}-${this.content.addFailureMessage} `);
        }
      });
  }


  async queryAgent(data?: any) {
    this.isLoading = true;
    try {
      const res = await this.api.initOrgetInternal$Json(data);
      this.listOfData = [];
      if (res && res.code == 200) {
        if (res.body.length == 0) {
          this.message.create('warning', this.trans['queryDatanull']);
        } else {
          this.getTableBindingData(res.body);
          this.message.create('success', this.trans['querySuccess']);
        }
      }
      else {
        this.message.create('error', this.trans['queryError']);
      }
    } catch (error) {
      console.log(error);
    } finally {
      this.isLoading = false;
    }
  }

  // common-select组件点击查询传递过来的数据
  async query(data?: any) {
    const param = {
      permission: data[0].value ? data[0].value : '',
      userid: data[1].value ? data[1].value.trim() : ''
    }
    await this.queryAgent(param);
  }
  // 接收table传过来的操作按钮数据以及按钮类别
  async optionalTagData(event: any) {
    console.log('点击删除接受的emit', event);
    // 保存选中行的数据
    this.selectedIds = event.data.id;
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.listOfData.filter(
      (item: any) => item.id === event.data.id
    );
    switch (String(event.optionalTag).trim()) {
      case 'edit':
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
        await this.api.deleteInternal$Json(id)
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
              this.message.create('error', this.content.deleteFailureMessage);
            }
          });
      },
    });
  }

  /**
   * 初始化数据文
   */
  async initData() {
    this.isLoading = true;
    try {
      this.listOfDataToTable = [];
      this.listOfData = [];
      const res = await this.api.initOrgetInternal$Json();
      if (res) {
        if (res.code == 200) {
          this.getTableBindingData(res.body);
          this.listOfDataToTable = res.body;
        } else {
          this.message.create('error', this.trans['dataLoadFail']);
        }
      } else {
        this.message.create('error', this.trans['noValidResponse']);
      }
    } catch (error) {
      this.message.create('error', this.trans['serviceError']);
    } finally {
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
        emplid: item.empl_id,
        namec: item.name_c,
        namee: item.name_e,
        mailid: item.mail_id,
        deptid: item.dept_id
      };
    });
  }


  // 获取模态中权限类别数据
  async getPermissionType() {
    const { body } = await this.api.getAuthority$Json();
    this.permissionTypeArray = body.map((item: any) => {
      return {
        label: item.permissions_type,
        value: item.permissions_value

      };
    });
    this.contentGroup[0].data = this.permissionTypeArray;
  }
}
