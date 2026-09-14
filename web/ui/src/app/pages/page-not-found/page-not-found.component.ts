import { Router } from '@angular/router';
import { Component, OnInit } from '@angular/core';

@Component({
  standalone: false,
  selector: 'app-page-not-found',
  templateUrl: './page-not-found.component.html',
  styleUrls: ['./page-not-found.component.css']
})
export class PageNotFoundComponent implements OnInit {

  constructor(
  ) { }

  ngOnInit() {
  }

  logout() {
    sessionStorage.clear();   // 清除所有session值
    this.clearAllCookie();
  }
  clearAllCookie() {
    const date = new Date();
    date.setTime(date.getTime() - 10000);
    const keys = document.cookie.match(/[^ =;]+(?=\=)/g);
    if (keys) {
      for (let i = keys.length; i--;) {
        document.cookie = keys[i] + '=0; expire=' + date.toUTCString() + '; path=/';
      }
    }
  }
}
