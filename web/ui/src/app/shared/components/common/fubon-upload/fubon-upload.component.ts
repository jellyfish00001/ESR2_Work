import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { NgZorroAntdModule } from 'src/app/ng-zorro-antd.module';
import { NzMessageService } from 'ng-zorro-antd/message';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { URLConst } from 'src/app/shared/const/url.const';

@Component({
  selector: 'app-fubon-upload',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, TranslateModule, NgZorroAntdModule],
  templateUrl: './fubon-upload.component.html',
  styleUrls: ['./fubon-upload.component.scss']
})
export class FubonUploadComponent implements OnInit {
  @ViewChild('fileInput') fileInput: ElementRef | undefined;

  showModal = false;
  selectedFile: File | null = null;
  isLoading = false;
  uploadedFileName = '';

  constructor(
    private readonly webApiService: WebApiService,
    private readonly message: NzMessageService,
    private readonly translate: TranslateService
  ) { }

  ngOnInit(): void {
  }

  // 開啟上傳模態窗
  openUploadModal(): void {
    this.resetForm();
    this.showModal = true;
  }

  // 關閉模態窗
  handleCancel(): void {
    this.showModal = false;
    this.resetForm();
  }

  // 重置表單
  private resetForm(): void {
    this.selectedFile = null;
    this.uploadedFileName = '';
    if (this.fileInput) {
      this.fileInput.nativeElement.value = '';
    }
  }

  // 選擇檔案
  onFileSelected(event: any): void {
    const file: File = event.target.files[0];
    if (file) {
      this.selectedFile = file;
      this.uploadedFileName = file.name;
    }
  }

  // 下載範例檔案
  downloadSampleFile(): void {
    const sampleFileUrl = 'assets/file/ar-bank-stmt-template-fubon.xlsx';
    const link = document.createElement('a');
    link.href = sampleFileUrl;
    link.download = 'ar-bank-stmt-template-fubon.xlsx';
    link.click();
  }

  // 確認上傳
  handleUpload(): void {
    if (!this.selectedFile) {
      this.message.error(this.translate.instant('fubonUpload.selectFile'));
      return;
    }

    // 驗證檔案類型
    const allowedTypes = ['application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 
                         'application/vnd.ms-excel', 
                         'text/csv'];
    if (!allowedTypes.includes(this.selectedFile.type)) {
      this.message.error('Please upload a valid Excel or CSV file');
      return;
    }

    this.isLoading = true;

    const formData = new FormData();
    formData.append('file', this.selectedFile);

    // 使用 WebApiService 上傳檔案
    this.webApiService.PostFormData(URLConst.FubonUpload, formData).subscribe({
      next: (response: any) => {
        this.isLoading = false;
        
        if (response && response.status === 200 && response.body?.status === 1) {
          this.message.success('Upload successful');
          this.showModal = false;
          this.resetForm();
        } else {
          this.message.error(response.message || 'Upload failed');
        }
      },
      error: (error: any) => {
        this.isLoading = false;    
        this.message.error(error?.message || 'Upload failed');
        console.error('Upload error:', error);
      }
    });
  }

  // 觸發檔案輸入
  triggerFileInput(): void {
    if (this.fileInput) {
      this.fileInput.nativeElement.click();
    }
  }
}

