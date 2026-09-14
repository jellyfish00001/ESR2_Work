import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

interface RequestInfo {
  region: string;
  inv_type: string;
  com_model_id: string;
  endPoint: string;
  key: string;
  client_id: string;
}
@Component({ standalone: false, 

  selector: 'app-compase-model-maintain',
  templateUrl: './compase-model-maintain.component.html',
  styleUrl: './compase-model-maintain.component.less'
})
export class CompaseModelMaintainComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};
  showButton = true;
  objectKey = Object.keys;
  contentMessage = {
    "jobidmessage": '工號不存在'
  }
  newModalTitle: string = 'ADD';
  resultModalTitle: string = 'modelFieldItem';
  // 新增模態框變量值
  isVisibleNew = false;
  isVisibleEdit = false;
  isViewResult = false;
  requestBody: RequestInfo = {
    region: '',
    inv_type: '',
    com_model_id: '',
    endPoint: '',
    key: '',
    client_id: '',
  };
  isVenLoading: boolean = true; // 加载loading
  modelListTitle: string = 'Compose Model Info:';
  modelFieldListTitle: string = 'Compose Model Field Info:';
  modelFieldListItemTitle: string = 'Compose Model Field Item Info:';
  addResult = '';
  //tabListDatas: Array<any> = [];
  modelListDatas: Array<any> = [];
  modelFieldListDatas: Array<any> = [];
  modelFiteldListItemDatas: Array<any> = [];
  modelTitleHeader: Array<any> = [
    { title: 'Region' },
    { title: 'Type' },
    { title: 'Compose Model ID' },
    { title: 'DI EndPoint' },
    { title: 'Client ID' },
  ];
  modelFieldTitleHeader: Array<any> = [
    { title: 'API Version' },
    { title: 'Compose Model ID' },
    { title: 'Compose Model Name' },
    { title: 'Model ID' },
    { title: 'Model Name' },
    { title: 'Field Name' },
    { title: 'Field type' },
  ];
  modelFieldItemTitleHeader: Array<any> = [
    { title: 'API Version' },
    { title: 'Model ID' },
    { title: 'Model Name' },
    { title: 'Field Name' },
    { title: 'Field type' },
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
    this.requestBody.region = data.region;
    //this.requestBody.inv_type = data.inv_type;
    this.requestBody.com_model_id = data.com_model_id;
    this.requestBody.endPoint = data.endPoint;
    //this.requestBody.key = data.key;
    this.requestBody.client_id = data.client_id;
    await this.queryAgent(this.requestBody);
  }
  // 點擊新增時從common-select組件中獲取modal的值
  openShowModal(): void {
    this.isVisibleNew = true;
  }

  // 监听modal状态变化
  newModalValue(isvisible: boolean) {
    this.isVisibleNew = isvisible
  }
  resultModalValue(isvisible: boolean) {
    this.isViewResult = isvisible
  }
  // 监听modal状态变化
  editModalValue(visible: boolean) {
    this.isVisibleEdit = visible;
  }
  async saveNewData(data: any) {
    console.log(data);
    this.requestBody = {
      region: data.region,
      inv_type: data.inv_type,
      com_model_id: data.com_model_id,
      endPoint: data.ocr_endpoint,
      key: data.ocr_key,
      client_id: data.client_id,
    };
    try {
      const respons = await this.api.checkModelId$Json(this.requestBody);
      if (respons && respons.code == 200) {
        if(respons.message == 'Model already exists'){
          this.message.create('success', this.trans['alreadyExists']);
        }else{
        this.message.create('success', this.trans['addSuccess']);
        }
        //this.addResult = JSON.stringify(respons.body);
        //this.isViewResult = true;
        this.requestBody.region = data.region;
        this.requestBody.com_model_id = data.com_model_id;
        this.requestBody.endPoint = data.ocr_endpoint;
        this.requestBody.client_id = data.client_id;
        await this.queryAgent(this.requestBody);
        this.isVisibleNew = false;
      } else {
        this.message.create('error', this.trans['addFailure']);
      }
    } catch (error) {
      console.log(error);
    }
  }

  async queryAgent(data?: any) {
    this.isVenLoading = true;
    try {
      const respons = await this.api.getModelInfo$Json(data)
      //this.tabListDatas = [];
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

  getTableBindingData(listdata: any[]) {
    this.modelListDatas = listdata[0].map((item: any) => {
      return {
        region: item.region,
        inv_type: item.inv_type,
        com_model_id: item.com_model_id,
        endPoint: item.endPoint,
        client_id: item.client_id,
      };
    });
    this.modelFieldListDatas = listdata[1].map((item: any) => {
      return {
        api_version: item.api_version,
        com_model_id: item.com_model_id,
        com_model_name: item.com_model_name,
        model_id: item.model_id,
        model_name: item.model_name,
        field_name: item.column_name,
        field_type: item.column_type,
      };
    });
    this.modelFiteldListItemDatas = listdata[2].map((item: any) => {
      return {
        api_version: item.api_version,
        model_id: item.model_id,
        model_name: item.model_name,
        field_name: item.column_name,
        field_type: item.column_type,
      };
    });
  }

  async optionalModelToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.modelTitleHeader.filter(
      (items: any) => items.id === event.data.id
    );
  }
  async optionalModelFieldToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.modelFieldTitleHeader.filter(
      (items: any) => items.id === event.data.id
    );
  }
  async optionalModelFieldItemToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.modelFieldItemTitleHeader.filter(
      (items: any) => items.id === event.data.id
    );
  }

}
