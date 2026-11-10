import { Component,Input,Output,EventEmitter,OnChanges,SimpleChanges  } from '@angular/core';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile } from 'ng-zorro-antd/upload';
import { Observable } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { Injector } from '@angular/core';
import { SafeResourceUrl } from '@angular/platform-browser';
import { NzMessageService } from 'ng-zorro-antd/message';
import { TranslateService } from '@ngx-translate/core';

@Component({
  standalone: false,
  selector: 'app-upload',
  templateUrl: './upload.component.html',
  styleUrl: './upload.component.scss'
})
export class UploadComponent implements OnChanges {

  // ** Input 單號 : 補附件時需要使用到 * //
  @Input() rno: string

  // * Input 附件清單 : 用來存放上傳的文件 * //
  @Input() fileList: NzUploadFile[] = [];

  // * Input 控件 : 是否允許多文件上傳 * //
  @Input() allowMultiple: boolean = true;

  // * Input 控件 : 是否啟用上傳（false表示禁用上傳行為） * //
  @Input() action: string | boolean = false;

  // * Input 控件 : 控制顯示刪除 ICON * //
  @Input() showRemove: boolean = true;

  // * Input 控件 : 顯示上傳按鈕和更新按鈕 * //
  @Input() showButton: boolean = false;

  // * Input 控件 : 上傳按鈕文字 * //
  @Input() buttonLabel?: string = 'Upload'; // 按鈕文字

  // * Input 控件 : 是否顯示更新按鈕 (補附件時才需使用) * //
  @Input() showUploadButton: boolean = true;

  // * Input 控件 : 是否顯示下載按鈕 (補附件時才需使用) * //
  @Input() showMessageButton: boolean = true;

  // * Input Funtion : 檔案上傳驗證依據父元件需求 * //
  @Input() beforeUpload: (file: NzUploadFile, fileList: NzUploadFile[]) => Observable<boolean> = null;

  // * Output Funtion : 文件更新事件 * //
  @Output() fileListChange = new EventEmitter<NzUploadFile[]>();

  // * Output Funtion : 文件移除回馈事件 * //
  @Output() fileRemove = new EventEmitter<NzUploadFile>();

  showUploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: this.showRemove,
    showDownloadIcon: false,
  };

  previewImage: string | undefined = '';
  previewVisible = false;
  drawerVisible: boolean = false;
  frameSrc: SafeResourceUrl;


  private commonSrv: CommonService;

  constructor(
    protected injector: Injector,
    private message: NzMessageService,
    public translate: TranslateService,
  ) {
    this.commonSrv = this.injector.get(CommonService);
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['showRemove']) {
      this.showUploadIcons = {
        ...this.showUploadIcons,
        showRemoveIcon: this.showRemove,
      };
    }
  }

  // 文件更新
  handleChange(info: NzUploadChangeParam): void {
    if (info.file.status === 'removed') {
      // 釋放本機檔案的 blob URL
      if (info.file.url?.startsWith('blob:')) {
        URL.revokeObjectURL(info.file.url);
      }
      this.fileList = this.fileList.filter((file) => file.uid !== info.file.uid);
    } else {
      // 完成上传逻辑
      let updatedFileList = [...info.fileList];
      updatedFileList = updatedFileList.map((file) => {
        file.status = 'done';
        // 本機剛選取的檔案沒有 url，以 blob URL 讓清單顯示為可點選的連結
        const raw = file.originFileObj || (file as unknown as File);
        if ((!file.url || file.url === '...') && raw) {
          if (!file.originFileObj) {
            file.originFileObj = raw as File;
          }
          file.url = URL.createObjectURL(raw);
        }
        if (!file.uid || !this.validateUID(file.uid)) {
          file.uid = this.generateCustomUID();
        }
        return file;
      });
      this.fileList = updatedFileList;

      if(this.showMessageButton)
      {
        this.message.success(this.translate.instant('uploadIsCheck'));
      }
    }
    console.log(this.fileList);
    this.fileListChange.emit(this.fileList);
  }


  // 文件預覽邏輯
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    const fileType = file?.type || '';

    // 圖檔 (彈跳視窗)
    if (fileType.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    }
    // PDF檔 (彈跳視窗)
    else if (fileType.indexOf('application/pdf') !== -1) {
      try {
        if (file?.originFileObj) {
          file.safeUrl = this.commonSrv.getFileUrl(file.originFileObj);
        } else if (file?.url) {
          file.safeUrl = this.commonSrv.getSafeResourceUrl(file.url);
        } else {
          throw new Error('PDF preview requires originFileObj or url');
        }
      } catch (error) {
        throw error;
      }
      this.frameSrc = file.safeUrl;
      this.drawerVisible = true;
    }
    // 其他檔案 (下載)
    else {
      if (!file.originFileObj && file.url && file.name && file.type) {
        try {
          const generatedFile = await this.commonSrv.getFileData(file.url, file.name, file.type);
          file.originFileObj = generatedFile;
        } catch (error) {
          return;
        }
      }
      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);
    }
  };


  // 文件移除邏輯
  handleRemove(file: NzUploadFile): boolean {
    const updatedFileList = this.fileList.filter((item) => item.uid !== file.uid);
    this.fileListChange.emit(updatedFileList); // 通知父组件文件列表已更新
    this.fileRemove.emit(file); // 通知父组件该文件已移除
    return true;
  }

  // 檔案上傳
  uploadAllFiles(): void {
    const formData = new FormData();
    console.log(this.fileList);
    this.fileList.forEach((file: NzUploadFile) => {
      if (file.originFileObj) {
        // 添加文件
        formData.append(`file-${file.uid}`, file.originFileObj);
        // 添加文件对应的 UID 信息
        formData.append('uids', file.uid);
      }
    });

    formData.append('rno', this.rno); // 单据编号

    this.commonSrv.uploadFile(formData)
      .then(message => {
        console.log(message);
        this.message.success('上傳成功');
      })
      .catch(error => {
        console.log(error);
        this.message.success('上傳失敗');
      });
  }

  generateCustomUID(): string {
      const part1 = this.randomHex(8);  // 8位16进制
      const part2 = this.randomHex(4); // 4位16进制
      const part3 = this.randomHex(4); // 4位16进制
      const part4 = this.randomHex(4); // 4位16进制
      const part5 = this.randomHex(12); // 12位16进制

      return `${part1}-${part2}-${part3}-${part4}-${part5}`;
  }


  // 辅助函数：生成指定长度的随机16进制字符串
  randomHex(length: number): string {
    return Array.from({ length }, () => Math.floor(Math.random() * 16).toString(16)).join('');
  }

  validateUID(uid: string): boolean {
  // 验证 UID 是否符合规定的格式（类似于 GUID 格式：8-4-4-4-12的16进制字符串）
    const regex = /^[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}$/;
    return regex.test(uid);
  }

}
