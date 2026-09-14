import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';


interface RequestClientId {
  ea_id: string;
  system_name: string;
  system_desc: string;
}

@Component({ standalone: false, 

  selector: 'app-clientid-maintain',
  templateUrl: './clientid-maintain.component.html',
  styleUrls: ['./clientid-maintain.component.less']
})
export class ClientidMaintainComponent implements OnInit {

  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};
  showButton = true;
  objectKey = Object.keys;
  contentMessage = {
    "jobidmessage": '工號不存在'
  }
  newModalTitle: string = '新增';
  eaid = '';
  systemName = '';
  systemDesc = '';
  // 新增模態框變量值
  isVisibleNew = false;
  isVisibleEdit = false;
  requestCleintId: RequestClientId = {
    ea_id: '',
    system_name: '',
    system_desc: ''
  };
  isVenLoading: boolean = true; // 加载loading
  tabListDatas: Array<any> = [];
  titleHeader: Array<any> = [
    { title: 'Client_ID' },
    { title: 'EAID' },
    { title: 'System Name' },
    { title: 'System Description' },
  ];
  headerWidth: Array<string> = [];
  // 表格操作按鈕
  ControlsArray: Array<any> = [
    //{ title: '編輯', icon: 'edit', color: 'blue', visible: true },
    // { title: '删除', icon: 'delete', color: 'red', visible: true },
  ];
  selectRowId: string = ''; // 選中当前行的Id
  selectedData: any = []; // 選中行的數據
  constructor(
    private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService
  ) {
    this.languageTranslate();

    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  ngOnInit() {
    this.isVenLoading = false;
  }

  async languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.trans = res;
    });
  }

  async filterSearch(data?: any) {
    this.eaid = data.eaid;
    this.systemName = data.systemName;
    this.requestCleintId.ea_id = this.eaid;
    this.requestCleintId.system_name = this.systemName;
    await this.queryAgent({ eaid: this.eaid, systemName: this.systemName });
  }
  // 點擊新增時從common-select組件中獲取modal的值
  openShowModal(): void {
    this.isVisibleNew = true;
  }

  // 监听modal状态变化
  newModalValue(isvisible: boolean) {
    this.isVisibleNew = isvisible
  }
  // 监听modal状态变化
  editModalValue(visible: boolean) {
    this.isVisibleEdit = visible;
  }
  async saveNewData(data: any) {
    console.log(data);
    const postData: any = {
      ea_id: data.eaid,
      system_name: data.systemName,
      system_desc: data.systemDesc
    }
    try {
      const respons = await this.api.genClientInfo$Json(postData);
      if (respons && respons.code == 200) {
        this.message.create('success', this.trans['addSuccess']);
        await this.queryAgent({ eaid: postData.ea_id, systemName: postData.system_name });
        this.isVisibleNew = false;
      } else {
        this.message.create('error', this.trans['addFailure']);
      }
    } catch (error) {
      console.log(error);
    }
  }

  async queryAgent(data?: any) {
    if (!data.eaid && !data.systemName) {
      this.message.create('warning', this.trans['lostnecessary']);
      return;
    } else {
      this.isVenLoading = true;
      try {
        const respons = await this.api.getClientInfo$Json(data)
        this.tabListDatas = [];
        if (respons && respons.code == 200) {
          this.isVenLoading = false;
          if (respons.body.length == 0) {
            this.message.create('warning', this.trans['queryDatanull']);
          } else {
            this.getTableBindingData(respons.body);
          }
        }
        else {
          this.isVenLoading = false;
          this.message.create('error', this.trans['queryError']);
        }
      } catch (error) {
        console.log(error);
      }
      finally {
        this.isVenLoading = false;
      }
    }
  }

  getTableBindingData(listdata: any[]) {
    this.tabListDatas = listdata.map((item: any) => {
      return {
        client_id: item.client_id,
        ea_id: item.ea_id,
        system_name: item.system_name,
        system_desc: item.system_desc,
      };
    });
  }

  async optionalToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.tabListDatas.filter(
      (items: any) => items.id === event.data.id
    );
  }

}
