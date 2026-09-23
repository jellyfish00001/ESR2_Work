import { Component, OnInit } from '@angular/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { AADInitService } from '../shared/service/aad-init.service';

@Component({
  standalone: false,
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.scss'],
})
export class LayoutComponent implements OnInit {
  dataReady = false;
  public userName: any;
  public userId: any;
  constructor(private aadInit: AADInitService, private commonSrv: CommonService) { }

  ngOnInit() {
    this.aadInit.dataReady$.subscribe(ready => {
      this.dataReady = ready;
    });
    if (localStorage.getItem('intranet') == null) {
      this.commonSrv.getNetWorkStatus();
    }
    if (localStorage.getItem('userInfo') == null || JSON.parse(localStorage.getItem('userInfo')).emplid != this.userId) {
      this.commonSrv.getEmployeeInfo();
    }
  }
}
