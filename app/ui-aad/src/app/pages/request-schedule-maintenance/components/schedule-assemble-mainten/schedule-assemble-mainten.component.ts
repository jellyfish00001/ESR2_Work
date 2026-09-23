import { Component, ElementRef, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { PickerService, ToastService } from 'ng-zorro-antd-mobile';
import { FormDetail } from 'src/app/pages/historical-data-query/components/historical-data-mainten/data-item';
import { dateToString2 } from 'src/app/shared/date';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { TranslateService } from '@ngx-translate/core';
import { Employee } from 'src/app/shared/dto/base-Dto'

@Component({
  selector: 'app-schedule-assemble-mainten',
  templateUrl: './schedule-assemble-mainten.component.html',
  styleUrls: ['./schedule-assemble-mainten.component.css']
})
export class ScheduleAssembleMaintenComponent implements OnInit {
  value: (string | number)[] = [];
  detailTableData: FormDetail[] = [];
  userInfo: any;

  // stateList1: any[] = [
  //   {
  //     label: this.translate.instant('save-state'),
  //     value: "temporary",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('signing'),
  //     value: "pending_approval",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('approved'),
  //     value: "approved",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('reject'),
  //     value: "rejected",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('cancel'),
  //     value: "canceled",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('posted'),
  //     value: "posted",
  //     // checked: false
  //   },
  //   {
  //     label: this.translate.instant('confirmed_posted'),
  //     value: "confirmed_posted",
  //     // checked: false
  //   },
  // ];


  // stateList2: any[] = [
  //   {
  //     label: "All",
  //     value: "",
  //   },
  //   {
  //     label: this.translate.instant('temporary'),
  //     value: "temporary", //T
  //   },
  //   {
  //     label: this.translate.instant('pending_approval'),
  //     // label: "申請中",
  //     value: "pending_approval", //P
  //   },
  //   {
  //     label: this.translate.instant('cancel'),
  //     // label: "申請通過",
  //     value: "canceled", //C
  //   }
  // ];

  stateList = [
    {
      label: this.translate.instant('save-state'),  //暂存
      value: "temporary",
      checked: false
    },
    {
      label: this.translate.instant('signing'), //签核中
      value: "pending_approval",
      checked: false
    },
    {
      label: this.translate.instant('approved'), // 已核准
      value: "approved",
      checked: false
    },
    {
      label: this.translate.instant('reject'), //駁回
      value: "rejected",
      checked: false
    },
    {
      label: this.translate.instant('cancel'), //取消
      value: "canceled",
      checked: false
    }
  ];
  statusValue = [{ value: '', label: 'ALL' }];
  statusName: string = '';
  queryParam: any;
  queryForm!: UntypedFormGroup;
  emplid: string = '';
  cname: string = '';
  companyData: string[] = [];
  datevalue: Date | null = null;
  pageIndex: number = 1;
  pageSize: number = 999;
  total: any;
  // 受款人
  payeeList = [{ value: '', label: '', name: '' }]
  payeeId = [{ value: '', label: '', name: '' }];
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
    // this.getUser();

    this.api.getEmployeeInfo().subscribe((data: Employee) => {
      this.userInfo = data || null;
    });

    this._toast.loading('Loading...', 0);
    this.formInitial();
    this.getSearchPayUserID();
  }
  formInitial(): void {
    this.queryForm = this.fb.group({
      rno: [null],
      applicantEmplid: [{ value: null, disabled: true }],
    });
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
      this._toast.hide();
      console.log(res);
      if (res.status === 200) {
        console.log(res.body);
        this.payeeName = res.body.emplid;
        this.emplid = res.body.emplid;
        this.cname = res.body.cname;
        this.payeeList = [
          {
            value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname, name: res.body.cname
          }
        ]
        this.payeeId = [{ value: res.body.emplid, label: res.body.emplid + '/' + res.body.cname, name: res.body.cname }];
        // this.queryResultWithParam(true);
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
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 999;
    }
    // console.log('this.statusName',this.statusName);

    let status = (this.statusName == 'ALL' || this.statusName == '') ? ['temporary', 'pending_approval', 'approved', 'rejected', 'canceled'] : [this.statusName];
    // if (this.statusName == '') {
    //   status = ['temporary', 'pending_approval', 'approved', 'rejected', 'canceled'];
    // }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: null,
        enddate: null,
        rno: null,
        // cemplid: this.payeeName,
        payeeid: this.payeeName,
        status: status,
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
        res.body.data?.records.forEach((o: any) => {
          let statu = o.status;
          let status = this.statusChange(o.status);
          console.log(o.paymentdate, "o.paymentdate");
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
        console.log('333333', result);
        // 对 result 数组进行排序，将 statu 等于 'T' 的项放在最前面，不影响原来的顺序
        result.sort((a, b) => {
          if (a.statu === 'temporary' && b.statu !== 'temporary') {  //T
            return -1; // a 在 b 前
          } else if (a.statu !== 'temporary' && b.statu === 'temporary') {
            return 1; // b 在 a 前
          } else {
            return 0; // 保持原有顺序
          }
        });
        this.detailTableData = result;
        this._toast.hide();
      }
    }, error => {
      console.log(error);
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
      case 'temporary':  // 临时
        route = 'general-expense';
        break;
      default:
        route = 'schedule-assemble-approved';
    }
    if (statu == 'temporary') {
      this.router.navigate([route], { queryParams: { rno: rno } });
    } else {
      this.router.navigate(['request-schedule-maintenance/' + route, rno]);
    }
  }
}
