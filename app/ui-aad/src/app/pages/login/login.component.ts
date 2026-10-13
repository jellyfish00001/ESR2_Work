import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AADInitService } from 'src/app/shared/service/sharedDataService/aad-init.service';
import { MsalDynamicService } from 'src/app/shared/utils';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  localeID = window.navigator.language;
  isLoading = false;
  constructor(private aadInit: AADInitService,
    private router: Router,
    private msalDynamic: MsalDynamicService
  ) {

  }

  ngOnInit(): void {
    // this.isLoading = true;
    this.aadInit.initData();
    const msalInstance = this.msalDynamic.getInstance();
    console.log('MSAL instance in LoginComponent:', msalInstance);

    msalInstance.handleRedirectPromise().then(result => {
      console.log('MSAL handleRedirectPromise result:', result);
      if (result && result.account) {
        msalInstance.setActiveAccount(result.account);
        // 这里可以做登录成功后的跳转
        const redirectUrl = sessionStorage.getItem('redirect') || '/home';
        sessionStorage.removeItem('redirect');
        this.router.navigate([redirectUrl]); // 或其它页面
        // this.isLoading = false;
      } else {
        // 没有 result，检查是否已有账号
        const accounts = msalInstance.getAllAccounts();
        console.log('MSAL accounts on no result:', accounts);

        if (accounts.length > 0) {
          msalInstance.setActiveAccount(accounts[0]);
          this.router.navigate(['/home']);
        }
      }
    });
  }
  login() {
    // this.isLoading = true;
    this.aadInit.login();
  }

}
