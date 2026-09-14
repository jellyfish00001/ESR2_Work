import { Component, Input } from '@angular/core';
import { FileTableColumn } from './classes/table-column';
import { DefaultFile } from './classes/data-item';

@Component({
  standalone: false,
  selector: 'app-button-default-file',
  templateUrl: './button-default-file.component.html',
  styleUrls: ['./button-default-file.component.scss']
})
export class ButtonDefaultFileComponent {
  @Input() allFileList: any[] = [];    // 父元件傳入的文件列表

  filteredTableData: DefaultFile[] = [];
  filteredTableColumns = FileTableColumn;

  showModal: boolean = false;

  // 開啟模態窗的按鈕
  onButtonClick() {
    this.prepareTableData();
    this.showModal = true;
  }

  prepareTableData() {
    this.filteredTableData = this.allFileList.map((detail) => {
      return {
        ...detail,
      };
    });
  }

  // 關閉模態窗
  handleCancel() {
    this.showModal = false;
  }

  generateDownloadUrl(fileUrl: string): string {
    return `../../../assets/file/${fileUrl}`;
  }
}
