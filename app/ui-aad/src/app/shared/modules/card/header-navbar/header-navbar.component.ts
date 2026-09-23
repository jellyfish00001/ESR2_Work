import { Component, Input, OnInit, SimpleChanges } from '@angular/core';
import { Location } from '@angular/common';
@Component({
  selector: 'app-header-navbar',
  templateUrl: './header-navbar.component.html',
  styleUrls: ['./header-navbar.component.css']
})
export class HeaderNavbarComponent implements OnInit {
  showTitle=false;

  // @Input() iconTemplate!: TemplateRef<any>;

  @Input() iconName!: string;
  @Input() title: string = '';
  constructor(private location: Location) { }

  ngOnInit() {
  }
  ngOnChanges(changes: SimpleChanges): void {
    this.iconName = changes['iconName'].currentValue;
  }
  onLeftClick() {
    // 返回上一頁
    // window.history.back();
    this.location.back();
  }
  searchBar() {
    console.log('searchBar');
    this.showTitle = !this.showTitle;
  }
}
