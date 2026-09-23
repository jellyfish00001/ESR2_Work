import { Component, Input, Injector, Output, EventEmitter } from '@angular/core';
import { UntypedFormGroup, UntypedFormControl, UntypedFormBuilder, Validators, ValidatorFn, AbstractControl, ValidationErrors } from '@angular/forms';
import { InvoiceFieldDefinition, validTypesSalesTaxNo } from '../classes/data-item';
import { TranslateService } from "@ngx-translate/core";
import { ERSConstants } from "src/app/common/constant";
import { CommonService } from "src/app/shared/service/common.service";
import { WebApiService } from "src/app/shared/service/webapi.service";
import { URLConst } from "src/app/shared/const/url.const";
import { NzMessageService } from "ng-zorro-antd/message";
import { InvoiceDataService } from "src/app/ERS-Pages/add-invoices/classes/invoice-data.service";
import { BaseComponent } from 'src/app/ERS-Pages/base.component';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'
import { firstValueFrom } from "rxjs";
import { InvoiceValidationService } from '../classes/InvoiceValidationService';
@Component({
  standalone: false,
  selector: 'invoice-form-field',
  templateUrl: './invoice-form-field.component.html'
})
export class InvoiceFormFieldComponent extends BaseComponent {

  public infoForm: UntypedFormGroup;
  @Input() readOnly: boolean = false; // 是否只读模式
  @Input() invoiceArea: string = '';
  @Input() company: string;
  @Input() senario: any;
  @Input() descriptionNotice: string = ''
  @Input() editModel: string; // 用于接收父组件传递的标识符edit还是add，用来判断是编辑还是新增
  @Input() invoiceFile: any[];
  @Input() isInvFileRequired: boolean = false; //是否需要上传发票文件
  @Output() isInvFileRequiredChange = new EventEmitter<boolean>();

  invoiceAddMethod: string = ''; //发票添加方式
  currList: any[] = [];
  invTypeList: any[] = [];
  buyerTaxNoList: any[] = [];
  salesTaxNoList: any[] = [];
  // 添加属性存储过滤后的选项
  filteredSalesList: any[] = [];
  responsiblePartyList: any[] = [];
  taxTypeList: any[] = [];
  currentCategory: string = ''; //当前发票类型ABCDE
  invTypeName: string = ''; //发票类型名称
  isSmartERS: boolean = false;
  isShowTaxNoMessage: boolean = false;
  isShowRemarksMessage: boolean = false;
  isShowSalesTaxNoSelect: boolean = false;
  isShowTravelReasonTips: boolean = false;
  isShowHSRInvNoTips: boolean = false;
  baseCurrency: string = ''; //本位币
  ERSConstants = ERSConstants;
  invoiceSource: string = ''; //发票来源：invoice pool,ocr,manual

  constructor(
    protected injector: Injector,
    public commonSrv: CommonService,
    public fb: UntypedFormBuilder,
    public translate: TranslateService,
    private Service: WebApiService,
    public message: NzMessageService,
    private invoiceDataService: InvoiceDataService,
    private invoiceValidationService: InvoiceValidationService,
  ) {
    super(injector);
  }

  // 提供枚举给模板使用
  invoiceField = InvoiceFieldDefinition;

  ngOnInit() {
    this.initForm();
    this.getEmployeeInfo();
    this.getCurrencyList();
    this.getTaxTypeList();
    this.getResponsiblePartyList();
    this.getBuyerTaxNoList();
    this.setDefaultBuyerTaxNo();

    //添加发票时，支持手填，默认看到的栏位和A类发票一样
    this.displayInvoiceField(ERSConstants.InvoiceCategory.A);

    // 订阅区域变化，更新相关栏位配置
    this.invoiceDataService.invoiceArea$.subscribe(area => {
      if (area && this.infoForm) {
        this.invoiceArea = area;
        if (this.invoiceArea === ERSConstants.Area.US || this.invoiceArea === ERSConstants.Area.MX) {
          this.infoForm.controls.isabnormal.setValue('false');
          this.infoForm.controls.abnormalreason.setValue(null);
          this.infoForm.controls.responsibleparty.setValue(null);
        }
        // 更新区域相关配置
        this.configureInvoiceFields();
        // 获取区域相关数据
        this.getInvTypeList();
      }
    });

    // 订阅发票添加方式变化，更新相关栏位配置
    this.invoiceDataService.addMethod$.subscribe(addMethod => {
      if (addMethod && this.infoForm) {
        this.invoiceAddMethod = addMethod;
        //號碼查詢不顯示是否異常發票
        console.log('this.invoiceAddMethod', this.invoiceAddMethod);
        if (this.invoiceArea === ERSConstants.Area.CN) {
          this.fieldVisibility[InvoiceFieldDefinition.isAbnormal] = this.invoiceAddMethod === this.invoiceValidationService.AddMethod_ByUpload;
        }
      }
    });

    // 抓取 company
    this.checkCompany(this.company);

    // 订阅报销情景变化，实时更新发票栏位
    this.configureByExpenseSenario(this.senario)

    //readOnly模式下，设置表单为只读，这个操作必须放到最后
    if (this.readOnly) {
      this.setDisable(true);
      this.clearValidators();
    }
  }
  /**
   * 设置表单控件为只读或可编辑状态
   */
  setDisable(disable: boolean): void {
    const fieldKeys = Object.values(InvoiceFieldDefinition);

    for (const field of fieldKeys) {
      if (this.invoiceSource === ERSConstants.InvoiceSource.InvoicePool) {//發票池發票依舊顯示可編輯
        if (field == InvoiceFieldDefinition.remarks) {
          continue;
        }
      }
      const control = this.infoForm.get(field);
      // 检查控件是否存在
      if (control) {
        if (disable) {
          // 禁用控件，不可编辑，但验证器Validators会失效
          control.disable();

        }
        else {
          // 否则启用控件
          control.enable();
        }
      }
    }
  }
  /**
   * 清除所有验证器，包括必填验证
   */
  clearValidators(): void {

    const fieldKeys = Object.values(InvoiceFieldDefinition);
    for (const field of fieldKeys) {
      const control = this.infoForm.get(field);
      // 检查控件是否存在
      if (control) {
        // 清除所有验证器，包括必填验证
        control.clearValidators();
        control.updateValueAndValidity();
      }
    }
  }

  private initForm(): void {
    this.infoForm = this.fb.group({
      id: [null],
      invno: [null, null],
      invcode: [null, null],
      invdate: [null, [Validators.required, this.dateValidator]],
      invtypecode: [null, [Validators.required]],
      curr: [null, [Validators.required]],
      startstation: [null, null],
      endstation: [null, null],
      buyertaxno: [null, null],
      salestaxno: [null, null],
      salesname: [null, null],
      oamount: [null, [Validators.required]],
      amount: [0, null],
      taxamount: [0, null],
      invoicetitle: [null, null],
      taxrate: [0, null],
      importtaxamount: [null, null],
      servicefee: [null, null],
      shippingfee: [null, null],
      transactionfee: [null, null],
      quantity: [null, null],
      productinfo: [null, null],
      remarks: [null, null],
      isabnormal: ['false', [Validators.required]], //默认为不是异常发票
      abnormalreason: [null, null],
      responsibleparty: [null, null],
      taxtype: [ERSConstants.InvoiceTaxType.Taxable, null], // 默认值为应税
    });
  }
  /**
   * 日期验证
   */
  dateValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    if (!!control.value && control.value > new Date()) {
      return { date: true, error: true };
    }
  };

  /**
   * 路名驗證
   */
  roadNameValidator = (control: UntypedFormControl): { [s: string]: boolean } => {
    const roadName = control.value;
    if (this.invoiceArea === 'TW') {

      if (!control.value)
        return { required: true, error: true };

      if (!!control.value && (control.value?.includes("無法提取路名") || control.value?.includes("無法") || control.value?.includes("提取"))) {
        return { required: true, error: true };
      }
    }
    return null;
  };


  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
      salesTaxNoCannot12868358: this.translate.instant('salesTaxNoCannot12868358'),
      salesTaxNoCannot00000000: this.translate.instant('salesTaxNoCannot00000000'),
    }
  };

  fieldVisibility: { [key: string]: boolean } = {
    //这些栏位默认不显示
    [InvoiceFieldDefinition.invNo]: false,
    [InvoiceFieldDefinition.invCode]: false,
    [InvoiceFieldDefinition.amount]: false,
    [InvoiceFieldDefinition.taxAmount]: false,
    [InvoiceFieldDefinition.startStation]: false,
    [InvoiceFieldDefinition.endStation]: false,
    [InvoiceFieldDefinition.buyerTaxNo]: false,
    [InvoiceFieldDefinition.salesTaxNo]: false,
    [InvoiceFieldDefinition.invoiceTitle]: false,
    [InvoiceFieldDefinition.taxRate]: false,
    [InvoiceFieldDefinition.importTaxAmount]: false,
    [InvoiceFieldDefinition.serviceFee]: false,
    [InvoiceFieldDefinition.shippingFee]: false,
    [InvoiceFieldDefinition.transactionFee]: false,
    [InvoiceFieldDefinition.quantity]: false,
    [InvoiceFieldDefinition.productInfo]: false,
    [InvoiceFieldDefinition.taxType]: false,
  };

  fieldRequired: { [key: string]: boolean } = {
    //这些栏位默认不非必填
    [InvoiceFieldDefinition.invNo]: false,
    [InvoiceFieldDefinition.invCode]: false,
    [InvoiceFieldDefinition.amount]: false,
    [InvoiceFieldDefinition.taxAmount]: false,
    [InvoiceFieldDefinition.startStation]: false,
    [InvoiceFieldDefinition.endStation]: false,
    [InvoiceFieldDefinition.buyerTaxNo]: false,
    [InvoiceFieldDefinition.invoiceTitle]: false,
    [InvoiceFieldDefinition.taxRate]: false,
    [InvoiceFieldDefinition.importTaxAmount]: false,
    [InvoiceFieldDefinition.serviceFee]: false,
    [InvoiceFieldDefinition.shippingFee]: false,
    [InvoiceFieldDefinition.transactionFee]: false,
    [InvoiceFieldDefinition.quantity]: false,
    [InvoiceFieldDefinition.productInfo]: false,
    [InvoiceFieldDefinition.remarks]: false,
    [InvoiceFieldDefinition.taxType]: false,
  };
  /**
   * 获取货币列表
   */
  getCurrencyList() {
    if (this.currList.length == 0) {
      this.Service.doGet(URLConst.GetCurrencyList, null).subscribe((res) => {
        if (res && res.status === 200) { this.currList = res.body?.map(item => item?.currency); }
        else { this.message.error(res.message); }
      });
    }
  }

  /**
   * 获取发票类型列表
   */
  async getInvTypeList() {
    const params = { area: this.invoiceArea };
    try {
      const res = await firstValueFrom(this.Service.doGet(URLConst.GetAllInvTypes, params));

      if (res && res.status === 200) {
        this.invTypeList = res.body.data?.map(o => ({
          invTypeCode: o.invtypecode,
          invType: o.invtype,
          category: o.category,
          area: o.area,
        }));

        //美墨默認選擇第一個發票類型，其他地區為空
        if (this.invoiceArea === ERSConstants.Area.US || this.invoiceArea === ERSConstants.Area.MX) {
          if (this.infoForm.get(InvoiceFieldDefinition.invTypeCode).value === null && this.invTypeList.length > 0) {
            this.infoForm.get(InvoiceFieldDefinition.invTypeCode).setValue(this.invTypeList[0].invTypeCode);
          }
        }
        else
          this.displayInvoiceField(ERSConstants.InvoiceCategory.A);

      } else {
        this.message.error(res.message || '取得發票類型失敗');
      }
    } catch (error) {
      this.message.error('無法取得發票類型，請稍後再試');
      console.error('Error fetching invoice types:', error);
    }
  }


  /**
   * 获取税籍资料
   */
  getSalesTaxNoList(invType: string) {
    const params = { invType };
    this.Service.doGet(URLConst.GetAllTransportationCorp, params).subscribe((res) => {
      if (res && res.status === 200) {
        this.salesTaxNoList = res.body.data?.map(o => { return { unifiedNo: o.unifiedNo, name: o.name } });
        this.ensureSelectedTaxNoOptions();
      }
      else { this.message.error(res.message); }
    });
  }

  /**
   * 發票類型 C 自動獲取流水號
   */
  async getInvoiceNo(area: string, invTypeName: string, invNo: string): Promise<void> {
    //只有台灣地區的發票才需要獲取流水號
    if (area !== ERSConstants.Area.TW /*|| !this.invoiceFile[0]?.name*/) {
      this.infoForm.get(InvoiceFieldDefinition.invNo)?.enable();
      return;
    }

    //手動填寫發票，以下運輸類型會自動產生發票號碼
    const validTypes = ['台鐵', '悠遊卡', '一卡通', '公車', '客運', '捷運', '機票'];
    if (!validTypes.some(type => this.invTypeName.includes(type))) {
      this.infoForm.get(InvoiceFieldDefinition.invNo)?.enable();
      return;
    }

    if (invNo !== null && invNo !== undefined && invNo !== '') {  //如果已經有發票號碼就不要再取號了，避免重複取號的問題
      setTimeout(() => this.infoForm.get(InvoiceFieldDefinition.invNo)?.disable(), 0)
    }
    else {
      this.Service.doGet(URLConst.GetInvoiceNo, null).subscribe((res) => {
        if (res?.status === 200) {
          if (res.body.status == 1 && res.body.data) {
            this.infoForm.get(InvoiceFieldDefinition.invNo)?.setValue(res.body.data);
            this.infoForm.get(InvoiceFieldDefinition.invNo)?.disable();
          }
          else if (res.body.status == 2) {
            this.message.error(res.body.message);
          }
        }
        else { this.message.error(res.message); }
      });
    }

  }

  /**
   * 获取买方税号列表
   */
  getBuyerTaxNoList() {
    this.Service.doGet(
      URLConst.QueryCategoryListByUserId,
      { userId: this.userInfo.emplid }
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.buyerTaxNoList = res.body.data?.map(o => {
          return { identificationNo: o.identificationNo, companyDesc: o.companyDesc };
        }) || [];
        this.ensureSelectedTaxNoOptions();

      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
      this.isSpinning = false;
    });
  }
  /**
   * 获取承担方列表
   */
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
  /**
   * 获取税别列表
   */
  getTaxTypeList() {
    if (this.taxTypeList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.TaxType}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.taxTypeList = res.body.data;
        }
        else { this.message.error(res.message); }
      });
    }
  }
  /**
   * 处理发票类型变化的方法
   */
  async onInvTypeChange(value): Promise<void> {
    this.isShowHSRInvNoTips = false;
    this.isShowTravelReasonTips = false;
    if (this.invTypeList.length && !!value) {
      /**
       * 如果需要根据发票类型设定默认值，除了前端要修改，后端也要同步修改；
       * 注意是否和父组件执行顺序有冲突，比如父组件是只读模式，这里不能设置为可编辑
       */
      let selectedItem = this.invTypeList.find(item => item.invTypeCode === value);
      if (!selectedItem && this.invTypeList.length > 0) {
        value = this.invTypeList[0].invTypeCode;
        selectedItem = this.invTypeList[0];
        this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.setValue(value);  // 同步更新表單值
      }

      this.invTypeName = selectedItem?.invType;

      // 預設發票號碼流水號，發票編輯時不需要有預設
      let invno = this.infoForm.get(InvoiceFieldDefinition.invNo)?.value;
      if (this.editModel === 'add' || this.editModel === 'edit') {
        await this.getInvoiceNo(this.invoiceArea, this.invTypeName, invno);
      }

      //如果发票来自于发票池，除备注栏外，其他栏位唯读
      if (this.invoiceSource === ERSConstants.InvoiceSource.InvoicePool) {
        this.setDisable(true);
      }
      else {
        this.setDisable(false);
      }

      //发票类型变化时，更新表单字段的可见性
      //重置所有表单字段可见性
      this.resetFieldVisibility();
      this.displayInvoiceField(selectedItem?.category);
      this.currentCategory = selectedItem?.category
      this.displayFieldByInvTypeName(this.invoiceArea, selectedItem?.category, this.invTypeName);

      //切換發票類型時如果發票號碼隱藏，清空發票號碼，避免本來沒有發票號碼的票據，存了自動產生的發票流水號碼
      if (this.fieldVisibility[InvoiceFieldDefinition.invNo] === false) {
        this.infoForm.get(InvoiceFieldDefinition.invNo).setValue(null);
      }

      //機打計程車​證明收據不強制上傳
      if (this.invoiceArea === ERSConstants.Area.TW && this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value === 'INV013') {
        this.isInvFileRequiredChange.emit(false);
      }
      else if (this.invoiceArea === ERSConstants.Area.TW) {
        this.isInvFileRequiredChange.emit(true);
      }

      if (this.invoiceArea === ERSConstants.Area.CN && this.infoForm.get(InvoiceFieldDefinition.isAbnormal)?.value == 'true') {
        //CN異常發票不需要上傳發票文件
        //發票號碼和發票日期非必填
        this.fieldRequired[InvoiceFieldDefinition.invDate] = false;
        this.infoForm.get(InvoiceFieldDefinition.invDate)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.invDate)?.updateValueAndValidity();

        this.fieldRequired[InvoiceFieldDefinition.invNo] = false;
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.updateValueAndValidity();
      }

      //設置預設買家稅號
      this.setDefaultBuyerTaxNo();
    }

    //機打計程車收據因為不一定要上傳票據，所以編輯時無法更改發票類型
    if (this.editModel === 'edit' && this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value === 'INV013') {
      setTimeout(() => this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.disable(), 0)
    }
  }
  /**
   * 重置所有字段的可见性和验证器
   */
  resetFieldVisibility(): void {
    // 首先将所有字段重置为不可见
    console.log('resetFieldVisibility');
    Object.keys(this.fieldVisibility).forEach(key => {
      this.fieldVisibility[key] = false;
      this.fieldRequired[key] = false;

      // 同时清除验证器
      const control = this.infoForm.get(key);
      if (control) {
        control.clearValidators();
        control.updateValueAndValidity();
      }
    });
  }

  //根据发票类型设置特定字段的可见性和验证器
  displayInvoiceField(invoiceCategory: string) {
    console.log('displayInvoiceField invoiceCategory:', invoiceCategory);
    let invTypeCode = this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value;
    this.fieldVisibility[InvoiceFieldDefinition.abnormalReason] = true;
    this.fieldVisibility[InvoiceFieldDefinition.invNo] = true;
    this.fieldVisibility[InvoiceFieldDefinition.amount] = true;
    this.fieldVisibility[InvoiceFieldDefinition.taxAmount] = true;
    this.fieldVisibility[InvoiceFieldDefinition.buyerTaxNo] = true;
    this.fieldVisibility[InvoiceFieldDefinition.salesTaxNo] = true;
    if (this.invoiceArea === ERSConstants.Area.MX || this.invoiceArea === ERSConstants.Area.US) {
      //美墨不顯示摘要欄位
      this.fieldVisibility[InvoiceFieldDefinition.remarks] = false;
      //美墨不顯示是否異常發票
      this.fieldVisibility[InvoiceFieldDefinition.isAbnormal] = false;
    }
    else {
      this.fieldVisibility[InvoiceFieldDefinition.remarks] = true;
      this.fieldVisibility[InvoiceFieldDefinition.isAbnormal] = true;
    }

    //税率只需要在WMX显示
    this.fieldVisibility[InvoiceFieldDefinition.taxRate] = (this.company === ERSConstants.CompanyList.WMX || this.invoiceArea === ERSConstants.Area.MX);
    this.fieldRequired[InvoiceFieldDefinition.taxRate] = this.invoiceArea !== ERSConstants.Area.TW;

    this.fieldRequired[InvoiceFieldDefinition.invDate] = true;

    switch (invoiceCategory) {
      case ERSConstants.InvoiceCategory.A:
        this.fieldVisibility[InvoiceFieldDefinition.invCode] = true;
        if (this.invoiceArea === ERSConstants.Area.TW) { //台灣為必填欄位
          this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] = true;
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValidators([Validators.required]);
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.updateValueAndValidity();
        }
        break;
      case ERSConstants.InvoiceCategory.B:
        //稅局發票
        this.fieldVisibility[InvoiceFieldDefinition.invCode] = true;
        this.fieldVisibility[InvoiceFieldDefinition.taxType] = true; //因為有默認值，可以簡單處理，不要求必填

        this.fieldRequired[InvoiceFieldDefinition.invNo] = true;
        this.fieldRequired[InvoiceFieldDefinition.amount] = true;
        this.fieldRequired[InvoiceFieldDefinition.taxAmount] = true;
        this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] = true;

        if (this.invoiceArea === ERSConstants.Area.TW) { //台灣為必填欄位
          this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] = true;
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValidators([Validators.required]);
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.updateValueAndValidity();
        }

        this.infoForm.get(InvoiceFieldDefinition.invNo).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.amount).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValidators([Validators.required]);

        //更新验证状态
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.amount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.updateValueAndValidity();

        //课税别默认为应税
        this.infoForm.get(InvoiceFieldDefinition.taxType).setValue(ERSConstants.InvoiceTaxType.Taxable);

        break;
      case ERSConstants.InvoiceCategory.C:
        if (invTypeCode === "INV012" || invTypeCode === "INV035") {//TW高鐵的發票號碼為必填
          this.fieldVisibility[InvoiceFieldDefinition.invNo] = true;
          this.fieldRequired[InvoiceFieldDefinition.invNo] = true;
          this.infoForm.get(InvoiceFieldDefinition.invNo).setValidators([Validators.required]);
          this.infoForm.get(InvoiceFieldDefinition.invNo)?.updateValueAndValidity();
        }
        this.fieldVisibility[InvoiceFieldDefinition.startStation] = true;
        this.fieldVisibility[InvoiceFieldDefinition.endStation] = true;

        this.fieldRequired[InvoiceFieldDefinition.startStation] = true;
        this.fieldRequired[InvoiceFieldDefinition.endStation] = true;
        this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] = true;
        this.fieldRequired[InvoiceFieldDefinition.amount] = true;
        this.fieldRequired[InvoiceFieldDefinition.taxAmount] = true;

        this.infoForm.get(InvoiceFieldDefinition.startStation).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.endStation).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.amount).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValidators([Validators.required]);

        //更新验证状态
        this.infoForm.get(InvoiceFieldDefinition.startStation)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.endStation)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.amount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.updateValueAndValidity();

        break;
      case ERSConstants.InvoiceCategory.D:
        this.fieldVisibility[InvoiceFieldDefinition.startStation] = true;
        this.fieldVisibility[InvoiceFieldDefinition.endStation] = true;
        break;
      case ERSConstants.InvoiceCategory.E:
        this.fieldVisibility[InvoiceFieldDefinition.salesTaxNo] = false;
        //為非必填，預設為0
        this.fieldVisibility[InvoiceFieldDefinition.importTaxAmount] = true;
        this.fieldVisibility[InvoiceFieldDefinition.serviceFee] = true;
        this.infoForm.get(InvoiceFieldDefinition.importTaxAmount).setValue(0);
        this.infoForm.get(InvoiceFieldDefinition.serviceFee).setValue(0);

        this.fieldRequired[InvoiceFieldDefinition.buyerTaxNo] = true;
        this.fieldRequired[InvoiceFieldDefinition.amount] = true;
        this.fieldRequired[InvoiceFieldDefinition.taxAmount] = true;
        this.fieldRequired[InvoiceFieldDefinition.taxRate] = true;

        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.amount).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValidators([Validators.required]);
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValidators([Validators.required]);

        //更新验证状态
        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.amount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxRate)?.updateValueAndValidity();
        break;
    }
  }

  /**
   *处理 isAbnormal 变化的方法
   */
  onIsAbnormalChange(value: string): void {
    /**
    *CN:异常发票一般指发票丢失，只能在没有发票资料的情况下，才允许手填并选择异常发票
    *TW:异常发票一般是指辨识结果不正确，没有所谓手填发票，一定要上传发票
    *MX/US:非异常发票需上传发票
    *执行顺序：onIsAbnormalChange->displayInvoiceField->onInvTypeChange，操作fieldRequired要注意顺序，否则会不生效
    */
    if (value === 'true') {
      // 如果是异常发票，设置异常原因和承担方为必填
      this.infoForm.get(InvoiceFieldDefinition.abnormalReason)?.setValidators([Validators.required]);
      this.infoForm.get(InvoiceFieldDefinition.responsibleParty)?.setValidators([Validators.required]);

      if (this.invoiceArea === ERSConstants.Area.CN) {
        //CN異常發票不需要上傳發票文件
        //發票號碼和發票日期非必填
        //CN異常發票預設為其他票據
        this.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.setValue("INV039");

        this.fieldRequired[InvoiceFieldDefinition.invDate] = false;
        this.infoForm.get(InvoiceFieldDefinition.invDate)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.invDate)?.updateValueAndValidity();

        this.fieldRequired[InvoiceFieldDefinition.invNo] = false;
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.updateValueAndValidity();
      }

    } else {
      // 如果不是异常发票，清除验证器
      this.infoForm.get(InvoiceFieldDefinition.abnormalReason)?.clearValidators();
      this.infoForm.get(InvoiceFieldDefinition.responsibleParty)?.clearValidators();

      // 清空值
      this.infoForm.get(InvoiceFieldDefinition.abnormalReason)?.setValue(null);
      this.infoForm.get(InvoiceFieldDefinition.responsibleParty)?.setValue(null);

      //非異常發票，發票日期必填
      this.fieldRequired[InvoiceFieldDefinition.invDate] = true;
      this.infoForm.get(InvoiceFieldDefinition.invDate)?.addValidators([Validators.required, this.dateValidator]);
      this.infoForm.get(InvoiceFieldDefinition.invDate)?.updateValueAndValidity();
    }

    // 更新验证状态
    this.infoForm.get(InvoiceFieldDefinition.abnormalReason)?.updateValueAndValidity();
    this.infoForm.get(InvoiceFieldDefinition.responsibleParty)?.updateValueAndValidity();
  }

  // 发票金额变化
  onOamountChange(event: any): void {
    //海关税单(TW) 发票金额并不等于不含税金额+税额，不做联动计算
    if (this.invoiceArea === ERSConstants.Area.TW && this.invTypeName.includes('海關稅單')) {
      return;
    }
    else {
      const value = this.infoForm.get(InvoiceFieldDefinition.oAmount).value;
      if (!value) {
        // 如果总金额被清空，重置相关字段
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(0);
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(0);
        return;
      }

      const taxRate = this.infoForm.get(InvoiceFieldDefinition.taxRate).value;
      // 有税率时：先计算不含税金额，再计算税额
      // 不含税金额 = 总金额 / (1 + 税率 / 100)
      const amount = this.calculateAmount(value / (1 + taxRate / 100), this.invoiceArea);
      this.infoForm.get(InvoiceFieldDefinition.amount).setValue(amount);

      // 税额 = 总金额 - 不含税金额
      const taxAmount = this.calculateAmount(value - Number(amount), this.invoiceArea);
      this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(taxAmount);
    }

  }

  // 税率变化
  onTaxRateChange(event: any): void {
    //海关税单(TW) 发票金额并不等于不含税金额+税额，不做联动计算
    if (this.invoiceArea === ERSConstants.Area.TW && this.invTypeName.includes('海關稅單')) {
      return;
    }
    else {
      const value = this.infoForm.get(InvoiceFieldDefinition.taxRate).value;
      // 如果值为空或null，设置为0
      if ((value ?? '') === '') {
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(0);
      }

      const oAmount = this.infoForm.get(InvoiceFieldDefinition.oAmount).value;
      // 不含税金额 = 总金额 / (1 + 税率 / 100)
      const amount = this.calculateAmount(oAmount / (1 + value / 100), this.invoiceArea);
      this.infoForm.get(InvoiceFieldDefinition.amount).setValue(amount);

      // 税额 = 总金额 - 不含税金额
      const taxAmount = this.calculateAmount(oAmount - amount, this.invoiceArea);
      this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(taxAmount);
    }

  }

  // 不含税金额变化
  onAmountChange(event: any): void {
    //海关税单(TW) 发票金额并不等于不含税金额+税额，不做联动计算
    if (this.invoiceArea === ERSConstants.Area.TW && this.invTypeName.includes('海關稅單')) {
      return;
    }
    else {
      let value = this.infoForm.get(InvoiceFieldDefinition.amount).value;//不含稅金額
      // 如果值为空或null，设置为0
      if ((value ?? '') === '') {
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(0);
      }
      else {
        const oAmount = this.infoForm.get(InvoiceFieldDefinition.oAmount).value;//發票金額(總金額、含稅金額)
        if (oAmount > 0 && value > 0) {
          if (value > oAmount) {//不含稅金額不能大於總金額
            value = oAmount;
            this.infoForm.get(InvoiceFieldDefinition.amount).setValue(value);
          }
          // 重新計算税额 = 总金额 - 不含税金额
          let taxAmount = this.calculateAmount(oAmount - value, this.invoiceArea);
          taxAmount = taxAmount < 0 ? 0 : taxAmount; //金額不能為負數

          this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(taxAmount);
          //重新計算稅率=稅額/不含稅金額
          const taxRate = this.calculateAmount(taxAmount / value * 100, this.invoiceArea);
          this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(taxRate);

        }
      }
    }
  }

  // 税额变化
  onTaxAmountChange(event: any): void {
    //海关税单(TW) 发票金额并不等于不含税金额+税额，不做联动计算
    if (this.invoiceArea === ERSConstants.Area.TW && this.invTypeName.includes('海關稅單')) {
      return;
    }
    else {
      const value = this.infoForm.get(InvoiceFieldDefinition.taxAmount).value;
      // 如果值为空或null，设置为0
      if ((value ?? '') === '') {
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(0);
      }
      else {
        const oAmount = this.infoForm.get(InvoiceFieldDefinition.oAmount).value;
        if (oAmount > 0) {
          // 重新計算不含税金额 = 总金额 - 税额
          let amount = this.calculateAmount(oAmount - value, this.invoiceArea);
          amount = amount < 0 ? 0 : amount; //金額不能為負數

          this.infoForm.get(InvoiceFieldDefinition.amount).setValue(amount);
          //重新計算稅率=稅額/不含稅金額
          const taxRate = this.calculateAmount(value / amount * 100, this.invoiceArea);
          this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(taxRate);
        }
      }
    }
  }

  /**
   * 设置默认买方税号和本位币
   */
  setDefaultBuyerTaxNo() {
    this.commonSrv.getCompanyList(this.userInfo.emplid).subscribe({
      next: (data) => {
        const companyList = (data || []) as BDcompanyCategory[];
        if (companyList.length > 0) {

          //当前只有一个公司别的时候，默认带出买方税号
          const currentBuyerTaxNo = String(this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.value ?? '').trim();
          if (companyList.length >= 1 && this.fieldRequired[InvoiceFieldDefinition.buyerTaxNo] == true && !currentBuyerTaxNo) {
            this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo).setValue(companyList[0].identificationNo);
          }

          // 如果本位币不为空，默认选中本位币,编辑页面带发票自己的币别
          this.baseCurrency = companyList[0].baseCurrency;
          if (this.baseCurrency && !this.infoForm.get(InvoiceFieldDefinition.curr)?.value) {
            this.infoForm.get(InvoiceFieldDefinition.curr)?.setValue(this.baseCurrency);
          }
        }
      },
      error: (err) => {
        this.message.error(err.message ?? this.translate.instant('server-error'), {
          nzDuration: 6000,
        });
      },
    });
  }






  /**
  * 配置发票字段初始状态和验证规则
  */
  configureInvoiceFields(): void {
    // 根据区域配置特定字段
    if (this.invoiceArea === ERSConstants.Area.TW) {
      // 台湾发票特殊处理
      this.isShowTaxNoMessage = true;
      this.isShowRemarksMessage = true;

      // 禁用税率字段（台湾固定税率）
      this.infoForm.get(InvoiceFieldDefinition.taxRate)?.disable();
    } else {
      // 非台湾发票处理
      this.isShowTaxNoMessage = false;
      this.isShowRemarksMessage = false;
      this.isShowSalesTaxNoSelect = false;
      this.isShowTravelReasonTips = false;
      this.isShowHSRInvNoTips = false;
      // 启用税率字段
      this.infoForm.get(InvoiceFieldDefinition.taxRate)?.enable();
      //TW發票類型選"高鐵"後改選其他發票類型，賣方稅號/統編要清掉
    }
  }

  /**
  * 是否為 SmartERS 公司別
  */
  checkCompany(company: string): void {
    if (company) {
      this.commonSrv.CheckAppconfigByCompany('SmartERS', company).subscribe((result) => {
        this.isSmartERS = result;
      });
    }
  }

  /**
  * 根据报销情景设定获取相关配置
  */
  configureByExpenseSenario(senario: any) {
    if (this.senario && this.infoForm) {
      if (!senario.isvat) {
        // 如果是增值税情景，显示不含税金额、税额和税率
        this.fieldVisibility[InvoiceFieldDefinition.amount] = false;
        this.fieldVisibility[InvoiceFieldDefinition.taxAmount] = false;
        this.fieldVisibility[InvoiceFieldDefinition.taxRate] = false;
      }
    }
  }

  async getTWVatRate(area): Promise<any> {
    if (area === ERSConstants.Area.TW) {
      try {
        const res = await firstValueFrom(this.Service.doGet(URLConst.GetVatRate + `?category=WHQ&area=${area}`, {}));
        if (res.body?.status === 1 && res.body?.data) {
          this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(res.body.data * 100)
        } else {
          this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(0)
        }
      } catch (error) {
        console.error('請求失敗:', error);
      }
    }
  }

  /*
  * 设置不含税金额，税额和税率
  */
  setTaxRelatedFields(area: string) {
    //海关税单(TW) 发票金额并不等于不含税金额+税额，不做联动计算
    if (this.invoiceArea !== ERSConstants.Area.TW && !this.invTypeName.includes('海關稅單')) {
      // 發票金額
      const oAmount = this.infoForm.get(InvoiceFieldDefinition.oAmount).value;

      // 稅率 (这里后端返回的是小数形式的税率，需要转换为百分比形式)
      const taxrate = this.infoForm.get(InvoiceFieldDefinition.taxRate).value * 100;

      // 稅額
      const taxAmount = this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.value < 0 ? 0 : this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.value; //金額不能為負數

      // 不含稅金額
      const amountMX = (oAmount - taxAmount) < 0 ? 0 : (oAmount - taxAmount); //金額不能為負數
      const amount = this.infoForm.get(InvoiceFieldDefinition.amount)?.value < 0 ? 0 : this.infoForm.get(InvoiceFieldDefinition.amount)?.value; //金額不能為負數

      // 墨西哥&台灣 稅額單獨確認邏輯不透過後端API計算
      if (this.invoiceArea === ERSConstants.Area.MX && taxrate === 0 || taxrate === null) {
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(0); // 稅率
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(0); // 稅額
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(+amountMX?.toFixed(2)); // 不含稅金額等於發票金額
      }
      else if (this.invoiceArea === ERSConstants.Area.MX) {
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(taxrate); // 稅率
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(+taxAmount?.toFixed(2)); // 稅額
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(+amountMX?.toFixed(2)); // 不含稅金額 = 總金額 - 稅額  (若直接帶OCR便是結果可能會導致部分金額遺漏)
      }
      else if (this.invoiceArea === ERSConstants.Area.TW) {
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(taxrate?.toFixed(0));  // 稅率
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(+taxAmount?.toFixed(2)); // 稅額
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(+amount?.toFixed(2)); // 不含稅金額
      }
      else {
        this.infoForm.get(InvoiceFieldDefinition.taxRate).setValue(taxrate); // 稅率
        this.infoForm.get(InvoiceFieldDefinition.taxAmount).setValue(+taxAmount?.toFixed(2)); // 稅額
        this.infoForm.get(InvoiceFieldDefinition.amount).setValue(+amount?.toFixed(2)); // 不含稅金額
      }
    }
  }

  /**
 * 根据区域判断是否取整或保留小数点后两位
 * @param value 要处理的数值
 * @param area 区域代码
 * @returns 处理后的数值
 */
  calculateAmount(value: number, area: string): number {
    if ((area ?? '') === ERSConstants.Area.TW) {
      // 台湾地区取整 //改為不取整，送出時再取整並給提示
      return +value.toFixed(2);
    } else {
      // 其他地区保留两位小数
      return +value.toFixed(2);
    }
  }

  /**
   * 同一類發票類型，顯示的欄位也不盡相同，需根據發票類型名稱來決定
   */
  async displayFieldByInvTypeName(area: string, invoiceCategory: string, invTypeName: string, salestaxno: string = null): Promise<void> {
    if (area === ERSConstants.Area.TW) {
      //台湾地区发票，摘要显示为必填
      this.fieldRequired[InvoiceFieldDefinition.remarks] = true;
      this.infoForm.get(InvoiceFieldDefinition.remarks)?.setValidators([
        Validators.required
      ]);
      this.infoForm.get(InvoiceFieldDefinition.remarks)?.updateValueAndValidity();

      if (invTypeName.includes('機打計程車​證明收據')) {
        //TW+機打計程車​證明以下欄位顯示必填
        this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] = true;
        this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.setValidators([Validators.required,]);
        this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.updateValueAndValidity();

        this.fieldVisibility[InvoiceFieldDefinition.startStation] = true;
        this.fieldRequired[InvoiceFieldDefinition.startStation] = true;
        this.infoForm.get(InvoiceFieldDefinition.startStation)?.setValidators([Validators.required, this.roadNameValidator]);
        this.infoForm.get(InvoiceFieldDefinition.startStation)?.updateValueAndValidity();

        this.fieldVisibility[InvoiceFieldDefinition.endStation] = true;
        this.fieldRequired[InvoiceFieldDefinition.endStation] = true;
        this.infoForm.get(InvoiceFieldDefinition.endStation)?.setValidators([Validators.required, this.roadNameValidator]);
        this.infoForm.get(InvoiceFieldDefinition.endStation)?.updateValueAndValidity();
      }

      //如果发票类型代码包含“收據”，隐藏相关字段
      if (invTypeName.includes('收據')) {
        //TW收據是沒有發票號碼、金額、稅額、稅率、課稅別等欄位等欄位

        this.fieldVisibility[InvoiceFieldDefinition.invNo] = false;
        this.fieldVisibility[InvoiceFieldDefinition.amount] = false;
        this.fieldVisibility[InvoiceFieldDefinition.taxAmount] = false;
        this.fieldVisibility[InvoiceFieldDefinition.taxRate] = false;
        this.fieldVisibility[InvoiceFieldDefinition.taxType] = false; //收据没有课税别

        this.fieldRequired[InvoiceFieldDefinition.invNo] = false;
        this.fieldRequired[InvoiceFieldDefinition.amount] = false;
        this.fieldRequired[InvoiceFieldDefinition.taxAmount] = false;
        this.fieldRequired[InvoiceFieldDefinition.taxType] = false;
        this.fieldRequired[InvoiceFieldDefinition.taxRate] = false;

        this.infoForm.get(InvoiceFieldDefinition.invNo)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.invNo)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.amount)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.amount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxType)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.taxType)?.updateValueAndValidity();
        this.infoForm.get(InvoiceFieldDefinition.taxRate)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.taxRate)?.updateValueAndValidity();

      }
      else {
        //发票获取默认税率
        await this.getTWVatRate(area);
      }

      // 檢查是否包含指定的運輸類型(大眾運輸)
      const validTypes = ['高鐵', '台鐵', '捷運', '客運', '國內機票登機證'];
      //大眾運輸類車票(高鐵/台鐵/捷運/客運/國內機票登機證/計程車)，顯示賣方稅號下拉選單；買方稅號為必填
      if (validTypes.some(type => invTypeName.includes(type))) {
        this.isShowSalesTaxNoSelect = true;
        this.getSalesTaxNoList(invTypeName);

        this.fieldRequired[InvoiceFieldDefinition.buyerTaxNo] = true;
        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.setValidators([
          Validators.required
        ]);
        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.updateValueAndValidity();
      }
      else {
        this.isShowSalesTaxNoSelect = false;
        this.isShowTravelReasonTips = false;
        this.isShowHSRInvNoTips = false;
        this.salesTaxNoList = [];
        this.filteredSalesList = [];

        this.fieldRequired[InvoiceFieldDefinition.buyerTaxNo] = false;
        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.clearValidators();
        this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.updateValueAndValidity();
      }

      const taxiType = ['高鐵', '台鐵', '捷運', '客運', '國內機票登機證', '計程車'];//因為計程車賣方稅號須為8個0，所以需要獨立出來不能使用isShowSalesTaxNoSelect
      if (taxiType.some(type => invTypeName.includes(type)))
        this.isShowTravelReasonTips = true;
      else
        this.isShowTravelReasonTips = false;

      //高鐵在發票號碼需顯示"高鐵票號為「Z」+高鐵車票上票號「後9碼」"
      if (invTypeName == "高鐵")
        this.isShowHSRInvNoTips = true;
      else
        this.isShowHSRInvNoTips = false;

      //針對發票類型為大眾運輸(高鐵、台鐵、捷運、公車/客運)，除了計程車，要將未稅金額及稅額改為不可編輯
      if (validTypes.some(type => invTypeName.includes(type)) && !invTypeName.includes("計程車")) {
        this.infoForm.get(InvoiceFieldDefinition.amount)?.disable();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.disable();
      }
      else {
        this.infoForm.get(InvoiceFieldDefinition.amount)?.enable();
        this.infoForm.get(InvoiceFieldDefinition.taxAmount)?.enable();
      }

      // 根據不同發票類型名稱，自動帶出賣方稅號
      // 台湾高铁发票自动带出销售方税号
      switch (true) {
        case this.invTypeName.includes('高鐵'):
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValue('16446274');
          break;

        case this.invTypeName.includes('台鐵'):
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValue('07524729');
          break;

        case validTypesSalesTaxNo.includes(this.invTypeName):
          this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValue('00000000');
          break;
      }

    }
    else {
      //其他地區，賣方稅號/統編選項要清掉 除了墨西哥以外
      if (area !== ERSConstants.Area.MX && area !== ERSConstants.Area.CN && this.fieldRequired[InvoiceFieldDefinition.salesTaxNo] !== true) {
        this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValue('');
      }

      this.isShowSalesTaxNoSelect = false;
      this.isShowTravelReasonTips = false;
      this.isShowHSRInvNoTips = false;
      this.salesTaxNoList = [];
      this.filteredSalesList = [];
    }

    if (salestaxno !== null) {
      this.infoForm.get(InvoiceFieldDefinition.salesTaxNo).setValue(salestaxno);
    }

    this.ensureSelectedTaxNoOptions();

  }

  /**
   * 確保編輯中的買方/賣方稅號會出現在選項中，避免 select 因選項缺失而無法回顯
   */
  public ensureSelectedTaxNoOptions(): void {
    if (!this.infoForm) {
      return;
    }

    const buyerTaxNo = String(this.infoForm.get(InvoiceFieldDefinition.buyerTaxNo)?.value ?? '').trim();
    if (buyerTaxNo && !this.buyerTaxNoList.some(item => item.identificationNo === buyerTaxNo)) {
      this.buyerTaxNoList = [
        { identificationNo: buyerTaxNo, companyDesc: buyerTaxNo },
        ...this.buyerTaxNoList
      ];
    }

    const sellerTaxNo = String(this.infoForm.get(InvoiceFieldDefinition.salesTaxNo)?.value ?? '').trim();
    if (sellerTaxNo && !this.salesTaxNoList.some(item => item.unifiedNo === sellerTaxNo)) {
      this.salesTaxNoList = [
        { unifiedNo: sellerTaxNo, name: sellerTaxNo },
        ...this.salesTaxNoList
      ];
    }
  }
}
