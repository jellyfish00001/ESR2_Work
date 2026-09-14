import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';

@Component({
  selector: 'app-request-schedule-maintenance',
  templateUrl: './request-schedule-maintenance.component.html',
  styleUrls: ['./request-schedule-maintenance.component.css']
})
export class RequestScheduleMaintenanceComponent implements OnInit {
  currentIconName = 'MenuOutlined';
  currentTitle = 'menu.progress-tracking';

  constructor(private router:Router,private route: ActivatedRoute, private cdr: ChangeDetectorRef) {
    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        this.updateIconAndTitle();
      }
    });
  }
  // ngAfterViewInit(): void {
  //   this.updateIconAndTitle();
  // }
  ngOnInit(): void {
    // this.currentIconName = 'MenuOutlined';
  }



  updateIconAndTitle() {
    console.log('updateIconAndTitle', this.router.url);

    // 判断是否在默认首页
    if (this.router.url === '/request-schedule-maintenance/schedule-assemble-maintenance') { // 替换为你的默认首页路径
      this.currentIconName = 'MenuOutlined';
      // this.currentTitle = '一般費用申請';
    } else {
      console.log('updateIconAndTitle');

      this.currentIconName = 'back2';
      // this.currentTitle = '返回';
    }
    // this.cdr.markForCheck();
  }




  onLeftClick() {
    // 返回上一頁
    window.history.back();
  }
}
