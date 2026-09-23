import { Component, ElementRef, OnInit } from '@angular/core';
import { FormGroup, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { PickerService, ToastService } from 'ng-zorro-antd-mobile';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { FormDetail } from './data-item';
import { dateToString2 } from 'src/app/shared/date';
import { LocalDateTimeService } from 'src/app/shared/service/sharedDataService/localDateTime.service';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-historical-data-mainten',
  templateUrl: './historical-data-mainten.component.html',
  styleUrls: ['./historical-data-mainten.component.css']
})
export class HistoricalDataMaintenComponent implements OnInit {

  userTimeZone: string = '';

  // 日期
  isLoading: boolean = true;
  datevalue: Date | null = null;
  datename = 'please-select-date'; //'請选择日期'
  emplid: string = '';
  cname: string = '';
  companyData: string[] = [];
  pageIndex: number = 1;
  pageSize: number = 999;
  total: any;
  // 查詢條件
  queryParam: any;
  queryForm!: UntypedFormGroup;
  detailTableData: FormDetail[] = [];
  // 受款人
  payeeList = [
    { value: '', label: '', name: '' }
  ]
  payeeId = [{ value: '', label: '', name: '' }];

  payeeName: string = '';
  // stateList: any[] = [
  //   {
  //     label: "All",
  //     value: "",
  //   },
  //   {
  //     label: this.translate.instant('draft'),
  //     value: "T",
  //   },
  //   {
  //     label: this.translate.instant('in-progress'),
  //     // label: "申請中",
  //     value: "P",
  //   },
  //   {
  //     label: this.translate.instant('approved'),
  //     // label: "申請通過",
  //     value: "A",
  //   },
  //   {
  //     label: this.translate.instant('completed'),
  //     value: "AL",
  //   },
  //   {
  //     label: this.translate.instant('rejected'),
  //     value: "R",
  //   },
  //   {
  //     label: this.translate.instant('cancel'),
  //     value: "C",
  //   },
  // ];
  // stateList = [
  //   {
  //     label: "All",
  //     value: "",
  //   },
  //   {
  //     label: this.translate.instant('approved'),
  //     value: "approved",
  //     checked: false
  //   },
  //   {
  //     label: this.translate.instant('posted'),
  //     value: "posted",
  //     checked: false
  //   },
  //   {
  //     label: this.translate.instant('confirmed_posted'),
  //     value: "confirmed_posted",
  //     checked: false
  //   },
  //   {
  //     label: this.translate.instant('pending_payment_approval'),
  //     value: "pending_payment_approval",
  //     checked: false
  //   },
  //   {
  //     label: this.translate.instant('payment_approved'),
  //     value: "payment_approved",
  //     checked: false
  //   }
  // ];
  stateList = [
    {
      label: this.translate.instant('approved'),
      value: "approved",
      checked: false
    },
    {
      label: this.translate.instant('rejected'),
      value: "rejected",
      checked: false
    },
    {
      label: this.translate.instant('posted'),
      value: "posted",
      checked: false
    },
    {
      label: this.translate.instant('confirmed_posted_approved'),
      value: "confirmed_posted_approved",
      checked: false
    },
    {
      label: this.translate.instant('confirmed_posted_rejected'),
      value: "confirmed_posted_rejected",
      checked: false
    },
    {
      label: this.translate.instant('pending_payment_approval'),
      value: "pending_payment_approval",
      checked: false
    },
    {
      label: this.translate.instant('payment_approved'),
      value: "payment_approved",
      checked: false
    }
  ];
  // 卡片樣式
  thumbStyle = {
    width: '32px',
    height: '32px'
  };

  constructor(
    private _picker: PickerService,
    private _element: ElementRef,
    private router: Router,
    private api: ApiRequestService,
    public translate: TranslateService,
    private _toast: ToastService,
    private fb: UntypedFormBuilder,
    private localDateTimeService: LocalDateTimeService,
  ) { }
  ngOnInit(): void {
    this.datevalue = new Date(new Date().getFullYear(), 0, 1); // 0 表示1月
    this.datename = this.currentDateFormat(this.datevalue, 'yyyy-mm-dd');

    this._toast.loading('Loading...', 0);
    this.getSearchPayUserID();
    this.formInitial();

    this.userTimeZone = this.localDateTimeService.getUTCOffset();
    console.log('用戶當前:', this.userTimeZone);
  }

  formInitial(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
    });
  }

  // 日期
  currentDateFormat(date: Date, format: string = 'yyyy-mm-dd HH:MM'): any {
    const pad = (n: number): string => (n < 10 ? `0${n}` : n.toString());
    return format
      .replace('yyyy', pad(date.getFullYear()))
      .replace('mm', pad(date.getMonth() + 1))
      .replace('dd', pad(date.getDate()))
      .replace('HH', pad(date.getHours()))
      .replace('MM', pad(date.getMinutes()))
      .replace('ss', pad(date.getSeconds()));
  }
  onOk(result: Date) {
    this.datename = this.currentDateFormat(result, 'yyyy-mm-dd');
    this.datevalue = result;
    this.queryResultWithParam(true);
  }

  payeeIdChange(value: any) {
    this.payeeName = value[0].value;
    this.queryResultWithParam(true);
  }

  getSearchPayUserID() {
    this.api.getSearchPayNumber().subscribe(res => {
      console.log(res);
      this._toast.hide();
      if (res.status === 200) {
        if (res.body.status == 1) {
          // status为1时抓取
          if (Array.isArray(res.body.data)) {
            this.payeeList = res.body.data.map((item: any) => ({
              value: item.payeeId,
              label: item.payeeId + '/' + item.payeename,
              name: item.payeename
            }));
            this.payeeId = [this.payeeList[0]];
            this.payeeName = this.payeeList[0].value;
            // 这里调用 getCompanyData，并传 emplid
            this.getCompanyData({ userId: this.payeeList[0].value }, () => {
              this.queryResultWithParam(true);
            });
          }
        } else {
          this.getUser();
        }
      }
    },
      error => {
        this._toast.hide();
        console.log(error);
      }
    );
  }

  // 用户
  getUser(e?: any) {
    this.api.getUserInfo(e).subscribe(res => {
      console.log(res);
      this._toast.hide();
      if (res.status === 200) {
        console.log(res.body);
        this.payeeName = res.body.emplid;
        this.emplid = res.body.emplid;
        this.cname = res.body.cname;
        this.payeeList = [
          { value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname, name: res.body.cname },
        ]
        this.payeeId = [{ value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname, name: res.body.cname }];
        // 这里调用 getCompanyData，并传 emplid
        this.getCompanyData({ userId: res.body.emplid }, () => {
          this.queryResultWithParam(true);
        });

      }
    },
      error => {
        this._toast.hide();
        console.log(error);
      }
    );
  }

   getCompanyData(params?: any, callback?: () => void) {
    this.api.getCompany(params).subscribe({
      next: res => {
        if (res.status === 200 && Array.isArray(res.body.data) && res.body.data.length > 0) {
          console.log('公司数据', res.body.data);
          this.companyData = res.body.data.map((item: any) => item.companyCategory);
        } else {
          this.companyData = [];
        }
         if (callback) callback(); // 数据处理完再回调
      },
      error: err => {
        console.log(err);
        this.companyData = [];
          if (callback) callback();
      }
    });
  }

  queryResultWithParam(initial: boolean = false) {
    console.log('--公司数据', this.companyData);
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 999;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: this.currentDateFormat(this.datevalue ?? new Date(), 'yyyy-mm-dd'), //this.datevalue
        enddate: null,
        rno: null,
        payeeid: this.payeeName,
        status: ['approved', 'rejected', 'posted', 'confirmed_posted_approved','confirmed_posted_rejected','pending_payment_approval','payment_approved'], //'confirmed_posted', 'pending_payment', 'paid'
        category: [],
        formcode: ['CASH_1','CASH_X'],
        company: [],
      }
    }
    // 显示加载提示
    this._toast.loading('Loading...', 0);
    this.api.getFormList(this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: FormDetail[] = [];
        res.body.data?.map((o: any) => {
          let statu = o.status;
          let status = this.statusChange(o.status)
          if (o.paymentdate != null && o.paymentdate != "pending payment") {
            status = this.translate.instant('completed');
            statu = "AL";
          }
          if (statu != 'pending_approval' && statu != 'temporary' && statu != 'canceled' && statu != 'future_approval') { //A
            const appliedDateInUserTimezone = this.localDateTimeService.convertToUserTimeZone(new Date(o.cdate));
            const paymentDateInUserTimezone = this.localDateTimeService.convertToUserTimeZone(new Date(o.paymentdate));
            result.push({
              companyCode: o.company,
              rno: o.rno,
              formTypeName: o.formname,
              appliedDept: o.deptid,
              applicant: o.cemplid,
              applicantName: o.cname,
              disabled: false,
              id: 0,
              appliedDate: dateToString2(new Date(appliedDateInUserTimezone)),
              expenseType: o.expname,
              dept: o.expdeptid,
              curr: o.currency,
              actualAmount: o.actamt ? o.actamt.toLocaleString() : '',
              step: o.stepname,
              paymentDate: (o.paymentdate == null || o.paymentdate == "pending payment") ? '' : dateToString2(new Date(paymentDateInUserTimezone)),
              apid: o.apid,
              status: status,
              statu: statu,
              payeeId: o.payeeId,
              payeename: o.payeename,
              invoiceNum: o.invoiceNum,
            });
          }
        });
        this.detailTableData = result;
      }
      this._toast.hide();
    }, error => {
      console.log(error);
      // 请求失败时也关闭加载提示
      this._toast.hide();
    });

  }
  statusChange(value: string): string {
    const matchedState = this.stateList.find(state => state.value === value);
    if (matchedState) {
      this.stateList = this.stateList.map(state => ({
        ...state,
        checked: state.value === value
      }));
      return matchedState.label;
    }
    return "undefined";
  }


  // card點擊事件跳轉詳情
  navigateToDetail(tag: string) {
    console.log('tag:', tag);

    let route = '';
    switch (tag) {
      case 'approved':
        route = 'historical-data-approved';
        break;
      default:
        route = 'historical-data-approved';
    }
    this.router.navigate(['historical-data-query/' + route, tag]);
  }
}
