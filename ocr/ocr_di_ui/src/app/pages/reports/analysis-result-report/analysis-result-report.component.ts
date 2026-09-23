import { DatePipe } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { Subject, takeUntil } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';

interface RequestInfo {
  com_model_id: string;
  model_id: string;
}

interface RequestTableInfo {
  model_id: string;
  start_time: string;
  end_time: string;
}

@Component({ standalone: false, 

  selector: 'app-analysis-result-report',
  templateUrl: './analysis-result-report.component.html',
  styleUrl: './analysis-result-report.component.less'
})
export class AnalysisResultReportComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};
  showButton = true;
  objectKey = Object.keys;
  requestBody: RequestInfo = {
    com_model_id: '',
    model_id: ''
  };
  requestTableBody: RequestTableInfo = {
    model_id: '',
    start_time: '',
    end_time: ''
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
  fieldListDatas: Array<any> = [];
  fieldItemDatas: Array<any> = [];
  headerWidth: Array<string> = [];
  //fieldListTitle: Array<any> = [];
  fieldTitleHeader: Array<any> = [];
  viewFieldTitle: string = 'Fields Data:';
  viewFieldItemTitle: Array<any> = [];
  viewFieldItemTitleHeader: Array<Array<any>> = [];
  viewFieldItemDatas: Array<Array<any>> = [];
  viewFiedldItemTieles: Array<Array<any>> = [];
  viewsShow: Array<any> = [];
  tableColumns: Array<any> = [];
  nzScroll: any = {}//{ x: '1000px', y: '240px' };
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
    private translate: TranslateService,
    private datePipe: DatePipe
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

  async queryfieldTitleHeader(data?: any) {
    this.isVenLoading = true;
    try {
      const respons = await this.api.getTableColumn$Json(data)
      if (respons && respons.code == 200) {
        if (respons.body.length == 0) {
          this.message.create('warning', this.trans['queryDatanull']);
        } else {
          this.tableColumns = [];
          for (const item of respons.body) {
            if (item.column_name == 'minio_file_path') {
              this.fieldTitleHeader.push({ title: item.column_name, operate: 'link' });
            } else {
              this.fieldTitleHeader.push({ title: item.column_name, operate: '' });
            }
            if (item.data_type == 'text' && item.column_name != 'ocr_content'  && item.column_name != 'remark') {
              this.tableColumns.push({ title: item.column_name });
            }
          }

        }
        console.log("fieldTitleHeader:", this.fieldTitleHeader);
        console.log("tableColumns:", this.tableColumns);
      }
    } catch (error) {
      console.log(error);
    }
  }

  async queryfieldItemTitleHeader(data?: any, field?: any) {
    this.isVenLoading = true;
    let tableName = '';
    try {
      for (let i = 0; i < field.length; i++) {
        tableName = data + '_' + field[i].title;
        const respons = await this.api.getTableColumn$Json(tableName)
        if (respons && respons.code == 200) {
          if (respons.body.length == 0) {
            this.message.create('warning', this.trans['queryDatanull']);
          } else {
            this.viewFieldItemTitleHeader[i] = [];
            this.viewFiedldItemTieles[i] = [tableName];
            for (const item of respons.body) {
              this.viewFieldItemTitleHeader[i].push({ title: item.column_name });
            }
          }
        }
      }
      console.log("viewFieldItemTitleHeader:", this.viewFieldItemTitleHeader);
    } catch (error) {
      console.log(error);
    }
  }

  async filterSearch(data?: any) {
    if (data.composeModelId == '' || data.modelId == '' || data.timeValue == null) {
      this.message.create('warning', this.trans['lostnecessary']);
    }
    await this.initData();
    this.requestBody = data;
    await this.queryfieldTitleHeader(data.modelId);
    this.requestTableBody.model_id = data.modelId;
    this.requestTableBody.start_time = this.datePipe.transform(data.timeValue[0], 'yyyy/MM/dd HH:mm:ss') || '';
    this.requestTableBody.end_time = this.datePipe.transform(data.timeValue[1], 'yyyy/MM/dd HH:mm:ss') || '';
    this.queryFieldsData(this.requestTableBody);
    await this.queryfieldItemTitleHeader(data.modelId, this.tableColumns);
    await this.queryFieldsItemData(this.requestTableBody, this.tableColumns);
    console.log("viewsShow:", this.viewsShow);
    for (const item of this.viewsShow) {
      console.log("item:", item);
      console.log("viewfieldsh:", item[0].viewFieldItemTitleHeader);
      console.log("viewfieldshtt:", item[0].viewFiedldItemTieles);
      console.log("viewfieldshdd:", item[0].viewFieldItemDatas);
    }
  }

  async queryFieldsData(data?: any) {
    this.isVenLoading = true;
    try {
      const respons = await this.api.getTableData$Json(data)
      //this.tabListDatas = [];
      if (respons && respons.code == 200) {
        this.isVenLoading = false;
        if (respons.body.length == 0) {
          this.message.create('warning', this.trans['queryDatanull']);
          await this.initData();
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

  async queryFieldsItemData(data?: any, field?: any) {
    this.isVenLoading = true;
    try {
      const model= data.model_id;
      for (let i = 0; i < field.length; i++) {
        data.model_id = model + "_" + field[i].title;
       // console.log("data.model_id:", data.model_id);
        const respons = await this.api.getTableData$Json(data)
        if (respons && respons.code == 200) {
          this.isVenLoading = false;
          if (respons.body.length == 0) {
           // this.message.create('warning', this.trans['queryDatanull']);
          } else {
            //this.getTableBindingData(respons.body);
            this.viewFieldItemDatas[i] = respons.body;
          }
          console.log("viewFieldItemDatas:", this.viewFieldItemDatas);
        }
        else {
          this.isVenLoading = false;
          this.message.create('error', this.trans['queryError']);
        }
        this.viewsShow[i] = [];
        this.viewsShow[i].push({
          viewFieldItemTitleHeader: this.viewFieldItemTitleHeader[i],
          viewFiedldItemTieles: this.viewFiedldItemTieles[i],
          viewFieldItemDatas: this.viewFieldItemDatas[i]
        });
      }
    } catch (error) {
      console.log(error);
    }
    finally {
      this.isVenLoading = false;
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
    /*var titleHeader=this.fieldTitleHeader;
    for (const item of titleHeader) {
      for(const list of listdata){
        this.modelListDatas.push({ [item.title]: list[item.title] });
      }
    }*/
    this.fieldListDatas = listdata;
    console.log("modelListDatas:", this.modelListDatas);
  }

  optionalFieldToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.fieldTitleHeader.filter(
      (items: any) => items.id === event.data.id
    );
  }

  optionalModelFieldToDatas(event: any) {
    this.selectRowId = event.data.id;   // 保存选中行的数据
    // 將單行操作返回的值，賦值給modal需要的變量
    this.selectedData = this.fieldTitleHeader.filter(
      (items: any) => items.id === event.data.id
    );
  }
  async initData() {
    //初始化
    this.fieldTitleHeader = [];
    this.fieldListDatas = [];
    this.viewFieldTitle = '';
    this.viewFiedldItemTieles = [];
    this.viewFieldItemTitleHeader = [];
    this.viewFieldItemDatas = [];
    this.viewsShow = [];
  }

  async getFile(data?: any) {
   try {
      const respons = await this.api.getFileSteam$Json(data)
      if (respons) {
        const base64 = atob(respons);
        const bytes = new Uint8Array(base64.length);
        for (let i = 0; i < base64.length; i++) {
          bytes[i] = base64.charCodeAt(i);
        }
        const strFileName = typeof data.fileLink === 'string' ? data.fileLink : data.fileLink.toString();
        let fileType=strFileName.substring(strFileName.lastIndexOf('.')+1).toLowerCase();
        if(fileType=='pdf'){
          fileType='application/pdf';
        }else if(fileType=='jpg'){
          fileType='image/jpeg';
        }else if(fileType=='jpeg'){
          fileType='image/jpeg';
        }else if(fileType=='png'){
          fileType='image/png';
        }else if(fileType=='docx'){
          fileType='application/vnd.openxmlformats-officedocument.wordprocessingml.document';
        }else if(fileType=='doc'){
          fileType='application/msword';
        }else if(fileType=='xlsx'){
          fileType='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
        }else if(fileType=='xls'){
          fileType='application/vnd.ms-excel';
        }else if(fileType=='pptx'){
          fileType='application/vnd.openxmlformats-officedocument.presentationml.presentation';
        }else if(fileType=='ppt'){
          fileType='application/vnd.ms-powerpoint';
        }
        const blob = new Blob([bytes], { type: fileType });
        //const blob = new Blob([bytes], { type: 'application/pdf' });
        const objectUrl = URL.createObjectURL(blob);
        window.open(objectUrl);
      }
    } catch (error) {
      console.log(error);
    }
  }
}
