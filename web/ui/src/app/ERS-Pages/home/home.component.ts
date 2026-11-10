import { Component, ElementRef, HostListener, Injector, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { NzMessageService } from 'ng-zorro-antd/message';
import { CommonService } from 'src/app/shared/service/common.service';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { BaseComponent } from '../base.component';
import { UntypedFormBuilder } from '@angular/forms';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { EnvironmentconfigService } from 'src/app/shared/service/environmentconfig.service';
import { URLConst } from 'src/app/shared/const/url.const';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item';
import { format } from 'date-fns';
import { BehaviorSubject, firstValueFrom } from 'rxjs';
import { ERSConstants } from 'src/app/common/constant';
import { contactTableColumn } from '../bd-contact-window/classes/table-column';
import { Column } from 'exceljs';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
  standalone: false
})


export class HomeComponent extends BaseComponent implements OnInit {
  constructor(injector: Injector) {
    super(injector);
  }

  showFlowModal = false;
  userInfo: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  applicantCompany: string;
  companyList: any[] = [];
  siteITContact: any;
  siteFinaceContact: any;
  toDoListTotal: number = 0;
  appliedTotal: number = 0;
  screenHeight$ = new BehaviorSubject<number>(window.innerHeight);
  @ViewChild('row1') row1!: ElementRef; // 获取 div 的引用
  @ViewChild('row2') row2!: ElementRef; // 获取 div 的引用
  @ViewChild('form') form!: ElementRef; // 获取 div 的引用
  row3Height = 0;
  uberToDoTotal: number = 0;
  accountingToDoTotal: number = 0;
  payToDoTotal: number = 0;
  reverseToDoTotal: number = 0;
  helpDataList: any[] = [];
  announcementDataList: any[] = [];

  showAnnouncementModal = false;
  selectedAnnouncement: any;
  contactList: any[] = [];
  displayContactList: any[] = [];
  listTableColumn = contactTableColumn;
  showContactModal = false;
  public filterVisibility: FilterVisibility;
  public filterValues: FilterValues;
  showPopup = false;
  selectedArea = '';

  async ngOnInit() {
    this.infoForm = this.fb.group({
      companycode: [null],
    });
    this.filterVisibility = this.getFilterVisibility;
    this.filterValues = this.getFilterValues;
    // 轮询等待 userInfo
    let tryCount = 0;
    while (!this.commonSrv.getUserInfo && tryCount < 20) {
      await new Promise(res => setTimeout(res, 200));
      tryCount++;
    }
    this.userInfo = this.commonSrv.getUserInfo;
    await this.getApplyCompany(this.userInfo?.emplid);
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    console.log('current user:', this.userInfo, this.applicantCompany, this.companyList);
    this.QueryToDoList();
    this.queryAppliedWithParam();
    this.queryContactWithParam(true);
    this.queryUberTotal();
    this.queryAccountingTotal();
    this.QueryPaymentToDoTotal();
    this.queryPendingReverseTotal();
    this.getHelpData();
    this.calculateRow3Height();
    let announcement = await this.GetAnnouncementByCompany(this.applicantCompany);
    this.announcementDataList = announcement?.body?.data;
    console.log('this.announcementDataList', this.announcementDataList)
  }

  @HostListener('window:resize', [])
  onResize() {
    this.screenHeight$.next(window.innerHeight);
  }

  //这里通过屏幕高度减去表头以及第一第二行高度得出第三行高度，48是表头的高度
  calculateRow3Height() {
    this.row3Height = window.innerHeight - 48 - this.row1.nativeElement.offsetHeight - this.row2.nativeElement.offsetHeight;
  }

  openFlowModal() {
    this.showFlowModal = true;
  }
  closeFlowModal() {
    this.showFlowModal = false;
  }
  redirectToSignForm(key: string = 'form101') {

    switch (key) {
      case 'form101':
        this.router.navigateByUrl('ers/form101');
        break;
      case 'uber':
        this.router.navigateByUrl('ers/form301');
        break;
      case 'accounting':
        this.router.navigateByUrl('ers/finance-pending-account-list');
        break;
      case 'pay':
        this.router.navigateByUrl('ers/finance-pending-payment-list');
        break;
      case 'reverse':
        this.router.navigateByUrl('ers/finance-pending-reverse-list');
        break;
      default:
        this.router.navigateByUrl('ers/form101');
    }
  }

  redirectToAppliedForm() {
    this.router.navigateByUrl('ers/report-applied-form-query');
  }

  redirectToHelp() {
    this.router.navigateByUrl('ers/help');
  }

  // 查詢 IT 窗口
  queryContactWithParam(initial: boolean = false) {
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }

    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        companyList: [],
      }
    }

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryContactWindowList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.data) {
          this.contactList = res.body.data;
          this.contactList.sort((a, b) => {
            // 如果 a.company 等于当前公司，排在前面
            if (a.company === this.applicantCompany && b.company !== this.applicantCompany) {
              return -1;
            }
            // 如果 b.company 等于当前公司，排在前面
            if (a.company !== this.applicantCompany && b.company === this.applicantCompany) {
              return 1;
            }
            // 其他情况保持原顺序
            return 0;
          });
          this.displayContactList = this.contactList;
          console.log('this.contactList', this.contactList)
          this.siteITContact = res.body.data.find(x => x.rolekey === 'IT');
          this.siteFinaceContact = res.body.data.find(x => x.rolekey === 'Finace');
        }
      }
    });
  }

  /**
   * 获取申请人公司信息
   */
  async getApplyCompany(userId: string) {
    if (!userId) {
      return;
    }
    let companyList: any[] = [];
    await this.service.doGet(
      this.environmentConfig.authConfig.ersUrl + URLConst.QueryCategoryListByUserId, { userId: userId }).toPromise().then((res) => {
        if (res && res.status === 200 && res.body != null) {

          this.companyList = res.body.data?.map(o => o.companyCategory);
          console.log('res.body.data', res.body.data, this.companyList)
          res.body.data?.map((o) => {
            companyList.push({
              companyCategory: o.companyCategory,
              primary: o.primary,
              baseCurrency: o.baseCurrency,
              area: o.area,
              vatrate: o.vatrate,
              companysap: o.companySap,
            });
          });
          if (companyList.length > 0) {
            for (const element of companyList) {
              if (element.primary) {
                this.applicantCompany = element.companyCategory;
                this.selectedArea = element.area;
                break; // 跳出循环
              }
            }
          }
        }
      });
  };


  QueryToDoList() {

    // 组装查询参数
    const queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        rno: null,
        company: null,
        cemplid: null,
        startDate: null,
        endDate: null,
        requirespaperattachment: null // 直接传字符串
      }
    };

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.getSelfPendingList, queryParam).subscribe(
      res => {
        if (res.body.status == 1) {
          // 设置总数（确保不为空）
          this.toDoListTotal = res.body.total || 0;
        }
      }
    ),
      error => {
        // 发生错误时也要关闭加载状态
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
      ;
  }

  queryAppliedWithParam() {
    let today = new Date();
    let startDate = new Date(today.getFullYear(), 0, 1, 0, 0, 0, 0);
    let endDate = new Date(today.getFullYear(), today.getMonth(), today.getDate(), 23, 59, 59, 999);
    // 优化日期格式，避免时区偏移，统一转为字符串
    const formatDateTime = (d: Date) => d ? format(d, "yyyy-MM-dd'T'HH:mm:ss") : null;
    let queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        startdate: formatDateTime(startDate),
        enddate: formatDateTime(endDate),
        rno: null,
        cemplid: this.userInfo?.emplid,
        status: [
          // "temporary",
          "pending_approval",
          "approved",
          // "canceled",
          "posted",
          "returned",
          "confirmed_posted_approved",
          "confirmed_posted_rejected",
          "pending_payment_approval",
          "payment_approved"],
        category: [],
        formcode: [],
        company: this.companyList,
        scenarioTypeName: null,
        paper: []
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryAppliedForm4HomePage, queryParam)
      .subscribe((res) => {
        const records = res.body?.data?.records ?? [];
        if (res.body.status == 1) {
          this.appliedTotal = res.body.total ?? 0;
        }
        else if (res.body.status == 2) {
          this.message.warning(res.body.message);
        }
      });
  }

  queryUberTotal(initial: boolean = false) {
    this.isSpinning = true;
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    let queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        emplid: this.userInfo.emplid,
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.GetUberFormToBeSigned, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status == 1) {
        this.uberToDoTotal = res.body.total;

      }

    }),
      error => {
        // 发生错误时也要关闭加载状态
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      };

    this.isSpinning = false;
  }

  queryAccountingTotal(initial: boolean = false, refreshExpenseTypeFilters: boolean = true) {
    if (initial) {
      this.pageIndex = 1;
    }
    // 保持pageSize由localStorage和分页开关控制，不在此处重置
    let queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        userId: this.userInfo?.emplid,
        expcode: [],
        voucherType: [],
        formcode: [],
        company: [],
        bank: [],
        signAccount: null,
        startdate: null,
        enddate: null,
        rno: null,
        signType: ERSConstants.FlowStep.PostReview,
        scenarioTypeName: null,
        requirespaperattachment: null,
        isByPass: null
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryAccountHeadReport, queryParam).subscribe((res) => {

      if (res && res.status === 200 && res.body != null) {
        this.accountingToDoTotal = res.body.total;
      }
    });
  }

  QueryPaymentToDoTotal(initial: boolean = false): void {
    var queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000
    }
    if (initial) {
      queryParam.pageIndex = 1;
      queryParam.pageSize = 10;
    }
    this.service.Post(URLConst.QueryPageCurrentApproverPaymentList, queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.payToDoTotal = res.body.total;
      }
    }, (error) => {
      // 捕获 HTTP 403 错误
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      } else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
    });
  };

  queryPendingReverseTotal(initial: boolean = false) {
    // 保持pageSize由localStorage和分页开关控制，不在此处重置
    let queryParam = {
      pageIndex: this.pageIndex,
      pageSize: 10000,
      data: {
        userId: this.userInfo?.emplid,
        expcode: [],
        voucherType: [],
        formcode: [],
        company: [],
        bank: [],
        signAccount: null,
        startdate: null,
        enddate: null,
        rno: null,
        signType: ERSConstants.FlowStep.ReverseReview,
        carryStatus: [ERSConstants.PostStatus.Reversing]
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryAccountHeadReport, queryParam).subscribe((res) => {

      if (res && res.status === 200 && res.body != null) {
        this.reverseToDoTotal = res.body.total;
      }
    });
  }

  getHelpData() {
    let company = this.userInfo.company;
    this.service.doGet(URLConst.GetHelpDocument + `?company=${company}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) { this.helpDataList = res.body.data.map(o => { return { name: o.name, url: o.url, path: o.path } }); }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else {
        this.isSpinning = false;
      }
    }),
      error => {
        // 发生错误时也要关闭加载状态
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      };
  }

  download(path: string, url: string) {
    let fileName = path;
    if (!path || !url) {
      this.message.error(this.translate.instant('tips-invalid-url'), { nzDuration: 6000 });
      return;
    }
    let startIdx = path.lastIndexOf('/');
    if (path.length < startIdx + 2) {
      this.message.error(this.translate.instant('tips-invalid-url'));
    }
    else {
      fileName = path.substring(startIdx + 1);
    }
    const a = document.createElement('a');
    document.body.appendChild(a);
    a.setAttribute('style', 'display:none');
    a.setAttribute('target', 'blank');
    a.setAttribute('href', url);
    a.setAttribute('download', fileName);
    a.click();
  }

  showAnnouncement(data: any) {
    this.showAnnouncementModal = true;
    this.selectedAnnouncement = data;
  }
  closeAnnouncement() {
    this.showAnnouncementModal = false;
  }
  showContact() {
    this.showContactModal = true;
  }
  closeContact() {
    this.showContactModal = false;
  }

  public get getFilterVisibility(): FilterVisibility {
    return {
      company: false
    }
  }

  public get getFilterValues(): FilterValues {
    return {
      company: "",
    }
  }

  public filter(): void {
    this.displayContactList = [...this.contactList];
    for (let filterName in this.filterValues) {
      if (this.filterValues[filterName] !== "") {
        this.displayContactList = this.displayContactList.filter((item: Column) =>
          item[filterName]?.toString().toLowerCase().indexOf(this.filterValues[filterName].toLowerCase()) !== -1 &&
          item[filterName]?.toString().toLowerCase().indexOf(this.filterValues[filterName].toLowerCase()) !== undefined
        );
        this.filterVisibility[filterName] = false;
      }
    }
  }

  public filterReset(filterName: keyof FilterValues): void {
    this.filterValues[filterName] = "";
    this.filterVisibility[filterName] = false;
    this.filter();
  }

  async GetAnnouncementByCompany(company: string) {
    return await firstValueFrom(this.service.doGet('/api/report/GetAnnouncementByCompany' + `?company=${company}`, null));
    this.service.doGet('/api/report/GetAnnouncementByCompany' + `?company=${this.applicantCompany}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) { this.helpDataList = res.body.data.map(o => { return { name: o.name, url: o.url, path: o.path } }); }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  showFlowChartImg() {
    if (this.selectedArea === ERSConstants.Area.TW) {
      return 'assets/image/flowchart_tcn.png';
    }
    if (this.selectedArea === ERSConstants.Area.CN) {
      return 'assets/image/flowchart_scn.png';
    }
    if (this.selectedArea !== ERSConstants.Area.TW && this.selectedArea !== ERSConstants.Area.CN) {
      return 'assets/image/flowchart_en.png';
    }
    return 'assets/image/flowchart_tcn.png';
  }
}

export interface FilterVisibility {
  company: boolean;
}

export interface FilterValues {
  company: string;
}
