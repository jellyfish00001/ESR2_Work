import { Component, ElementRef, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { PickerService, ToastService } from 'ng-zorro-antd-mobile';
import { FormDetail } from 'src/app/pages/historical-data-query/components/historical-data-mainten/data-item';
import { dateToString2 } from 'src/app/shared/date';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-schedule-assemble-mainten',
  templateUrl: './schedule-assemble-mainten.component.html',
  styleUrls: ['./schedule-assemble-mainten.component.css']
})
export class ScheduleAssembleMaintenComponent implements OnInit {
  value: (string | number)[] = [];
  detailTableData: FormDetail[] = [];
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
    // {
    //   label: this.translate.instant('completed'),
    //   value: "AL",
    // },
    // {
    //   label: this.translate.instant('rejected'),
    //   value: "R",
    // },
    // {
    //   label: this.translate.instant('cancel'),
    //   value: "C",
    // },
  ];
  statusValue = [{ value: '', label: 'All' }];
  statusName: string = '';
  queryParam: any;
  queryForm!: UntypedFormGroup;
  emplid: string = '';
  cname: string = '';
  datevalue: Date | null = null;
  pageIndex: number = 1;
  pageSize: number = 999;
  total: any;
  // 受款人
  payeeList = [
    { value: '', label: '' },
    { value: '', label: '' },
  ]
  payeeId = [{ value: '', label: '' }];
  payeeName: string = '';
  costTypeValue = [{ value: '0', label: 'All' }];
  costTypeName: string = 'All';

  // 卡片樣式
  thumbStyle = {
    width: '32px',
    height: '32px'
  };

  constructor(private _picker: PickerService,
    private _element: ElementRef,
    private router: Router,
    private api: ApiRequestService,
    public translate: TranslateService,
    private _toast: ToastService,
    private fb: UntypedFormBuilder) { }
  ngOnInit(): void {
    this.getUser();
    this.formInitial();
  }
  formInitial(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
    });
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
    let status = this.statusName == 'AL' ? ['A'] : [this.statusName];
    if (this.statusName == '') {
      status = ['T','P','A'];
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: null,
        enddate: null,
        rno: null,
        cemplid: this.payeeName,
        status: status,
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
        res.body.data?.forEach((o: any) => {
          let statu = o.status;
          let status = this.statusChange(o.status);
          // console.log(o.paymentdate, "o.paymentdate");
          if (o.paymentdate != null && o.paymentdate !== "pending payment") {
            status = this.translate.instant('completed');
            statu = "AL";
          }
          if (statu == "AL") {//完成的不显示
            // if (o.paymentdate != null && o.paymentdate !== "pending payment") {
            //   result.push({
            //     companyCode: o.company,
            //     rno: o.rno,
            //     formTypeName: o.formname,
            //     appliedDept: o.deptid,
            //     applicant: o.cemplid,
            //     applicantName: o.cname,
            //     disabled: false,
            //     id: 0,
            //     appliedDate: dateToString2(new Date(o.cdate)),
            //     expenseType: o.expname,
            //     dept: o.expdeptid,
            //     curr: o.currency,
            //     actualAmount: o.actamt ? o.actamt.toLocaleString() : '',
            //     step: o.stepname,
            //     paymentDate: (o.paymentdate == null || o.paymentdate == "pending payment") ? '' : dateToString2(new Date(o.paymentdate)),
            //     apid: o.apid,
            //     status: status,
            //     statu: statu,
            //     payeeId: o.payeeId,
            //     payeename: o.payeename,
            //     invoiceNum: o.invoiceNum,
            //   });
            // }
          } else {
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
        // 对 result 数组进行排序，将 statu 等于 'T' 的项放在最前面，不影响原来的顺序
        result.sort((a, b) => {
          if (a.statu === 'T' && b.statu !== 'T') {
            return -1; // a 在 b 前
          } else if (a.statu !== 'T' && b.statu === 'T') {
            return 1; // b 在 a 前
          } else {
            return 0; // 保持原有顺序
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

  statuChange(value: any) {
    console.log(value, 'statuChange');
    this.statusName = value[0].value;
    this.queryResultWithParam(true);
  }
  payeeIdChange(value: any) {
    console.log(value, 'payeeIdChange');
    this.payeeName = value[0].value;
    this.queryResultWithParam(true);
  }
  costTypeChange(value: any) {
    console.log(value, 'costTypeChange');
    this.costTypeName = this.getResult(value);
  }

  // 關於下拉框的值賦值給Brief標籤要顯示的name
  getResult(result: any) {
    this.value = [];
    let temp = '';
    result.forEach((item: any) => {
      this.value.push(item.label || item);
      temp += item.label || item;
    });
    return this.value.map(v => v).join(',');
  }


  // card點擊事件跳轉詳情
  navigateToDetail(rno: string, statu: string) {
    console.log('tag:', rno, statu);

    let route = '';
    switch (statu) {
      case 'T':  // 草稿
        route = 'general-expense';
        break;
      case 'applying':
        route = 'schedule-assemble-applying';
        break;
      case 'approved':
        route = 'schedule-assemble-approved';
        break;
      case 'paid':
        route = 'schedule-assemble-paid';
        break;
      case 'reject':
        route = 'schedule-assemble-reject';
        break;
      case 'cancel':
        route = 'schedule-assemble-cancel';
        break;
      // 其他 case...
      default:
        route = 'schedule-assemble-approved';
    }
    if (statu == 'T') {
      this.router.navigate([route], { queryParams: { rno: rno } });
    } else {
      this.router.navigate(['request-schedule-maintenance/' + route, rno]);
    }
  }
}
