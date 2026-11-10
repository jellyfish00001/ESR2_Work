import { Component, OnDestroy, OnInit, Injector, ViewChild } from '@angular/core';
import { AuthService } from 'src/app/shared/service/auth.service';
import { UntypedFormControl, UntypedFormGroup, Validators, } from '@angular/forms';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { NzShowUploadList, NzUploadFile } from 'ng-zorro-antd/upload';
import { ReturnTaiwanInfo } from './classes/data-item';
import { ExceptionDetail } from '../rq601/classes/data-item';
import { DetailTableColumn } from '../rq601/classes/table-column';
import { ReturnTaiwanTableColumn } from './classes/table-column';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, map, Observable, Observer, switchMap } from 'rxjs';
import { HttpParams } from '@angular/common/http';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { ERSConstants } from 'src/app/common/constant';
import { BaseComponent } from '../base.component';
import { AddInvoicesComponent } from 'src/app/ERS-Pages/add-invoices/add-invoices.component';
import { InvoicesModalComponent } from 'src/app/ERS-Pages/_components/invoices-modal/invoices-modal.component';
import { EmplidData } from '../../shared/classes/data-item'
import Decimal from 'decimal.js';
import { FormatService } from 'src/app/shared/service/format.service';

@Component({
  standalone: false,
  selector: 'app-rq601',
  templateUrl: './rq601.component.html',
  styleUrls: ['./rq601.component.scss'],
})

export class RQ601Component extends BaseComponent implements OnInit, OnDestroy {
  @ViewChild('addInvoicesRef') addInvoicesComponent: AddInvoicesComponent;
  @ViewChild('invoicesModalRef') invoicesModal: InvoicesModalComponent;
  navigationSubscription;

  nzFilterOption = (input, option) => {
    if (option.nzLabel.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let data = this.sceneList.filter((o) => o.id == option.nzValue)[0];
    let keyword = data?.keyword;
    if (!!keyword && keyword.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    let senarioname = data?.senarioname;
    if (!!senarioname && senarioname.toLowerCase().indexOf(input.toLowerCase()) >= 0) {
      return true;
    }
    return false;
  };

  // Default seting
  screenWidth: any;
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  showModal: boolean = false;
  isSaveLoading: boolean = false;
  isSpinning: boolean = false;
  canSave: boolean = true;

  // Default List
  companyList = [] as BDcompanyCategory[]; // 公司別
  selectedCompanySap: string = ''; //SAP
  projectCodeList: any[] = []; // project
  currList: any[] = []; // 幣別
  deptList: any[] = []; // 費用歸屬部門

  // Default data
  curr: string; // 本位幣
  exchangeRate = 1; // 匯率

  // 附件
  noNeedUploadFile: any[] = []; // 是否顯示上傳附件公司別清單
  showUpload: boolean = false; // 是否顯示上傳附件區塊
  attachList: NzUploadFile[] = []; // 附件列表
  totalattachList: NzUploadFile[] = [];
  isRequiresinvoice: boolean = false // 是否需上傳發票
  isRequiresattachment: boolean = false // 是否需上傳佐證文件
  isRequirespaperattachment: boolean = false // 是否需上傳紙本文件
  fileRequstTips: string = '' // 佐證文件提示文字
  fileCategory: string = '' // 佐證文件格式
  isaccount: boolean = false;

  // 發票
  detailListTableColumn = DetailTableColumn;
  detailTableData: ExceptionDetail[] = [];
  totalDetailTableData: ExceptionDetail[] = [];
  senarioInfo: any;

  // 報銷明細
  listTableColumn = ReturnTaiwanTableColumn;
  listTableData: ReturnTaiwanInfo[] = [];
  listOfCurrentPageData: ReturnTaiwanInfo[] = [];
  checked = false;
  addloading = false;
  deleteloading = false;
  indeterminate = false;
  setOfCheckedId = new Set<number>();

  keyId: number = 0;
  uid: number = 0;
  exInfo: any[] = [];
  exWarning: string[] = [];
  exTip: string = '';
  exTotalWarning: any[] = [];
  tipAffordParty = '';
  canConfirm = this.translate.instant('confirm');
  totalFileList: NzUploadFile[] = [];
  fileList: NzUploadFile[] = [];
  attachmentList: NzUploadFile[] = [];

  // 收款人資訊
  costdeptid: any = { deptId: null, deptName: null, deptLabel: null };
  applicantInfo: any;
  sceneKeyword: string = '';
  userIdList: string[] = [];
  sceneList: any[] = [];
  expname: string = '';
  expensecodeList: any[] = [];
  cuser: string;
  isLoading = false;
  selectedArea: string = '';
  selectedVatrate: number = 0;
  searchChange$ = new BehaviorSubject('');
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;

  // 類似單據檢核（送出時比對歷史單據）
  showDuplicateExpenseModal: boolean = false;
  duplicateExpenseDigest: string = '';
  dupExpenseMsg: string = '';
  action: string = ''; // 'save' | 'submit' | 'PreviewApprovalProcess'
  payeeCompanyList: any[] = [];

  constructor(
    protected injector: Injector,
    private modal: NzModalService,
    private authService: AuthService,
    private formatService: FormatService) {
    super(injector);
  }

  async ngOnInit() {
    this.loading(true);
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';

    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: false }],
      payeeName: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: false }],
      applicationReason: [null],
      projectCode: [null],
      companyCode: [null, [Validators.required]],
      appliedTotal: [{ value: 0, disabled: true }],
      individualTax: [{ value: 0, disabled: true }],
      actualTotal: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      selectedUser: [null, [Validators.required]],
      status: [null]
    });

    this.listForm = this.fb.group({
      feeDate: [null, [this.dateValidator]], // 費用&頻證日期
      feeType: [null, [Validators.required]], // 報銷情景
      digest: [null, [Validators.required]], // 費用名稱
      expenseAttribDept: [null, [Validators.required]], // 費用歸屬部門
      curr: [null, [Validators.required]], // 幣別
      appliedAmount: [null, [Validators.required]],
      exchangeRate: [null],
      toLocalCurrAmount: [null],
      remark: [null],
      invoiceDetailList: [[], [Validators.required]],
      disabled: [false],
      id: [this.keyId],
      senarioid: [null],
      seq: [null],
      attachList: [[]]
    });
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];
    this.columnSubscribe();
    // 使用者基本資訊
    this.getEmployeeInfo();
    this.GetExpenseList();

    // headForm 預設
    this.getApplicant();

    // 申請人公司別
    this.getCompanyData(this.userInfo.emplid);

    // 幣別抓取
    this.commonSrv.getCurrency().subscribe(res => {
      if (res) {
        this.currList = res
      }
    });

    // 抓取URL設定預設
    this.getRnoInfo().subscribe(async (res) => {
      if (res) {
        await this.assembleFromData(res);
      }
    });



    // 取得 Appconfig 設定
    this.commonSrv.GetValueByKey('detailNoNeedUploadFile').subscribe((result) => {
      this.noNeedUploadFile = result?.split(',') || [];
    });

    this.loading(false);
  }

  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }

  /**
   * 申請人基本資料
   */
  getApplicant() {
    this.applicantInfo = this.userInfo
    this.headForm.controls.emplid.setValue(this.userInfo?.emplid); //申请人
    this.headForm.controls.applicantName.setValue(this.userInfo?.cname); //申请人姓名
    this.headForm.controls.dept.setValue(this.userInfo?.deptid); //申请人部门
    this.headForm.controls.ext.setValue(this.userInfo?.phone); //申请人分机

    // 收款人初始同為申請人
    this.headForm.controls.payee.setValue(this.userInfo?.emplid); // 收款人工號
    this.headForm.controls.payeeName.setValue(this.userInfo?.cname); // 收款人姓名
    this.headForm.controls['selectedUser'].setValue({
      emplid: this.userInfo?.emplid,
      name: this.userInfo?.cname
    });

    this.isaccount = this.userInfo.isaccount
  }

  /**
   *  事件監聽集合
   */
  columnSubscribe() {
    // 收款人
    this.headForm.controls.payee.valueChanges.subscribe((value) => {
      if (value) {
        this.commonSrv.getEmployeeInfoById(value).subscribe(async (res) => {
          this.applicantInfo = res;
          this.commonSrv.getCompanyList(value).toPromise().then(
            (data) => {
              this.payeeCompanyList = data
            });
          let costDeptInfo = await this.getGetCostDeptid(this.applicantInfo?.deptid, this.applicantInfo?.company);
          if (costDeptInfo) {
            this.applicantInfo.costdeptid = costDeptInfo?.body?.data;
          }
          this.costdeptid.deptId = this.applicantInfo.costdeptid;

          // 費用歸屬部門 用收款人部門查詢
          if (this.costdeptid.deptId) {
            this.getDeptList(this.costdeptid.deptId);
          } else {
            this.getDeptList(this.headForm.controls.dept.value);
          }
        });
      }
    });

    // 公司別
    this.headForm.controls.companyCode.valueChanges.subscribe((value) => {
      if (!!value && this.headForm.controls.companyCode.enabled) {
        this.DefaultRequiresData();
        this.selectedArea = this.companyList.find(x => x.companyCategory === value)?.area || '';
        this.curr = this.companyList.find(x => x.companyCategory === value)?.baseCurrency || '';
        this.selectedCompanySap = this.companyList.find((o) => o.companyCategory == value)?.companySap || '';
        this.noNeedUploadFile.includes(value) ? this.showUpload = false : this.showUpload = true;
        this.getSceneList(value);
      }
    });

    // 幣別
    this.listForm.get('curr').valueChanges.subscribe((value) => {
      if (!!value && value != this.curr) {
        const params = { ccurfrom: value, ccurto: this.curr, };
        this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.GetExchangeRate, params).subscribe((res) => {
          if (res && res.status === 200) {
            this.exchangeRate = res.body;
          } else {
            this.message.error(res.message, { nzDuration: 6000 });
            this.exchangeRate = 0;
          }
          this.afterChangeCurr(value);
        });
      } else if (value == this.curr) {
        this.exchangeRate = 1;
        this.afterChangeCurr(value);
      }
    });

    // 報銷情景
    this.listForm.controls.feeType.valueChanges.subscribe((value) => {
      if (!!value) {
        let data = this.sceneList.filter((o) => o.id == value)[0];
        console.log('sceneList', this.sceneList)
        this.listForm.controls.senarioid.setValue(data?.id);
        const expenseItem = this.expensecodeList.find(item => item.expcode === data?.expensecode);
        this.expname = data?.expensecode
          ? '(' + data.expensecode + ')' + this.commonSrv.getExpenseNameByArea(this.selectedArea, expenseItem)
          : '';
        if (!!data) {
          this.sceneKeyword = data.keyword;
          this.isRequiresinvoice = data.requiresinvoice
          this.isRequiresattachment = data.requiresattachment
          this.isRequirespaperattachment = data.requirespaperattachment
          this.fileRequstTips = data.attachmentnotice || ''
          this.fileCategory = data.attachmentname || ''

          //根据报销情境是否需要发票检查发票栏位是否必填
          if (this.isRequiresinvoice) {
            this.listForm.get('invoiceDetailList').setValidators(Validators.required);
            this.listForm.get('invoiceDetailList').markAsDirty();
            this.listForm.get('invoiceDetailList').updateValueAndValidity();
          } else {
            this.listForm.get('invoiceDetailList').clearValidators();
            this.listForm.get('invoiceDetailList').updateValueAndValidity();
          }
        } else {
          this.sceneKeyword = '';
          this.DefaultRequiresData();
        }
        //报销情景传给新增发票页面判断栏位显示
        this.onExpenseSenarioChange(this.sceneList?.find(s => s.id === value));
      } else {
        this.expname = '';
      }
    });
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
    },
  };

  DefaultRequiresData(): void {
    this.isRequiresinvoice = false;
    this.isRequiresattachment = false;
    this.isRequirespaperattachment = false;
    this.fileRequstTips = '';
    this.fileCategory = '';
  }

  // 動態計算是否需要附件上傳
  get GetRequiresAttachment(): boolean {
    return this.listTableData.some(data => data.isRequiresattachment);
  }

  // 動態計算是否需要附件上傳
  get GetRequirespaperattachmentt(): boolean {
    return this.listTableData.some(data => data.isRequirespaperattachment);
  }

  // 動態計算是否需要附件上傳
  get GetisRequiresinvoice(): boolean {
    return this.listTableData.some(data => data.isRequiresinvoice);
  }

  // 動態計算 fileRequestTips 是否有任何內容
  get GetfileRequestTipsList(): string[] {
    return this.listTableData
      .filter(data => data.fileRequstTips)
      .map(data => data.fileRequstTips as string);
  }


  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!control.value) {
      return { error: true, required: true };
    } else if (control.value > new Date()) {
      return { date: true, error: true };
    }
  };

  afterChangeCurr(value): void {
    // 不再同步將幣別寫回發票清單，僅重新計算稅額與異常提示
    if (this.detailTableData.length > 0) {
      this.detailTableData.map((o) => {
        if (!o.disabled) {
          o.taxLoss = Number((o.amount * this.selectedVatrate).toFixed(2));
          const toLocalTaxLossRaw = o.taxLoss * this.exchangeRate;
          // 如果是台幣四捨五入整數
          o.toLocalTaxLoss = /^(NTD)$/i.test(this.curr || '')
            ? Math.round(toLocalTaxLossRaw)
            : Number(toLocalTaxLossRaw.toFixed(2));
          const baseCurrencyTaxLoss = o.toLocalTaxLoss;
          o.exTips = this.commonSrv.FormatString(
            this.translate.instant('manual-exception-warning-sample'),
            o.invoiceNo == null ? this.translate.instant('null') : o.invoiceNo,
            o.amount.toLocaleString(),
            o.curr,
            o.reason,
            baseCurrencyTaxLoss.toLocaleString(),
            o.affordParty
          );
        }
      });
    }
  }

  /** 明細有發票內容時，幣別欄位唯讀（新增/編輯彈窗皆適用） */
  get isCurrencyReadOnly(): boolean {
    const list = this.listForm?.get('invoiceDetailList')?.value;
    return Array.isArray(list) && list.length > 0;
  }

  /**
   *  帶入抓取詳細資料
   */
  async assembleFromData(value): Promise<void> {
    let headData = value.head;
    let listData = value.detail;
    let summaryAtmData = value.amount;
    this.attachmentList = value.file;

    // headform 資料
    if (headData != null) {
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      this.applicantInfo = {
        company: headData.company,
        emplid: headData.payeeId,
        deptid: headData.deptid,
        cname: headData.payeename,
        phone: headData.ext,
        curr: headData.currency,
        costdeptid: headData.costdeptid,
        isaccount: true,
      };
      this.cuser = headData.cuser;
      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.headForm.controls.projectCode.setValue(headData.projectcode);
      };

      this.headForm.controls.emplid.setValue(headData?.cuser); //申请人
      this.headForm.controls.applicantName.setValue(headData?.cname); //申请人姓名
      this.headForm.controls.dept.setValue(headData?.deptid); //申请人部门
      this.headForm.controls.ext.setValue(headData?.ext); //申请人分机
      this.headForm.controls.companyCode.setValue(headData.company); //公司别
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');
      this.headForm.controls.payee.setValue(headData?.payeeId); // 收款人工號
      await this.commonSrv.getCompanyList(headData?.payeeId).toPromise().then(
        (data) => {
          this.payeeCompanyList = data
        });
      this.headForm.controls.payeeName.setValue(headData?.payeename); // 收款人姓名
      this.headForm.controls.rno.setValue(headData?.rno); //報銷單號
      this.headForm.controls.status.setValue(headData?.status); // 狀態

      this.headForm.controls['selectedUser'].setValue({
        emplid: headData?.payeeId,
        name: headData?.payeename
      });
    }

    // 金額
    if (summaryAtmData != null) {
      this.headForm.controls.appliedTotal.setValue(summaryAtmData.amount);
      this.headForm.controls.actualTotal.setValue(summaryAtmData.actamt);
      this.headForm.controls.totalAmount.setValue(summaryAtmData.actamt);
      this.headForm.controls.individualTax.setValue(
        Number((summaryAtmData.amount - summaryAtmData.actamt).toFixed(2))
      );
    }

    // 報銷明細
    if (listData != null) {
      const maplistData = listData.map((o) => {
        let selfTaxAmt = 0;
        o.invList.filter((i) => i.undertaker == 'self')
          .map((i) => { selfTaxAmt += i.taxloss; });

        o.invList.map((i) => {
          if (i.expcode != null && i.expcode != '') {
            this.exTotalWarning.push(i.expcode);
          }
        });

        // 組裝檔案列表，參考 rq101 的做法
        let fileList = o.invList
          .filter((item) => item.invstat === 'N')
          .map((item) => ({
            id: o.seq,
            uid: item.item.toString(),
            name: item.invtypename,
            status: 'done',
            url: this.commonSrv.changeDomain(item.fileurl),
            type: item.filetype,
          }));

        let attachList = o.fileList
          .filter((f) => f.ishead == 'N' && f.status == 'F')
          .sort((a, b) => b.item - a.item)
          .map((f) => {
            const fileObj = {
              id: o.seq, // 檔案的 id 應該對應到明細的 id，這樣 reorderSeq 才能正確匹配
              seq: f.seq, // 保留原始的 seq
              uid: Guid.create().toString(),
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              category: f.category,
              source: '',
              originFileObj: null,
              path: f.path, // 保存 path 資訊
              tofn: f.tofn, // 保存 tofn 資訊
              cdate: f.cdate, // 保存創建時間，供 file-list-modal 顯示
            };
            return fileObj;
          });

        // 組裝發票明細列表，參考 rq101 的做法；異常提示使用 manual-exception-warning-sample（4 參數）
        const rowRate = o.rate != null && Number(o.rate) > 0 ? Number(o.rate) : 1;
        let invoiceDetailList = o.invList.map((i) => {
          const affordParty =
            i.undertaker == 'self'
              ? this.translate.instant('individual-afford')
              : i.undertaker == 'company'
                ? this.translate.instant('company-afford')
                : '';
          const toLocalTaxLossRaw = (i.taxloss ?? 0) * rowRate;
          // 如果是台幣四捨五入整數
          const toLocalTaxLoss = /^(NTD)$/i.test(this.curr || '')
            ? Math.round(toLocalTaxLossRaw)
            : Number(toLocalTaxLossRaw.toFixed(2));
          const baseCurrencyTaxLoss = toLocalTaxLoss;
          const exTipsText = i.expdesc
            ? this.commonSrv.FormatString(
              this.translate.instant('manual-exception-warning-sample'),
              i.invno == null ? this.translate.instant('null') : i.invno,
              (i.amount ?? 0).toLocaleString(),
              i.curr ?? '',
              i.expdesc,
              baseCurrencyTaxLoss.toLocaleString(),
              affordParty
            )
            : i.expcode;

          return {
            invoiceCode: i.invcode,
            invoiceNo: i.invno,
            amount: i.amount,
            taxLoss: i.taxloss,
            curr: i.curr,
            affordParty,
            disabled: i.abnormal == 'N',
            id: o.seq,
            index: i.item,
            uid: i.invoiceid || i.item,
            exTips: exTipsText,
            toLocalTaxLoss,
            affordPartyValue: i.undertaker,
            reason: i.expdesc,
            invdate: i.invdate,
            taxamount: i.taxamount,
            oamount: i.oamount,
            invstat: i.invstat,
            abnormalamount: i.abnormalamount,
            paymentName: i.paymentName,
            paymentNo: i.paymentNo,
            collectionName: i.collectionName,
            collectionNo: i.collectionNo,
            expdesc: i.expdesc,
            expcode: i.expcode,
            invdesc: i.invdesc,
            invtype: i.invtype,
            invoiceid: i.invoiceid,
            invabnormalreason: i.invabnormalreason,
            invty: i.invabnormalreason,
            invtypecode: i.invtypecode,
          };
        });

        return {
          seq: o.seq,
          feeDate: formatDateOnly(o.rdate),
          curr: o.currency,
          appliedAmount: o.amount1,
          toLocalCurrAmount: this.selectedArea === 'TW' ? Math.round(Number(o.baseamt)) : o.baseamt,
          exchangeRate: o.rate,
          expenseAttribDept: o.deptid,
          digest: o.summary,
          feeType: o.senarioid,
          scenarioTypeName: o.senarioname,
          remark: o.remarks,
          id: o.seq,
          disabled: false,
          whiteRemark: '',
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          senarioid: o.senarioid,
          invList: o.invList,
          fileList: fileList,
          invoiceDetailList: invoiceDetailList,
          attachList: attachList,
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
        };
      });
      this.listTableData = await Promise.all(maplistData);
      // 重新編排 seq 順序並同步檔案和發票
      let totalFileList: any[] = [];
      let totalInvoiceList: any[] = [];
      this.listTableData.forEach(detail => {
        totalFileList = totalFileList.concat(detail.fileList || []);
        totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
      });
      this.keyId = this.listTableData.sort((a, b) => b.id - a.id)[0].id;
      // 載入單據時依後端 seq 排序顯示，不呼叫 reorderSeq，以保持 seq 與各欄位與 DB 一致
      this.listTableData = this.listTableData.sort((a, b) => (a.seq || 0) - (b.seq || 0));
      this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList, totalInvoiceList);
      // 同步更新 totalFileList 和 totalDetailTableData
      this.totalFileList = totalFileList;
      this.totalDetailTableData = totalInvoiceList;
    }
    else {
      this.listTableData = [];
    }

    // 组装附件
    this.attachmentList.map(async (o) => {
      o.id = o.seq,
        o.uid = o.item.toString(),
        o.name = o.filename,
        o.status = 'done',
        o.url = this.commonSrv.changeDomain(o.url),
        o.type = o.filetype,
        o.originFileObj = await this.commonSrv.getFileData(o.url, o.filename, o.type);
    });

    this.fileList = this.totalFileList;
    this.isSpinning = false;
  }

  /** TW 時隱藏「含稅總金額」欄位*/
  get showInvoiceTaxColumns(): boolean {
    return this.selectedArea !== ERSConstants.Area.TW;
  }

  /** 不含稅金額 */
  getDetailPriceExcludingTax(data: ReturnTaiwanInfo): number {
    if (data?.exclusiveTaxAmt != null) return data.exclusiveTaxAmt;
    if (this.selectedArea === ERSConstants.Area.TW) {
      const scene = this.sceneList?.find((s: any) => s.id === data?.feeType || s.id === data?.senarioid);
      const isNtd = ((data?.curr ?? '') as string).toString().toUpperCase() === 'NTD';
      const decimals = isNtd ? 0 : 2;
      if (scene?.isvatdeductable) {
        return new Decimal(data?.appliedAmount ?? 0).div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
      }
      return data?.appliedAmount ?? 0;
    }
    // 非 TW：以表單「申請金額」為不含稅金額
    const applied = data?.appliedAmount ?? 0;
    if (applied != null && applied !== 0) return Number(applied);
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : (data?.invList?.length === 1 ? data.invList[0] : null);
    if (inv) {
      if (inv.amount != null) return Number(inv.amount);
      if (inv.oamount != null && inv.taxamount != null) return Number(inv.oamount) - Number(inv.taxamount);
    }
    return data?.appliedAmount ?? 0;
  }

  /** 稅額：TW 才用「申請金額 - 稅前金額」推導；非 TW 直接取發票稅額（不另外計算） */
  getDetailTaxAmount(data: ReturnTaiwanInfo): number {
    const amount1 = new Decimal(data?.appliedAmount ?? 0);
    const curr = ((data?.curr ?? '') as string).toString().toUpperCase();
    const decimals = (curr === 'NTD' || curr === 'VND') ? 0 : 2;

    // 非 TW：稅金直接取發票稅額，不做「含稅-未稅」計算
    if (this.selectedArea !== ERSConstants.Area.TW) {
      const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : (data?.invList?.length === 1 ? data.invList[0] : null);
      const tax = inv?.taxamount;
      return new Decimal(tax ?? 0)
        .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
        .toNumber();
    }

    // TW：依需求 稅額 = 申請金額(amount1) - 稅前金額(excludingTaxAmt)
    // 優先使用明細欄位 exclusiveTaxAmt；若無則使用既有的不含稅金額推導結果（與畫面顯示一致）
    const excludingTaxAmt = data?.exclusiveTaxAmt != null
      ? Number(data.exclusiveTaxAmt)
      : Number(this.getDetailPriceExcludingTax(data));

    return amount1
      .minus(new Decimal(excludingTaxAmt ?? 0))
      .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
      .toNumber();
  }

  /**
   * 存 DB 的明細稅額：
   * TW 維持「申請金額 - 不含稅金額」；
   * 非 TW 若對應單張發票，依申請金額占該發票含稅總額比例分攤發票稅額，避免部分請款時出現負值。
   */
  getPersistedDetailTaxAmount(data: ReturnTaiwanInfo, detailExclusiveTaxAmt?: number): number {
    const amount1 = new Decimal(data?.appliedAmount ?? 0);
    const curr = ((data?.curr ?? '') as string).toString().toUpperCase();
    const decimals = (curr === 'NTD' || curr === 'VND') ? 0 : 2;

    if (this.selectedArea !== ERSConstants.Area.TW) {
      const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : (data?.invList?.length === 1 ? data.invList[0] : null);
      const invoiceTotal = new Decimal(inv?.oamount ?? 0);
      const invoiceTax = new Decimal(inv?.taxamount ?? 0);

      if (inv && !invoiceTotal.isZero()) {
        return amount1
          .times(invoiceTax)
          .div(invoiceTotal)
          .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
          .toNumber();
      }

      return 0;
    }

    const excludingTaxAmt = detailExclusiveTaxAmt != null
      ? Number(detailExclusiveTaxAmt)
      : Number(this.getDetailPriceExcludingTax(data));

    return amount1
      .minus(new Decimal(excludingTaxAmt ?? 0))
      .toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP)
      .toNumber();
  }

  /** 稅額／不含稅顯示格式：NTD 整數、非 NTD 兩位小數 */
  getDetailTaxNumberFormat(data: ReturnTaiwanInfo): string {
    return ((data?.curr ?? '') as string).toString().toUpperCase() === 'NTD' ? '1.0-0' : '1.0-2';
  }
  /**
   * 報銷情景資料
   */
  getSceneList(value: string) {
    if (value) {
      this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
        { Companycategory: value, Category: "reimbursement", Keyword: '' }
      ).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            // 過濾報銷情景 模組代碼 = 3 (返台車資)
            this.sceneList = res.body.data.filter(item => item.extraformcode == '3');
            this.updateTableDataDetails(this.listTableData, this.sceneList);
          } else {
            this.errorMessage(res.body.message);
          }
        } else {
          this.errorMessage('server-error');
        }
      });
    }
  }
  /*
  ** 公司別查詢
  */
  getCompanyData(value: string) {
    this.commonSrv.getCompanyList(value).subscribe({
      next: (data) => {
        this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(data || []) as BDcompanyCategory[];
        if (this.companyList.length > 0) {
          this.companyList.sort((a, b) => (a.primary === b.primary ? 0 : a.primary ? -1 : 1));
          if (this.companyList[0].primary && !this.headForm.controls.rno.value) {
            this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
          }
          const primary = this.companyList.find(c => c.primary) || this.companyList[0];
          this.headForm.controls.companyCode.setValue(primary.companyCategory);
          this.selectedArea = primary.area;
          this.selectedCompanySap = primary.companySap;
          this.curr = primary.baseCurrency;
        }
      },
      error: (err) => {
        this.message.error(err.message ?? this.translate.instant('server-error'), {
          nzDuration: 6000,
        });
      },
    });
  }
  /*
  ** 更新 listdatTable
  */
  async updateTableDataDetails(listTableData: ReturnTaiwanInfo[], sceneList: any[]): Promise<ReturnTaiwanInfo[]> {
    // 遍历现有 listTableData 数据并更新特定字段
    const updatedData = listTableData.map((item) => {
      // 根据 senarioid 匹配 sceneList 中的数据
      const matchData = sceneList.find((scene) => scene.id === item.senarioid);
      // 如果找到匹配的数据，则更新需要的字段
      if (matchData) {
        item.isRequiresinvoice = matchData.requiresinvoice ?? false;
        item.isRequiresattachment = matchData.requiresattachment ?? false;
        item.isRequirespaperattachment = matchData.requirespaperattachment ?? false;
        item.fileRequstTips = matchData.attachmentnotice ?? '';
        item.fileCategory = matchData.attachmentname ?? '';
      } else {
        // 没找到对应的匹配数据，默认填充
        item.isRequiresinvoice = false;
        item.isRequiresattachment = false;
        item.isRequirespaperattachment = false;
        item.fileRequstTips = '';
        item.fileCategory = '';
      }
      // 返回更新后的 item
      return item;
    });
    // 返回 Promise 格式以便能配合异步流程
    return Promise.resolve(updatedData);
  }
  /*
  ** ProjectCode 查詢
  */
  getProjectCode(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.errorMessage('Please choose company first!')
      return;
    }
    if (value.length > 0) {
      const params = {
        code: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.GetProjectCode, params).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
        } else {
          this.errorMessage(res.message)
        }
      });
    } else this.projectCodeList = [];
  }
  /*
  **  費用歸屬部門
  */
  getDeptList(value) {
    if (!this.headForm.controls.companyCode.value) {
      this.errorMessage('Please choose company first!');
    }
    if (value.length > 0) {
      const params = {
        deptid: value,
        company: this.headForm.controls.companyCode.value,
      };
      this.service.doGet(this.environmentConfig.authConfig.ersUrl + URLConst.GetDeptList, params).subscribe((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body?.map((item) => {
            return {
              deptId: item.deptid,
              deptName: item.descr,
              deptLabel: `${item.deptid} : ${item.descr}`,
            };
          });

          // 收款人部門資訊
          if (this.deptList.length > 0) {
            this.costdeptid = this.deptList[0];
            this.listForm.controls.expenseAttribDept.setValue(this.deptList[0].deptId);
          }
          else {
            this.deptList = [];
          }
        } else {
          this.errorMessage(res.message);
        }
      });
    } else this.deptList = [];
  }

  /*
  ** 添加发票时，台湾发票需要根据报销情景的是否为VAT，来决定是否带出税额，税率相关栏位
  */
  onExpenseSenarioChange(value): void {
    if ((this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WHQ
      || this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WIH) && !!value) {
      this.senarioInfo = value;
    }
  }
  /*
  **  新增報銷 初始化資料
  */
  resetFormData(first: boolean = false) {
    this.fileList = []; // 附件
    this.detailTableData = []; // 發票 Table
    this.attachList = []; // 附件 Table
    this.expname = '';
    let deptId = null;
    if (this.headForm.controls.companyCode.value) {
      this.deptList = [];
      this.deptList.push(this.costdeptid);
      deptId = this.costdeptid.deptId;
    }

    if (first) {
      this.listForm.controls.expenseAttribDept.setValue(deptId);
      this.listForm.controls.curr.setValue(this.curr);
    } else {
      this.keyId++;
      this.listForm.reset({
        disabled: false,
        id: this.keyId,
        curr: this.curr,
        expenseAttribDept: deptId,
      });
    }
  }
  /*
  ** 報銷明細
  */
  onCurrentPageDataChange(listOfCurrentPageData: ReturnTaiwanInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  /*
  ** 報銷明細
  */
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(
      ({ disabled }) => !disabled
    );
    this.checked = listOfEnabledData.every(({ id }) =>
      this.setOfCheckedId.has(id)
    );
    this.indeterminate =
      listOfEnabledData.some(({ id }) => this.setOfCheckedId.has(id)) &&
      !this.checked;
  }
  /*
  ** 報銷明細
  */
  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }
  /*
  ** 報銷明細
  */
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }
  /*
  ** 更新報銷明細
  */
  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /*
  ** 新增報銷明細 model (入無任何報銷情景則無法新增)
  */
  addItem(): void {
    if (this.sceneList.length == 0) {
      return this.errorMessage('no-expense-scenario');
    }
    this.addloading = true;
    this.resetFormData();
    this.showModal = true;
  }

  /*
  ** 發票明細
  */
  checkInvoiceDetail(id: number): void {
    // 參考 rq101 的做法，從 listTableData 取得對應的 invoiceDetailList，供 file-list-modal 使用
    if (this.listTableData.filter((o) => o.id == id).length > 0) {
      let rowData = this.listTableData.filter((o) => o.id == id);
      this.fileList = rowData[0].invoiceDetailList || [];
    }
  }
  /*
  ** 編輯報銷明細
  */
  editRow(id: number): void {
    this.detailTableData = [];
    let rowFormData = this.listTableData.filter((d) => d.id == id)[0];
    this.listForm.reset(rowFormData);
    this.deptList.push({
      deptId: rowFormData.expenseAttribDept,
      deptName: '',
      deptLabel: rowFormData.expenseAttribDept,
    });
    // 參考 rq101 的做法，從明細的 invoiceDetailList 和 fileList 取得資料
    this.detailTableData = rowFormData.invoiceDetailList || [];
    this.detailTableData = [...this.detailTableData];
    this.fileList = rowFormData.fileList || [];
    this.attachList = rowFormData.attachList || [];
    this.showModal = true;
  }
  /*
  ** 刪除報銷明細
  */
  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {
      //多选操作
      this.listTableData = this.listTableData.filter(
        (d) => !this.setOfCheckedId.has(d.id)
      );
      this.setOfCheckedId.clear();
    } else {
      this.listTableData = this.listTableData.filter((d) => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    // 重新編排 seq 順序並同步檔案和發票，參考 rq101 的做法
    let totalFileList: any[] = [];
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalFileList = totalFileList.concat(detail.fileList || []);
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList, totalInvoiceList);
    // 同步更新 totalFileList 和 totalDetailTableData
    this.totalFileList = totalFileList;
    this.totalDetailTableData = totalInvoiceList;
    this.setStatistic();
    this.deleteloading = false;
  }
  /*
  ** 加載 loading 控制
  */
  loading(value: boolean) {
    this.isSpinning = value;
    this.isSaveLoading = value;
  }
  /*
  ** 申請報銷視窗新增按鈕
  */
  handleOk(): void {
    this.loading(true);
    this.listForm.controls.invoiceDetailList.setValue(this.detailTableData);

    // 必填欄位確認
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.errorMessage('fill-in-form');
      this.addloading = false;
      this.loading(false);
      return;
    }
    // 申請金額
    let amount = this.listForm.controls.appliedAmount.value;
    if (amount == 0) {
      this.errorMessage('amount-zero-error');
      this.addloading = false;
      this.loading(false);
      return;
    }
    // 佐證文件檢測 (CN)
    if (this.isRequiresattachment && this.attachList.length == 0 && this.showUpload) {
      this.errorMessage('upload-attachment-required');
      this.addloading = false;
      this.loading(false);
      return;
    }

    // 待確認
    let totalExAmount = 0;
    let invoiceExAmount = 0;
    this.detailTableData.map((o) => {
      if (o.disabled) {
        invoiceExAmount += Number(o.oamount);
        totalExAmount += Number(o.oamount);
      }
      totalExAmount += Number(o.amount);
    });
    if (invoiceExAmount > 0) {
      if (Number(Number(totalExAmount).toFixed(2)) < Number(Number(amount).toFixed(2))) {
        this.errorMessage('amount-error-ex-ap', [amount.toLocaleString(), totalExAmount.toLocaleString()]);
        return;
      }
    }
    else {
      if (totalExAmount != 0 && Number(Number(totalExAmount).toFixed(2)) != Number(Number(amount).toFixed(2))) {
        this.errorMessage('amount-error-ex-ap', [amount.toLocaleString(), totalExAmount.toLocaleString()]);
        return;
      }
    }
    this.setListTableData();
  }

  setListTableData(): void {
    let amount = this.listForm.controls.appliedAmount.value;
    this.listForm.controls.exchangeRate.setValue(this.exchangeRate);
    const toLocalRaw = amount * this.exchangeRate;
    // TW 地區：折算本位幣四捨五入到整數；非 TW 保留兩位小數
    const toLocalCurrValue = this.selectedArea === 'TW'
      ? Math.round(toLocalRaw)
      : Number(toLocalRaw.toFixed(2));
    this.listForm.controls.toLocalCurrAmount.setValue(toLocalCurrValue);

    let feeDType = typeof this.listForm.controls.feeDate.value;
    if (this.listForm.controls.feeDate.value != null && feeDType != 'string') {
      let feeDate =
        this.listForm.controls.feeDate.value == null
          ? null
          : format(this.listForm.controls.feeDate.value, 'yyyy/MM/dd');
      this.listForm.controls.feeDate.setValue(feeDate);
    }
    let scenarioTypeName = this.sceneList.filter(
      (o) => o.id == this.listForm.controls.feeType.value
    )[0].senarioname;
    let data = this.listForm.getRawValue();
    data['scenarioTypeName'] = scenarioTypeName;

    let rowId = this.listForm.controls.id.value;
    const existingItem = this.listTableData.find(o => o.id === rowId);
    this.listTableData = this.listTableData.filter((o) => o.id != rowId);

    // 設置新增/編輯的檔案和發票的 id 為 rowId，參考 rq101 的做法
    if (this.fileList.length > 0) {
      this.fileList.forEach(file => {
        file.id = rowId;
      });
      data['fileList'] = this.fileList;
    } else {
      data['fileList'] = [];
    }

    // 附件
    if (this.attachList.length > 0) {
      this.attachList.forEach(file => {
        file.id = rowId;
      });
      data['attachList'] = this.attachList;
    } else {
      data['attachList'] = [];
    }

    if (this.detailTableData.length > 0) {
      this.detailTableData.forEach(invoice => {
        invoice.id = rowId;
      });
      data['invoiceDetailList'] = this.detailTableData;
    } else {
      data['invoiceDetailList'] = [];
    }

    // 计算amount2
    let selfAmt = 0;
    this.selectedVatrate = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.incomeTaxRate || 0;
    data.invoiceDetailList
      .forEach((e) => {
        if (e.affordPartyValue == 'self') {
          selfAmt += Number(e.amount * this.selectedVatrate);
        }
        e.taxloss = Number((e.amount * this.selectedVatrate).toFixed(2));
        e.taxLoss = e.taxloss;
        const baseCurrencyTaxLossRaw = e.taxloss * this.exchangeRate;
        // 如果是台幣四捨五入整數
        const baseCurrencyTaxLoss = /^(NTD)$/i.test(this.curr || '')
          ? Math.round(baseCurrencyTaxLossRaw)
          : Number(baseCurrencyTaxLossRaw.toFixed(2));
        e.exTips = e.expdesc ? this.commonSrv.FormatString(
          this.translate.instant('manual-exception-warning-sample'),
          e.invoiceNo == null ? this.translate.instant('null') : e.invoiceNo,
          data.appliedAmount.toLocaleString(),
          data.curr,
          e.expdesc,
          baseCurrencyTaxLoss.toLocaleString(),
          e.affordParty
        ) : null;
      });
    data['selfTaxAmt'] = Number(selfAmt.toFixed(2));
    data.toLocalAmt = data.appliedAmount * this.exchangeRate;
    let actualAmt = Number(
      (this.listForm.controls.toLocalCurrAmount.value - selfAmt).toFixed(2)
    );
    data['actualAmt'] = Number(actualAmt.toFixed(2));

    // 新增設置 seq；編輯，保留原有 seq
    if (!existingItem) {
      // 新增
      data['seq'] = this.listTableData.length + 1;
    } else {
      // 編輯
      data['seq'] = existingItem.seq || this.listTableData.length + 1;
    }

    // 確保 data.id 與 rowId 一致
    data['id'] = rowId;

    // 報銷情景相關欄位 (佐證文件)
    data['isRequiresinvoice'] = this.isRequiresinvoice;
    data['isRequiresattachment'] = this.isRequiresattachment;
    data['isRequirespaperattachment'] = this.isRequirespaperattachment;
    data['fileRequstTips'] = this.fileRequstTips;
    data['fileCategory'] = this.fileCategory;

    data['taxexpense'] = this.getDetailTaxAmount(data);
    data['exclusiveTaxAmt'] = this.getDetailPriceExcludingTax(data);

    this.listTableData.push(data);
    // 重新編排 seq 順序並同步檔案和發票的 seq
    let totalFileList: any[] = [];
    let totalInvoiceList: any[] = [];
    this.listTableData.forEach(detail => {
      totalFileList = totalFileList.concat(detail.fileList || []);
      totalInvoiceList = totalInvoiceList.concat(detail.invoiceDetailList || []);
    });
    this.commonSrv.reorderSeq('seq', this.listTableData, totalFileList, totalInvoiceList);
    // 同步更新 totalFileList 和 totalDetailTableData
    this.totalFileList = totalFileList;
    this.totalDetailTableData = totalInvoiceList;

    this.listTableData = [...this.listTableData]; // 刷新表格
    this.setStatistic();
    this.showModal = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.isSpinning = false;
  }

  // 收款人模糊查詢變更
  onSelectedUserChange(user: EmplidData | null): void {
    this.headForm.controls['selectedUser'].setValue(user);
    this.headForm.controls['payee'].setValue(user.emplid);
    this.headForm.controls['payeeName'].setValue(user.name);
  }

  setStatistic(): void {
    let appliedTotal = 0;
    let selfTax = 0;
    if (this.listTableData.length > 0) {
      this.headForm.controls.emplid.disable({ emitEvent: false });
      this.headForm.controls.companyCode.disable({ emitEvent: false });
    } else {
      this.headForm.controls.emplid.enable({ emitEvent: false });
      this.headForm.controls.companyCode.enable({ emitEvent: false });
    }
    this.listTableData.map((o) => {
      appliedTotal += Number(o.toLocalCurrAmount);
    });
    this.totalDetailTableData
      .filter((o) => o.affordPartyValue == 'self')
      .map((e) => (selfTax += Number(e.taxLoss ? e.taxLoss : 0)));
    appliedTotal = Number(appliedTotal.toFixed(2));
    selfTax = Number(selfTax.toFixed(2));
    this.headForm.controls.appliedTotal.setValue(appliedTotal);
    this.headForm.controls.totalAmount.setValue(appliedTotal);
    this.headForm.controls.individualTax.setValue(selfTax);
    this.headForm.controls.actualTotal.setValue(
      Number((appliedTotal - (selfTax ? selfTax : 0)).toFixed(2))
    );
    // 异常提示：
    this.exTotalWarning = [];
    let idx = 0;
    this.totalDetailTableData.map((o) => {
      if (!!o.exTips || !o.disabled) {
        this.exTotalWarning.push(++idx + '. ' + o.exTips);
      }
    });

    //WTX的单据检查费用归属部门，如果是C开头的，则projectcode必填
    if (this.headForm.controls.companyCode.value === ERSConstants.CompanyList.WTX) {
      let projectCodeRequired = false;
      this.listTableData.forEach((o) => {
        if (o.expenseAttribDept?.toUpperCase().startsWith('C')) {
          projectCodeRequired = true;
          return;
        }
      });
      if (projectCodeRequired) {
        this.headForm.get('projectCode').setValidators(Validators.required);
        this.headForm.get('projectCode').markAsDirty();
        this.headForm.get('projectCode').updateValueAndValidity();
      } else {
        this.headForm.get('projectCode').clearValidators();
        this.headForm.get('projectCode').updateValueAndValidity();
      }
    }
  }

  /*
  ** 申請報銷視窗取消按鈕
  */
  handleCancel(): void {
    this.showModal = false;
    this.addloading = false;
  }

  // 文件上传验证逻辑
  beforeUploadHandler(listName: 'attachmentList' | 'attachList') {
    return (file: NzUploadFile, fileList: NzUploadFile[]) => {
      const targetList = listName === 'attachmentList' ? this.attachmentList : this.attachList;

      return new Observable((observer: Observer<boolean>) => {
        // 設定檔案是否可重複
        const uploadedFile = targetList.find((existingFile) => existingFile.name === file.name);
        const canUpload = !uploadedFile;

        // 重複文件的錯誤處理
        if (!canUpload) {
          this.errorMessage('has-been-uploaded-that', [
            uploadedFile[0].originFileObj.name,
            uploadedFile[0].name,
          ]);
        }

        observer.next(canUpload); // 是否允许上传
        observer.complete();
      });
    };
  }


  // 文件列表变更事件处理 (Head)
  onFileListChange(updatedFiles: NzUploadFile[], listName: 'attachmentList' | 'attachList'): void {
    if (listName === 'attachmentList') {
      this.attachmentList = updatedFiles; // 更新主檔案列表
    } else if (listName === 'attachList') {
      this.attachList = updatedFiles; // 更新一般附件列表
    }
  }

  // 文件移除事件处理 (Head)
  onFileRemove(file: NzUploadFile, listName: 'attachmentList' | 'attachList'): void {
    if (listName === 'attachmentList') {
      this.attachmentList = this.attachmentList.filter((item) => item.uid !== file.uid);
      console.log('Head Upload:', file);
    } else if (listName === 'attachList') {
      this.attachList = this.attachList.filter((item) => item.uid !== file.uid);
      console.log('Detail Upload:', file);
    }
  }

  /*
  ** 發票新增按鈕
  */
  addInvoice(value): void {
    this.detailTableData = [];
    this.fileList = [];
    let amount = 0;
    value.forEach((o) => {
      let item = o;
      if (o.oamount != null && o.oamount !== undefined && o.oamount !== '') {
        amount += o.oamount;
      }
      item['uid'] = (++this.uid).toString();
      item['index'] = this.uid.toString();
      this.detailTableData.push(item);
      // 參考 rq101 的做法，fileList 的 id 使用 o.id（從子組件傳來的發票 id）
      this.fileList.push({
        id: o.id,
        uid: o.invoiceid || o.uid || (++this.uid).toString(),
        url: o.fileurl || o.url,
        name: o.invtypename || o.name || o.invdesc,
        upload: true,
      });
    });

    if (value != null && value.length > 0) {
      if (value[0].curr != null && value[0].curr !== undefined && value[0].curr !== '') {
        this.listForm.controls.curr.setValue(value[0].curr);
      }
      if (value[0].invdate != null && value[0].invdate !== undefined && value[0].invdate !== '') {
        this.listForm.controls.feeDate.setValue(value[0].invdate);
      }
      if (typeof amount === 'number' && !isNaN(amount)) {
        this.listForm.controls.appliedAmount.setValue(amount);
      }
      //台灣區，若發票起訖地和摘要有值的話需帶回來並放到費用摘要欄位
      if (this.selectedArea === ERSConstants.Area.TW) {
        let digest = '';
        const start = value[0].startstation?.trim();
        const end = value[0].endstation?.trim();
        const remark = value[0].remarks?.trim();
        const routeParts: string[] = [];
        if (start) routeParts.push(start);
        if (end) routeParts.push(end);
        // 處理起站/終站（用 - 連）
        if (routeParts.length === 2) {
          digest = routeParts.join(' - ');
        } else if (routeParts.length === 1) {
          digest = routeParts[0];  // 只有起站或只有終站
        }
        // 處理備註（用 , 接）
        if (remark) {
          const separator = digest ? ', ' : '';
          digest += separator + remark;
        }

        this.listForm.controls.digest.setValue(digest)
      }

    }
    this.listForm.controls.invoiceDetailList.setValue(this.detailTableData);
    this.detailTableData = [...this.detailTableData];
  }

  /*
  ** 調用發票元件
  */
  showAddInvliceModalNew() {
    this.addInvoicesComponent.showAddInvoiceModal();
  }

  /*
  ** 調用發票元件
  */
  onInvoiceAdded(Id: any) {
    this.invoicesModal.addInvoiceToSelect(Id);
  }

  /*
  ** 送單檢測數據
  */
  checkParam(action: string): boolean {

    // 銀行卡檢測
    if (!this.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.errorMessage('have-not-bank-card');
    }

    // 必填欄位檢測
    if (!this.headForm.valid) {
      let invalidFields: string[] = [];

      Object.entries(this.headForm.controls).forEach(([key, control]) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
          invalidFields.push(key);
        }
      });

      // 錯誤提示，並顯示具體必填欄位
      const errorMessage = invalidFields.length
        ? `請填寫必填欄位: ${invalidFields.join(', ')}`
        : '表單驗證失敗。';
      console.error(errorMessage); // 打印到日誌
      this.errorMessage('fill-in-form', [errorMessage]); // 可在UI上顯示具體內容
      return false;
    }



    // 佐證文件 (TW 檢測)
    if (action == 'submit' && !this.showUpload) {
      if (!this.attachmentList.length && this.isRequiresattachment) {
        this.errorMessage('upload-attachment-required');
        return false;
      }
    }

    //检查当前收款人变更时是否有当前公司别权限
    if (this.headForm.controls.payee.value !== this.headForm.controls.emplid.value) {
      let mapCompany = this.payeeCompanyList.find(x => x.companyCategory === this.headForm.controls.companyCode.value);
      if (!mapCompany) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('differentCompanyWarning'),
            this.headForm.controls.companyCode.value
          ),
          { nzDuration: 6000 }
        );

        return false;
      }
    }

    return true;
  }

  /**
   * 檢查重複費用（僅在 submit 時呼叫）
   */
  async checkDuplicateExpenseBeforeSubmit(): Promise<void> {
    this.dupExpenseMsg = '';
    this.duplicateExpenseDigest = '';
    const detailDtos = this.listTableData.map((o) => {
      const feeTypeData = this.sceneList.filter((i) => i.id == o.feeType)[0];
      return {
        rno: this.headForm.controls.rno.value,
        keep: null,
        rdate: o.feeDate,
        expcode: feeTypeData?.expensecode,
        amount1: o.appliedAmount,
        formcode: ERSConstants.FormCode.CASH_6,
        company: this.headForm.controls.companyCode.value,
        payeeid: this.headForm.controls.payee.value,
        costdeptid: o.expenseAttribDept,
        collectionNo: this.totalDetailTableData[0]?.collectionNo,
      };
    });
    const checkRes = await this.commonSrv.getDuplicateFormInfo(detailDtos);
    if (checkRes?.body?.data) {
      let idx = 1;
      this.listTableData.forEach((o) => {
        const feeTypeData = this.sceneList.filter((i) => i.id == o.feeType)[0];
        const oDate = formatDateOnly(o.feeDate) ?? '';
        checkRes.body.data.some((d: any) => {
          if (formatDateOnly(d.rdate) === oDate && d.expcode === feeTypeData?.expensecode && d.amount1 === o.appliedAmount) {
            this.dupExpenseMsg += this.commonSrv.FormatString(
              this.translate.instant('duplicateExpenseWarning'),
              idx,
              d.rno,
              d.cuser,
            ) + '<br>';
            return true;
          }
          return false;
        });
        idx++;
      });
    }
  }

  /**
   * 檢查重複費用摘要（彈窗確認後）
   */
  checkDuplicateExpenseDigest(): void {
    if (!(this.duplicateExpenseDigest || '').trim()) {
      this.message.error(this.translate.instant('fill-in-form'), { nzDuration: 6000 });
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }
    this.showDuplicateExpenseModal = false;
    if (this.action === 'save') {
      this.save();
    } else {
      this.submit();
    }
  }

  /**
   * 保存或送出前檢查是否有重複費用（僅送出時檢核類似單據）
   */
  async checkBeforeSaveAndSubmit(action: string): Promise<void> {
    this.isSpinning = true;
    this.isSaveLoading = true;
    this.action = action;

    if (action === 'submit' && this.selectedArea === ERSConstants.Area.TW) {
      await this.checkDuplicateExpenseBeforeSubmit();
      if (this.dupExpenseMsg) {
        this.showDuplicateExpenseModal = true;
        this.isSpinning = false;
        this.isSaveLoading = false;
        return;
      }
    }

    if (action === 'save') {
      this.save();
    } else {
      this.submit();
    }
  }

  submit(): void {
    this.loading(true);
    if (!this.checkParam('submit')) {
      this.loading(false);
      return;
    }

    let formData = this.SetParam();
    // 提交表單
    this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.SubmitRq601,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        let tips = res.body.message;
        this.modal.success({
          nzTitle: this.translate.instant('submit-successfully'),
          nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
          nzOkText: this.translate.instant('createNew'),
          nzClosable: false,
          nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
            this.router.navigate(['/ers/rq601']);
          })   // reset form data
        });
      } else
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }

  save(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.checkParam('save')) return;
    let formData = this.SetParam();
    //暫存表單
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.SaveRq601, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.message.success(
          this.translate.instant('save-successfully') +
          `Request NO: ${res.body.data.rno}`
        );
        this.headForm.controls.rno.setValue(res.body.data.rno);
        if (!this.cuser) {
          this.cuser = this.userInfo?.emplid;
        }
      }
      else {
        this.errorMessage('server-error');
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }

  SetParam(): FormData {
    const formData = new FormData();
    //#region 组装数据
    let rno = this.headForm.controls.rno.value;
    let headData = {
      rno: rno,
      cname: this.headForm.controls.applicantName.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      companySap: this.selectedCompanySap,
      projectcode: this.headForm.controls.projectCode.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      currency: this.curr,
      payeeId: this.headForm.controls.payee.value,
      payeename: this.headForm.controls.payeeName.value,
      status: this.headForm.controls.status.value,
    };
    formData.append('head', JSON.stringify(headData));

    const expDigestStr = this.duplicateExpenseDigest
      ? this.dupExpenseMsg + this.commonSrv.FormatString(this.translate.instant('dupExpenseTips'), this.duplicateExpenseDigest)
      : '';
    let listData = this.listTableData.map((o) => {
      let feeTypeData = this.sceneList.filter(
        (i) => i.id == o.feeType
      )[0];
      const decimals = this.formatService.isNTDOrVND(o.curr) ? 0 : 2;
      let detailExclusiveTaxAmt: number;
      if (o.exclusiveTaxAmt != null) {
        detailExclusiveTaxAmt = o.exclusiveTaxAmt;
      } else if (this.selectedArea === ERSConstants.Area.TW) {
        const scene = this.sceneList?.find((s: any) => s.id === o.feeType || s.id === o.senarioid);
        if (scene?.isvatdeductable) {
          const amount1 = new Decimal(o.appliedAmount ?? 0);
          detailExclusiveTaxAmt = amount1.div(1.05).toDecimalPlaces(decimals, Decimal.ROUND_HALF_UP).toNumber();
        } else {
          detailExclusiveTaxAmt = o.appliedAmount ?? 0;
        }
      } else {
        const inv = o.invoiceDetailList?.length === 1 ? o.invoiceDetailList[0] : (o.invList?.length === 1 ? o.invList[0] : null);
        if (inv) {
          detailExclusiveTaxAmt = inv.amount != null ? Number(inv.amount) : (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : o.appliedAmount ?? 0);
        } else {
          detailExclusiveTaxAmt = o.appliedAmount ?? 0;
        }
      }
      const detailTaxexpense = this.getPersistedDetailTaxAmount(o, detailExclusiveTaxAmt);
      return {
        rno: rno,
        seq: o.seq,
        rdate: o.feeDate,
        deptid: o.expenseAttribDept,
        currency: o.curr,
        amount1: Number(o.appliedAmount),
        baseamt: this.formatService.roundMoneyByCurrency(Number(o.toLocalCurrAmount), this.curr),
        rate: o.exchangeRate,
        summary: expDigestStr ? (o.digest + ' ' + expDigestStr) : o.digest,
        expcode: feeTypeData.expensecode,
        expname: this.commonSrv.getExpenseNameByArea(
          this.selectedArea,
          this.expensecodeList.find(item => item.expcode === feeTypeData.expensecode)
        ),
        senarioname: o.scenarioTypeName,
        remarks: o.remark,
        basecurr: this.curr,
        acctcode: feeTypeData?.accountcode,
        acctname: feeTypeData?.accountname,
        amount: this.formatService.roundMoneyByCurrency(Number(o.actualAmt), this.curr),
        senarioid: feeTypeData.id,
        taxexpense: Number(detailTaxexpense),
        exclusiveTaxAmt: Number(detailExclusiveTaxAmt),
        projectcode: this.headForm.controls.projectCode.value,
        payeeId: this.headForm.controls.payee.value,
        payeename: this.headForm.controls.payeeName.value,
      };
    });
    formData.append('detail', JSON.stringify(listData));

    let detailData = this.totalDetailTableData.map((o) => {
      return {
        seq: o.seq,
        item: Number(o.index),
        invcode: o.invoiceCode,
        invno: o.invoiceNo,
        amount: o.amount,
        taxloss: Number(o.taxLoss ?? 0),
        curr: o.curr,
        undertaker: o.affordPartyValue,
        invdate: o.invdate,
        taxamount: o.taxamount,
        oamount: o.oamount,
        invstat: o.invstat,
        abnormalamount: o.abnormalamount,
        paymentName: o.paymentName,
        paymentNo: o.paymentNo,
        collectionName: o.collectionName,
        collectionNo: o.collectionNo,
        expdesc: o.expdesc,
        expcode: o.exTips,
        invdesc: o.invdesc,
        invtype: o.invtype,
        invtypecode: o.invtypecode,
        reason: o.reason,
        abnormal: o.disabled ? 'N' : 'Y',
        invoiceid: o.invoiceid,
        invabnormalreason: o.invabnormalreason,
      };
    });
    formData.append('inv', JSON.stringify(detailData));
    console.log('inv', detailData);
    console.log('inv', JSON.stringify(detailData));
    let invoiceFileData = this.totalFileList.map((o) => {
      return {
        rno: rno,
        seq: o.seq,
        item: Number(o.uid),
        filetype: o.type,
        filename: o.name,
        ishead: 'N',
        key: Guid.create().toString(),
      };
    });

    // Detail 附件
    let attachData = [];
    this.listTableData.forEach(item => {
      if (item.attachList && item.attachList.length > 0) {
        const data = item.attachList.map((o) => {
          return {
            rno: rno,
            seq: o.id,
            item: o.index,
            filetype: o.type,
            filename: o.filename || o.name,
            tofn: o.tofn,
            category: o.category,
            ishead: 'N',
            status: 'F',
            key: o.uid,
            path: o.path,
          };
        });
        attachData = [...attachData, ...data]; // 汇总所有的附件数据
      }
    });
    // Head 附件
    let item = 0;
    let attachmentData = this.attachmentList.map((o) => {
      return {
        rno: rno,
        seq: 0,
        item: item++,
        filetype: o.type,
        filename: o.name,
        ishead: 'Y',
        key: o.uid,
      };
    });

    formData.append('file', JSON.stringify(attachmentData.concat(attachData)));

    let amountData = {
      rno: rno,
      currency: this.curr,
      amount: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.appliedTotal.value), this.curr),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.headForm.controls.actualTotal.value), this.curr),
    };
    formData.append('amount', JSON.stringify(amountData));

    this.attachmentList.forEach((file: any) => {
      formData.append(file.uid, file.originFileObj);
    });

    // 3. append 明細附件實體檔案
    this.listTableData.forEach(item => {
      if (item.attachList && item.attachList.length > 0) {
        item.attachList.forEach((file: any) => {
          if (file.originFileObj) {
            formData.append(file.uid, file.originFileObj, file.filename || file.name);
          }
        });
      }
    });

    //#endregion
    return formData;
  }


  async getGetCostDeptid(deptid: string, company: string): Promise<any> {
    // 构造 HttpParams
    let params = new HttpParams()
      .set('deptid', deptid)
      .set('company', company);
    return firstValueFrom(
      this.service.doGet(
        this.environmentConfig.authConfig.ersUrl + URLConst.GetCostDeptid + '?deptid=' + deptid + '&company=' + company,
        null
      ));
  }

  // 發票明細下載
  DownloadInvs() {
    let totalDetailTableData = [];
    this.listTableData.map((o) => {
      o.invList.map((i) => {

        i.scenarioTypeName = this.sceneList.find(x => x.id === o.feeType)?.senarioname;
        totalDetailTableData = totalDetailTableData.concat(i);

      });
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }

  print() {
    this.commonSrv.print(new Set<string>([this.rno]))
  }

  /**
   * 获取费用代码列表
   */
  GetExpenseList() {
    this.expensecodeList = [];
    this.service.doGet(URLConst.GetExpenseList, null).subscribe((res) => {
      if (res && res.status === 200) {
        this.expensecodeList = res.body.data;
      } else {
        this.message.error(res.message);
      }
    });
  }
}
