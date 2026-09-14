import { ChangeDetectorRef, Component, ElementRef, EventEmitter, Input, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { endOfMonth } from 'date-fns';
import { NzUploadFile } from 'ng-zorro-antd/upload';
import { ApiService } from 'src/app/shared/service/api.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';

@Component({ standalone: false, 

  selector: 'app-normal-select',
  templateUrl: './normal-select.component.html',
  styleUrl: './normal-select.component.less'
})
export class NormalSelectComponent implements OnInit {
  // 多國語係部分
  destroy$ = new Subject();
  trans: any = {};

  objectKey = Object.keys;
  ranges = {
    Today: [new Date(), new Date()],
    'This Month': [new Date(), endOfMonth(new Date())],
  };
  @Input('subData') subData: Array<any> = [];
  // 过度数据
  subDataCopy: Array<any> = [];

  @Output() contentData = new EventEmitter<any>();
  @Output() dataChange = new EventEmitter<any>();
  @Output() cardNumbChange = new EventEmitter<any>();
  @Output() emplidNumbChange = new EventEmitter<any>();
  // 精度
  precision = 2;

  // upload -變量
  content = { // 額外需要多國語系的部分
    upload: 'Upload',
    fileTypeMsg: '僅支持上傳gif, png, jpg, jpef的文件,麻煩您重新上傳',
    fileSizeMsg: '上傳文件不能超過',
  };
  // 文件列表 --未使用此變量
  fileList: NzUploadFile[] = [];
  // 上傳按鈕是否顯示
  nzShowButton: boolean = true;
  imageUrl: string = '';
  // 文件限定大小
  @Input('fileSize') fileSize: Number = 1800;
  previewImage: string | undefined = '';  // 預覽圖片
  previewVisible = false; // 是否顯示預覽圖片
  // 返回當前的上傳文件集合
  @Output() exportFileResult = new EventEmitter<any>();
  @Output() siteChange = new EventEmitter<any>();
  // nubmer-input
  title = '請輸入數字';
  @ViewChild('inputElement', { static: false }) inputElement?: ElementRef;

  constructor(private api: ApiService, private message: NzMessageService,
    private translate: TranslateService, private cdr: ChangeDetectorRef) {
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
    this.translate.get('common.file').subscribe((res) => {
      this.trans = res;
      this.translateInit();
    });
  }

  translateInit() {
    this.content = {
      upload: this.trans['upload'],
      fileTypeMsg: this.trans['file-type-msg'],
      fileSizeMsg: this.trans['file-size-msg'],
    };
  }

  ngOnInit() {
    // 组件初始化时进行一次深拷贝
    this.subDataCopy = JSON.parse(JSON.stringify(this.subData));
    console.log(this.subDataCopy);
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['subData'] && changes['subData'].currentValue) {
      this.subData = changes['subData'].currentValue;
      //初始化所有的數據默認不顯示紅色的提示内容
      this.subData.forEach((element) => {
        element.alertMsgStatus = false;
      });
      // 更新深拷贝
      this.subDataCopy = JSON.parse(JSON.stringify(this.subData));
      this.cdr.detectChanges();
    }
  }

  timeData(result: Date, identify: string, subData: any) {
    // this.timeChange.emit({ result, identify, subData });
  }
  dateOnChange(result: Date, identify: string, subData: any): void {
    // console.log('dateOnChange: ', result, identify);
    // this.dateChange.emit({ result, identify, subData });
  }

  startEndDateonChange(result: Date[], identify: string, subData: any): void {
    // this.startEndDateChange.emit({ result, identify, subData });
  }

  bindDataChange(event: any, identify: string, subData: any) {
    // console.log('bindDataChange', event, identify, subData);
    this.checkFillSigleStatus(identify)
    this.dataChange.emit({ event, identify, subData });
  }
  bindLocationDataChange(event: any, identify: string, subData: any) {
    for (let i = 0; i < this.subDataCopy[2].data.length; i++) {
      if(this.subDataCopy[2].data[i].value == event) {
        this.subDataCopy[6].value = this.subDataCopy[2].data[i].machineno;
    }
  }
    this.checkFillSigleStatus(identify);
    this.dataChange.emit({ event, identify, subData });
  }
  bindSiteDataChange(event: any, identify: string, subData: any) {
    this.checkFillSigleStatus(identify)
    this.siteChange.emit(event);
  }
  onInputChange(identify: string, value?: any) {
    // console.log('onInputChange');
  }

  // input 卡機編號帶site廠商   工號帶個人信息
  async blurData(event: any, identify: string, subData: any) {
    // console.log('blurData', event, identify, subData);
    switch (identify) {
      case 'cardmachinenumber':
        this.cardNumbChange.emit(event);
        break;
      case 'emplid':
        this.emplidNumbChange.emit(event);
        break;
      default:
        break;
    }
  }

  // 上傳圖片
  uploadChange(info: any, identify: string, subData: any) {
    // console.log('uploadChange', info,);
    this.fileList = [...info.fileList];
    switch (info.file.status) {
      case 'uploading':
        break;
      case 'done':
        break;
      case 'error':
        // this.message.error('上傳成功');
        this.message.success('上傳成功');
        info.file.status = 'done';
        if (info.fileList) {
          info.fileList.map((file: any) => {
            if (file.status === 'error') {
              file.status = 'done';
              this.exportFileResult.emit(file.originFileObj);
            }
          })
        } else {
          this.message.error('上傳失敗');
        }
        break;
    }
    this.fileList = this.fileList.map((file: any) => {
      if (file.status === 'error') {
        file.status = 'done';
      }
      return file;
    });
  }

  // 處理圖片預覽
/*  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (!file.url && !file['preview']) {
      file['preview'] = await getBase64(file.originFileObj!);
    }
    this.previewImage = file.url || file['preview'];
    this.previewVisible = true;
  };*/
  /**
    * 過濾不符合的文件類型，並提醒用戶重新傳
    * @param file
    * @returns
    */
  beforeUpload = (file: any): boolean => {
    // console.log('beforeUpload', file);
    const regex = new RegExp(/^.+\.(gif|png|jpe?g)$/i);
    return true;
  };

  remove = (): boolean => {
    this.nzShowButton = true;
    this.fileList.pop();
    this.exportFileResult.emit(void 0);
    return true;
  };


  //  // 檢查必填欄位是否都有數據,存在必填欄位則返回true
  checkFillStatus() {
    this.subDataCopy.forEach((element) => {
      if (element.required) {
        if (
          element.value === undefined ||
          String(element.value).trim() === '' ||
          String(element.value).trim() === '{}' ||
          String(element.value).trim() === 'null' ||
          element.value.length === 0
        ) {
          element.alertMsgStatus = true;
        } else {
          element.alertMsgStatus = false;
        }
      } else {
        element.alertMsgStatus = false;
      }
    });

    // 如果必填内容都填寫完成,則把選擇數據emit出去
    if (!this.subDataCopy.some((item) => item.alertMsgStatus)) {
      this.subDataCopy.forEach((element) => {
        if (!element?.special) {
          delete element.alertMsgStatus;
        } else {
          element.alertMsgStatus = true;
        }
      });

      this.contentData.emit(this.subDataCopy);
    }
  }
  // 檢查單個狀態
  checkFillSigleStatus(identify: string) {
    this.subDataCopy.forEach((element) => {
      if (element.required && element.identify === identify) {
        if (
          element.value === undefined ||
          String(element.value).trim() === '' ||
          String(element.value).trim() === '{}' ||
          element.value === null ||
          element.value.length === 0
        ) {
          element.alertMsgStatus = true;
        } else {
          element.alertMsgStatus = false;
        }
      }
    });

    if (!this.subDataCopy.some((item) => item.alertMsgStatus)) {
      this.subDataCopy.forEach((element) => {
        delete element.alertMsgStatus;
      });
    }
  }

  // 处理数据格式---并返回--不在这处理了，在modal中处理
  getSelectData() {
    console.log(this.subDataCopy);
    const newData = this.subDataCopy.map(item => ({
      identify: item.identify,
      value: item.value,
      title: item.title
    }));
    this.contentData.emit(newData);
  }

  // 检查输入是否合法
  private isValidInput(value: string): boolean {
    const regex = /[^\d.-]/; // 检查是否包含任何非数字、非小数点和非负号的字符
    return !regex.test(value);
  }
  onChange(value: string, identify: any): void {

    if (this.isValidInput(value)) {
      this.updateValue(value, identify);
    }
    else {
      this.updateValue('', identify);
    }
  }

  onBlur(item: any, identify: any): void {
    if (item === '-' || item === '.') {
      this.inputElement!.nativeElement.value = '';
    }
  }

  updateValue(value: string, identify: any): void {
    this.checkFillSigleStatus(identify)
    this.inputElement!.nativeElement.value = value;
  }
}

