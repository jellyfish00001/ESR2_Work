import { Component, OnInit, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { ApiService } from 'src/app/shared/service/api.service';
import { UserInfoService } from 'src/app/shared/service/user-info.service';

@Component({ standalone: false, 

  selector: 'app-main-page',
  templateUrl: './main-page.component.html',
  styleUrl: './main-page.component.less'
})
export class MainPageComponent implements OnInit {
  @ViewChild('header', { static: false }) header: any;
  isCollapsed: boolean = false;
  siderWidth = '0';
  private subscription: Subscription = new Subscription();
  constructor(private api: ApiService, private userInfoService: UserInfoService) { }
  async ngOnInit() {}
  ngOnDestroy() {
    this.subscription.unsubscribe();
  }

  closeOrOpenMenuList(data: any) {
    // console.log('手機屏按鈕是否展開\n', data);
    if (data) {
      this.isCollapsed = true;
      this.siderWidth = '0';
    } else {
      this.isCollapsed = false;
      this.siderWidth = '100vw';
    }
  }

  sendMenuCloseStatus(data: any) {
    // console.log('menuList是否展開\n', data);
    /*
      調用pc-header的showMenuList
      解決點擊menu的li以後，
      此時再點擊右上角的按鈕必須點擊2次才有作用的bug
    */
    this.header.showMenuList();
  }
}

