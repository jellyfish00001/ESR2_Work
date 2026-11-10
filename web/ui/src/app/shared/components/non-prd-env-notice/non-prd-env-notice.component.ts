import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TranslateModule } from '@ngx-translate/core';
import { ConfigLoaderService } from 'src/app/shared/service/config-loader-service';
import { FubonUploadComponent } from '../common/fubon-upload/fubon-upload.component';

@Component({
  standalone: true,
  selector: 'app-non-prd-env-notice',
  imports: [CommonModule, TranslateModule, FubonUploadComponent],
  templateUrl: './non-prd-env-notice.component.html',
  styleUrls: ['./non-prd-env-notice.component.scss']
})
export class NonPrdEnvNoticeComponent implements OnInit {
  showNotice = false;
  envLabel = 'DEV';
  prdUrl = 'https://ers.wistron.com';

  constructor(private readonly configLoader: ConfigLoaderService) { }

  ngOnInit(): void {
    const config = this.configLoader.getConfig();
    const env = (config?.env || 'DEV').toString();

    this.envLabel = env;
    this.showNotice = env.toUpperCase() !== 'PRD';

    if (config?.prdUrl) {
      this.prdUrl = config.prdUrl;
    }
  }
}
