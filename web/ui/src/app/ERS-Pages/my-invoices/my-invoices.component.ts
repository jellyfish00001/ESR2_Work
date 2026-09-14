import { Component, OnInit, ViewChild } from "@angular/core";
import { FormControl, UntypedFormBuilder, UntypedFormControl, UntypedFormGroup, Validators } from "@angular/forms";
import { DomSanitizer } from "@angular/platform-browser";
import { ActivatedRoute, Router } from "@angular/router";
import { TranslateService } from "@ngx-translate/core";
import { NzMessageService } from "ng-zorro-antd/message";
import { NzModalService } from "ng-zorro-antd/modal";
import { BehaviorSubject, catchError, debounceTime, filter, firstValueFrom, map, Observable, Observer, switchMap } from "rxjs";
import { URLConst } from "src/app/shared/const/url.const";
import { AuthService } from "src/app/shared/service/auth.service";
import { CommonService } from "src/app/shared/service/common.service";
import { WebApiService } from "src/app/shared/service/webapi.service";
import { InvoiceFormFieldComponent } from "src/app/ERS-Pages/add-invoices/invoice-form-field/invoice-form-field.component";
import { DetailTableColumn } from "./classes/table-column";
import { format } from 'date-fns';
import { ERSConstants } from "src/app/common/constant";
import { Approver } from "src/app/shared/models/assign-step";
import lodashIsEmpty from 'lodash-es/isEmpty';
import lodashTrim from 'lodash-es/trim';
import { InvoiceFieldDefinition, InvoiceInfo } from "src/app/ERS-Pages/add-invoices/classes/data-item";
import { InvoiceDataService } from "src/app/ERS-Pages/add-invoices/classes/invoice-data.service";
import { InvoiceValidationService } from "src/app/ERS-Pages/add-invoices/classes/InvoiceValidationService";
import { INVOICE_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { AddInvoicesComponent } from 'src/app/ERS-Pages/add-invoices/add-invoices.component';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter } from "ng-zorro-antd/upload";
import { BatchAddInvoiceTableColumn } from "./classes/batch-add-invoice-table-column";
import { BDcompanyCategory } from "src/app/shared/classes/data-item";

@Component({
  standalone: false,
  selector: 'my-invoices',
  templateUrl: './my-invoices.component.html',
  styleUrls: ['./my-invoices.component.scss']
})
/***
 * 添加发票已挪走，如果有添加发票逻辑修改请去add-invoices修改
 */
export class MyInvoicesComponent implements OnInit {
  @ViewChild('editFormField') editFormField: InvoiceFormFieldComponent;// 用于获取子组件的表单实例
  @ViewChild('viewFormField') viewFormField: InvoiceFormFieldComponent;
  @ViewChild('addInvoicesRef') addInvoicesComponent: AddInvoicesComponent;
  readonly tagColors = INVOICE_TAG_COLORS;
  nzFilterOption = () => true;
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
  detailListTableColumn = DetailTableColumn;
  paymentDic: { [key: string]: string } = {
    [ERSConstants.PayType.Requested]: this.translate.instant('have-been-payout'),
    [ERSConstants.PayType.UnRequested]: this.translate.instant('to-be-payout'),
    [ERSConstants.PayType.Recorded]: this.translate.instant('funds-recorded')
  };

  drawerVisible: boolean = false;
  frameSrc: string | undefined = '';
  previewVisible = false;
  previewImage: string | undefined = '';
  invoiceNo: string = "";
  invoiceArea: string = "";
  invoiceCode: string = "";
  isModalSpinning = false;
  fileTypeDictionary: { [key: string]: string } = { ['jpg']: 'image/jpeg', ['jpeg']: 'image/jpeg', ['png']: 'image/png', ['bmp']: 'image/bmp', ['pdf']: 'application/pdf' }
  originalOcrResult: InvoiceInfo = null; // 存储原始OCR结果
  ocrResultVisible: boolean = false; // 控制OCR结果模态窗口显示
  // 将常量暴露给模板
  public InvoiceSource = ERSConstants.InvoiceSource;
  employeeInfoList: Approver[] = [];
  searchChange$ = new BehaviorSubject('');
  isLoading = false;
  onSearch(value: string): void {
    this.isLoading = true;
    this.searchChange$.next(value);
  }
  selectedUserId: string = '';
  previewLink: string = '';
  responsiblePartyList: any[] = [];
  companyCodeList: any[] = [];
  companyCode: string = "";
  companyList: BDcompanyCategory[] = [];
  ERSConstants = ERSConstants;

  batchAddModalVisible: boolean = false;
  batchInvoiceFiles: NzUploadFile[] = [];
  batchInvoiceOCRResults: InvoiceInfo[] = [];
  spinningText: string = 'Loading...';
  showBatchInvoiceItems: boolean = false;
  deleteloading = false;
  setOfCheckedId = new Set<number>();
  setOfCheckedId2 = new Set<string>(); //for主頁面的選取
  batchAddInvoiceTableColumn = BatchAddInvoiceTableColumn;
  checked = false;
  checked2 = false;//for主頁面的選取
  indeterminate = false; //最上面的全选框状态
  indeterminate2 = false; //主頁面最上面的全选框状态
  maxFileCount: number;
  maxFileCountTips: string;
  uploadingCount: number = 0;
  //防止超限提示重复弹出（beforeUpload 会对每个文件都调用一次）
  isFileCountLimitShow = false;
  pageIndexBatchInvoice: number = 1;
  pageSizeBatchInvoice: number = 10;
  isShowBatchAddInvoice = false;
  editingBatchInvoiceSeq: number = -1;
  pagedBatchInvoiceData = []; // 当前页数据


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
    private EnvironmentconfigService: EnvironmentconfigService,
    private invoiceDataService: InvoiceDataService,
    private invoiceValidationService: InvoiceValidationService) {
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
    this.queryForm.controls.paytype.setValue("unrequested");
    this.isMobile = this.commonSrv.CheckIsMobile();
    this.getEmployeeInfo();
    this.getPayTypeList();
    this.getResponsiblePartyList();

    this.queryForm.valueChanges.subscribe(value => {
      this.showItems = false;
    });

    this.commonSrv.getCompanyByEmloyeeInfo().subscribe((result) => {
      this.companyCode = result;
      this.updateTableColumn(this.companyCode);
    });

    this.commonSrv.GetValueByKey('BatchProcessOCRMaxFileCount').subscribe((result) => {
      this.maxFileCount = parseInt(result, 10);
    });
    this.commonSrv.getCompanyList(this.userInfo.emplid).subscribe({ //取得申請時的公司列表
      next: (result: BDcompanyCategory[]) => {
        this.companyList = result;
      },
      error: (err) => {
        console.error('取得公司列表失敗', err);
        this.companyList = []; // 失敗時至少給空陣列，避免 undefined
      }
    });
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
   * 请款状态列表
   */
  getPayTypeList() {
    this.Service.doGet(URLConst.GetPayTypeList, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.payStateList = res.body.data.map(o => { return { code: o, name: this.paymentDic[o] } });
          this.payStateList = [ { code: '', name: '' }, ...this.payStateList];
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  /**
   * 页码改变
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }
  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }
  /**
   * 查询发票信息
   */
  queryResultWithParam(initial: boolean = false) {
    if (!this.queryForm.valid) {
      Object.values(this.queryForm.controls).forEach(control => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('exist-invalid-field'));
      return;
    }
    this.isQueryLoading = true;
    let paramValue = this.queryForm.getRawValue();
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.setOfCheckedId2.clear();
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        startdate: paramValue.startDate,
        enddate: paramValue.endDate,
        emplid: this.userInfo?.emplid,
        paytype: paramValue.paytype,
        isphone: this.isMobile,
      }
    }

    this.Service.Post(URLConst.QueryInvoice, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;
        let result: InvoiceInfo[] = [];
        res.body.data?.map((o, i) => {
          result.push({
            id: o.id,
            buyername: o.buyername,
            salesname: o.salesname,
            salestaxno: o.salestaxno,
            invcode: o.invcode,
            invno: o.invno,
            invtypename: o.invtypename,
            invdate: !o.invdate ? null : o.invdate,
            oamount: o.oamount,
            taxamount: o.taxamount,
            amount: o.amount,
            taxrate: o.taxrate,
            verifytype: paramValue.verifytype,
            paytype: o.paytype,
            abnormalreason: o.abnormalreason,
            rno: o.rno,
            filepath: o.filepath,
            emplid: o.emplid,
            cuser: o.cuser,
            isfill: o.isfill,
            url: o.url,
            curr: o.curr,
            cdate: !o.cdate ? null : format(new Date(o.cdate), "yyyy/MM/dd"),
            buyertaxno: o.buyertaxno,
            remarks: o.remarks,
            startstation: o.startstation,
            endstation: o.endstation,
            source: o.source,
            existpool: o.existpool,
            ocrid: o.ocrid,
            identificationno: o.identificationno,
            invoicetitle: o.invoicetitle,
            taxbase: o.taxbase,
            importtaxamount: o.importtaxamount,
            servicefee: o.servicefee,
            shippingfee: o.shippingfee,
            transactionfee: o.transactionfee,
            quantity: o.quantity,
            productinfo: o.productinfo,
            invoicecategory: o.invoicecategory,
            responsibleparty: o.responsibleparty,
            taxtype: o.taxtype,
            invtypecode: o.invtypecode,
            region: o.region,
            filename: o.filename,
            seq: i,
            exception: null
          })
        });

        this.invoiceItemList = result;
        this.showItems = true;
        this.isQueryLoading = false;
        this.isSaveLoading = false;
        this.isModalSpinning = false;
      }
    });
  }

  /**
   * 编辑发票按鈕
   */
  editRow(item: any = null) {
    if (item) {
      this.itemDetail = item;
    }
    this.editModal = true;
    //使用setTimeout 确保在组件加载后设置表单数据
    setTimeout(() => {
      if (this.editFormField) {
        this.Service.doGet(URLConst.GetInvTypeByCode + `?invTypeCode=${this.itemDetail.invtypecode}`, null).subscribe((res) => {
          if (res && res.status === 200) {
            if (res.body.status == 1 && res.body.data) {
              // 通过服务通知其他组件区域变化
              this.invoiceArea = res.body.data.area;
              this.invoiceDataService.setInvoiceArea(this.invoiceArea);
            }
            else { this.message.error(res.body.message); }
          }
          else { this.message.error(res.message); }
        });

        // 初始化子组件的表单
        this.editFormField.infoForm.reset(this.prepareFormData(this.itemDetail));

        this.editFormField.infoForm.get(InvoiceFieldDefinition.isAbnormal).setValue((this.itemDetail.abnormalreason || '').trim() ? 'true' : 'false');

        //重置所有表单字段可见性
        this.editFormField.resetFieldVisibility();
        //更新字段可见性
        this.editFormField.displayInvoiceField(this.itemDetail.invoicecategory);

        // 客製化設定
        this.editFormField.displayFieldByInvTypeName(this.itemDetail.region, this.itemDetail.invoicecategory, this.itemDetail.invtypename, this.itemDetail.salestaxno)

        //如果发票状态不是待付款，表单不可编辑
        if (this.itemDetail.paytype !== null && this.itemDetail.paytype !== ERSConstants.PayType.UnRequested) {
          this.editFormField.setDisable(true);
          this.editFormField.infoForm.get(InvoiceFieldDefinition.remarks).disable();
          this.editFormField.infoForm.get(InvoiceFieldDefinition.isAbnormal).disable();
        }

        //如果发票来自于发票池，除备注栏外，其他栏位唯读
        this.editFormField.invoiceSource = this.itemDetail.source;
        if (this.editFormField.invoiceSource === ERSConstants.InvoiceSource.InvoicePool) {
          this.editFormField.setDisable(true);
        }

        //批量新增编辑发票时，要记录当下编辑的发票序号，保存时根据这个序号更新相应的实体；而正常的编辑更新的是bd_invoice_folder表
        if (this.itemDetail.paytype === null) {
          this.editingBatchInvoiceSeq = this.itemDetail.seq;
        }
      }
    });

  }
  /**
   * 显示OCR结果模态窗口
   */
  showOcrResult() {
    // 根据当前发票ID或OCR ID获取OCR结果
    const ocrId = this.itemDetail.ocrid;
    if (ocrId) {
      // 调用API获取OCR识别结果
      this.Service.doGet(URLConst.GetOcrResult + `?ocrid=${ocrId}`, null).subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1 && res.body.data) {

            this.originalOcrResult = res.body.data;

            //使用setTimeout 确保在组件加载后设置表单数据
            setTimeout(() => {
              if (this.viewFormField) {
                // 初始化子组件的表单
                this.viewFormField.infoForm.reset(this.prepareFormData(this.originalOcrResult));

                //非OCR辨析结果原生栏位，隐藏不显示
                this.viewFormField.fieldVisibility[InvoiceFieldDefinition.remarks] = false;
                this.viewFormField.fieldVisibility[InvoiceFieldDefinition.taxType] = false;
                this.viewFormField.fieldVisibility[InvoiceFieldDefinition.isAbnormal] = false;
                this.viewFormField.fieldVisibility[InvoiceFieldDefinition.abnormalReason] = false;
                this.viewFormField.fieldVisibility[InvoiceFieldDefinition.responsibleParty] = false;
              }
            });

            // 显示OCR结果模态窗口
            this.ocrResultVisible = true;
          }
          else { this.message.error(res.body.message); }
        } else { this.message.error(res.message); }

        this.isSpinning = false;
      },
      );
    }
  }

  /**
   * 发票内容编辑
   */
  async handleEditOk() {
    this.isSpinning = true;
    this.isSaveLoading = true;

    //获取要访问的子组件实例
    if (this.editFormField) {
      //将子组件表单值同步到父组件
      const childFormValues = this.editFormField.infoForm.getRawValue();
      Object.keys(childFormValues).forEach(key => {
        if (this.editFormField.infoForm.get(key)) {
          this.editFormField.infoForm.get(key).setValue(childFormValues[key]);
        }
      });

      if (this.itemDetail.paytype !== null && this.itemDetail.paytype !== ERSConstants.PayType.UnRequested) {
        this.message.error(this.translate.instant('tips-item-cannot-edit'));
        this.stopLoading();
        return;
      }

      let formData = this.editFormField.infoForm.getRawValue();
      formData.region = this.invoiceArea;
      if (!await this.invoiceValidationService.validateInvoiceForm(formData, this.editFormField, this.invoiceArea)) {
        this.stopLoading();
        return;
      }
      //驗證發票字軌是否存在
      let checkinvtype = this.editFormField.infoForm.get(InvoiceFieldDefinition.invTypeCode)?.value?.trim() || null;
      let checkinvno = this.editFormField.infoForm.get(InvoiceFieldDefinition.invNo)?.value?.trim() || null;
      let checkinvdate = this.editFormField.infoForm.get(InvoiceFieldDefinition.invDate)?.value || null;

      const invRailCheckMsg = await this.invoiceValidationService.checkInvoiceRail(this.editFormField, checkinvtype, this.invoiceArea, checkinvno, checkinvdate)
      if (invRailCheckMsg !== null) {
        this.message.error(invRailCheckMsg);
        this.stopLoading();
        return;
      }

      //TW並且NTD才需要四捨五入
      if (formData.curr === "NTD" && formData.region === ERSConstants.Area.TW &&
        ((formData.oamount !== null && formData.oamount !== undefined && formData.oamount % 1 !== 0) ||
          (formData.taxamount !== null && formData.taxamount !== undefined && formData.taxamount % 1 !== 0) ||
          (formData.amount !== null && formData.amount !== undefined && formData.amount % 1 !== 0))) {
        formData.oamount = Math.round(formData.oamount);
        formData.amount = Math.round(formData.amount);
        formData.taxamount = Math.round(formData.taxamount);
      }

      if (this.itemDetail.paytype === ERSConstants.PayType.UnRequested) {
        //正常编辑，更新数据库中数据
        this.Service.Post(URLConst.MaintainInvoice, formData).subscribe(res => {
          if (res && res.status === 200 && res.body != null) {
            if (res.body.status == 1) {
              this.message.success(res.body.message);

              this.queryResultWithParam();
              this.editModal = false;
            } else {
              this.message.error(res.body.message);
            }
            this.isSpinning = false;
            this.isSaveLoading = false;
          }
        });
      }
      else if (this.itemDetail.paytype === null) {
        //批量新增的编辑，更新的是页面上显示的实体，不涉及数据库
        const invoiceToEdit = this.batchInvoiceOCRResults.find(invoice => invoice.seq === this.editingBatchInvoiceSeq);

        if (invoiceToEdit) {
          let originalInvTypeCode = invoiceToEdit.invtypecode;
          Object.assign(invoiceToEdit, formData);

          //如果发票类型有变更，则需要重新根据发票类型代码获取发票类型名称
          if (formData.invtypecode && formData.invtypecode !== originalInvTypeCode) {
            const invtypename = await this.resolveInvTypeNameByCode(this.invoiceArea, invoiceToEdit.invtypecode);
            if (invtypename) {
              invoiceToEdit.invtypename = invtypename;
            }
          }

          this.message.success(this.translate.instant('save-successfully'));
          this.editModal = false;
          this.editingBatchInvoiceSeq = -1;
        }
        this.stopLoading();

        this.showPagedDataBatchAdd();

      }
    }
  }

  /**
   * 分享发票
   */
  shareInv(item: any = null) {
    if (!!item) {
      this.itemDetail = item;
    }
    if (this.itemDetail.paytype != ERSConstants.PayType.UnRequested) {
      this.message.error(this.translate.instant('tips-item-cannot-operate'));
      return;
    }
    this.shareModal = true;
    this.receiver = null;
  }

  /**
   * 分享发票
   */
  handleShare() {
    if (!this.receiver) {
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    this.isSpinning = true;
    this.isSaveLoading = true;
    this.receiver = this.receiver.trim();
    let params = {
      id: this.itemDetail.id,
      emplid: this.receiver
    }
    this.Service.Post(URLConst.ShareInvoice, params).subscribe(res => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(res.body.message);
          this.queryResultWithParam();
          this.shareModal = false;
          this.isSaveLoading = false;
          this.isSpinning = false;
        } else {
          this.message.error(res.body.message);
          this.isSaveLoading = false;
          this.isSpinning = false;
        }
      }
    });
  }

  /**
   * 删除发票
   */
  deleteRow(item: any = null) {
    if (!!item) {
      this.itemDetail = item;
    }
    if (this.itemDetail.paytype == ERSConstants.PayType.Requested) {
      this.message.error(this.translate.instant('tips-item-cannot-operate'));
      return;
    }
    this.isSpinning = true;
    this.Service.Post(URLConst.DeleteInvoice + `?id=${this.itemDetail.id}`, null).subscribe(res => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('tips-delete-success'));
          this.queryResultWithParam();
        } else {
          this.message.error(res.body.message);
        }
      } else {
        this.message.error(this.translate.instant('server-error'));
      }
      this.isSpinning = false;
    });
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
    this.isQueryLoading = false;
  }

  /*
  * 显示添加发票模态框，调用子组件方法
  */
  showAddInvoiceModal() {
    this.addInvoicesComponent.showAddInvoiceModal(); // 调用子组件方法
  }

  /*
  * 子组件调用父组件，刷新列表
  */
  onInvoiceAdded(data: any) {
    this.queryResultWithParam();
  };

  /*
  * 根據選用戶公司別更新表格欄位
  */
  updateTableColumn(companyCode: string): void {
    //根据公司配置决定是否显示异常原因、责任方和发票代码列
    this.commonSrv.CheckAppconfigByCompany('SmartERS', companyCode).subscribe((result) => {
      const allColumns = DetailTableColumn;
      if (result) {
        this.detailListTableColumn = allColumns;
      } else {
        this.detailListTableColumn = allColumns.filter((column) =>
          column.columnKey !== 'abnormalreason' &&
          column.columnKey !== 'responsibleparty' &&
          column.columnKey !== 'invcode');
      }
    });

    //检查是否要显示批量添加发票按钮
    this.commonSrv.CheckAppconfigByCompany('EnableBatchAddInvoiceCompany', companyCode).subscribe((result) => {
      this.isShowBatchAddInvoice = result;
    });
  }

  // Show the batch add invoices modal
  showBatchAddInvoiceModal(): void {
    this.batchAddModalVisible = true;
    this.batchInvoiceFiles = [];
    this.batchInvoiceOCRResults = [];

    this.getInvoiceAreaList();
    this.setDefaultInvoiceArea();

    this.maxFileCountTips = this.commonSrv.FormatString(this.translate.instant('tips.upload-max-file-count'), this.maxFileCount)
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
        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isSpinning = false;
    });
  }

  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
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
   * 文件上传状态变化处理函数
   */
  handleFileChange(info: NzUploadChangeParam) {
    //文件预处理和实际上传都会触发handleFileChange(状态都是uploading)，所以要加上这个判断，避免异步触发两次OCR辨识API
    //只要有任一文件处于uploading，就不显示确认上传按钮，避免误操作
    if (info.file.status === 'uploading') {
      this.uploadingCount++;
    }
    else {
      this.batchInvoiceFiles = [...info.fileList];
      this.batchInvoiceFiles = this.batchInvoiceFiles.map(file => {
        file.status = "done";
        file.url = "...";
        return file;
      });

      this.batchInvoiceFiles.forEach(o => { o.safeUrl = o.safeUrl ? o.safeUrl : this.commonSrv.getFileUrl(o.originFileObj); });

      console.log('this.batchInvoiceFiles.length:', this.batchInvoiceFiles.length);
    }
  }

  /**
   * 文件上传前的处理函数
  */
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      // 1) 重复文件校验（按文件名）
      const uploadedFile = this.batchInvoiceFiles.filter(
        (o) => o.originFileObj?.name === file.name
      );
      //true表示没有找到同名文件，可以上传；找到了同名文件，不能上传
      let upload = uploadedFile.length === 0;

      if (!upload) {
        observer.next(upload);
        observer.complete();

        this.modal.error({
          nzTitle: this.translate.instant('tips'),
          nzWidth: '600px',
          nzContent: this.commonSrv.FormatString(this.translate.instant('has-been-uploaded-that'), uploadedFile[0].originFileObj?.name, uploadedFile[0].name)
        });
      }

      // 2) 数量上限校验
      const currentCount = this.batchInvoiceFiles.length;
      const realNewAddCount = _fileList.length;
      const willTotal = currentCount + realNewAddCount;

      if (willTotal > this.maxFileCount) {
        upload = false;

        if (!this.isFileCountLimitShow) {
          this.isFileCountLimitShow = true;

          this.modal.error({
            nzTitle: this.translate.instant('tips'),
            nzWidth: '600px',
            nzContent: this.commonSrv.FormatString(this.translate.instant('max-file-count-exceeded'), this.maxFileCount)
          });

          // 释放：稍后允许再次提示（避免同一轮多文件选择时刷屏）
          setTimeout(() => (this.isFileCountLimitShow = false), 500);
        }
      }

      observer.next(upload);
      observer.complete();
    });
  };

  /**
 * 取消按鈕觸發
 */
  handleCancel() {
    this.editModal = false
    this.editingBatchInvoiceSeq = -1;
  }

  /**
 * 批量新增取消按鈕觸發
 */
  handleCancelBatchAdd() {
    this.isModalSpinning = false;
    this.resetBatchAddState();
  }

  //批量识别发票文件
  batchRecognizeInvoiceFiles(): void {
    if (this.batchInvoiceFiles.length === 0) {
      this.message.error(this.translate.instant('please-choice-upload-file'));
      return;
    }

    this.isQueryLoading = true;
    this.isModalSpinning = true;
    this.spinningText = this.translate.instant('ocr-progress-loading');

    const formData = new FormData();
    this.batchInvoiceFiles.forEach(file => {
      formData.append(file.uid, file.originFileObj);
    });
    formData.append('invoiceArea', this.invoiceArea);

    this.Service.Post(URLConst.BatchProcessOCR, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1) {

        this.showBatchInvoiceItems = true;
        let exceptionCount = res.body.data?.filter(o => !lodashIsEmpty(o.exception)).length || 0;

        let result: InvoiceInfo[] = [];
        let seq = 0;
        res.body.data?.map(o => {
          result.push({
            id: o.id,
            buyername: o.buyername,
            salesname: o.salesname,
            salestaxno: o.salestaxno,
            invcode: o.invcode,
            invno: o.invno,
            invtypename: o.invtypename,
            invdate: !o.invdate ? null : o.invdate,
            oamount: o.oamount,
            taxamount: o.taxamount,
            amount: o.amount,
            taxrate: o.taxrate,
            verifytype: null,
            //批量新增发票默认状态为null，不是待请款，批量新增的编辑发票会根据此状态处理不同逻辑
            paytype: null,
            abnormalreason: null,
            rno: o.rno,
            filepath: o.filepath,
            emplid: null,
            cuser: null,
            isfill: o.isfill,
            url: o.url,
            curr: o.curr,
            cdate: null,
            buyertaxno: o.buyertaxno,
            remarks: null,
            startstation: o.startstation,
            endstation: o.endstation,
            source: o.source,
            existpool: o.existpool,
            ocrid: o.ocrid,
            identificationno: o.identificationno,
            invoicetitle: o.invoicetitle,
            taxbase: o.taxbase,
            importtaxamount: o.importtaxamount,
            servicefee: o.servicefee,
            shippingfee: o.shippingfee,
            transactionfee: o.transactionfee,
            quantity: o.quantity,
            productinfo: o.productinfo,
            invoicecategory: o.invoicecategory,
            responsibleparty: o.responsibleparty,
            taxtype: o.taxtype,
            invtypecode: o.invtypecode,
            region: o.invoiceArea,
            filename: o.filename,
            seq: seq++,
            exception: o.exception
          });
        });

        //优先显示来自OCR的结果
        this.batchInvoiceOCRResults = result.sort((a) => (a.source === 'ocr' ? -1 : 1));
        this.showPagedDataBatchAdd();
        let msg = this.commonSrv.FormatString(this.translate.instant('tips.upload-invoice-state3'), this.batchInvoiceOCRResults.length, this.batchInvoiceOCRResults.length - exceptionCount, exceptionCount);
        if (res.body.message) {
          msg += `<br><div> ${res.body.message.replace(/\n/g, '<br>')}</div>` // 替换换行符为 <br>
        }

        this.modal.info({
          nzTitle: this.translate.instant('invoice-recognize-result-warning'),
          nzWidth: '800px',
          nzContent: msg
        });

      }

      this.stopLoading();
    });
  }

  /**
   * 批量新增发票
  */
  async batchAddInvoice() {
    this.isQueryLoading = true;
    this.isSaveLoading = true;
    this.isModalSpinning = true;
    this.spinningText = "";

    if (this.batchInvoiceOCRResults.length === 0) {
      this.message.error(this.translate.instant('please-choice-upload-file'));
      this.stopLoading();
      return;
    }
    else {
      let totalResults = this.batchInvoiceOCRResults.length;

      //在文件上传清单里，匹配出相应的文件
      const filteredFiles = this.batchInvoiceFiles.filter(file =>
        this.batchInvoiceOCRResults.some(result => result.filename === file.name)
      );
      this.batchInvoiceFiles = filteredFiles;

      //全部发票实体都传到后台，后台会过滤掉OCR辨识错误的发票实体
      //为了提高效能，OCR辨识错误的发票实体不需要带上附件一起传到后台
      const formData = new FormData();
      this.batchInvoiceFiles.forEach(file => {
        const result = this.batchInvoiceOCRResults.find(r => r.filename === file.name);
        if (result && lodashIsEmpty(result.exception)) {
          formData.append(file.uid, file.originFileObj);
        }
      });
      formData.append('invoices', JSON.stringify(this.batchInvoiceOCRResults));
      formData.append('invoiceArea', this.invoiceArea);

      this.Service.Post(URLConst.BatchAddInvoice, formData).subscribe((res) => {
        if (res && res.status === 200 && res.body?.status === 1) {

          //过滤添加发票有错误的，并将错误信息通过弹跳视窗提示
          const successCount = res.body.data?.filter(o => lodashIsEmpty(o.exception)).length || 0;

          let msg = this.commonSrv.FormatString(this.translate.instant('tips.upload-invoice-state3'), totalResults, successCount, totalResults - successCount);
          if (res.body.message) {
            msg += `<br><div> ${res.body.message.replace(/\n/g, '<br>')}</div>` // 替换换行符为 <br>
          }

          this.modal.info({
            nzTitle: this.translate.instant('invoice-add-result-warning'),
            nzWidth: '800px',
            nzContent: msg
          });

        }

        this.resetBatchAddState();

        this.queryResultWithParam();
        this.stopLoading();
      });
    }
  }

  /**
 * 刪除明細行（支援單筆或多選刪除）
 */
  deleteRowBatchAdd(id: number = -1): void {
    console.log('deleteRowBatchAdd seq:', id);
    if (id === -1) {
      //批量删除
      this.setOfCheckedId.forEach(e => {
        this.batchInvoiceOCRResults = this.batchInvoiceOCRResults.filter(x => x.seq !== e);
      });
    }
    else {
      this.batchInvoiceOCRResults = this.batchInvoiceOCRResults.filter(x => x.seq !== id);
      this.updateCheckedSet(id, true);
    }

    this.refreshCheckedStatus();
    this.setOfCheckedId.clear();
    this.showPagedDataBatchAdd();
  }

  // 單選
  onItemChecked(seq: number, checked: boolean): void {
    console.log('deleteRowBatchAdd seq & checked:', seq, checked);
    this.updateCheckedSet(seq, checked);
    this.refreshCheckedStatus();
  }
  // 全選
  onAllChecked(checked: boolean): void {
    this.batchInvoiceOCRResults
      .forEach(({ seq }) => this.updateCheckedSet(seq, checked));
    this.refreshCheckedStatus();
  }

  updateCheckedSet(seq: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(seq);
    } else {
      this.setOfCheckedId.delete(seq);
    }
  }

  // 刷新勾選狀態
  refreshCheckedStatus(): void {
    this.checked = this.batchInvoiceOCRResults.every(({ seq }) =>
      this.setOfCheckedId.has(seq)
    );
    this.indeterminate =
      this.batchInvoiceOCRResults.some(({ seq }) => this.setOfCheckedId.has(seq)) &&
      !this.checked;
  }

//*************批量刪除[S]*************\\
  deleteRow2(): void {
    let params: any = [];
    if (this.setOfCheckedId2.size > 0) {
      params = Array.from(this.setOfCheckedId2);
    }
    else {
      this.message.error(this.translate.instant('please-select-items-to-delete'));
      return;
    }

    this.isSpinning = true;
    this.setOfCheckedId2.forEach(e => {
      this.Service.Post(URLConst.DeleteInvoice + `?id=${e}`, null).subscribe(res => {
        if (res && res.status === 200 && res.body != null) {
          if (res.body.status == 1) {
            this.queryResultWithParam();
          } else {
            this.message.error(res.body.message);
          }
        } else {
          this.message.error(this.translate.instant('server-error'));
        }
      });
    });

    this.message.success(this.translate.instant('tips-delete-success'));
    this.isSpinning = false;
    this.setOfCheckedId2.clear();
    this.refreshCheckedStatus2();

  }

  // 單選
  onItemChecked2(id: string, checked: boolean): void {
    this.updateCheckedSet2(id, checked);
    this.refreshCheckedStatus2();
  }
  // 全選
  onAllChecked2(checked: boolean): void {
    this.invoiceItemList.forEach(({ id, paytype }) => {
      if (paytype !== ERSConstants.PayType.Requested) {
        this.updateCheckedSet2(id, checked);
      }
    });
    this.refreshCheckedStatus2();
  }

  updateCheckedSet2(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId2.add(id);
    } else {
      this.setOfCheckedId2.delete(id);
    }
  }

  // 刷新勾選狀態
  refreshCheckedStatus2(): void {
    this.checked2 = this.invoiceItemList.every(({ id }) => this.setOfCheckedId2.has(id));
    this.indeterminate2 = this.invoiceItemList.some(({ id }) => this.setOfCheckedId2.has(id)) && !this.checked2;
  }
//*************批量刪除[E]*************\\

  /**
 * 页码改变
 */
  pageIndexChangeBatchAdd(value) {
    this.pageIndexBatchInvoice = value;
    this.refreshCheckedStatus2();
    this.showPagedDataBatchAdd();
  }
  pageSizeChangeBatchAdd(value) {
    this.pageSizeBatchInvoice = value;
    this.pageIndexBatchInvoice = 1; // 重置到第一页
    this.showPagedDataBatchAdd();
  }

  //批量新增发票显示分页资料
  showPagedDataBatchAdd(): void {
    const startIndex = (this.pageIndexBatchInvoice - 1) * this.pageSizeBatchInvoice;
    const endIndex = this.pageIndexBatchInvoice * this.pageSizeBatchInvoice;
    this.pagedBatchInvoiceData = this.batchInvoiceOCRResults.slice(startIndex, endIndex);
  }

  /**
   * 根據 invtypecode 解析 invtypename
   */
  private async resolveInvTypeNameByCode(area: string, invtypecode: string): Promise<string | null> {
    if (!area || !invtypecode) return null;

    let invTypeList: any[] = await this.getInvTypeList(area);
    const match = invTypeList.find(x => `${x.invTypeCode}` === `${invtypecode}`);
    if (!match) return null;

    return `${match.invType}`;
  }

  /**
   * 取得指定區域的發票類型清單
   */
  private async getInvTypeList(area: string): Promise<Array<{ invTypeCode: string; invType: string; category?: string; area?: string }>> {
    if (!area) return [];
    const params = { area };
    const res = await firstValueFrom(this.Service.doGet(URLConst.GetAllInvTypes, params));
    if (res && res.status === 200) {
      const list =
        res.body.data?.map(o => ({
          invTypeCode: o.invtypecode,
          invType: o.invtype,
          category: o.category,
          area: o.area,
        })) ?? [];
      return list;
    }
    else {
      this.message.error(res.message || '取得發票類型失敗');
    }
  }

  /**
   * 重置批量新增状态
   */
  private resetBatchAddState(): void {
    this.uploadingCount = 0;
    this.batchInvoiceFiles = [];
    this.batchInvoiceOCRResults = [];
    this.editingBatchInvoiceSeq = -1;
    this.batchAddModalVisible = false;
    this.showBatchInvoiceItems = false;

    // 連帶重置分頁/勾选（避免下次打開沿用舊狀態）
    this.pageIndexBatchInvoice = 1;
    this.setOfCheckedId.clear();
    this.checked = false;
    this.indeterminate = false;
    this.pagedBatchInvoiceData = [];
  }
}
