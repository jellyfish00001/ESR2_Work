import { Component, ElementRef, OnInit } from '@angular/core';
import { FormGroup, UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { PickerService, ToastService } from 'ng-zorro-antd-mobile';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { FormDetail } from './data-item';
import { dateToString2 } from 'src/app/shared/date';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-historical-data-mainten',
  templateUrl: './historical-data-mainten.component.html',
  styleUrls: ['./historical-data-mainten.component.css']
})
export class HistoricalDataMaintenComponent implements OnInit {

  // 日期
  isLoading: boolean = true;
  datename = 'please-select-date'; //'請选择日期'
  emplid: string = '';
  cname: string = '';
  datevalue: Date | null = null;
  pageIndex: number = 1;
  pageSize: number = 999;
  total: any;
  // 查詢條件
  queryParam: any;
  queryForm!: UntypedFormGroup;
  detailTableData: FormDetail[] = [];
  // 受款人
  payeeList = [
    { value: '', label: '' },
    { value: '', label: '' },
  ]
  payeeId = [{ value: '', label: '' }];
  payeeName: string = '';
  stateList: any[] = [
    {
      label: "All",
      value: "",
    },
    {
      label: this.translate.instant('draft'),
      value: "T",
    },
    {
      label: this.translate.instant('in-progress'),
      // label: "申請中",
      value: "P",
    },
    {
      label: this.translate.instant('approved'),
      // label: "申請通過",
      value: "A",
    },
    {
      label: this.translate.instant('completed'),
      value: "AL",
    },
    {
      label: this.translate.instant('rejected'),
      value: "R",
    },
    {
      label: this.translate.instant('cancel'),
      value: "C",
    },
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
    private fb: UntypedFormBuilder
  ) { }
  ngOnInit(): void {
    //Called after the constructor, initializing input properties, and the first call to ngOnChanges.
    //Add 'implements OnInit' to the class.
    this.getUser();
    this.formInitial();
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

  // 用户
  getUser(e?: any) {
    this.api.getUserInfo(e).subscribe(res => {
      console.log(res);
      if (res.status === 200) {
        console.log(res.body);
        this.payeeName = res.body.emplid;
        this.emplid = res.body.emplid;
        this.cname = res.body.cname;
        this.payeeList = [
          { value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname },
        ]
        this.payeeId = [{ value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname }];
        this.queryResultWithParam(true);
      }
    },
      error => {
        console.log(error);
      }
    );
  }

  queryResultWithParam(initial: boolean = false) {
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 999;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: this.datevalue,
        enddate: null,
        rno: null,
        cemplid: this.payeeName,
        status: ['C', 'R', 'A'],
        category: [],
        formcode: ['CASH_1'],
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
          if (statu!='A') {
            result.push({
              companyCode: o.company,
              rno: o.rno,
              formTypeName: o.formname,
              appliedDept: o.deptid,
              applicant: o.cemplid,
              applicantName: o.cname,
              disabled: false,
              id: 0,
              appliedDate: dateToString2(new Date(o.cdate)),
              expenseType: o.expname,
              dept: o.expdeptid,
              curr: o.currency,
              actualAmount: o.actamt ? o.actamt.toLocaleString() : '',
              step: o.stepname,
              paymentDate: (o.paymentdate == null || o.paymentdate == "pending payment") ? '' : dateToString2(new Date(o.paymentdate)),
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
      case 'paid':
        route = 'historical-data-paid';
        break;
      case 'reject':
        route = 'historical-data-reject';
        break;
      case 'cancel':
        route = 'historical-data-cancel';
        break;
      // 其他 case...
      default:
        route = 'historical-data-approved';
    }
    this.router.navigate(['historical-data-query/' + route, tag]);
  }
}
