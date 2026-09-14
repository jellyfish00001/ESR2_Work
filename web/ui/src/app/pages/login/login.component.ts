import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { switchMap } from 'rxjs/operators';
import { AADInitService } from 'src/app/shared/service/aad-init.service';
import { ERSConstants } from 'src/app/common/constant';
import { MsalDynamicService } from 'src/app/shared/service/msal-service';
@Component({
  standalone: false,
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {
  CONSTANT_WORDING = ERSConstants.COPYRIGHT;
  localeID = window.navigator.language;

  constructor(
    private aadInit: AADInitService,
    private router: Router,
    private route: ActivatedRoute,
    private msalDynamic: MsalDynamicService
  ) { }

  ngOnInit() {
  }

  login() {
    // 检查是否有交互在进行
    this.aadInit.login();
  }
}
