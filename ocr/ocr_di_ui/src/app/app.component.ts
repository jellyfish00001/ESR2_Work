import { Component } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Component({ standalone: false, 

  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.less']
})
export class AppComponent {
  title = 'ocr_di_ui';
  constructor(private translate: TranslateService) {
    this.translate.setDefaultLang('zh');
  }
}
