import { Component, model, OnInit } from '@angular/core';
import { DataFormattingMaintainModule } from "./data-formatting-maintain.module";
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ApiService } from 'src/app/shared/service/api.service';
import { Subject, takeUntil } from 'rxjs';
import { ViewModule } from "src/app/shared/component/view/view.module";
import { DatePipe } from '@angular/common';

@Component({ 

  selector: 'app-data-formatting-maintain',
  standalone: true,
  imports: [DataFormattingMaintainModule, ViewModule],
  templateUrl: './data-formatting-maintain.component.html',
  styleUrl: './data-formatting-maintain.component.less'
})
export class DataFormattingMaintainComponent implements OnInit {
  destroy$ = new Subject();
  trans: any = {};
  isVenLoading: boolean = true; // 加载loading
  isVisibleNew = false;
  isVisibleEdit = false;
  tabListDatas: Array<any> = [];

  filterData: any = {
    model: '',
    sourceName: '',
    targetName: '',
    rule: ''
  };

  titleHeader: Array<any> = [
    { title: 'Model Name' },
    { title: 'Source Column Name' },
    { title: 'Target Column Name' },
    { title: 'Rule Name' },
    { title: 'Split By' },
    { title: 'Number Of Split' },
    { title: 'Source Format' },
    { title: 'Target Format' },
    { title: 'String Length' },
    { title: 'Create User' },
    { title: 'Create Time' },
    { title: 'Operation', width: '120px' }
  ];

  ControlsArray: Array<any> = [
    { title: '編輯', icon: 'edit', color: 'blue', visible: true },
    { title: '删除', icon: 'delete', color: 'red', visible: true },
  ];
  headerWidth: Array<string> = [];
  selectRowId: string = ''; // 選中当前行的Id
  selectedData: any = []; // 選中行的數據
  newModalTitle: string = '新增';
  editModalTitle: string = '編輯';

  modelFields: Array<any> = [];



  constructor(private api: ApiService,
    private message: NzMessageService,
    private translate: TranslateService,
  private datePipe: DatePipe ) {
    this.languageTranslate();

    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslate();
      });
  }
  async ngOnInit() {
    await this.queryAgent({ model: "", sourceName: "", 
          targetName: "", rule: "" });
    this.isVenLoading = false;
    this.initModelFields();
  }

  async languageTranslate() {
    this.translate.get('common').subscribe((res) => {
      this.trans = res;
    });
  }
  // 點擊新增時從common-select組件中獲取modal的值
  openShowModal(): void {
    this.isVisibleNew = true;
  }
   // 监听modal状态变化
  newModalValue(isvisible: boolean) {
    this.isVisibleNew = isvisible
  }
  // 點擊編輯時從common-select組件中獲取modal的值
  editModalValue(isvisible: boolean): void {
    this.isVisibleEdit = isvisible;
  }



  async filterSearch(data?: any) {
    this.filterData = data;
    await this.api.getDataFormat$Json(this.filterData).then((res: any) => {
      if (res && res.code === 200) {
        this.getTableBindingData(res.body);
        this.isVenLoading = false;
      }
    }).catch((error: any) => {
      this.isVenLoading = false;
      this.message.create('error', "Error fetching data format: " + error.message);
    });
  }

  getTableBindingData(listdata: any[]) {
    this.tabListDatas = listdata.map((item: any) => {
      return {
        id: item.id,
        model: item.model_id,
        sourceName: item.source_keyname,
        targetName: item.target_keyname,
        rule: item.rule_name,
        splitBy: item.split_by,
        numberOfSplit: item.number_of_split,
        sourceFormat: item.source_format,
        targetFormat: item.target_format,
        stringLength: item.string_length,
        createUser: item.create_user,
        createTime: this.datePipe.transform(item.create_time, 'yyyy-MM-dd HH:mm:ss')
      };
    });
  }

  async optionalToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.tabListDatas.filter(
      (items: any) => items.id === event.data.id
    );
    if (event.optionalTag === 'edit') {
      this.isVisibleEdit = true;
      this.editModalTitle = '編輯';
    }
    if (event.optionalTag === 'delete') {
      this.deleteDataFormat(event.data);
    }
  }

  async saveNewData(data: any) {
    const postData: any = {
      model_id: data.model,
      source_keyname: data.sourceName,
      target_keyname: data.targetName,
      rule_name: data.rule,
      split_by: data.splitBy,
      number_of_split: data.numberOfSplit,
      source_format: data.sourceFormat,
      target_format: data.targetFormat,
      string_length: data.stringLength,
      create_user: localStorage.getItem('userEmpno')
    }
    try {
      // 檢查 model 和 sourceName 是否已存在
      const exists = await this.checkModelAndSourceNameExist(postData.model_id, postData.source_keyname);
      if (exists) {
        this.message.create('error', 'Model and Source Column Name already exist');
        return;
      }
      const respons = await this.api.saveDataFormat$Json(postData);
      if (respons && respons.code == 200) {
        this.message.create('success', this.trans['addSuccess']);
        await this.queryAgent({ model: postData.model_id, sourceName: postData.source_keyname, 
          targetName: postData.target_keyname, rule: postData.rule_name });
        this.isVisibleNew = false;
      } else {
        this.message.create('error', this.trans['addFailure']);
      }
    } catch (error) {
      console.log(error);
    }
  }

  async checkModelAndSourceNameExist(model: string, sourceName: string): Promise<boolean> {
    const data = {
      model: model,
      sourceName: sourceName
    };
    try {
      const response = await this.api.getDataFormat$Json(data);
      if (response && response.code === 200) {
        //return response.body.length > 0; // 如果返回的數據長度大於0，則表示已存在
        if (response.body.length > 0) {
          //this.message.create('error', 'Model and Source Name already exist');
          return true; // 如果存在，則返回true
        }
      }
      return false; // 如果沒有返回數據，則表示不存在
    } catch (error) {
      console.error('Error checking model and source name existence:', error);
      return false; // 如果發生錯誤，則默認返回不存在
    }
  }

  async queryAgent(data?: any) {
      this.isVenLoading = true;
      try {
        const respons = await this.api.getDataFormat$Json(data);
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

  async saveEditData(data: any) {
    const postData: any = {
      id: data.id,
      model_id: data.model,
      source_keyname: data.sourceName,
      target_keyname: data.targetName,
      rule_name: data.rule,
      split_by: data.splitBy,
      number_of_split: data.numberOfSplit,
      source_format: data.sourceFormat,
      target_format: data.targetFormat,
      string_length: data.stringLength,
      create_user: localStorage.getItem('userEmpno')
    }
    try {
      const respons = await this.api.updateDataFormat$Json(postData);
      if (respons && respons.code == 200) {
        this.message.create('success', this.trans['editSuccess']);
        await this.queryAgent({ model: postData.model_id, sourceName: postData.source_keyname,
          targetName: postData.target_keyname, rule: postData.rule_name });
        this.isVisibleEdit = false;
      } else {
        this.message.create('error',this.trans['editFailure']);
      }
    } catch (error) {
      console.log(error);
    }
  }
  async deleteDataFormat(data: any) {
    const postData: any = {
      id: data.id,
      createUser: localStorage.getItem('userEmpno')
    }
    try {
      const respons = await this.api.deleteDataFormat$Json(postData);
      if (respons && respons.code == 200) {
        this.message.create('success',this.trans['successDelete']);
        await this.queryAgent({ model: postData.model_id, sourceName: postData.source_keyname,
          targetName: postData.target_keyname, rule: postData.rule_name });
      }
    } catch (error) {
      console.log(error);
      this.message.create('error',this.trans['failureDelete']);
    }
  }

  async initModelFields() {
    try {
      const response = await this.api.getAllModelFields$Json();
      if (response && response.code === 200) {
        //this.headerWidth = response.body.map((item: any) => item.field_name);
        this.modelFields = response.body.map((item: any) => ({
          model: item.model_id,
          sourceName: item.column_name
        }));
      } else {
        this.message.create('error', 'Failed to fetch model fields');
      }
    } catch (error) {
     // console.error('Error fetching model fields:', error);
     // this.message.create('error', 'Error fetching model fields: ' + error.message);
    }
  }

}
