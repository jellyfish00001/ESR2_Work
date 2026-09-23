import { Component, EventEmitter, Input, OnInit, Output, ViewChild, ViewEncapsulation } from "@angular/core";
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from "@angular/forms";
import { DomSanitizer } from "@angular/platform-browser";
import { ActivatedRoute, Router } from "@angular/router";
import { TranslateService } from "@ngx-translate/core";
import { NzMessageService } from "ng-zorro-antd/message";
import { NzModalService } from "ng-zorro-antd/modal";
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from "ng-zorro-antd/upload";
import { BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, lastValueFrom, map, Observable, Observer, switchMap } from "rxjs";
import { URLConst } from "src/app/shared/const/url.const";
import { AuthService } from "src/app/shared/service/auth.service";
import { CommonService } from "src/app/shared/service/common.service";
import { WebApiService } from "src/app/shared/service/webapi.service";
import { InvoiceFieldDefinition, InvoiceInfo } from "./classes/data-item";
import { InvoiceValidationService } from "./classes/InvoiceValidationService";
import { InvoiceFormFieldComponent } from "./invoice-form-field/invoice-form-field.component";
import { format } from 'date-fns';
import { ERSConstants } from "src/app/common/constant";
import { Approver } from "src/app/shared/models/assign-step";
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { InvoiceDataService } from "src/app/ERS-Pages/add-invoices/classes/invoice-data.service";
import { INVOICE_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { de } from "date-fns/locale";


@Component({
  standalone: false,
  selector: 'add-invoices',
  templateUrl: './add-invoices.component.html',
  styleUrls: ['./add-invoices.component.scss'],
  encapsulation: ViewEncapsulation.None
})

export class AddInvoicesComponent implements OnInit {
  @ViewChild('editFormFields') editFormFields: InvoiceFormFieldComponent;// 用于获取子组件的表单实例
  @ViewChild('viewFormFields') viewFormFields: InvoiceFormFieldComponent;
  @ViewChild('addFormFields') addFormFields: InvoiceFormFieldComponent;
  @Output() invoiceAdded = new EventEmitter<any>();
  @Input() isShowButton: boolean = false; // 由父组件传值控制
  @Input() company!: string;
  @Input() companyList: any[] = [];
  @Input() senario: any;
  @Input() descriptionNotice: string = ''
  readonly tagColors = INVOICE_TAG_COLORS;
  nzFilterOption = () => true;
  screenHeight: any;
  screenWidth: any;
  minWidth: any;
  queryForm: UntypedFormGroup;
  isSpinning = false;
  isSaveLoading = false;
  userInfo: any;
  invoiceItemList: InvoiceInfo[] = [];
  verifyStateList: any[] = [];
  payStateList: any[] = [];
  invoiceAreaList: any[] = [];
  isMobile: boolean;
  showItems: boolean = false;
  queryParam: any;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  isQueryLoading: boolean = false;
  editModal: boolean = false;
  shareModal: boolean = false;
  receiver: string = null;
  itemDetail: InvoiceInfo = null;
  paymentDic: { [key: string]: string } = {
    [ERSConstants.PayType.Requested]: this.translate.instant('have-been-payout'),
    [ERSConstants.PayType.UnRequested]: this.translate.instant('to-be-payout'),
    [ERSConstants.PayType.Recorded]: this.translate.instant('funds-recorded')
  };
  drawerVisible: boolean = false;
  frameSrc: string | undefined = '';
  addMethod: string; // 添加发票方式
  previewVisible = false;
  previewImage: string | undefined = '';
  uploadModal: boolean = false;
  uploadMode: string = "";
  invoiceNo: string = "";
  invoiceArea: string = "";
  invoiceCode: string = "";
  isModalSpinning = false;
  spinningText = 'Loading...';
  invoiceFile: any[] = [];
  fileTypeDictionary: { [key: string]: string } = { ['jpg']: 'image/jpeg', ['jpeg']: 'image/jpeg', ['png']: 'image/png', ['bmp']: 'image/bmp', ['pdf']: 'application/pdf' }
  originalOcrResult: InvoiceInfo = null; // 存储原始OCR结果
  // 将常量暴露给模板
  public InvoiceSource = ERSConstants.InvoiceSource;
  employeeInfoList: Approver[] = [];
  searchChange$ = new BehaviorSubject('');
  isLoading = false;
  isInvoiceAreaDisabled: boolean = false;
  onSearch(value: string): void {
    this.isLoading = true;
    this.searchChange$.next(value);
  }
  selectedUserId: string = '';
  previewLink: string = '';
  responsiblePartyList: any[] = [];
  companyCode: string;
  salesTaxNoListFather: any[] = [];
  buyerTaxNoListFather: any[] = [];
  selectedInvtypecode: string = '';
  isInvFileRequired: boolean = false;
  isShowUploadBtn: boolean = true;

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private message: NzMessageService,
    private router: Router,
    private actRoute: ActivatedRoute,
    public commonSrv: CommonService,
    public domSanitizer: DomSanitizer,
    private invoiceDataService: InvoiceDataService,
    public invoiceValidationService: InvoiceValidationService) {
    const getEmployeeInfoList = (keyword: string): Observable<any> =>
      this.Service
        .doGet(URLConst.QueryEmployeeInfos + `?keyword=${keyword}`, null)
        .pipe(
          catchError((err, caught) => {
            console.log(err);
            throw err;
          }),
          map((res: any) => res.body.data),
          map((list: Approver[]) => list.map((item: any) => {
            return {
              emplid: item.emplid,
              name: item.name,
              nameA: item.nameA,
              display: lodashIsEmpty(lodashTrim(item.nameA)) ? item.name : item.nameA,
            } as Approver;
          })
          ),
        );

    const employeeInfoList$: Observable<Approver[]> = this.searchChange$
      .asObservable()
      .pipe(
        filter((keyword: string) => !lodashIsEmpty(lodashTrim(keyword)) && keyword.length >= 2),
        debounceTime(300),
        switchMap(getEmployeeInfoList)
      );

    employeeInfoList$.subscribe(data => {
      this.receiver = '';
      this.employeeInfoList = data;
      this.isLoading = false;
    });
  }

  ngOnInit(): void {
    this.initForm();
    this.isSpinning = true;
    this.minWidth = window.innerWidth < 300 ? window.innerWidth * 0.9 + 'px' : (window.innerWidth > 580 ? '580px' : '300px');
    let today = new Date();
    let year = new Date(`${today.getFullYear()}-01-01`);
    this.queryForm.controls.startDate.setValue(year);
    this.queryForm.controls.endDate.setValue(today);
    this.isMobile = this.commonSrv.CheckIsMobile();
    this.companyCode = this.company;
    console.log("test: ", this.companyList)
    this.getEmployeeInfo();
    this.getPayTypeList();
    this.queryForm.valueChanges.subscribe(value => {
      this.showItems = false;
    });
    this.isInvoiceAreaDisabled = false;
  }

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };

  /**
   * 准备表单数据
   */
  private initForm(): void {
    this.queryForm = this.fb.group({
      startDate: [null, [this.startDateValidator]],
      endDate: [null, [this.endDateValidator]],
      invno: [null],
      invtypecode: [null],
      verifytype: [null],
      paytype: [null],
    });
  }

  /**
   * 开始日期验证器，不能大于当前日期
   */
  startDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.queryForm.controls.endDate.value && new Date(control.value).setHours(0, 0, 0, 0) > (new Date(this.queryForm.controls.endDate.value)).setHours(0, 0, 0, 0))
        return { startdate: true, error: true };
      if (!this.queryForm.controls.endDate.pristine) {
        this.queryForm.controls.endDate!.markAsPristine();
        this.queryForm.controls.endDate!.updateValueAndValidity();
      }
    }
  };

  /**
   * 结束日期验证器，不能大于当前日期，且不能小于开始日期
   */
  endDateValidator = (control: FormControl): { [s: string]: boolean } => {
    if (!!control.value) {
      if (control.value > new Date())
        return { date: true, error: true };
      if (!!this.queryForm.controls.startDate.value && new Date(control.value).setHours(0, 0, 0, 0) < (new Date(this.queryForm.controls.startDate.value)).setHours(0, 0, 0, 0))
        return { enddate: true, error: true };
      if (!this.queryForm.controls.startDate.pristine) {
        this.queryForm.controls.startDate!.markAsPristine();
        this.queryForm.controls.startDate!.updateValueAndValidity();;
      }
    }
  };

  /**
   * 日期验证器，不能大于当前日期
   */
  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!!control.value && control.value > new Date()) {
      return { date: true, error: true };
    }
  };

  /**
   * 获取登入者信息
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    this.isSpinning = false;
  }

  /**
   * 付款列表
   */
  getPayTypeList() {
    this.Service.doGet(URLConst.GetPayTypeList, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.payStateList = res.body.data.map(o => { return { code: o, name: this.paymentDic[o] } });
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  /**
   * 发票区域列表
   */
  getInvoiceAreaList() {
    this.Service.doGet(URLConst.GetCompanyAreaList, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.invoiceAreaList = res.body.data;
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  /**
   * 设置默认发票区域
   */
  setDefaultInvoiceArea() {
    this.Service.doGet(URLConst.GetCompanyUserArea, null).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.invoiceArea = res.body.data;
          //根据登入者区域带出该区域发票类型
          this.invoiceDataService.setInvoiceArea(this.invoiceArea);

          //TW區發票必須上傳發票檔案
          if (this.invoiceArea === ERSConstants.Area.TW) {
            this.isInvFileRequired = true;
          }


        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  /**
   * 设置发票表单数据
   */
  onRadioBtnChange(item) {
    this.addMethod = item;

    // 通过服务通知其他组件发票添加方式变化
    this.invoiceDataService.setAddMethod(this.addMethod);

    setTimeout(() => {
      if (this.addFormFields) {
        //若發票來自於發票池，除備註欄外，其他欄位唯讀
        if (this.addMethod == this.invoiceValidationService.AddMethod_ByQuery || this.isInvoiceAreaDisabled) {
          //若發票來自於發票池，除備註欄外，其他欄位唯讀
          this.addFormFields.setDisable(true);
        }
        else {
          this.addFormFields.setDisable(false);
        }
      }
    });

  }
  /**
   * 识别发票文件
   */
  recognizeInvoiceFile() {
    //页面执行顺序： recognizeInvoiceFile全部执行完->InvoiceFormFieldComponent.onInvTypeChange，注意页面组件disable问题，两边不要互相干扰
    if (this.invoiceFile.length > 0) {
      this.isModalSpinning = true;
      this.spinningText = this.translate.instant('ocr-progress-loading');

      const formData = new FormData();
      formData.append('invoiceArea', this.invoiceArea);
      let partfileList = [];
      //一次只能上传一份发票
      partfileList = this.invoiceFile.slice(0, 1);
      partfileList.forEach((file: any) => {
        formData.append(file.uid, file.originFileObj);
      });

      this.Service.Post(URLConst.RecognizeInvoice, formData).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1 && res.body.data.length > 0) {

            let resultList = [];
            resultList = resultList.concat(res.body.data);
            const resultinvtypename = res.body.data[0].invtypename;
            //把resultList添加到 invoiceItemList中
            this.addInvoiceItemList(resultList, res.body.data[0].source);

            setTimeout(() => {
              if (this.addFormFields && this.invoiceItemList.length > 0) {

                // 初始化子组件的表单
                this.addFormFields.infoForm.reset(this.prepareFormData(this.invoiceItemList[0]));

                // 稅率預設 (TW MX 配置)
                if (res.body.data[0].region === ERSConstants.Area.MX || res.body.data[0].region === ERSConstants.Area.TW) {
                  this.addFormFields.setTaxRelatedFields(res.body.data[0].region)
                }

                // 如果OCR没有识别出发票类型，则使用預設发票类型
                if (!resultinvtypename) {
                  this.addFormFields.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.setValue(this.selectedInvtypecode);
                }

                //如果发票来自于发票池，除备注栏外，其他栏位唯读
                this.addFormFields.invoiceSource = this.invoiceItemList[0].source;

                this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal).setValue("false");
              }
            });
          }
          else if (res.body.status == 2) {
            this.invoiceFile = [];//辨識有錯就把檔案清空
            this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal).setValue("false");
            this.modal.error({
              nzTitle: this.translate.instant('tips'),
              nzContent: res.message ?? res.body.message
            });

            this.isSpinning = false;
            this.isModalSpinning = false;
            this.isSaveLoading = false;
          }
        }
      });
    }
  }
  /**
   * 根据发票号码查询发票池发票信息，如果发票池有发票号码和发票代码，这两个信息都要填写才能查到
   */
  queryInvoiceInfo() {
    if (!this.invoiceNo) {
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSaveLoading = false;
      this.isSpinning = false;
      this.isModalSpinning = false;
      return;
    }
    this.invoiceNo = this.invoiceNo.trim();
    this.invoiceCode = this.invoiceCode.trim();
    let resultList = [];

    this.Service.Post(URLConst.ManaulInvoiceQuery + `?invno=${[this.invoiceNo]}&invcode=${[this.invoiceCode]}&invoiceArea=${[this.invoiceArea]}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body?.data) {
        if (res.body.data.length > 0) {
          resultList = resultList.concat(res.body.data);
          //把resultList添加到 invoiceItemList中
          this.addInvoiceItemList(resultList, res.body.data[0].source);
          //paymentstat為true可請款
          if (res.body.data[0].paymentstat) {
            setTimeout(() => {
              if (this.addFormFields && this.invoiceItemList.length > 0) {
                // 初始化子组件的表单
                this.addFormFields.infoForm.reset(this.prepareFormData(this.invoiceItemList[0]));

                //如果发票来自于发票池，除备注栏外，其他栏位唯读
                this.addFormFields.invoiceSource = this.invoiceItemList[0].source;
              }
            });
          }
        }
        else {
          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzContent: res.body.message
          });
        }
      }
      else {
        this.modal.error({
          nzTitle: this.translate.instant('tips'),
          nzContent: res.message
        });
      }

      this.isSaveLoading = false;
      this.isSpinning = false;
      this.isModalSpinning = false;
    });
  }

  /**
   * 添加发票
   */
  async addInvoice() {
    this.isSaveLoading = true;
    this.isModalSpinning = true;

    if (this.addFormFields) {
      let formData = this.addFormFields.infoForm.getRawValue();

      if (!await this.invoiceValidationService.validateInvoiceForm(formData, this.addFormFields, this.invoiceArea)) {
        this.stopLoading();
        return;
      }

      //TW不能手填發票，即使異常發票也要上傳發票檔案，除了機打計程車證明收據
      if (this.invoiceArea === ERSConstants.Area.TW && this.invoiceItemList.length === 0 && this.addFormFields.invTypeName?.toString() !== '機打計程車​證明收據') {
        this.message.error(this.translate.instant('upload-invoice-required'));
        this.stopLoading();
        return;
      }

      //台灣票據的買賣方稅號須為8位數字
      if (this.invoiceArea === ERSConstants.Area.TW){
        const isEightDigit = (taxNo: any): boolean =>{
          if(taxNo === null || taxNo === undefined) return false;
          return /^\d{8}$/.test(String(taxNo).trim());
        }
        let buyerTaxNo = this.addFormFields.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.value?.trim() || null;
        let salesTaxNo = this.addFormFields.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.value?.trim() || null;

        if ((buyerTaxNo && !isEightDigit(buyerTaxNo))) {
          this.message.error(this.translate.instant('buyerTaxNoNeed8Digits'));
          this.stopLoading();
          return;
        }
        if ((salesTaxNo && !isEightDigit(salesTaxNo))) {
          this.message.error(this.translate.instant('salesTaxNoNeed8Digits'));
          this.stopLoading();
          return;
        }
      }

      //发票池或OCR识别的发票
      if (this.invoiceItemList.length > 0) {
        const formData = new FormData();
        let firstItem = this.invoiceItemList[0];


        let invoiceSource = firstItem.source;
        //发票池的发票信息不能修改；OCR辨识的发票信息可以修改，一旦有修改，则source为manual
        if (invoiceSource === ERSConstants.InvoiceSource.OCR) {
          // 获取所有 InvoiceFieldDefinition 枚举值
          const invoiceFieldDefinition = Object.values(InvoiceFieldDefinition);
          //遍历属性列表，逐一比较
          for (const property of invoiceFieldDefinition) {
            let ocrValue = firstItem[property];
            let formFillValue = this.addFormFields.infoForm.get(property)?.value;

            //日期須轉換成時間戳後再比較，否則會有誤差問題，被當做不同
            if (property.toString() === "invdate") {
              ocrValue = new Date(ocrValue).getTime();
              formFillValue = new Date(formFillValue).getTime();
            }

            //摘要、是否異常發票、異常原因、承擔方、賣方廠商名稱、不含稅金額、稅額不參與比較
            if (property.toString() === "remarks" || property.toString() === "abnormalreason" ||
              property.toString() === "responsibleparty" || property.toString() === "salesname" ||
              property.toString() === "isabnormal" || property.toString() === "amount" || property.toString() === "taxamount")
              break;

            if (property.toString() === "salestaxno" && !ocrValue?.trim())//當OCR辨識不出賣方稅號而自行填寫時，不算manual
              break;

            if (ocrValue !== formFillValue) {
              invoiceSource = ERSConstants.InvoiceSource.Manual;
              break;
            }
          }
        }

        firstItem.invcode = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invCode)?.value?.trim() || null;
        firstItem.invno = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invNo)?.value?.trim() || null;
        firstItem.invdate = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invDate)?.value || null;
        firstItem.invtypecode = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value || null;
        firstItem.curr = this.addFormFields.infoForm.get(InvoiceFieldDefinition.curr)?.value || null;
        firstItem.oamount = this.addFormFields.infoForm.get(InvoiceFieldDefinition.oAmount)?.value || 0.0;
        firstItem.amount = this.addFormFields.infoForm.get(InvoiceFieldDefinition.amount)?.value || 0.0;
        firstItem.taxamount = this.addFormFields.infoForm.get(InvoiceFieldDefinition.taxAmount)?.value || 0.0;
        firstItem.startstation = this.addFormFields.infoForm.get(InvoiceFieldDefinition.startStation)?.value?.trim() || null;
        firstItem.endstation = this.addFormFields.infoForm.get(InvoiceFieldDefinition.endStation)?.value?.trim() || null;
        firstItem.buyertaxno = this.addFormFields.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.value?.trim() || null;
        firstItem.salestaxno = this.addFormFields.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.value?.trim() || null;
        firstItem.salesname = this.addFormFields.infoForm.get(InvoiceFieldDefinition.salesName)?.value?.trim() || null;
        firstItem.invoicetitle = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invoiceTitle)?.value?.trim() || null;
        firstItem.taxrate = this.addFormFields.infoForm.get(InvoiceFieldDefinition.taxRate)?.value || 0.0;
        firstItem.importtaxamount = this.addFormFields.infoForm.get(InvoiceFieldDefinition.importTaxAmount)?.value || 0.0;
        firstItem.servicefee = this.addFormFields.infoForm.get(InvoiceFieldDefinition.serviceFee)?.value || 0.0;
        firstItem.shippingfee = this.addFormFields.infoForm.get(InvoiceFieldDefinition.shippingFee)?.value || 0.0;
        firstItem.transactionfee = this.addFormFields.infoForm.get(InvoiceFieldDefinition.transactionFee)?.value || 0.0;
        firstItem.quantity = this.addFormFields.infoForm.get(InvoiceFieldDefinition.quantity)?.value || 0.0;
        firstItem.productinfo = this.addFormFields.infoForm.get(InvoiceFieldDefinition.productInfo)?.value?.trim() || null;
        firstItem.remarks = this.addFormFields.infoForm.get("remarks")?.value?.trim() || null;
        firstItem.source = invoiceSource;
        firstItem.abnormalreason = this.addFormFields.infoForm.get("abnormalreason")?.value?.trim() || null;
        firstItem.responsibleparty = this.addFormFields.infoForm.get("responsibleparty")?.value || null;
        firstItem.taxtype = this.addFormFields.infoForm.get("taxtype")?.value || null;
        firstItem.region = this.invoiceArea;

        if (firstItem.oamount < firstItem.amount) {//驗證金額，不含稅金額不能大於發票金額
          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzContent: this.translate.instant('TaxAmtCannotExceedInvAmt'),
          });
          this.stopLoading();
          return;
        }
        if (firstItem.oamount < firstItem.taxamount) {//驗證金額，稅額不能大於發票金額
          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzContent: this.translate.instant('AmtExcludingTaxCannotExceedInvAmt'),
          });
          this.stopLoading();
          return;
        }

        //驗證發票字軌
        const invRailCheckMsg = await this.invoiceValidationService.checkInvoiceRail(this.addFormFields, firstItem.invtypecode, this.invoiceArea, firstItem.invno, firstItem.invdate)
        if (invRailCheckMsg !== null) {
          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzContent: invRailCheckMsg
          });
          this.stopLoading();
          return;
        }

        //TW並且NTD才需要四捨五入
        if (((firstItem.curr === "NTD" && firstItem.region === ERSConstants.Area.TW ) ||  (firstItem.curr === "VND" && firstItem.region === ERSConstants.Area.VN)) &&
           (firstItem.oamount !== null && firstItem.oamount !== undefined && !Number.isInteger(firstItem.oamount))) {
          const confirmd = await this.showRoundConfirm(firstItem);
          if (!confirmd) {
            this.stopLoading();
            return;
          }
        }

        //台灣收據的賣方稅號，不能使用在營業人稅籍資料表中的使用統一發票為Y者
        if(firstItem.region === ERSConstants.Area.TW && this.addFormFields.invTypeName?.includes("收據") && firstItem.salestaxno){
          let useInvoice=false;
          const res = await lastValueFrom(
                  this.Service.doGet(URLConst.CheckUseInvoice + `?sellerTaxNo=${firstItem.salestaxno}`, null));
          if (res?.status === 200 && res.body?.status === 1 && res.body.data) {
            useInvoice = res.body.data;
          } else {
            console.warn(this.translate.instant('fileNotExists'));
          }

          if (useInvoice){
            this.modal.error({
              nzTitle: this.translate.instant('tips'),
              nzContent:this.translate.instant('checkuseinvoice'),
            });
            this.stopLoading();
            return;
          }
        }

        let partInvList = [];
        //一次只能上传一份发票
        partInvList = this.invoiceItemList.slice(0, 1);
        formData.append('invoices', JSON.stringify(partInvList));
        let fileList = partInvList.filter(o => !!o.file).map(o => { return o.file })
        fileList.forEach((file: any) => {
          formData.append(file.uid, file.originFileObj);
        });

        this.Service.Post(URLConst.AddInvoice, formData).subscribe((res) => {
          if (res && res.status === 200 && !!res.body) {
            if (res.body.status == 1 && res.body.data.length > 0) {
              this.message.success(this.translate.instant('tips.upload-invoice-success'), { nzDuration: 5000 });
              this.isSaveLoading = false;
              this.isModalSpinning = false;
              this.isSpinning = false;
              this.uploadModal = false;
              this.isInvoiceAreaDisabled = false;
              // 通知父组件发票添加成功后
              this.invoiceAdded.emit(res.body.data);
            }
            else if (res.body.status == 2) {
              this.modal.error({
                nzTitle: this.translate.instant('tips'),
                nzContent: res.body.message
              });

              this.isSpinning = false;
              this.isSaveLoading = false;
              this.isModalSpinning = false;
            }
          }
        });
      }
      else {
        //手填发票
        const formData = new FormData();
        const invoiceInfo: InvoiceInfo = {
          ...this.addFormFields.infoForm.getRawValue(),
          source: ERSConstants.InvoiceSource.Manual,
          region: this.invoiceArea
        };

        let isReceipt = false;
        if (this.invoiceArea === ERSConstants.Area.TW) { //台灣收據不用發票號碼
          isReceipt = this.addFormFields.invTypeName?.includes("收據");
        }

        if (this.addFormFields.fieldRequired[InvoiceFieldDefinition.invNo] && !invoiceInfo.invno && !isReceipt) {
          this.message.error(this.translate.instant('invalid-invoice-error'));
          this.stopLoading();
          return false;
        }

        if (this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal).value === 'false') {
          //非异常发票，不需要存异常原因和承担方
          invoiceInfo.abnormalreason = null;
          invoiceInfo.responsibleparty = null;
        }

        //大陸區非異常發票必須上傳發票文件
        if (this.invoiceArea === ERSConstants.Area.CN) {
          if (this.addMethod == this.invoiceValidationService.AddMethod_ByUpload && this.invoiceFile.length <= 0 && this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal).value != 'true') {
            this.message.error(this.translate.instant('notAbnormalNeedUploadInvoice'));
            this.stopLoading();
            return;
          }
        }

        //台灣一定要上傳發票,但機打計程車證明收據可以不用
        if (this.invoiceArea === ERSConstants.Area.TW && this.addMethod == this.invoiceValidationService.AddMethod_ByUpload && this.invoiceFile.length <= 0 && this.addFormFields.invTypeName?.toString() !== '機打計程車​證明收據') {
          this.message.error(this.translate.instant('upload-attachment-required'));
          this.stopLoading();
          return;
        }

        if (((invoiceInfo.curr === "NTD" && this.invoiceArea === ERSConstants.Area.TW) || (invoiceInfo.curr === "VND" && this.invoiceArea === ERSConstants.Area.VN)) &&
           (invoiceInfo.oamount !== null && invoiceInfo.oamount !== undefined && !Number.isInteger(invoiceInfo.oamount))) {
          const confirmd = await this.showRoundConfirm(invoiceInfo);
          if (!confirmd) {
            this.stopLoading();
            return;
          }
        }

        formData.append('invoices', JSON.stringify([invoiceInfo]));
        this.Service.Post(URLConst.AddInvoice, formData).subscribe((res) => {
          if (res && res.status === 200 && !!res.body) {
            if (res.body.status === 1) {
              this.message.success(this.translate.instant('tips.upload-invoice-success'), { nzDuration: 5000 });
              this.isSaveLoading = false;
              this.isModalSpinning = false;
              this.isSpinning = false;
              this.uploadModal = false;
              // 通知父组件发票添加成功后
              this.invoiceAdded.emit(res.body.data);
            } else {
              this.modal.error({
                nzTitle: this.translate.instant('tips'),
                nzContent: res.body.message
              });
              this.isSpinning = false;
              this.isSaveLoading = false;
              this.isModalSpinning = false;
            }
          }
        });
      }
    }
  }

  //四捨五入提示
  private async showRoundConfirm(firstItem: InvoiceInfo): Promise<boolean> {
    return new Promise<boolean>((resolve) => {
      this.modal.confirm({
        nzTitle: this.translate.instant('roundWarningTitle'),
        nzContent: this.commonSrv.FormatString(
          this.translate.instant('roundWarning'),
          Math.round(firstItem.oamount)
        ),
        nzOkText: this.translate.instant('yes'),
        nzCancelText: this.translate.instant('no'),
        nzOnOk: () => {
          // 按「是」時才做四捨五入
          firstItem.oamount = Math.round(firstItem.oamount);
          firstItem.amount = Math.round(firstItem.amount);
          firstItem.taxamount = Math.round(firstItem.taxamount);

          console.log('使用者接受四捨五入');
          resolve(true);   // ← 告訴呼叫端：繼續
        },
        nzOnCancel: () => {
          console.log('使用者取消');
          resolve(false);  // ← 告訴呼叫端：不要繼續
        }
      });
    });
  }

  /**
   * 頁面初始化加載內容
   */
  showAddInvoiceModal() {
    if (!this.userInfo) {
      this.getEmployeeInfo();
    }

    //重置发票上传页面，清空发票上传历史列表
    this.invoiceItemList = [];
    this.invoiceFile = [];
    this.showItems = false;
    this.invoiceNo = "";
    this.invoiceCode = "";
    this.addMethod = this.invoiceValidationService.AddMethod_ByUpload;

    //获取和设置区域
    this.getInvoiceAreaList();
    this.setDefaultInvoiceArea();

    this.uploadModal = true;
    this.uploadMode = "";
  }
  /**
   * 文件上传状态变化处理函数
   */
  handleFileChange(info: NzUploadChangeParam) {
    //文件预处理和实际上传都会触发handleFileChange(状态都是uploading)，所以要加上这个判断，避免异步触发两次OCR辨识API
    if (info.file.status !== 'uploading') {
      let fileList = [...info.fileList];
      fileList = fileList.map(file => {
        file.status = "done";
        file.url = "...";
        return file;
      });
      this.invoiceFile = fileList;
      this.invoiceFile.map(o => { o.safeUrl = !!o.safeUrl ? o.safeUrl : this.commonSrv.getFileUrl(o.originFileObj) });

      //上传前，先清空发票栏位值
      this.selectedInvtypecode = this.addFormFields.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value

      this.addFormFields.infoForm.reset();
      this.recognizeInvoiceFile();
    }
  }
  /**
   * 删除文件
   */
  removeFile = (file: NzUploadFile) => {
    return new Observable((observer: Observer<boolean>) => {
      this.addFormFields.infoForm.controls.fileList.setValue(this.invoiceFile);
      //删除文件，清空发票栏位值
      this.addFormFields.infoForm.reset();
      observer.next(true);
      observer.complete();
    });
  }
  /**
   * 预览文件
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      this.previewImage = file.safeUrl;
      this.previewVisible = true;
    }
    else {
      const blobUrl = URL.createObjectURL(file.originFileObj as Blob);
      window.open(blobUrl, '_blank');
    }
  };
  /**
   * 文件上传前的处理函数
   */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {

      try {
        let isUpload = true;
        if (this.uploadModal && this.invoiceFile.length > 0) {
          isUpload = false
          this.message.error(this.translate.instant('can-upload-only-one-item'));
        }

        observer.next(isUpload); //文件上传执行到这里会发生异常，这是原来程式代码问题，待修复
        observer.complete();
      } catch (error) {
        console.error('Error in beforeUpload:', error);
        observer.error(error);
      }
    });
  };

  filters: UploadFilter[] = [
    {
      name: 'type',
      fn: (fileList: NzUploadFile[]) => {
        const filterFiles = fileList.filter(w =>
          ~['image/jpeg'].indexOf(w.type) ||
          ~['image/png'].indexOf(w.type) ||
          ~['image/bmp'].indexOf(w.type) ||
          ~['application/pdf'].indexOf(w.type) ||
          ~['application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'].indexOf(w.type) ||  // 加這行：xlsx
          ~['application/vnd.ms-excel'].indexOf(w.type)
        );
        if (filterFiles.length !== fileList.length) {
          this.message.error(this.translate.instant('file-format-erro-inv'));
          return filterFiles;
        }
        return fileList;
      }
    }
  ];

  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  /**
   * 添加发票列表
   */
  addInvoiceItemList(resultList: any, source: string) {
    if (resultList.length > 0) {
      let existRepeatItems = [];
      let existDuplicationItems = [];
      let list = resultList;
      if (list.length > 0) {
        resultList.map(o => {
          let duplicationItem = [];
          duplicationItem = list.filter(f => !!f.invcode && !!f.invno && f.invcode == o.invcode && f.invno == o.invno);
          if (duplicationItem.length > 1) {
            existDuplicationItems.push(duplicationItem.shift());
            duplicationItem.map(i => {
              let idx = list.indexOf(i);
              list.splice(idx, 1);
            });
          }
        });
      }
      if (this.invoiceItemList.length > 0) {
        resultList.map(o => {
          if (!o.invcode && !o.invno) {
            let repeatItem = [];
            existRepeatItems = existRepeatItems.concat(repeatItem);
          }
          else {
            let repeatItem = [];
            existRepeatItems = existRepeatItems.concat(repeatItem);
          }
        });
      }

      if (existRepeatItems.length == 0 && existDuplicationItems.length == 0) {
        this.loadData(resultList, source)
      }
      if (existRepeatItems.length > 0) {
        let repeatMsg = this.translate.instant('invoice-list-repeat-items') + '<br>';
        let idx = 1;
        existRepeatItems.map(o => {
          if (!o.invno && !o.invcode) {
            repeatMsg += `<p>${idx}. ${this.commonSrv.FormatString(this.translate.instant('tips-invoice-repeat-name'), o.objectName)}</p>`;
          }
          else {
            repeatMsg += `<p>${idx}. ${this.commonSrv.FormatString(this.translate.instant('tips-invoice-repeat-no-code'), o.objectName, o.invName, o.invno, o.invcode)}</p>`;
          }
          idx++;
        });
        existRepeatItems = existRepeatItems.map(o => { return o.invName + '^' + o.invcode + '^' + o.invno });
        list = list.filter(o => existRepeatItems.indexOf(this.invoiceFile.filter(i => i.uid == o.flag)[0]?.name + '^' + o.invcode + '^' + o.invno) == -1);
        if (list.length == 0) {
          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzContent: repeatMsg
          });
        }
        else {
          this.modal.confirm({
            nzTitle: this.translate.instant('tips-continue-add'),
            nzContent: repeatMsg,
            nzOnOk: () => {
              if (existDuplicationItems.length == 0) {
                this.loadData(list, source)
              }
            }
          });
        }
      }
      if (existDuplicationItems.length > 0) {
        let repeatMsg = this.translate.instant('invoice-list-duplication-items') + '<br>';
        let idx = 1;
        existDuplicationItems.map(o => {
          repeatMsg += `<p>${idx}. Invoice No.${o.invno}, Invoice Code.${o.invcode}</p>`;
          idx++;
        })
        if (list.length > 0) {
          this.modal.confirm({
            nzTitle: this.translate.instant('tips-choose-one-to-add'),
            nzContent: repeatMsg,
            nzOnOk: () => this.loadData(list, source)
          });
        }
      }
    }
    else {
      this.message.error('system error');
    }

    this.isSaveLoading = false;
    this.isSpinning = false;
    this.isModalSpinning = false;
    this.spinningText = 'Loading...'
  }

  //把发票数据加载到列表invoiceItemList
  loadData(data: any, source: string): any {
    let itemList = [];
    let expMsg = [];
    let idx = 0;
    data.map(o => {
      if (o.paymentstat) { //可请款
        let item = o;

        item['file'] = this.addMethod == this.invoiceValidationService.AddMethod_ByUpload ? this.invoiceFile[0] : null;
        item['remarks'] = null;
        item['source'] = source;
        if(item.existpool)
          this.isInvoiceAreaDisabled = true;
        else
          this.isInvoiceAreaDisabled = false;
        itemList.push(item);
      }
      else {
        idx++;
        let msg = '';//`<p>${idx}. Invoice No.${o.invno ?? ''} ${this.translate.instant('add-failed')},`;
        if (o.invno)
          msg += `<p>${idx}. Invoice No.${o.invno} ${this.translate.instant('add-failed')}`;
        else
          msg += this.translate.instant('invalid-invoice-error');
        if (!o.paymentstat && (o.expinfo ?? '') !== '') { msg += o.expinfo + ';' } //不可請款原因
        if (!o.existpool && (o.msg ?? '') !== '') { msg += '<br>' + o.msg + ';' } //发票不存在于发票池错误
        msg += '</p>'
        expMsg.push(msg);

        let tips = "";
        expMsg.map(o => tips += o);
        this.modal.error({
          nzTitle: this.translate.instant('tips'),
          nzContent: tips
        });

        this.invoiceFile = [];//把檔案清空
        this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal).setValue("false");
        this.isSpinning = false;
        this.isModalSpinning = false;
        this.isSaveLoading = false;
      }
    });

    if (itemList.length > 0) {
      this.invoiceItemList = []; //清空列表，确保每次添加的都是最新的发票
      this.invoiceItemList = this.invoiceItemList.concat(itemList);
    }
  }
  /**
   * 转换表单数据中的日期字段为Date类型
   */
  prepareFormData(data: any): any {
    const formData = { ...data };

    //转换所有日期字段，nz-date-picker要绑定Date类型，如果绑定string类型会报错
    const dateFields = ['invdate', 'cdate', 'mdate']; // 所有日期字段

    for (const field of dateFields) {
      if (formData[field] && typeof formData[field] === 'string') {
        try {
          formData[field] = new Date(formData[field]);
        } catch (e) {
          formData[field] = null;
        }
      }
    }

    return formData;
  }

  /**
   * 处理用户选择事件，更新接收人信息
   */
  selectedUser(event: any) {
    this.isSpinning = false;
    this.receiver = event;
  }

  /**
   * 处理发票区域变更，更新相关组件的数据
   */
  async onInvoiceAreaChange(selectedArea: string): Promise<void> {
    this.invoiceArea = selectedArea;


    if (this.invoiceArea !== ERSConstants.Area.TW) {
      this.addFormFields.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(0);
    }

    // 通过服务通知其他组件区域变化
    this.invoiceDataService.setInvoiceArea(selectedArea);

    // 如果表单组件已经初始化，可以直接调用其更新方法
    if (this.addFormFields) {
      this.invoiceFile = [];//檔案清空
      this.addFormFields.infoForm.reset();
      this.addFormFields.infoForm.enable();
      //重置異常發票相關欄位
      this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal)?.setValue('false');

      // 清空当前发票类型选择
      this.addFormFields.infoForm.get(InvoiceFieldDefinition.invTypeCode).setValue(null);

      // 重新获取发票类型列表
      this.addFormFields.getInvTypeList();

      if (this.invoiceArea === ERSConstants.Area.CN && this.addFormFields.infoForm.get(InvoiceFieldDefinition.isAbnormal)?.value == 'true') {
        this.addFormFields.fieldRequired[InvoiceFieldDefinition.invDate] = false;
      }
      //TW區發票必須上傳發票檔案
      if (selectedArea === ERSConstants.Area.TW) {
        this.isInvFileRequired = true;
      }
    }
  }

  //[暫不使用]清空form的內容，可以保留預設異常發票為否
  clearFormInvoiceDate(invoiceForm:UntypedFormGroup){
    if (!invoiceForm) { return; }

    const exclude = new Set([InvoiceFieldDefinition.curr,  //幣別, 發票類型, 摘要不清空
                             InvoiceFieldDefinition.invTypeCode,
                             InvoiceFieldDefinition.remarks
                            ]);

    Object.values(InvoiceFieldDefinition).forEach((field) => {
      if (exclude.has(field)) return;

      let value = invoiceForm.get(field)?.value;

      if(typeof value === "string")
        invoiceForm.get(field)?.setValue("");
      else if(typeof value === "number")
        invoiceForm.get(field)?.setValue(0);
      else if(typeof value === "boolean")
        invoiceForm.get(field)?.setValue(false);
      else if(typeof value === "object")
        invoiceForm.get(field)?.setValue(null);
    });

    invoiceForm.get(InvoiceFieldDefinition.isAbnormal)?.setValue("false"); //異常發票要特別設"否"
    this.invoiceFile = [];//檔案清空
  }

  async getPreviewLink(filePath: string): Promise<any> {
    return firstValueFrom(
      this.Service.Post(
        URLConst.GetPreviewLink + `/${filePath}`,
        null
      )
    );
  }

  async previewFile(filePath: string) {
    const encodedParam = encodeURIComponent(filePath);
    let res = await this.getPreviewLink(encodedParam);
    this.previewLink = res?.body?.data;
    window.open(this.previewLink, '_blank');
  }

  getResponsiblePartyList() {
    if (this.responsiblePartyList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.ResponsibleParty}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.responsiblePartyList = res.body.data;
        }
        else { this.message.error(res.message); }
      });
    }
  }

  getResponsiblePartyName(value: string): string {
    if (!value) return '';

    this.getResponsiblePartyList();
    // 在责任方列表中查找对应项
    const item = this.responsiblePartyList.find(item => item.value === value);

    if (item) {
      // 使用通用的多语言方法
      return this.commonSrv.getLocalizedName(
        item.name,
        item.nameZhcn,
        item.nameZhtw,
        item.nameEs,
        item.nameVn,
        item.nameCz
      );
    }

    return value; // 没找到时返回原值
  }

  /**
 * 停止所有加载状态
 */
  private stopLoading(): void {
    this.isSpinning = false;
    this.isModalSpinning = false;
    this.isSaveLoading = false;
  }

  /**
  * 取消按鈕觸發
  */
  handleCancel() {
    this.uploadModal = false;
    this.isInvoiceAreaDisabled = false;
  }

  //判斷是否允許顯示號碼查詢
  isAllowedCompany(): boolean {
    if(!this.companyList || this.companyList.length === 0) return false;

    const allowed = ['WZS', 'WTZS'];

    return this.companyList.every(item=>{
        const code = item.company?.trim();
        return allowed.includes(code || '');
    });
  }
}
