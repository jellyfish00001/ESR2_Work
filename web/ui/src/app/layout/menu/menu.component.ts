import { Component, OnInit } from '@angular/core';
import { LayoutService } from '../layout.service';
import { NavigationEnd, Router } from '@angular/router';
import { filter, take, takeUntil } from 'rxjs/operators';
import { UntilDestroy, untilDestroyed } from '@ngneat/until-destroy';
import lodashEach from 'lodash-es/each';
import lodashFind from 'lodash-es/find';
import lodashIncludes from 'lodash-es/includes';
import { TranslateService } from '@ngx-translate/core';
import { MenusService } from 'src/app/shared/service/menus.service';
@UntilDestroy()
@Component({
  standalone: false,
  selector: 'app-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.scss']
})
export class MenuComponent implements OnInit {

  currentPageName: string;

  menu: any
  constructor(
    private router: Router,
    public layoutService: LayoutService,
    public menusService: MenusService,
    public translate: TranslateService,
  ) {

    // 訂閱路由事件，以便在每次導航結束時更新路由信息
    this.router.events
      .pipe(
        filter((event: any) => event instanceof NavigationEnd),
        untilDestroyed(this)
      )
      .subscribe(() => {
        this.isSubMenuOpen(this.router.url);
        this.changeCurrentPageName();
      });
  }
  ngOnInit(): void {
    // 确保菜单数据加载完成后调用
    this.menusService.menusBS$
      .pipe(
        // take(1),// 只订阅一次
        untilDestroyed(this)
      )
      .subscribe((menus) => {
        if (menus && menus.length > 0) {
          this.changeCurrentPageName();
          this.isSubMenuOpen(this.router.url);
        }
      });
  }

  changeCurrentPageName() {
    let _this = this;
    // 如果当前路由是根路径，设置 currentPageName 为空
    if (_this.router.url === '/') {
      this.currentPageName = '';
      return;
    }
    // 只比對路徑，忽略 query（防呆：避免取 split 後 [0] 為 undefined）
    const pathWithQuery = _this.router.url?.slice(1) ?? '';
    const pathParts = pathWithQuery.split('?');
    const pathOnly = pathParts.length > 0 ? pathParts[0] : pathWithQuery;

    lodashFind(this.menusService.menus, function iter(menuItem) {
      if (menuItem.url === pathOnly) {
        // 忽略 menu.ar-payment-slip，由頁面自行決定標題
        if (menuItem.title === 'menu.ar-payment-slip') {
          _this.currentPageName = menuItem.titlesec;
        }
        else {
          _this.currentPageName = menuItem.title;
        }
        return;
      }
      return lodashFind(menuItem.children, iter);
    });
  }

  // 判斷是否有開啟子選單 並 設定openSubMenu屬性
  isSubMenuOpen(subMenuRouterLink: string) {
    let menus = this.menusService.menus;
    const currentUrl = subMenuRouterLink.slice(1); // 去掉第一个斜杠
    lodashEach(menus, function iter(menuItem) {
      // 检查子菜单是否匹配
      if (menuItem.children && menuItem.children.length > 0) {
        const childMatch = lodashFind(menuItem.children, (child) => lodashIncludes(currentUrl, child.url));
        if (childMatch) {
          // 设置父菜单的状态
          menuItem.open = true;
          menuItem.selected = true;
          // 同步更新子菜单的状态
          lodashEach(menuItem.children, (child) => {
            if (currentUrl === child.url) {
              // 只更新匹配的子菜单
              child.open = true;
              child.selected = true;
            } else {
              child.open = false;
              child.selected = false;
            }
          });
        } else {
          menuItem.open = false;
          menuItem.selected = false;
          // 同步更新子菜单的状态
          lodashEach(menuItem.children, (child) => {
            child.open = menuItem.open;
            child.selected = menuItem.selected;
          });
        }
        // 递归处理子菜单
        lodashEach(menuItem.children, iter);
      }
    });

  }

  checkClick(e: KeyboardEvent, menu: any) {
    // only left click should prevent default
    if (false === e.ctrlKey) {
      e.preventDefault();
    }
  }



}
