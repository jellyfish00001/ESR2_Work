import { Component, ElementRef, OnInit, Renderer2 } from '@angular/core';
import { UntypedFormBuilder } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { PickerService, StepStatusEnum, ToastService } from 'ng-zorro-antd-mobile';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { FileInfo, GeneralExpenseInfo, HeadData, SignLogList } from './data-item';
import { dateToEditFormat2, dateToString2, dateToTimeFormat, numberToChinese } from 'src/app/shared/date';
import { EnvironmentconfigService } from 'src/app/shared/service/sharedDataService/environmentconfig.service';
import { TranslateService } from '@ngx-translate/core';
import { LocalDateTimeService } from 'src/app/shared/service/sharedDataService/localDateTime.service';

@Component({
  selector: 'app-historical-data-approved',
  templateUrl: './historical-data-approved.component.html',
  styleUrls: ['./historical-data-approved.component.css']
})
export class HistoricalDataApprovedComponent implements OnInit {
  tag: string | null = null;

  // 折疊面板
  head: HeadData | undefined;
  detailTableData: GeneralExpenseInfo[] = [];
  exTotalWarning: any[] = [];
  accordions: Array<any> = [];
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  fileList: any[] = [];
  activeKey: any = [0, 1]; // 預設展開的面板(当前激活 tab 面板的 key)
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

  signTableData: SignLogList[] = [];
  signLogTableData: SignLogList[] = [];
  isModalSignature = false;
  signatureData: any[] = [];
  constructor(private route: ActivatedRoute,
    private _picker: PickerService,
    private _element: ElementRef,
    private _renderer: Renderer2,
    private api: ApiRequestService,
    private environment: EnvironmentconfigService,
    public translate: TranslateService,
    private _toast: ToastService,
    private localDateTimeService: LocalDateTimeService,
    private fb: UntypedFormBuilder) { }
  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.tag = params.get('tag');
      console.log('Received tag:', this.tag);
    });
    this.head = {
      companyCode: '',
      applicantName: '',
      applicantId: '',
      applicantDate: '',
      payeeName: '',
      payeeId: '',
      rno: '',
      deptid: '',
      projectCode: '',
      status: '',
      statu: '',
      paymentdate: '',
      signeddate: '',
      rejectdate: '',
      rejectuser: '',
      rejectremark: '',
      updateDate: '',
      file: null,
    };
    this.getRnoInfo();
    // this.api.getCurrentFlowList('C25101000496').subscribe((result) => {
    //   console.log('历史', result);
    //   let status = ['approved', 'rejected', 'posted', 'confirmed_posted_approved', 'confirmed_posted_rejected', 'pending_payment_approval', 'payment_approved'];
    //   if (result && result.status === 200 && result.body != null) {
    //     if (result.body?.status == 1 && result.body?.data) {
    //       console.log(result.body.data, "res.body.data");
    //       result.body.data.map((i: any) => {
    //         this.signLogTableData.push({
    //           step: i.step,
    //           signUser: i.aassignedemplid,
    //           signDate: dateToEditFormat2(new Date(i.approvedate)),
    //           status: i.status,  // == 'A' ? this.translate.instant('signform.status.approval') : (i.aresult == 'R' ? this.translate.instant('signform.status.reject') : ''),
    //           remark: i.comment
    //         });
    //         this.signatureData.push({
    //           status:
    //             i.status === 'approved'
    //               ? StepStatusEnum.FINISH
    //               : i.status === 'rejected'
    //                 ? StepStatusEnum.ERROR
    //                 : i.status === 'posted'
    //                   ? StepStatusEnum.FINISH
    //                   : i.status === 'confirmed_posted_approved'
    //                     ? StepStatusEnum.FINISH
    //                     : i.status === 'confirmed_posted_rejected'
    //                       ? StepStatusEnum.ERROR
    //                       : i.status === 'pending_payment_approval'
    //                         ? StepStatusEnum.PROCESS
    //                         : i.status === 'payment_approved'
    //                           ? StepStatusEnum.FINISH
    //                           : StepStatusEnum.WAIT,

    //           title: i.status === 'approved'
    //             ? 'Finished'
    //             : i.status === 'rejected'
    //               ? 'Reject'
    //               : i.status === 'posted'
    //                 ? 'Finished'
    //                 : i.status === 'confirmed_posted_approved'
    //                   ? 'Finished'
    //                   : i.status === 'confirmed_posted_rejected'
    //                     ? 'Reject'
    //                     : i.status === 'pending_payment_approval'
    //                       ? 'In Progress'
    //                       : i.status === 'payment_approved'
    //                         ? 'Finished'
    //                         : 'Waiting',
    //           description: `${i.aassignedemplid || 'Unknown'} ${i.approvedate ? dateToEditFormat2(new Date(i.approvedate)) : 'Invalid Date'}`
    //         });
    //       });
    //       this.signLogTableData = [...this.signLogTableData];
    //       this.signatureData = [...this.signatureData];
    //       console.log(this.signatureData, "signatureData");

    //     }
    //   }
    // });
  }

  getRnoInfo() {
    let param = { rno: this.tag };
    // 显示加载提示
    this._toast.loading('Loading...', 0);
    this.api.getFormDetail(param).subscribe((res) => {
      console.log('表单详情', res);

      if (res != null && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          console.log(res.body.data);

          let value = res.body.data;
          let headData = value.head;
          let listData = value.detail;
          this.attachmentList = value.file;
          let summaryAtmData = value.amount;
          if (this.head && headData != null) {
            // const appliedDateInUserTimezone = this.localDateTimeService.convertToUserTimeZone(new Date(headData.cdate));

            this.head.companyCode = headData.company;
            this.head.applicantName = headData.cname;
            this.head.applicantId = headData.cuser;
            this.head.applicantDate = dateToEditFormat2(new Date(headData.cdate)); // dateToString2(new Date(appliedDateInUserTimezone))
            this.head.status = headData.status;
            this.head.payeeName = headData.payeename;
            this.head.payeeId = headData.payeeId;
            this.head.rno = headData.rno;
            this.head.deptid = headData.deptid;
            this.head.projectCode = headData.projectcode;
            this.head.file = headData.file;
            this.getFormDetail(headData.rno);
          }
          if (listData != null) {
            let exInfoList: any = [];
            listData.map((o: { fileList: any[]; invList: any[]; deptList: any[]; amount1: number; baseamt: number; advancerno: any; expcode: any; expname: any; location: any; city: any; rdate: string | number | Date; cartype: any; journey: any; summary: any; gotime: string | number | Date; backtime: string | number | Date; currency: any; rate: any; seq: any; amount: any; assignment: any; taxexpense: any; }) => {
              let fileList = o.fileList
                .filter((f) => f.ishead == 'N' && f.status != 'F')
                .sort((a, b) => b.item - a.item)
                .map((f) => {
                  return {
                    id: f.seq,
                    uid: f.item.toString(),
                    name: f.filename,
                    filename: f.tofn,
                    status: 'done',
                    url: f.url,
                    type: f.filetype,
                    originFileObj: null,
                    category: f.category,
                    invno: f.invoiceno,
                  };
                });
              let attachList = o.fileList
                .filter((f) => f.ishead == 'N' && f.status == 'F')
                .sort((a, b) => b.item - a.item)
                .map((f) => {
                  return {
                    id: f.seq,
                    uid: '',
                    name: f.filename,
                    filename: f.tofn,
                    status: 'done',
                    url: f.url,
                    type: f.filetype,
                    category: f.category,
                    source: '',
                    originFileObj: null,
                  };
                });
              let selfTaxAmt = 0;
              o.invList.forEach((i) => {
                if (i.expcode != null && i.expcode != '') {
                  this.exTotalWarning.push(i.expcode);
                }
                if (i.undertaker == 'self') {
                  selfTaxAmt += i.taxloss;
                }
              });
              o.deptList.forEach((i) => {
                i.amount = Number((o.amount1 * i.percent * 0.01).toFixed(2));
                i.baseamount = Number((o.baseamt * i.percent * 0.01).toFixed(2));
              });
              let invoiceUrls: FileInfo[] = [];
              let attachmentUrls: FileInfo[] = [];
              console.log(o.fileList, "fileList");
              o.fileList.forEach((i) => {
                if (i.ishead == 'N' && i.status == 'F') {
                  attachmentUrls.push({
                    url: this.environment.authConfig.appUrl + "/ERS/GetImage/" + i.url,
                    filename: i.filename,
                  });
                } else {
                  invoiceUrls.push({
                    url: this.environment.authConfig.appUrl + "/ERS/GetImage/" + i.url,
                    filename: i.filename,
                  });
                }
              });
              console.log(invoiceUrls, "invoiceUrls");
              console.log(attachmentUrls, "attachmentUrls");
              let index = 1;
              this.detailTableData.push({
                title: this.translate.instant('receipt') + ' ' + `${this.translate.instant('common.' + numberToChinese(index++))}`,
                advanceRno: o.advancerno,
                scene: o.expcode,
                sceneName: o.expname,
                attribDept: o.deptList.map((i) => i.deptId).join(','),
                attribDeptList: o?.deptList || [],
                startingPlace: o.location,
                cityOnBusiness: o.city,
                feeDate: dateToString2(new Date(o.rdate)),
                carType: o.cartype,
                carTypeName: '',
                kil: o.journey,
                summary: o.summary,
                startingTime: dateToTimeFormat(new Date(o.gotime)),
                backTime: dateToTimeFormat(new Date(o.backtime)),
                curr: o.currency,
                expenseAmt: o.amount1,
                exchangeRate: o.rate,
                toLocalAmt: o.baseamt,
                attachList: attachList,
                fileList: fileList,
                // 安全处理 o.invList 数据，确保始终为数组
                invoiceDetailList: Array.isArray(o?.invList) && o.invList.length > 0 ? o.invList : [{ invtype: 'N/A', invno: 'N/A', invcode: 'N/A' }],
                fileCategory: attachList.length > 0 ? attachList[0].category : null,
                id: o.seq,
                disabled: false,
                selfTaxAmt: selfTaxAmt,
                actualAmt: o.amount,
                whiteRemark: o.assignment,
                taxexpense: o.taxexpense,
                invoiceUrls: invoiceUrls,
                attachmentUrls: attachmentUrls,
              });
            });
            console.log(this.detailTableData, "this.detailTableData");
            this.detailTableData = this.detailTableData.sort((a, b) => a.id - b.id);
            this.detailTableData = [...this.detailTableData];
          }
          console.log(this.head);
        } else {
          // this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        // this.message.error(
        //   res.message ?? this.translate.instant('server-error'),
        //   { nzDuration: 6000 }
        // );
      }
      // 请求失败时也关闭加载提示
      this._toast.hide();
    }, error => {
      console.log(error);
      // 请求失败时也关闭加载提示
      this._toast.hide();
    });
  }
  getFormDetail(rno: string) {
    let param = {
      pageIndex: 1,
      pageSize: 10,
      data: {
        startdate: null,
        enddate: null,
        rno: rno,
        cemplid: null,
        status: [],
        category: [],
        formcode: [],
        company: [],
      }
    }
    this.api.getFormList(param).subscribe((res) => {
      console.log('单据列表', res);
      if (res && res.status === 200 && res.body != null) {
        console.log('历史123', res.body.data);
        res.body.data?.map((o: any) => {
          if (this.head) {
            this.head.statu = o.status;
            // this.head.status = o.status;
            this.head.status = this.statusChange(o.status);
            if (o.paymentdate != null) {
              this.head.paymentdate = o.paymentdate;
              // this.head.status = this.translate.instant('completed'); //已完成
              // this.head.statu = "completed";
            }
            // if (o.status == "rejected" || o.status == "approved" || o.status == "posted") {//驳回或签核完成 查询签核记录
            this.api.getCurrentFlowList(rno).subscribe((result) => {
              if (result && result.status === 200 && result.body != null) {
                if (result.body?.status == 1 && result.body?.data) {
                  console.log(result.body.data, "res.body.data");
                  result.body.data.map((i: {
                    approveremplid: any; step: any; aassignedemplid: any; approvedate: string | number | Date; status: any; comment: any; aresult: string; aename: any; adate: string | number | Date;
}) => {
                    this.signLogTableData.push({
                      step: i.step,
                      signUser: i.aassignedemplid,
                      signDate: i.approvedate !== '0001-01-01T00:00:00' ? dateToEditFormat2(new Date(i.approvedate)) : '',
                      status: i.status,  // == 'A' ? this.translate.instant('signform.status.approval') : (i.aresult == 'R' ? this.translate.instant('signform.status.reject') : ''),
                      remark: i.comment
                    });
                    this.signatureData.push({
                      status:
                        i.status === 'approved'
                          ? StepStatusEnum.FINISH
                          : i.status === 'rejected'
                            ? StepStatusEnum.ERROR
                            : i.status === 'posted'
                              ? StepStatusEnum.FINISH
                              : i.status === 'confirmed_posted_approved'
                                ? StepStatusEnum.FINISH
                                : i.status === 'confirmed_posted_rejected'
                                  ? StepStatusEnum.ERROR
                                  : i.status === 'pending_payment_approval'
                                    ? StepStatusEnum.PROCESS
                                    : i.status === 'payment_approved'
                                      ? StepStatusEnum.FINISH
                                      : StepStatusEnum.WAIT,
                      title: this.formatStatus(i.status),

                      // title: i.status === 'approved'
                      //   ? 'Finished'
                      //   : i.status === 'rejected'
                      //     ? 'Reject'
                      //     : i.status === 'posted'
                      //       ? 'Finished'
                      //       : i.status === 'confirmed_posted_approved'
                      //         ? 'Finished'
                      //         : i.status === 'confirmed_posted_rejected'
                      //           ? 'Reject'
                      //           : i.status === 'pending_payment_approval'
                      //             ? 'In Progress'
                      //             : i.status === 'payment_approved'
                      //               ? 'Finished'
                      //               : 'Waiting',
                      description: `${i.aassignedemplid || 'Unknown'} ${i.approvedate !== '0001-01-01T00:00:00' ? dateToEditFormat2(new Date(i.approvedate)) : ''}`
                    });
                    if (this.head) {
                      if (o.status == "rejected") {
                        this.signLogTableData.forEach((i) => {
                          if (i.status == "rejected") {
                            if (this.head) {
                              this.head.rejectdate = i.signDate?.substring(0, 10);
                              this.head.rejectuser = i.signUser;
                              this.head.rejectremark = i.remark;
                            }
                          }
                        });
                      }
                      if (o.status == "approved") {
                        this.signLogTableData.forEach((i) => {
                          if (i.status == "approved") {
                            if (this.head) {
                              const DateTimeTmp = i.signDate
                              ? this.localDateTimeService.convertToUserTimeZoneString(new Date(i.signDate))
                              : this.localDateTimeService.convertToUserTimeZoneString(new Date());
                              this.head.signeddate = DateTimeTmp;
                            }
                          }
                        });
                      }
                    }
                  });
                  this.signLogTableData = [...this.signLogTableData];
                  this.signatureData = [...this.signatureData];
                  // let index = 1;
                  // result.body.data.signProcess.forEach((i: { stepname: any; approval: any; adate: string | number | Date; status: any; aremark: any; }) => {
                  //   if (i.status == 'P') {
                  //     this.signatureData.push({
                  //       status: index == 1 ? StepStatusEnum.PROCESS : StepStatusEnum.WAIT,
                  //       title: index == 1 ? 'In Progress' : 'Waiting',
                  //       description: i.approval
                  //     });
                  //     index++;
                  //   }
                  // });
                  // this.signatureData = [...this.signatureData];
                  console.log(this.signatureData, "signatureData");
                  //签核记录最后一步放通过或驳回时间，驳回人，驳回原因
                  // if (this.head) {
                  //   console.log(o);

                  //   if (o.status == "rejected") {
                  //     this.head.rejectdate = dateToEditFormat2(o.approvedate);
                  //     this.head.rejectuser = o.aassignedemplid;
                  //     this.head.rejectremark = o.comment;
                  //     // this.head.rejectdate = dateToEditFormat2(new Date(this.signLogTableData[this.signLogTableData.length - 1].signDate));
                  //     // this.head.rejectuser = this.signLogTableData[this.signLogTableData.length - 1].signUser;
                  //     // this.head.rejectremark = this.signLogTableData[this.signLogTableData.length - 1].remark;
                  //   }
                  //   if (o.status == "approved") {
                  //     this.head.signeddate = dateToEditFormat2(o.approvedate);
                  //   }
                  // }
                }
              }
            });
            // }
          }
        });
      }
    });
  }

  // 这里是计算head里的status显示值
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
  // 折疊面板
  onChange(event: any) {
    console.log(event);
  }
  showSign() {
    this.isModalSignature = true;
  }

  onClose(): void {
    this.isModalSignature = false;
  }

  // 先将value去下划线并每个单词首字母大写
  formatStatus = (val: string) => {
    return val.split('_').map(word => word.charAt(0).toUpperCase() + word.slice(1)).join(' ');
  };
}
