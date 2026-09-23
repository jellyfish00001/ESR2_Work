import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';

@Component({
  selector: 'app-historical-data-query',
  templateUrl: './historical-data-query.component.html',
  styleUrls: ['./historical-data-query.component.css']
})
export class HistoricalDataQueryComponent implements OnInit {
  currentIcon = 'MenuOutlined';
  currentTitle = 'menu.application-history';

  constructor(private router:Router,private route: ActivatedRoute, private cdr: ChangeDetectorRef) {
    this.router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        this.updateIconAndTitle();
      }
    });
  }
  ngOnInit(): void {
    //Called after the constructor, initializing input properties, and the first call to ngOnChanges.
    //Add 'implements OnInit' to the class.

  }
  updateIconAndTitle() {
    if (this.router.url === '/historical-data-query/historical-data-mainten') { // 替换为你的默认首页路径
      this.currentIcon = 'MenuOutlined';
    } else {
      this.currentIcon = 'back2';
    }
  }

  onLeftClick() {
    // 返回上一頁
    // window.history.back();
    this.router.navigate(['../'], { relativeTo: this.route });
  }
}
