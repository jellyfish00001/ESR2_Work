import { finalize, takeUntil } from 'rxjs/operators';
import { DatePipe } from '@angular/common';
import { Component, ElementRef, OnInit, Renderer2, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PickerService, ToastService } from 'ng-zorro-antd-mobile';
import { catchError, Subscription,Subject, forkJoin, throwError, of } from 'rxjs';
import { ApiRequestService } from 'src/app/shared/service/api/apiRequest.service';
import { CommonService } from 'src/app/shared/service/sharedDataService/common.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { AuthService } from 'src/app/shared/service/sharedDataService/auth.service';
import { Guid } from 'guid-typescript';
import { TranslateService } from '@ngx-translate/core';
import { MessageService } from 'src/app/shared/service/sharedDataService/message.service';
import { ActivatedRoute, Router } from '@angular/router';
import { dateToString } from 'src/app/shared/date';
@Component({
  selector: 'app-general-expense',
  templateUrl: './general-expense.component.html',
  styleUrls: ['./general-expense.component.css'],
  providers: [DatePipe]
})
export class GeneralExpenseComponent implements OnInit {
  rno: any = '';
  iconName = 'MenuOutlined';
  currentTitle = 'menu.general-expense-application';
  userInfo: any;
  applicantInfo: any;
  registerForm: FormGroup = new FormGroup({});
  subBtn = false;
  saveBtn = false;
  isShowProCode = false;
  projectCodeList: any[] = [];

  value: (string | number)[] = [];

  // 公司
  companyData: (string | number)[] = [];
  companyValue: any;
  companyName = '請选择';

  // 費用归属部门
  costdeptid: string | undefined;
  expenseDepartData: any[] = [];
  isShowExpDepart = false; // 是否显示费用归属部门下拉框

  // 費用類型
  expenseTypeData: any = [];

  // 憑證類型
  // certificateTypeData: any[] = [];
  // 日期
  datename = '請选择日期';


  // 幣別
  currType = ''; //初始币别
  currTypechange = ''; //切换币别

  currencyData = [];
  // 幣別汇率
  exchangeRate = 1;
  taxRate: number = 0.25;

  // 图片上传
  // fileSize: number = 1 * 1024 * 1024;
  fileSize: number = 20 * 1024 * 1024;
  fileType: string[] = ['image/jpeg', 'image/jpg', 'application/pdf']; //'image/png',
  fileObjs: any[] = []; //发票
  attachmentList: any[] = []; //其他附件
  @ViewChild('fileEle') fileEleRef: ElementRef = new ElementRef('input');
  @ViewChild('fileEles') fileElesRef: ElementRef = new ElementRef('input');

  showImageViewer = false; // 控制图片查看模态框显示
  currentImageUrl: string | null = null; // 当前查看的图片
  imageSrc: SafeResourceUrl | undefined; // 图片文件的 URL
  frameSrc: SafeResourceUrl | undefined; // PDF 文件的 URL
  isPdf = false; // 是否是 PDF 文件

  noticeBarContent = ''; // 通知栏内容

  showOverlay = false; // 控制遮罩层显示的变量
  deleteIndex: number | null = null; // 要删除的索引
  showMessage = false; // 控制消息的显示
  msgText: string = ''; // 动态消息内容

  // 折疊面板
  accordionData: Array<any> = [
    {
      title: '',
      datename: '',
      content: {
        expense_type: [], //费用类型
        expense_Dept: '', //费用归属部门
        // certificate_type: [], //凭证类型
        receipt: [], //单据图片
        otherFile: [], //其他单据图片
        document_number: '', //单据号
        invoice_code: '', //发票代码
        document_date: null,//单据日期
        amount_applied: '', //申请金额
        local_currency: '', //本币金额
        pretax_amount: '', //税前金额
        invoice_tax: '', //发票税金
        // subsidy_amount: '', //补贴金额
        seller_uniform_number: '', //卖方统一编号
        remark: '', //备注
        tax_rate: '', //税率
        currency: [this.currType], //币别
        isShowExpDepart: false,
        isTicket: false, //是否是发票夹数据
        isNoticeBarVisible: false, // 是否显示通知栏
      },
      errors: {
        expense_Dept: false,
        expense_type: false,
        // certificate_type: false,
        receipt: false,
        document_date: false,
        currency: false,
        amount_applied: false,
        remark: false
      }
    }
  ];
  activeKey: any = [0]; // 預設展開的面板(当前激活 tab 面板的 key)
  isTipVisible = false; // 控制tip提示框的显示
  private subscriptions: Subscription = new Subscription();
  destroy$ = new Subject<void>();
  trans: { [key: string]: string } = {}
  private timeoutIds: ReturnType<typeof setTimeout>[] = [];  // 用数组存储多个定时器的ID
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private _toast: ToastService,
    private _element: ElementRef,
    private _renderer: Renderer2,
    private datePipe: DatePipe,
    private api: ApiRequestService,
    private commonSrv: CommonService,
    public domSanitizer: DomSanitizer,
    private translate: TranslateService,
    private msgService: MessageService
  ) {
    this.registerForm = this.fb.group({
      empNo: [null, [Validators.required]],
      empName: [{ value: null, disabled: true }],
      deptid: [{ value: null, disabled: true }],
      company: [null, [Validators.required]],
      projectCode: [null],
    });

    // 初始化
    this.languageTranslates();
    // 多語言按鈕被切換時觸發
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe((curLang) => {
        this.languageTranslates();
      });
  }
  ngOnInit(): void {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      console.log('Can not get user information. Please refresh the page...', this.userInfo);
    }
    this.initFormByRouteParams1();
    this.getCompanyData();
    this.getCurrencyData();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();  // 取消所有的订阅
    this.timeoutIds.forEach(id => clearTimeout(id)); // 清除所有的定时器
  }

  languageTranslates() {
    this.translate.get(['please-select-date', 'common']).subscribe((resParams) => {
      this.datename = resParams['please-select-date'];
      this.trans = resParams['common'];
      this.accordionData[0].title = this.trans['receipt-title-1'];
      this.accordionData[0].datename = this.datename;
    });
  }


  //用户信息
  getApplicant() {
    this.commonSrv
      .getEmployeeInfoById(this.userInfo?.emplid)
      .subscribe((res) => {
        console.log('用户信息', res);
        this.registerForm.get('empNo')?.setValue(res.emplid);
        this.registerForm.get('empName')?.setValue(res.cname);
      });
  }

  // 提交表单
  Submit() {
    if (!this.validateFormAndData()) return;
    let formData = this.setParam();
    this.saveBtn = true;
    this.api.submitRq101(formData).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.msgService.showMessage(`${this.trans['submit-success']} ${res.body.message}`, 'success') //this.trans['submit-success']
        this.saveBtn = false;
        const timeoutId = setTimeout(() => {
          this.router.navigate(['/request-schedule-maintenance/schedule-assemble-maintenance']);
          this.clearData();
        }, 3000);  // 3秒后执行
        this.timeoutIds.push(timeoutId);  // 存储定时器ID
        console.log('提交', res.body.message);
      } else {
        this.saveBtn = false;
        this.msgService.showMessage(res.body.message, 'error'); //'submit-fail'
        console.log(res.body.message);
      }
    },
      (error) => {
        this.saveBtn = false;
        console.log('提交错误', error);
        this.msgService.showMessage(error, 'error');
      }
    );
  }
  //存儲草稿
  storedDraft() {
    if (!this.validateFormAndData()) return;
    let formData = this.setParam();
    this.saveBtn = true;
    this.api.saveRq101(formData).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        console.log('存储草稿', res.body.message);
        this.msgService.showMessage(`${this.trans['save-success']} ${res.body.data.rno}`, 'success');
        this.saveBtn = false;
        const timeID = setTimeout(() => {
          this.router.navigate(['/request-schedule-maintenance/schedule-assemble-maintenance']);
          this.clearData();
        }, 3000);
        this.timeoutIds.push(timeID);  // 存储定时器ID
      } else {
        console.log('保存失败');
        this.saveBtn = false;
        this.msgService.showMessage(res.body.message, 'error'); //'save-fail'
      }
    },
      (error) => {
        this.saveBtn = false;
        console.log('保存错误', error);
        this.msgService.showMessage(error, 'error');
      }
    );
  }
  //数据格式
  setParam() { //:FormGroup
    const formData = new FormData();
    formData.append('clientType', 'app');
    // 报销单据
    let headData = {
      rno: this.rno,
      cname: this.userInfo.cname, //申请人 this.registerForm.value.empName
      deptid: this.registerForm.controls['deptid'].value, //部门 this.registerForm.value.deptid
      ext: '', //分机号
      company: this.registerForm.value.company[0], //公司
      projectcode: this.registerForm.value.projectCode,
      currency: this.currTypechange, //币别
      amount: 0,//不確定
      payeeId: this.registerForm.controls['empNo'].value, //申请人
      payeename: this.registerForm.controls['empName'].value, //部门
    }
    formData.append('head', JSON.stringify(headData));
    let totalDetailTableData: any[] = []; //发票
    let totalFileList: any[] = []; //图片附件
    let totalAttachList: any[] = []; //费用类型附件
    let percent = 100;
    let totalAmount = 0;
    let totalActAmount = 0;
    let listData = this.accordionData.map((o, _index) => {
      let attribDeptList = []; // 转换费用归属部门
      totalAmount += Number(o.content.amount_applied);
      totalActAmount += Number(o.content.local_currency);
      totalDetailTableData = totalDetailTableData.concat(o.content.receipt);
      totalFileList = totalFileList.concat(o.content.otherFile);
      totalAttachList.push({ id: _index + 1, cont: o.content.otherFile });
      let sceneData = this.expenseTypeData.filter((i: any) => i.value.expcode === o.content.expense_type[0].value.expcode && i.value.expname === o.content.expense_type[0].value.expname)[0];
      return {
        rno: this.rno, //报销单号
        seq: _index + 1,
        advancerno: '',//预支金单号
        expcode: o.content.expense_type[0].value.expcode, //报销情景--费用类型--费用代码
        expname: o.content.expense_type[0].value.expname, //报销情景--费用类型--费用名称
        deptList: [{
          deptId: o.content.expense_Dept.split(":")[0],
          percent: 100,
          amount: Number((o.content.amount_applied * percent * 0.01).toFixed(2)),
          baseamount: Number((o.content.local_currency * percent * 0.01).toFixed(2)),//折算本位币
        }], //部门
        location: '', //地点-起始地
        city: '',
        rdate: this.datePipe.transform(o.content.document_date, 'yyyy-MM-dd'), //日期
        cartype: 0, //车辆类型cartype: o.carType == null ? 0 : o.carType
        journey: null, //公里数
        summary: o.content.remark, //摘要
        gotime: '', //出发时间
        backtime: '', //返回时间
        currency: o.content.currency[0], //切换币别
        basecurr: this.currType, //默认币别
        amount1: o.content.amount_applied, //申请金额
        rate: o.content.tax_rate, //汇率
        baseamt: o.content.local_currency, //本币金额
        acctcode: sceneData.value.acctcode, //费用类型code
        acctname: sceneData.value.acctname, //费用类型名称
        amount: o.content.amount_applied, //？好像是需要交的税金  ？下方actamt合计
      }
    });
    formData.append('detail', JSON.stringify(listData));
    // 根据发票有关的数据--totalDetailTableData
    let detailData = this.accordionData.map((o: any, index: number) => {
      return {
        seq: index + 1,
        item: Number(index + 1),
        invcode: o.content.invoice_code, //发票代码
        invno: o.content.document_number, //发票号
        oamount: o.content.amount_applied,  //申请的金额
        taxloss: 0, //税损-异常报销使用
        curr: o.content.currency[0], //币别
        undertaker: '',//指异常报销中的承担方
        invdate: this.datePipe.transform(o.content.document_date, 'yyyy-MM-dd'), //发票日期
        amount: Number(o.content.pretax_amount), //税前金额
        taxamount: Number(o.content.invoice_tax), //发票税金
        invstat: 0, //发票状态
        abnormalamount: 0, //异常金额
        paymentName: '', //付款人
        paymentNo: '', //付款人工号
        collectionName: '', //收款人
        collectionNo: '', //收款人工号
        expdesc: '', //异常费用描述
        expcode: '', //异常报销原因
        invdesc: '', //发票描述
        invtype: this.trans['other-voucher'], //o.content.certificate_type[0].label发票类型-凭证类型
        reason: '', //异常原因
        abnormal: '', // 'N' : 'Y'
        invoiceid: o.content.receipt[0].uid, //发票ID
        invabnormalreason: '', //异常
      }
    })
    formData.append('inv', JSON.stringify(detailData));
    // 发票文件
    let attachFileData = totalDetailTableData.map((o, y) => {
      return {
        rno: this.rno,
        seq: y + 1,
        item: y + 1,
        filetype: o.type,
        filename: o.name,
        category: this.trans['voucher'], //this.accordionData[y].content.certificate_type[0].label
        ishead: 'N',
        status: '',  //发票文件就放空
        key: o.uid,
      };
    });
    // 其他文件
    let otherFileData: any[] = [];
    totalAttachList.forEach((o: any, y) => {
      o.cont.forEach((i: any, x: number) => {
        otherFileData.push({
          rno: this.rno,
          seq: y + 1,
          item: x + 1,
          filetype: i.type,
          filename: i.name,
          category: this.trans['other-voucher'], //this.accordionData[y].content.certificate_type[0].label
          ishead: 'N',
          status: 'F',
          key: i.uid,
        })
      });
    });
    formData.append('file', JSON.stringify(attachFileData.concat(...otherFileData)));
    let amountData = {
      rno: this.rno,
      currency: this.currTypechange, //币别
      amount: totalAmount,//申请金额总计
      actamt: totalActAmount,  //实际报销总计  申请总金额-个人承担税金
    }
    formData.append('amount', JSON.stringify(amountData));
    //追加文件
    totalDetailTableData.forEach((file: any) => { //发票文件
      formData.append(file.uid, file.fileObj);
    });
    totalFileList.forEach((file: any) => { //其他文件
      formData.append(file.uid, file.fileObj);
    });
    return formData;
  }

  cancel() { //点击取消按钮时触发
    console.log('onCancel');
  }

  // 模糊搜索-清除
  clear(value: any, _index: any) { //点击清除按钮时触发
    const searchBar = this._element.nativeElement.querySelector('.am-search-synthetic-ph-icon');
    if (searchBar) {
      this._renderer.setStyle(searchBar, 'visibility', 'visible');
    }
    this.accordionData[_index].content.expense_Dept = '';
    this.accordionData[_index].content.isShowExpDepart = false;
  }

  // 公司
  companyChange(params: any) {
    console.log('wks', params);
    this.companyValue = params[0]; //公司
    this.companyName = params[0];
    this.registerForm.get('company')?.setValue(params);
    this.getExpenseTypeList({ company: params[0] });
  }


  // 切换日期
  onChangeDate(result: Date, index: number) {
    this.accordionData[index].content.document_date = result;
    this.accordionData[index].datename = dateToString(result);
  }

  // 費用類型
  expenseTypeChange(params: any, index: number) {
    this.accordionData[index].content.expense_type = params;
  }

  // 憑證類型
  // certificateTypeChange(value: any, index: number) {
  //   this.accordionData[index].content.certificate_type = [...value];
  // }

  // 改变币别
  onChangeCurrency(params: any, index: number) {
    this.accordionData[index].content.currency = [...params];
    this.currTypechange = params[0];
    this.onChangCurrencyRate(params[0], index);
  }

  // 输入-申请金额
  amountChange(value: any, index: number) {
    this.accordionData[index].content.amount_applied = value;
    let curr = this.accordionData[index].content.currency[0];
    this.onChangCurrencyRate(curr, index);
  }

  // isEmptyObject(obj: any) {     // 判断凭证类型是否选取
  //   return Object.keys(obj).length !== 0 && obj.constructor === Object;
  // }

  // 传ocr时处理公司名称
  handleCompanyName(company: any) {
    if (company.includes('VN')) {     // 判断是否包含VN字母
      return 'VN';
    } else {
      return 'CN';
    }
  }
  // 处理orc返回栏位信息根据analysisResult中的key值匹配value如果value为空就赋值为空
  handleAnalysisResult(analysisResult: any, _i: number) {
    for (let j = 0; j < analysisResult.length; j++) {
      let key = analysisResult[j].key;
      if (key === 'invoice_id') {
        this.accordionData[_i].content.document_number = analysisResult[j].value ? analysisResult[j].value : ''; //单据号
      } else if (key === 'invoice_code') {
        this.accordionData[_i].content.invoice_code = analysisResult[j].value; //发票代码
      } else if (key === 'invoice_date') {
        this.accordionData[_i].datename = analysisResult[j].value ? dateToString(new Date(analysisResult[j].value)) : this.datename; //单据日期
        this.accordionData[_i].content.document_date = analysisResult[j].value ? new Date(analysisResult[j].value) : null; //单据日期
      } else if (key === 'amount') {
        this.accordionData[_i].content.amount_applied = Number(analysisResult[j].value.replace(/[^0-9.]/g, '')); // 申请金额
      } else if (key === 'sub_amount') {
        this.accordionData[_i].content.pretax_amount = analysisResult[j].value; //税前金额
      } else if (key === 'tax_amount') {
        this.accordionData[_i].content.invoice_tax = analysisResult[j].value; //发票税金
      } else if (key === 'seller_tax_id') {
        this.accordionData[_i].content.seller_uniform_number = analysisResult[j].value; //卖方统一编号
      }
    }
  }

  // 处理来自发票夹的ocr识别结果
  handleAnalysisResultFromFolder(analysisResult: any, _i: number) {
    this.accordionData[_i].datename = dateToString(new Date(analysisResult.invdate));
    this.accordionData[_i].content.document_number = analysisResult.invno; //发票号
    this.accordionData[_i].content.invoice_code = analysisResult.invcode; //发票代码
    this.accordionData[_i].content.document_date = new Date(analysisResult.invdate); //发票日期
    this.accordionData[_i].content.amount_applied = analysisResult.oamount; //申请金额
    this.accordionData[_i].content.pretax_amount = analysisResult.amount;  //税前金额
    this.accordionData[_i].content.invoice_tax = analysisResult.taxamount;  //发票税金  ?taxloss
    this.accordionData[_i].content.seller_uniform_number = analysisResult?.salestaxno;  //卖方统一编号
    // this.accordionData[_i].content.remark = analysisResult.remark;
  }

  // 上传单个文件-汇率计算
  updateCurrencyRate(_i: any) {
    const params = {
      ccurfrom: this.currTypechange,
      ccurto: this.currType
    }
    this.api.getCurrencyRate(params).subscribe(response => {
      if (response && response.status === 200) {
        this.exchangeRate = response.body;
        if (response.body === 0) {
          this.exchangeRate = 1;
          this.accordionData[_i].content.tax_rate = this.exchangeRate;
          this.accordionData[_i].content.local_currency = this.accordionData[_i].content.amount_applied;
        } else {
          this.accordionData[_i].content.tax_rate = this.exchangeRate;
          this.afterChangeCurr(response.body, _i);
        }
      }
    },
      (error) => {
        console.log('ocr-汇率计算订阅错误', error);
      }
    );
  }

  private showErrorMessage(message: string) {
    this.msgService.showMessage(message, 'error');
  }

  beforeUploadSingle(_event: any, _i: any) {
    try {
      this._toast.loading('Loading...', 0);
      const file = _event.target.files[0];
      this.fileEleRef.nativeElement.value = '';
      const company = this.registerForm.get('company')?.value[0];
      // 文件是否存在且有效
      if (!file) {
        this.showErrorMessage(this.trans['file-upload-fail']);
        return;
      }
      if (!this.isValidFile(file)) {
        return;
      }
      // 定义传给ocr的请求参数-formData
      const formData = new FormData();
      formData.append('file', file);
      formData.append('InvoiceRegion', this.handleCompanyName(company));
      formData.append('InvoiceType', 'invoice');
      // ocr请求
      this.api.getInvoiceInfo(formData).pipe(
        catchError(err => {
          console.log('ocr识别错误', err);
          // this.showErrorMessage(`'ocr识别错误-' ${err.error.message}`);
          return throwError(err);
        }),
        finalize(() => {
          this._toast.hide();
        })
      ).subscribe(res => {
        if (res && res.status === 200) {
          if (res.body.invoicefolder === 'N') {
            this.accordionData[_i].content.isTicket = false;
            this.accordionData[_i].content.isNoticeBarVisible = true;
            this.noticeBarContent = this.trans['noticeTipOcr'];
            let analysisResult = res.body.body[0]?.analysis_result ? res.body.body[0].analysis_result : [];
            if (analysisResult.length === 0) {
              console.log('ocr返回数据错误', res.body.message);
              this.accordionData[_i].content.isNoticeBarVisible = false;
              this.showErrorMessage(res.body.message);
              return;
            }
            this.handleAnalysisResult(analysisResult, _i);
          } else {
            this.accordionData[_i].content.isTicket = true;
            this.accordionData[_i].content.isNoticeBarVisible = true;
            this.noticeBarContent = this.trans['noticeTip'];
            let analysisResult1 = res.body?.body;
            if (analysisResult1 === null) {
              console.log('ocr返回数据为空', res.body.message);
              this.accordionData[_i].content.isNoticeBarVisible = false;
              this.showErrorMessage(res.body.message);
              return;
            }
            this.handleAnalysisResultFromFolder(analysisResult1, _i);
          }
          this.updateCurrencyRate(_i);
          // this.readFile(file, _i, 'receipt');
        } else {
          console.log('res--ocr识别错误', res.body.message);
          this.showErrorMessage(res.body.message);
        }
      },
        (error) => {
          // console.log(error);
          this._toast.hide();
          this.showErrorMessage(`${this.trans['ocr-fail']}'-' ${error.error.message}`);
        },
        () => {
          this._toast.hide();
        }
      );
      this.readFile(file, _i, 'receipt');
    } catch (error) {
      console.log('上传单个文件', error);
      this.showErrorMessage(this.trans['file-upload-fail']);
    } finally {
      this._toast.hide();
    }
  }

  // 上传多个文件-其他文件
  beforeUploadMultiple(_event: any, _key: any) {
    const files: FileList = _event.target.files;
    // this.fileElesRef.nativeElement.value = '';
    this._toast.loading('Loading...', 3000);
    if (files.length === 0) {
      this.showErrorMessage(this.trans['file-upload-fail']);
      this._toast.hide();
      return;
    }
    for (let i = 0; i < files.length; i++) {
      const file = files[i];
      if (file && this.isValidFile(file)) {
        this.readFile(file, _key, 'otherFile');
      } else {
        console.log('文件类型不支持');
      }
    }
    this._toast.hide();
  }


  // 判断文件类型
  isValidFile(file: File): boolean {
    const validTypes = ['image/jpeg', 'image/jpg', 'image/png', 'application/pdf'];
    const maxSize = 6 * 1024 * 1024; // 6MB
    if (!validTypes.includes(file.type)) {
      this.msgService.showMessage(this.trans['file-type-not-support'], 'error');
      return false;
    }
    if (file.size > maxSize) {
      this.msgService.showMessage(this.trans['file-size-exceeds-limit'], 'error');
      return false;
    }
    if (file?.name?.split('.')[0].length > 100) {
      this.msgService.showMessage(this.trans['file-name-length-exceeds-limit'], 'error');
      return false;
    }
    return true;
  }

  // 整理文件
  readFile(file: File, index: number, type: 'receipt' | 'otherFile') {
    let fileItem = {
      uid: Guid.create().toString(),
      name: file.name,
      url: '',
      status: 'done',
      fileObj: file,
      type: file.type,
    };
    const reader = new FileReader();
    reader.onload = (e: any) => {
      const fileUrl = e.target.result;
      fileItem.url = fileUrl;
      this.accordionData[index].content[type].push(fileItem);
    };
    reader.readAsDataURL(file);
  }

  beforeUploadSingle1(_event: any, _i: any) {
    try {
      this._toast.loading('Loading...', 0);
      const file = _event.target.files[0];
      this.fileEleRef.nativeElement.value = '';
      const company = this.registerForm.get('company')?.value[0];
      // 文件是否存在且有效
      if (!file) {
        this.showErrorMessage(this.trans['file-upload-fail']);
        return;
      }
      // 判断文件大小，如果大于10MB，进行压缩
      if (file.size > 1 * 1024 * 1024) { // 文件大于10MB
        this.compressImage(file).then(compressedFile => {
          if (compressedFile) {
            this.uploadFile(compressedFile, company, _i);  // 上传压缩后的文件
          } else {
            this.showErrorMessage(this.trans['file-upload-fail']);
          }
        }).catch(error => {
          console.log('文件压缩失败', error);
          this.showErrorMessage(this.trans['file-upload-fail']);
        });
      } else {
        this.uploadFile(file, company, _i);  // 上传不需要压缩的文件
      }
    } catch (error) {
      console.log('上传单个文件', error);
      this.showErrorMessage(this.trans['file-upload-fail']);
    } finally {
      this._toast.hide();
    }
  }
  // 上传文件的方法
  uploadFile(file: File, company: any, _i: any) {
    // 定义传给ocr的请求参数-formData
    const formData = new FormData();
    formData.append('file', file);
    formData.append('InvoiceRegion', this.handleCompanyName(company));
    formData.append('InvoiceType', 'invoice');
    // ocr请求
    this.api.getInvoiceInfo(formData).pipe(
      catchError(err => {
        console.log('ocr识别错误', err);
        return throwError(err);
      }),
      finalize(() => {
        this._toast.hide();
        this.readFile(file, _i, 'receipt');
      })
    ).subscribe(res => {
      if (res && res.status === 200) {
        if (res.body.invoicefolder === 'N') {
          this.accordionData[_i].content.isTicket = false;
          this.accordionData[_i].content.isNoticeBarVisible = true;
          this.noticeBarContent = this.trans['noticeTipOcr'];
          let analysisResult = res.body.body[0]?.analysis_result ? res.body.body[0].analysis_result : [];
          if (analysisResult.length === 0) {
            console.log('ocr返回数据错误', res.body.message);
            this.accordionData[_i].content.isNoticeBarVisible = false;
            this.showErrorMessage(res.body.message);
            return;
          }
          this.handleAnalysisResult(analysisResult, _i);
        } else {
          this.accordionData[_i].content.isTicket = true;
          this.accordionData[_i].content.isNoticeBarVisible = true;
          this.noticeBarContent = this.trans['noticeTip'];
          let analysisResult1 = res.body?.body;
          if (analysisResult1 === null) {
            console.log('ocr返回数据为空', res.body.message);
            this.accordionData[_i].content.isNoticeBarVisible = false;
            this.showErrorMessage(res.body.message);
            return;
          }
          this.handleAnalysisResultFromFolder(analysisResult1, _i);
        }
        this.updateCurrencyRate(_i);
      } else {
        console.log('res--ocr识别错误', res.body.message);
        this.showErrorMessage(res.body.message);
      }
    }, (error) => {
      this._toast.hide();
      this.showErrorMessage(`${this.trans['ocr-fail']}'-' ${error.error.message}`);
    });
  }
  // 压缩图片的函数
  compressImage(file: File): Promise<File> {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        const img = new Image();
        img.onload = () => {
          const canvas = document.createElement('canvas');
          const ctx = canvas.getContext('2d');
          const scale = Math.min(1024 / img.width, 1024 / img.height);  // 缩放比例
          canvas.width = img.width * scale;
          canvas.height = img.height * scale;
          ctx?.drawImage(img, 0, 0, canvas.width, canvas.height);
          // 压缩后的图片
          canvas.toBlob((blob) => {
            if (blob) {
              const compressedFile = new File([blob], file.name, { type: file.type });
              console.log(`压缩后的文件大小: ${(compressedFile.size / 1024 / 1024).toFixed(2)} MB`);
              resolve(compressedFile);
            } else {
              reject(new Error('(压缩失败)Failed to compress image.'));
            }
          }, 'image/jpeg', 0.8); // 设置图片压缩质量
        };
        img.onerror = reject;
        img.src = e.target.result;
      };
      reader.onerror = reject;
      reader.readAsDataURL(file);
    });
  }



  // 关闭提示框
  onClickBar(index: number) {
    this.accordionData[index].content.isNoticeBarVisible = !this.accordionData[index].content.isNoticeBarVisible;
  }

  showTip() {
    this.isTipVisible = true;
  }

  hideTip() {
    this.isTipVisible = false;
  }

  // 查看图片
  viewImage(list?: any) {
    // console.log('y', list);
    // console.log('z', list.fileObj.type);
    let fileType = list.fileObj.type;
    if (fileType === 'application/pdf') {
      // this.frameSrc = this.domSanitizer.bypassSecurityTrustResourceUrl(window.URL.createObjectURL(new Blob([url], { type: 'application/pdf' })));
      const fileURL = URL.createObjectURL(list.fileObj);
      this.frameSrc = this.domSanitizer.bypassSecurityTrustResourceUrl(fileURL);
      if (/Mobi|Android/i.test(navigator.userAgent)) {
        window.open(fileURL, '_blank');
      } else {
        this.isPdf = true;
        window.open(fileURL, '_blank', 'toolbar=0,location=0,menubar=0');
      }
    } else if (fileType.startsWith('image/')) {
      this.isPdf = false;
      const fileURL = URL.createObjectURL(list.fileObj);
      this.currentImageUrl = fileURL;
      this.showImageViewer = true;
    }
  }

  // 关闭图片查看器
  closeImageViewer() {
    this.showImageViewer = false;
    this.isPdf = false;
    this.currentImageUrl = null;
    this.frameSrc = undefined;
  }

  // 删除文件
  deleteFile(index: number, fileIndex: number) {
    this.accordionData[index].content.receipt.splice(fileIndex, 1);
  }

  // 删除其他文件
  deleteOtherFile(index: number, fileIndex: number) {
    this.accordionData[index].content.otherFile.splice(fileIndex, 1);
  }

  // 折叠面板新增
  addAccordionItem() {
    // const translatedText = this.translate.instant('receipt'); // 获取翻译后的文本
    this.accordionData.push(
      {
        title: `${this.trans['receipt']} ${this.trans[this.convertToChinese(this.accordionData.length + 1)]}`,
        datename: this.trans['please-select-date'],
        content: {
          expense_type: [],
          expense_Dept: '', //费用归属部门
          // certificate_type: [],
          receipt: [],
          otherFile: [],
          document_number: '',
          invoice_code: '',
          document_date: null,
          amount_applied: '',
          local_currency: '',
          pretax_amount: '',
          invoice_tax: '', //發票稅金
          seller_uniform_number: '',
          remark: '', //备注
          tax_rate: '', //税率
          currency: [this.currType],
          isShowExpDepart: false,
          isTicket: false,
          isNoticeBarVisible: false
        },
        errors: {
          expense_type: false, //費用類型必填
          expense_Dept: false, //費用归属部门必填
          // certificate_type: false, //憑證類型必填
          receipt: false, //圖片必填
          document_date: false, //日期必填
          currency: false, //币别必填
          amount_applied: false, //申请金额必填
          remark: false
        }
      });
    this.activeKey = [this.accordionData.length - 1];
    this.updateAccordionTitles();
  }

  // 折叠面板删除
  removeAccordionItem(index: number) {
    this.showOverlay = true;
    this.deleteIndex = index;
  }

  // 確定刪除
  confirmDelete() {
    if (this.deleteIndex !== null && this.deleteIndex > -1) {
      this.accordionData.splice(this.deleteIndex, 1);
      this.updateAccordionTitles();
      this.cancelDelete(); //关闭遮罩层
      this.showMessageWithContent(this.trans['delete-success']);
    }
  }

  // 取消刪除
  cancelDelete() {
    this.showOverlay = false;
    this.deleteIndex = null;
  }

  //控制面板隱藏|顯示
  toggleOverlay(_index?: number) {
    this.showOverlay = !this.showOverlay;
    this.deleteIndex = null;
  }

  // 更新折叠面板标题
  updateAccordionTitles() {
    this.accordionData.forEach((item, index) => {
      item.title = `${this.trans['receipt']} ${this.trans[this.convertToChinese(index + 1)]}`;
    });
  }

  // 處理標題數字轉汉字
  convertToChinese(num: number): string {
    const chineseNumbers = ['零', '一', '二', '三', '四', '五', '六', '七', '八', '九'];
    const units = ['', '十', '百', '千', '万', '亿'];
    let str = '';
    let unitPos = 0;
    while (num > 0) {
      const digit = num % 10;
      str = chineseNumbers[digit] + units[unitPos] + str;
      num = Math.floor(num / 10);
      unitPos++;
    }
    return str.replace(/零[十百千]/g, '零').replace(/零+/g, '零').replace(/零$/, '').replace(/^一十/, '十');
  }
  // 顯示message消息
  showMessageWithContent(message: string) {
    this.msgText = message;
    this.showMessage = true;
    setTimeout(() => {
      this.showMessage = false;
    }, 2500);
  }
  // 用户
  getUser(e?: any) {
    this._toast.loading('Loading...', 0);
    this.api.getUserInfo(e).subscribe(res => {
      if (res.status === 200) {
        console.log(res.body);
        this.registerForm.patchValue({
          empNo: res.body.emplid,
          empName: res.body.cname,
          deptid: res.body.deptid,
          company: [res.body.company],
        });
        this.getExpenseTypeList({ company: res.body.company }); //费用类型
        // this.getVoucherTypeList({ company: res.body.company }); //凭证类型
        this.getExpDepListOption({ deptid: res.body.costdeptid, company: res.body.company }); //费用归属部门
        this.companyValue = res.body.company; //[res.body.company]
        this.companyName = res.body.company;
        // this.expenseDepartment = res.body.costdeptid;  //费用归属部门变量
        this.currType = res.body.curr; //币别
        this.currTypechange = res.body.curr; //初始化默认更改后的币别
        this.costdeptid = res.body.costdeptid; //大部门代号
        this.accordionData.forEach((item, _index) => {
          item.content.currency = [res.body.curr];
        }
        );
        this.applicantInfo = res.body;
      } else {
        this.registerForm.patchValue({
          empNo: '',
          empName: '',
          deptid: '',
          company: [],
        })
      }
    },
      error => {
        console.log(error);
        this._toast.hide();
      },
      () => {
        this._toast.hide();
      }
    );
  }

  // 公司
  getCompanyData() {
    this.api.getCompany().subscribe(res => {
      if (res.status === 200 && res.body.data.length > 0) {
        this.companyData = res.body.data;
      } else {
        this.companyData = [];
      }
    },
      error => {
        console.log(error);
      }
    );
  }

  // 费用归属部门
  onChangeExpDepList(event: any, index: number) { //输入值发生变化时触发
    const searchBar = this._element.nativeElement.querySelector('.am-search-synthetic-ph-icon');
    if (searchBar) {
      this._renderer.setStyle(searchBar, 'visibility', 'hidden');
    }
    const params = {
      deptid: event,
      company: this.registerForm.controls['company'].value[0]
    };
    if (event.length > 0) {
      this.getExpDepListOption(params);
      this.accordionData[index].content.isShowExpDepart = true;
    } else {
      this.expenseDepartData = [];
      this.accordionData[index].content.isShowExpDepart = false;
    }
  }
  // 选择费用归属部门
  selectExpenseDept(dept: any, index: number) {
    this.accordionData[index].content.expense_Dept = `${dept.deptid}:${dept.descr}`;
    this.accordionData[index].content.isShowExpDepart = false;
    this.expenseDepartData = [];
  }
  // 費用归属部门 模糊查詢
  getExpDepListOption(params?: any) {
    this.api.getExpenseDepList(params).subscribe((res: { status: number; body: any; }) => {
      if (res && res.status === 200) {
        if (res.body.length > 0) {
          this.expenseDepartData = [...res.body];
        } else {
          this.expenseDepartData = [];
        }
      } else {
        this.expenseDepartData = [];
      }
    },
      (error: any) => {
        console.log(error);
      }
    );
  }

  // 费用类型
  getExpenseTypeList(params?: any) {
    this.expenseTypeData = [];
    const expenseTypeSubscription = this.api.getExpenseType(params).pipe(
      catchError(error => {
        console.error('Expense type data error:', error);
        return [];  // 返回一个空数组以避免影响 UI
      })
    ).subscribe(res => {
      if (res && res.status === 200 && res.body.data.length > 0) {
        res.body.data.forEach((item: any) => this.expenseTypeData.push({ label: item.expname, value: item }));
      } else {
        this.expenseTypeData = [];
      }
    });
    this.subscriptions.add(expenseTypeSubscription);  // 管理订阅
  }

  // 幣別
  getCurrencyData() {
    this.currencyData = [];
    const currencySubscription = this.api.getCurrency().pipe(
      catchError(error => {
        console.error('Currency data error:', error);
        return [];  // 返回一个空数组以避免影响 UI
      })
    ).subscribe(res => {
      if (res && res.status === 200 && res.body.length) {
        this.currencyData = res.body.map((item: any) => item.currency);
      } else {
        this.currencyData = [];
      }
    });
    this.subscriptions.add(currencySubscription);  // 管理订阅
  }

  // 憑證類型
  // getVoucherTypeList(company: any) {
  //   // console.log('company', company);
  //   this.api.getVoucherType(company).pipe(
  //     map(res => {
  //       if (res.status === 200 && res.body.data?.length > 0) {
  //         return res.body.data.map((o: any) => ({ label: o.invtype, value: o }));
  //       } else {
  //         return [];
  //       }
  //     }),
  //     catchError(error => {
  //       console.error('Voucher type data error:', error);
  //       return [];  // 返回一个空数组以避免影响 UI
  //     })
  //   ).subscribe(res => {
  //     this.certificateTypeData = [...res];
  //   });
  // }

  // 根据汇率算折算本位币
  onChangCurrencyRate(param: any, list: number) {
    const params = {
      ccurfrom: param,
      ccurto: this.currType
    }
    if (params.ccurfrom === params.ccurto) {
      this.exchangeRate = 1;
      this.accordionData[list].content.tax_rate = this.exchangeRate;
      this.accordionData[list].content.local_currency = this.accordionData[list].content.amount_applied;
      return;
    }
    this._toast.loading('Loading...', 0);
    this.api.getCurrencyRate(params)
      .pipe(
        catchError(err => {
          console.log('汇率计算错误', err);
          return of(null);
        }),
        finalize(() => {
          this._toast.hide();
        })
      )
      .subscribe(res => {
        // console.log('汇率', res);
        if (res && res.status === 200) {
          if (res.body === 0) {
            this.exchangeRate = 1;
            this.accordionData[list].content.tax_rate = this.exchangeRate;
            this.accordionData[list].content.local_currency = this.accordionData[list].content.amount_applied;
          } else {
            this.exchangeRate = res.body;
            this.accordionData[list].content.tax_rate = this.exchangeRate;
            this.afterChangeCurr(res.body, list);
          }
        }
      },
        (error) => {
          console.log('汇率计算订阅错误', error);
        }
      );
  }
  afterChangeCurr(rate: any, index: number) {
    console.log(rate);
    this.accordionData[index].content.local_currency = (Number(this.accordionData[index].content.amount_applied) * rate).toFixed(2);
    // this.accordionData[index].content.invoice_tax = this.accordionData[index].content.pretax_amount * rate;
  }


  // 驗證折疊面板數據必填項
  validateAccordionData() {
    let isValid = true;
    this.accordionData.forEach((item: any, _index: number) => {
      item.errors.expense_type = item.content.expense_type.length === 0;
      item.errors.expense_Dept = item.content.expense_Dept === '';
      // item.errors.certificate_type = item.content.certificate_type.length === 0;
      item.errors.receipt = item.content.receipt.length === 0;
      item.errors.document_date = item.content.document_date === null;
      item.errors.currency = item.content.currency.length === 0;
      item.errors.amount_applied = item.content.amount_applied === '';
      // item.errors.seller_uniform_number = item.content.seller_uniform_number === '';
      item.errors.remark = item.content.remark === '';
      if (Object.values(item.errors).some(error => error)) {
        isValid = false;
      }
    });
    return isValid;
  }

  //检查表单和折疊面板的数据有效性
  validateFormAndData(): boolean {
    if (this.registerForm.invalid) {  // 检查 表单的有效性
      Object.keys(this.registerForm.controls).forEach(field => {
        const control = this.registerForm.get(field);
        control?.markAsTouched({ onlySelf: true });
      });
      this.msgService.showMessage(this.trans['form-controls'], 'warning');
      return false;
    }
    if (!this.validateAccordionData()) {  // 检查折叠面板的数据有效性
      this.msgService.showMessage(this.trans['accordion-controls'], 'warning');
      return false;
    }
    return true;    // 返回 true 当且仅当所有验证都通过
  }

  // 提交-清空数据
  clearData() {
    this.registerForm.get('projectCode')?.setValue('')
    this.accordionData = [
      {
        title: `${this.trans['receipt']} ${this.trans['一']}`,
        datename: this.trans['please-select-date'],
        content: {
          expense_type: [], //费用类型
          expense_Dept: '', //费用归属部门
          // certificate_type: [], //凭证类型
          receipt: [], //单据图片
          otherFile: [], //其他单据图片
          document_number: '', //单据号
          invoice_code: '', //发票代码
          document_date: null,//单据日期
          amount_applied: '', //申请金额
          local_currency: '', //本币金额
          pretax_amount: '', //税前金额
          invoice_tax: '', //发票税金
          seller_uniform_number: '', //卖方统一编号
          remark: '', //备注
          tax_rate: '', //税率
          currency: [this.currType], //币别
          isShowExpDepart: false,
          isTicket: false,
          isNoticeBarVisible: false
        },
        errors: {
          expense_Dept: false,
          expense_type: false,
          // certificate_type: false,
          receipt: false,
          document_date: false,
          currency: false,
          amount_applied: false,
          remark: false
        }
      }
    ]
  }
  // 根据路由传值表单号初始化信息
  initFormByRouteParams1() {
    // 获取查询参数中的 rno
    this.route.queryParamMap.subscribe(
      (params) => {
        if (params.has('rno') && params.keys.length > 0) { //params.get('rno')
          this._toast.loading('Loading...', 0);
          this.rno = params.get('rno');
          this.api.getFormDetail({ rno: params.get('rno') }).subscribe(
            res => {
              if (res && res.status === 200 && !!res.body) {
                if (res.body.status === 1) {
                  const headData = res.body.data.head;
                  // 获取费用类型和凭证类型
                  forkJoin([
                    this.api.getExpenseType({ company: headData.company })
                    // this.api.getVoucherType({ company: headData.company })
                  ]).subscribe(([expenseTypeRes]) => {
                    if (expenseTypeRes.status === 200 && expenseTypeRes.body.data.length > 0) {
                      this.expenseTypeData = expenseTypeRes.body.data.map((item: any) => ({ label: item.expname, value: item }));
                    }
                    // if (voucherTypeRes.status === 200 && voucherTypeRes.body.data && 200 && Array.isArray(voucherTypeRes.body.data)) {
                    //   // voucherTypeRes.body.data.forEach((item: any) => this.certificateTypeData.push({ label: item.invtype, value: item }));
                    //   this.certificateTypeData = voucherTypeRes.body.data.map((item: any) => ({ label: item.invtype, value: item }));
                    // }
                    // this.assembleFromData(res.body.data);
                  },
                    error => {
                      console.log('forkJoin error', error);
                    },
                    () => { // complete callback
                      this.assembleFromData(res.body.data);
                      this._toast.hide();
                    }
                  );
                } else {
                  this.msgService.showMessage(this.trans['form-has-been-rejected'], 'error');
                }
              } else {
                this.msgService.showMessage(this.trans['server-error'], 'error');
              }
            },
            error => {
              console.log(error);
              this.msgService.showMessage(this.trans['fail-to-get-data'], 'error');
            },
            () => {
              this._toast.hide();
            }
          );
        } else {
          // this.getEmployeeInfo1();
          this.rno = '';
          this.getUser();
        }
      },
      error => {
        console.log('route queryParamMap error', error);
        this._toast.hide();
      }
    );
  }

  assembleFromData(value: any): void {
    let headData = value.head;
    let listData = value.detail;
    let arconData: any = []
    if (headData != null) {
      this.applicantInfo = {
        company: headData.company,
        emplid: headData.payeeId,
        deptid: headData.deptid,
        cname: headData.payeename,
        curr: headData.currency,
        costdeptid: headData.costdeptid,
        isaccount: true,
      };
      this.getEmployeeInfo1();
      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.registerForm.get('projectCode')?.setValue(headData.projectcode);
      }
    }
    if (listData != null) {
      listData.forEach((o: any) => {
        let fileLists = o.fileList
          .filter((f: any) => f.ishead == 'N' && f.status == '')   //发票
          .sort((a: any, b: any) => b.item - a.item)
          .map((f: any) => {
            return {
              id: f.seq,
              uid: f.invoiceid,
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomains(f.url), //f.url,
              type: f.filetype,
              fileObj: null, // 确保 fileObj 存在
              upload: true,
              invoiceid: f.invoiceid,
              invno: f.invoiceno,
              category: f.category,
            };
          })
        let attachList = o.fileList
          .filter((f: any) => f.ishead == 'N' && f.status == 'F')  //其他附件
          .sort((a: any, b: any) => b.item - a.item)
          .map((f: any) => {
            return {
              id: f.seq,
              uid: Guid.create().toString(),
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomains(f.url), //f.url,
              type: f.filetype,
              fileObj: null, // 确保 fileObj 存在
              category: f.category,
              source: '',
            };
          })

        // 整理费用类型
        let expenseType: { label: any; value: any; }[] = [];
        if (o.expcode != null && o.expcode != '') {
          expenseType = [{
            label: o.expname,
            value: this.expenseTypeData.filter((item: any) => item.value.expcode == o.expcode)[0]?.value ?? {},
          }];
        }
        // 整理费用归属部门
        let deptId = '';
        if (o.deptList != null && o.deptList.length > 0) {
          deptId = o.deptList[0].deptId;
        }
        //凭证类型
        // let certificateType: any = [];
        // if (o?.fileList[0]?.category) {
        // let typeValue =  this.certificateTypeData.filter((item: any) => item.value.invtype == o.fileList[0].category)
        //   certificateType.push({
        //     label: o.fileList[0].category,
        //     value: typeValue[0]?.value ?? {},
        //   })
        // }
        // const translatedText = this.translate.instant('receipt'); // 获取翻译后的文本
        this.currTypechange = o.currency; //初始化默认更改后的币别
        o.invList.forEach((item: any) => {
          arconData.push({
            title: `${this.trans['receipt']} ${this.trans[this.convertToChinese(arconData.length + 1)]}`,
            datename: dateToString(new Date(item.invdate)),
            content: {
              expense_type: expenseType,
              expense_Dept: deptId, //费用归属部门,this.costdeptid
              // certificate_type: certificateType,
              receipt: fileLists,
              otherFile: attachList,
              document_number: item.invno,
              invoice_code: item.invcode,
              document_date: new Date(item.invdate),
              amount_applied: item.oamount, //amount
              local_currency: o.baseamt, //item.oamount
              pretax_amount: item.amount,  //taxamount
              invoice_tax: item.taxamount,  // invoice_tax: item.taxloss,
              seller_uniform_number: item.salestaxno,
              remark: o.summary,
              tax_rate: o.rate, //item.taxloss, item.taxrate
              currency: [item.curr],
              isShowExpDepart: false,
              isTicket: !!item.existautopa,  // item.existautopa ? true : false
              isNoticeBarVisible: false
            },
            errors: {
              expense_type: false, //費用類型必填
              expense_Dept: false, //費用归属部门必填
              // certificate_type: false, //憑證類型必填
              receipt: false, //圖片必填
              document_date: false, //日期必填
              currency: false, //币别必填
              amount_applied: false, //申请金额必填
              remark: false
            }
          })
        });
      })
      arconData.map((o: any) => {
        o.content.receipt.map(async (f: any) => {
          f.fileObj = await this.commonSrv.getFileData(
            f.url,
            f.filename,
            f.type
          );
        });
        o.content.otherFile.map(async (f: any) => {
          f.fileObj = await this.commonSrv.getFileData(
            f.url,
            f.filename,
            f.type
          );
        });
      });
      this.accordionData = [...arconData];
    }
  }

  getEmployeeInfo1() {
    if (!this.applicantInfo) {
      this.applicantInfo = this.userInfo;
    }
    this.registerForm.get('empNo')?.setValue(this.applicantInfo.emplid);//申请人
    this.registerForm.get('empName')?.setValue(this.applicantInfo.cname);
    this.registerForm.get('deptid')?.setValue(this.applicantInfo.deptid);
    this.registerForm.get('company')?.setValue([this.applicantInfo.company]);
    this.companyValue = this.applicantInfo.company; //[res.body.company]
    this.companyName = this.applicantInfo.company;
    this.currType = this.applicantInfo.curr; //币别
    this.costdeptid = this.applicantInfo.costdeptid; //大部门代号
    // this.commonSrv
    //   .getEmployeeInfoById(this.userInfo?.emplid)
    //   .subscribe((res) => {
    //     this.currType = res.curr;
    //     this.registerForm.get('empName')?.setValue(res?.cname);
    //   });
  }

  // projectCode 模糊查询
  getProjectCode(event: any) {
    const param = {
      code: event,
      company: this.registerForm.controls['company'].value[0]
    };
    if (event.length > 0) {
      this.api.getProjectCode(param).subscribe(res => {
        if (res.status === 200 && res.body.length > 0) {
          this.isShowProCode = true;
          this.projectCodeList = res.body.map(
            (item: any) => `${item.code}-${item.description}`
          );
        } else {
          this.projectCodeList = [];
          this.isShowProCode = false;
        }
      },
        error => {
          console.log(error);
        }
      );
    } else {
      this.isShowProCode = false;
      this.projectCodeList = [];
    }
  }
  selectCode(event: any) {
    this.registerForm.patchValue({
      projectCode: event
    });
    this.isShowProCode = false;
    this.projectCodeList = [];
  }
  isShowProCodeList() {
    this.isShowProCode = false;
    this.projectCodeList = [];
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
  // 管道-日期
  formatDate(date: string): string {
    return this.datePipe.transform(date, 'yyyy-MM-dd') || '';
  }

  getResult(result: any) {
    this.value = [];
    let temp = '';
    result.forEach((item: any) => {
      this.value.push(item.label || item);
      temp += item.label || item;
    });
    return this.value.map(v => v).join(',');
  }

  getValue(result: any) {
    let value: any[] = [];
    let temp = '';
    result.forEach((item: { value: any; }) => {
      value.push(item.value || item);
      temp += item.value || item;
    });
    return value;
  }
}
