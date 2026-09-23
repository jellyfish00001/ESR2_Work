import { Component, ElementRef, OnInit, Renderer2 } from '@angular/core';
import { UntypedFormBuilder } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PickerService, StepStatusEnum, ToastService } from 'ng-zorro-antd-mobile';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { dateToEditFormat2, dateToString2, dateToTimeFormat, numberToChinese } from 'src/app/shared/date'
import { SignLogList, GeneralExpenseInfo, HeadData, FileInfo } from 'src/app/pages/historical-data-query/components/historical-data-approved/data-item';
import { Location } from '@angular/common';
import { EnvironmentconfigService } from 'src/app/shared/service/sharedDataService/environmentconfig.service';
import { TranslateService } from '@ngx-translate/core';
import { MessageService } from 'src/app/shared/service/sharedDataService/message.service';
@Component({
  selector: 'app-schedule-assemble-approved',
  templateUrl: './schedule-assemble-approved.component.html',
  styleUrls: ['./schedule-assemble-approved.component.css']
})
export class ScheduleAssembleApprovedComponent implements OnInit {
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
  stateList: any[] = [];
  signLogTableData: SignLogList[] = [];
  message = "";
  showmessage = false;
  isModalSignature = false;
  signatureData: any[] = [];
  constructor(private route: ActivatedRoute,
    private _picker: PickerService,
    private _element: ElementRef,
    private _renderer: Renderer2,
    private api: ApiRequestService,
    private fb: UntypedFormBuilder,
    private router: Router,
    private environment: EnvironmentconfigService,
    public translate: TranslateService,
    private _toast: ToastService,
    private msgService: MessageService,
    private location: Location) { }
  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.tag = params.get('tag');
      console.log('Received tag:', this.tag);
    });
    this.stateList = [
      {
        label: "All",
        value: "",
      },
      {
        label: this.translate.instant('save-state'),
        value: "temporary",
      },
      {
        label: this.translate.instant('signing'),
        value: "pending_approval",
      },
      {
        label: this.translate.instant('approved'),
        value: "approved",
      },
      {
        label: this.translate.instant('reject'),
        value: "rejected",
      },
      {
        label: this.translate.instant('cancel'),
        value: "canceled",
      }
    ];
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
  }

  getRnoInfo() {
    let param = { rno: this.tag };
    // 显示加载提示
    this._toast.loading('Loading...', 0);
    this.api.getFormDetail(param).subscribe((res) => {
      if (res != null && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          console.log(res.body.data);

          let value = res.body.data;
          let headData = value.head;
          let listData = value.detail;
          this.attachmentList = value.file;
          let summaryAtmData = value.amount;
          if (this.head && headData != null) {
            this.head.companyCode = headData.company;
            this.head.applicantName = headData.cname;
            this.head.applicantId = headData.cuser;
            this.head.applicantDate = dateToEditFormat2(new Date(headData.cdate));
            this.head.payeeName = headData.payeename;
            this.head.payeeId = headData.payeeId;
            this.head.rno = headData.rno;
            this.head.deptid = headData.deptid;
            this.head.projectCode = headData.projectcode;
            this.head.file = headData.file;
            this.head.status = headData.status;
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
              // o.invList.forEach((i) => {
              //   if (i.fileurl != null) {
              //     invoiceUrls.push({
              //       url: this.environment.authConfig.appUrl+"/"+i.fileurl,
              //       filename: i.filename,
              //     });
              //   }
              // });

              o.fileList.forEach((i) => {
                if (i.ishead == 'N' && i.status == 'F') {
                  attachmentUrls.push({
                    // url: i.url,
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
                attribDept: o?.deptList?.map((i) => i.deptId).join(',') || '',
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
          // this._toast.success('Load success !!!', 3000);
        }
      } else {
        this._toast.fail('Load failed !!!', 3000);
      }
      this._toast.hide();
    }, error => {
      console.log(error);
      // 请求失败时也关闭加载提示
      this._toast.hide();
    });
  }
  // 获取表单详情的方法，接收一个字符串类型的参数rno
  getFormDetail(rno: string) {
    // 定义请求参数对象，包含分页信息和查询条件
    let param = {
      pageIndex: 1, // 当前页码
      pageSize: 999, // 每页显示的记录数
      data: {
        startdate: null, // 开始日期
        enddate: null, // 结束日期
        rno: rno, // 表单编号
        cemplid: null,
        status: [], // 状态列表
        category: [], // 类别列表
        formcode: [], // 表单代码列表
        company: [], // 公司列表
      }
    }
    // 调用API获取表单列表，并订阅返回的结果
    this.api.getFormList(param).subscribe((res) => {
      // 检查返回结果是否有效
      if (res && res.status === 200 && res.body != null) {
        // 遍历返回的数据
        res.body.data?.map((o: any) => {
          // 如果head对象存在，则更新head对象的状态信息
          if (this.head) {
            this.head.statu = o.status; // 设置状态码
            this.head.status = this.statusChange(o.status); // 转换状态并设置
            // 如果有支付日期，则更新head对象的相关信息
            if (o.paymentdate != null) {
              this.head.paymentdate = o.paymentdate; // 设置支付日期
              // this.head.status = this.translate.instant('completed'); // 设置状态为完成
              // this.head.statu = "AL"; // 设置状态码为AL
            }
            // if (o.status == "C") {
            //   this.head.updateDate= dateToEditFormat2(new Date(o.udate));
            // }
            if (o.status !=='temporary') {//驳回或签核完成 查询签核记录
            this.api.getCurrentFlowList(rno).subscribe((result) => {
              if (result && result.status === 200 && result.body != null) {
                if (result.body?.status == 1 && result.body?.data) {
                  console.log(res.body.data, "res.body.data");
                  result.body.data.map((i: {
                    approveremplid: any; step: any; aassignedemplid: any; approvedate: string | number | Date; status: any; comment: any; aresult: string; aename: any; adate: string | number | Date;
                  }) => {
                    this.signLogTableData.push({
                      step: i.step,
                      signUser: i.aassignedemplid,
                      signDate: (!!i.approvedate && i.approvedate !== '0001-01-01T00:00:00')
                        ? dateToEditFormat2(new Date(i.approvedate))
                        : '',
                      status: i.status,  // == 'A' ? this.translate.instant('signform.status.approval') : (i.aresult == 'R' ? this.translate.instant('signform.status.reject') : ''),
                      remark: i.comment
                    });

                    this.signatureData.push({
                      status:
                        i.status === 'approved'
                          ? StepStatusEnum.FINISH
                          : i.status === 'rejected'
                            ? StepStatusEnum.ERROR
                            : i.status === 'pending_approval'
                              ? StepStatusEnum.PROCESS
                                  : StepStatusEnum.WAIT,
                      // i.status === 'approved'
                      //   ? StepStatusEnum.FINISH
                      //   : i.status === 'rejected'
                      //     ? StepStatusEnum.ERROR
                      //     : i.status === 'posted'
                      //       ? StepStatusEnum.FINISH
                      //       : i.status === 'confirmed_posted_approved'
                      //         ? StepStatusEnum.FINISH
                      //         : i.status === 'confirmed_posted_rejected'
                      //           ? StepStatusEnum.ERROR
                      //           : i.status === 'pending_payment_approval'
                      //             ? StepStatusEnum.PROCESS
                      //             : i.status === 'payment_approved'
                      //               ? StepStatusEnum.FINISH
                      //               : StepStatusEnum.WAIT,
                      title: this.formatStatus(i.status),
                      description: `${i.aassignedemplid || 'Unknown'} ${(!!i.approvedate && i.approvedate !== '0001-01-01T00:00:00') ? dateToEditFormat2(new Date(i.approvedate)) : ''}`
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
                              this.head.signeddate = i.signDate?.substring(0, 10);
                            }
                          }
                        });
                      }
                    }
                    // this.signatureData.push({
                    //   status: i.aresult === 'A'
                    //     ? StepStatusEnum.FINISH
                    //     : (i.aresult === 'R'
                    //       ? StepStatusEnum.ERROR
                    //       : StepStatusEnum.PROCESS),
                    //   title: i.aresult === 'Approve'
                    //     ? 'Finished'
                    //     : (i.aresult === 'Return'
                    //       ? 'Reject'
                    //       : 'In Progress'),
                    //   description: `${i.aename || 'Unknown'} ${i.adate ? dateToEditFormat2(new Date(i.adate)) : 'Invalid Date'}`
                    // });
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

                  //签核记录最后一步放通过或驳回时间，驳回人，驳回原因
                  // if (this.head) {
                  //   if (o.status == "R") {
                  //     this.head.rejectdate = this.signLogTableData[this.signLogTableData.length - 1].signDate;
                  //     this.head.rejectuser = this.signLogTableData[this.signLogTableData.length - 1].signUser;
                  //     this.head.rejectremark = this.signLogTableData[this.signLogTableData.length - 1].remark;
                  //   }
                  //   if (o.status == "A") {
                  //     this.head.signeddate = this.signLogTableData[this.signLogTableData.length - 1].signDate;
                  //   }
                  // }
                }
              }
            });
            }
          }
        });
      }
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
  // 折疊面板
  onChange(event: any) {
    console.log(event);
  }
  back() {
    this.location.back();
  }
  cancel(rno: any) {//取消申請
    this.api.cancel(rno).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.msgService.showMessage(this.translate.instant("common.cancel-success"), "success");
          setTimeout(() => {
            this.location.back();
          }, 1000); // 延迟 1 秒（1000 毫秒）
        } else {
          this.msgService.showMessage(res.body.message, "error");
        }
      }
    });
  }
  reapply(rno: any) {//重新申請
    this.router.navigate(['general-expense'], { queryParams: { rno: rno } });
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
