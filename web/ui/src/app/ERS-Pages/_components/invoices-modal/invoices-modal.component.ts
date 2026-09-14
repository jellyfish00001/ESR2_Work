import { Component, EventEmitter, Input, OnChanges, OnInit, Output, SimpleChanges, ViewChild } from '@angular/core';
import { CommonService } from 'src/app/shared/service/common.service';
import { TranslateService } from '@ngx-translate/core';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { format } from 'date-fns';
import { DetailTableColumn } from "./classes/table-column";
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { InvoiceDetail } from './classes/data-item';
import { NzMessageService } from 'ng-zorro-antd/message';
import { ERSConstants } from 'src/app/common/constant';
import { InvoiceFieldDefinition, InvoiceInfo } from "src/app/ERS-Pages/add-invoices/classes/data-item";
import { InvoiceFormFieldComponent } from "src/app/ERS-Pages/add-invoices/invoice-form-field/invoice-form-field.component";
import { InvoiceDataService } from "src/app/ERS-Pages/add-invoices/classes/invoice-data.service";
import { InvoiceValidationService } from "src/app/ERS-Pages/add-invoices/classes/InvoiceValidationService";
import { firstValueFrom } from "rxjs";
@Component({
  standalone: false,
  selector: 'invoices-modal',
  templateUrl: './invoices-modal.component.html',
  styleUrls: ['./invoices-modal.component.scss']
})
export class InvoicesModalComponent implements OnInit, OnChanges {
  @ViewChild('editFormField') editFormField: InvoiceFormFieldComponent;// 用于获取子组件的表单实例

  get showItemsForMobile(): boolean {
    return this.showItems && this.isMobile;
  }
  get showItemsForPC(): boolean {
    return this.showItems && !this.isMobile;
  }
  @Input() userId: string = null;
  @Input() allSelectedInvItemList: any[] = [];
  @Input() keyId: number;
  @Input() curr: string;
  @Input() company: string;
  @Output() addInvoice = new EventEmitter();
  @Input() area: string;
  @Input() isPlural: boolean = false;
  @Input() senario: any;
  @Input() formCode: string = '';
  @Input() CompanysCanExpandByInvoices: string = '';

  detailListTableColumn = DetailTableColumn;
  invoiceItemList: InvoiceDetail[] = [];
  selectedInvItemList: any[] = [];
  isMobile: boolean;
  showItems: boolean = false;
  total: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  isLoading: boolean = false;
  TableisLoading: boolean = false;
  invExceptionModal: boolean = false;
  isSaveLoading: boolean = false;
  isSpinning: boolean = false;
  affordDic: { [key: string]: string } = { 'self': this.translate.instant('individual-afford'), 'company': this.translate.instant('company-afford') }
  showInvoicePageModal = false;
  responsiblePartyList: any[] = [];
  selectInvoiceRemind: string = '';
  itemDetail: any = null;
  minWidth: any;
  editModal: boolean = false;
  invoiceArea: string = '';
  editingBatchInvoiceSeq: number = -1;
  remindprefix="";
  remindpostfix="";

  constructor(
    public commonSrv: CommonService,
    public translate: TranslateService,
    private Service: WebApiService,
    private fb: UntypedFormBuilder,
    private message: NzMessageService,
    private invoiceDataService: InvoiceDataService,
    private invoiceValidationService: InvoiceValidationService,
  ) { }

  ngOnInit(): void {
    this.getResponsiblePartyList();
    this.invoiceItemList = [];
    this.isMobile = this.commonSrv.CheckIsMobile();
    this.minWidth = window.innerWidth < 300 ? window.innerWidth * 0.9 + 'px' : (window.innerWidth > 580 ? '580px' : '300px');

    if (!!this.allSelectedInvItemList) {
      this.selectedInvItemList = this.allSelectedInvItemList.filter(o => o.id == this.keyId);
      this.selectedInvItemList.map(o => this.setOfCheckedId.add(o.invoiceid));
    }

    //發票的公司別提示
    const tpl = this.translate.instant('selectInvoiceRemind');
    const parts = tpl.split('{0}');
    this.remindprefix = parts[0];
    this.remindpostfix = parts[1]

    this.updateTableColumn(this.company);
  }
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };
  /**
   * 當輸入的公司別改變時，清空發票列表
   */
  ngOnChanges(changes: SimpleChanges): void {
    if (!!changes.company) {
      this.invoiceItemList = [];
    }
  }
  /*
    * 根據選擇的公司更新表格欄位
    */
  updateTableColumn(company: string): void {
    this.commonSrv.CheckAppconfigByCompany('SmartERS', company).subscribe((result) => {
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
  }
  /**
   * 打开发票文件夹
   */
  isCN: boolean = false;
  openFolder() {
    if (this.invoiceItemList.length == 0) {
      this.getInvoices();
      this.isCN = this.area === ERSConstants.Area.CN;
    }
    else {
      //打开票夹时，加载已选择的发票
      if (this.allSelectedInvItemList.length > 0) {
        this.selectedInvItemList = this.allSelectedInvItemList.filter(o => o.id == this.keyId);
        this.setOfCheckedId.clear();
        this.selectedInvItemList.map(o => this.setOfCheckedId.add(o.invoiceid));
      }
      this.showItems = true;
    }
  }
  /**
   * 获取发票列表
   */
  getInvoices(autoload: boolean = false) {
    this.selectInvoiceRemind = this.commonSrv.FormatString(this.translate.instant('selectInvoiceRemind'), this.company);
    this.isLoading = true;
    this.TableisLoading = true;
    this.Service.doGet(URLConst.GetUnpaidInvoice + `/${this.userId}` + `?company=${this.company}`, null).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.total = res.body.total;
          let result: InvoiceDetail[] = [];
          res.body.data?.map(o => {
            let item = o;
            item['invoiceid'] = o.id;
            item['disabled'] = false;
            item['sellertaxid'] = o.salestaxno;
            item['region'] = o.region;
            item['invdate'] = !o.invdate ? null : format(new Date(o.invdate), "yyyy/MM/dd");
            // 個人或公司承擔
            if (o.responsibleparty)
              item['affordPartyValue'] = o.responsibleparty == 'individual_responsible' ? 'self' : 'company';
            // TODO 暫時固定回傳 0 避免申請錯誤 後續將開發街口調用計算
            item['taxlosstotal'] = 0;
            item['rno'] = o.rno;
            result.push(item);
          });
          this.invoiceItemList = result;
          console.log(this.invoiceItemList);
          let disabledInvIds = this.allSelectedInvItemList.filter(o => o.id != this.keyId && o.disabled).map(o => { return o.invoiceid })
          this.invoiceItemList.filter(o => disabledInvIds.includes(o.invoiceid)).forEach(o => o.disabled = true);
          // disable 原先不可更改修正的發票，更改成移除在發票列表中，避免使用者誤選已不可選的發票
          this.invoiceItemList = this.invoiceItemList.filter(o => !o.disabled);
          disabledInvIds.map(o => this.setOfCheckedId.add(o));
          let selectedInvIds = this.selectedInvItemList.map(o => { return o.invoiceid });
          this.selectedInvItemList = [];
          selectedInvIds.map(o => { this.packUpItem(o) });
          if (autoload) {
            this.showItems = false;
            this.handleConfirm();
          } else {
            this.showItems = true;
          }

        }
        else { this.message.error(res.body.message, { nzDuration: 6000 }); }
      }
      else { this.message.error(res.message ?? this.translate.instant('server-error'), { nzDuration: 6000 }); }
      this.isLoading = false;
      this.TableisLoading = false;
    });
  }
  /**
   * 页码改变
   */
  pageIndexChange(value) {
    this.pageIndex = value;
    this.getInvoices();
  }
  /**
   * 每页条数改变
   */
  pageSizeChange(value) {
    this.pageSize = value;
    this.getInvoices();
  }

  ////////带选择框表
  checked = false;
  indeterminate = false;
  listOfCurrentPageData: InvoiceDetail[] = [];
  setOfCheckedId = new Set<string>();
  /**
   * 更新勾选状态
   */
  updateCheckedSet(id: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }
  /**
   * 当前页数据变化时触发
   */
  onCurrentPageDataChange(listOfCurrentPageData: InvoiceDetail[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }
  /**
   * 刷新勾选状态
   */
  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ invoiceid: id }) => this.setOfCheckedId.has(id));
    this.indeterminate = listOfEnabledData.some(({ invoiceid: id }) => this.setOfCheckedId.has(id)) && !this.checked;
  }

  // 全選
  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => {
        this.updateCheckedSet(id, checked);
        checked ? this.packUpItem(id) : this.deleteInvItem(id);
      });
    this.refreshCheckedStatus();
  }

  /**
   * 勾選觸發
   */
  onItemChecked(id: string, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
    if (checked) {
      this.packUpItem(id);
    } else {
      this.deleteInvItem(id);
    }
  }

  /**
   * 勾選觸發
   * @param inoviceid
   */
  packUpItem(inoviceid: string) {
    let row = this.invoiceItemList.filter(o => o.invoiceid == inoviceid)[0];
    if (!!row) {
      let item = JSON.parse(JSON.stringify(row));
      item['id'] = this.keyId;
      item['affordParty'] = this.affordDic[item['affordPartyValue']]
      item['reason'] = row.expdesc;
      item['invoiceCode'] = row.invcode;
      item['invoiceNo'] = row.invno;
      // 異常訊息
      item['exTips'] = !!row.expcode ? this.commonSrv.FormatString(
        this.translate.instant('manual-inv-exception-warning-sample'),
        row.invno ?? this.translate.instant('null'),
        row.expdesc,
        item['toLocalTaxLoss'] ?? 0,
        item['affordParty'])
        :
        null;
      item['abnormalamount'] = 0;
      item['invoiceid'] = row.invoiceid;
      item['uid'] = row.invoiceid;
      item.disabled = true;
      if (!this.selectedInvItemList.some(existing => existing.invoiceid === item.invoiceid)) {//避免加入重複發票
        this.selectedInvItemList.push(item);
      }
    }
  }
  /**
   * 確認按鈕觸發
   */
  handleConfirm() {
    if (!this.isPlural && this.area === ERSConstants.Area.TW && this.selectedInvItemList?.length > 1 && this.formCode && this.formCode !== 'RQ201A') {
      this.message.error(this.translate.instant('only-select-one-invoice'), {
        nzDuration: 6000,
      });
      return;
    }
    // 檢核所選發票幣別是否相同（發票可能為 curr 或 currency）
    if (this.selectedInvItemList?.length > 1) {
      const currencies = this.selectedInvItemList
        .map((item) => (item.curr ?? item.currency ?? '').toString().trim())
        .filter((c) => c !== '');
      const uniqueCurrencies = [...new Set(currencies)];
      if (uniqueCurrencies.length > 1) {
        this.message.error(this.translate.instant('cannot-select-invoices-different-currency'), {
          nzDuration: 6000,
        });
        return;
      }
    }
    // WVN 公司別卡控：只可上傳一張發票
    if ((this.company === ERSConstants.CompanyList.WVN || this.company === ERSConstants.CompanyList.WPVN || this.company === ERSConstants.CompanyList.WGVN || this.company === ERSConstants.CompanyList.WTVN)) {
      // 計算當前 keyId 已選中的發票數量
      const currentKeySelectedCount = this.selectedInvItemList.filter(
        item => item.id === this.keyId
      ).length;

      // 如果超過 1 張，則阻止並顯示錯誤訊息
      if (currentKeySelectedCount > 1 && (this.CompanysCanExpandByInvoices.indexOf(this.company) === -1)) {
        this.message.error(
          this.translate.instant('only-select-one-invoice'),
          { nzDuration: 6000 }
        );
        return;
      }
    }

    this.showItems = false;
    this.addInvoice.emit(this.selectedInvItemList);
  }

  /**
   * 取消按鈕觸發
   */
  handleCancel() {
    this.showItems = false;
  }

  /**
   * 取消按鈕觸發
   */
  handleEditCancel() {
    this.editModal = false;
  }

  /**
   * 刪除發票項目
   */
  deleteInvItem(invoiceid: string) {
    this.selectedInvItemList = this.selectedInvItemList.filter(o => o.invoiceid != invoiceid);
    let invItem = this.invoiceItemList.filter(o => o.invoiceid == invoiceid)[0];
    if (!!invItem) { invItem.disabled = false; }
    this.setOfCheckedId.delete(invoiceid);
    if (!this.showItems)
      this.addInvoice.emit(this.selectedInvItemList);
  }
  /**
   * 显示发票页面
   */
  showInvoicePage() {
    this.showInvoicePageModal = true;
  }

  getResponsiblePartyName(value: string): string {
    if (!value) return '';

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

  getResponsiblePartyList() {
    if (this.responsiblePartyList.length === 0) {
      this.Service.doGet(URLConst.GetDataDictionary + `?category=${ERSConstants.DataDictionary.ResponsibleParty}`, null).subscribe((res) => {
        if (res && res.status === 200) {
          this.responsiblePartyList = res.body.data;
        }
        else { this.message.error(res.message); }
      });
    }
  };
  addInvoiceToSelect(Id: any): void {
    //添加到已选中列表
    this.selectedInvItemList.push({ id: Id, invoiceid: Id });
    this.setOfCheckedId.add(Id);
    //获取最新发票列表 并自动选中
    this.getInvoices(true);
  };
  onInvoiceAdded(Id: any) {
    this.getInvoices();
  }

  updateAffordParty(data) {
    let formData = { Id: data.id, responsibleparty: data.responsibleparty }
    this.Service.Post(URLConst.UpdateAffordParty, formData).subscribe(res => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1) {
          this.selectedInvItemList.forEach(item => {
            if (item.invoiceid === data.id) {
              item.responsibleparty = data.responsibleparty;
              item.affordParty = this.affordDic[data.responsibleparty === 'individual_responsible' ? 'self' : 'company'];
              item.affordPartyValue = data.responsibleparty === 'individual_responsible' ? 'self' : 'company';
              return;
            }
          });
          this.message.success(this.translate.instant('save-successfully'));
        } else {
          this.message.error(res.body.message);
        }
        this.isSpinning = false;
        this.isSaveLoading = false;
      }
    });
  }

  //一般费用、交际、宴客卡选了发票后不给新增
  showAddBTN() {
    if (this.area !== 'TW') {
      return true;
    } else {
      if (this.setOfCheckedId?.size > 0 && (this.formCode === 'RQ101' || this.formCode === 'RQ201' || this.formCode === 'RQ201A')) {
        return false;
      } else {
        return true;
      }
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

      if (this.itemDetail.paymentStatDesc !== null && this.itemDetail.paymentStatDesc !== ERSConstants.PayType.UnRequested) {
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

      if (this.itemDetail.paymentStatDesc === ERSConstants.PayType.UnRequested) {
        //正常编辑，更新数据库中数据
        this.Service.Post(URLConst.MaintainInvoice, formData).subscribe(res => {
          if (res && res.status === 200 && res.body != null) {
            if (res.body.status == 1) {
              this.message.success(res.body.message);
              this.editModal = false;
            } else {
              this.message.error(res.body.message);
            }
            this.stopLoading();
            this.getInvoices();
          }
        });
      }
    }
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

        this.editFormField.infoForm.get(InvoiceFieldDefinition.isAbnormal).setValue((this.itemDetail.expdesc || '').trim() ? 'true' : 'false');

        //重置所有表单字段可见性
        this.editFormField.resetFieldVisibility();
        //更新字段可见性
        this.editFormField.displayInvoiceField(this.itemDetail.invtype);

        // 客製化設定
        this.editFormField.displayFieldByInvTypeName(this.itemDetail.region, this.itemDetail.invtype, this.itemDetail.invtype, this.itemDetail.sellertaxid)
        this.editFormField.ensureSelectedTaxNoOptions?.();

        //如果发票状态不是待付款，表单不可编辑
        console.log(this.itemDetail);
        if (this.itemDetail.paymentStatDesc !== null && this.itemDetail.paymentStatDesc !== ERSConstants.PayType.UnRequested) {
          this.editFormField.setDisable(true);
          this.editFormField.infoForm.get(InvoiceFieldDefinition.remarks).disable();
          this.editFormField.infoForm.get(InvoiceFieldDefinition.isAbnormal).disable();
        }

        //如果发票来自于发票池，除备注栏外，其他栏位唯读
        this.editFormField.invoiceSource = this.itemDetail.source;
        if (this.editFormField.invoiceSource === ERSConstants.InvoiceSource.InvoicePool) {
          this.editFormField.setDisable(true);
        }
      }
    });
  }

  /**
   * 转换表单数据中的日期字段为Date类型
   */
  prepareFormData(data: any): any {
    const formData = { ...data };

    // 兼容不同来源的买方/卖方税號欄位命名
    formData.buyertaxno = formData.buyertaxno || formData.buyerTaxNo || formData.paymentNo || null;
    formData.salestaxno = formData.salestaxno || formData.sellertaxid || formData.sellerTaxId || formData.collectionNo || null;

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
   * 停止所有加载状态
   */
  private stopLoading(): void {
    this.isSpinning = false;
    this.isSaveLoading = false;
  }
}
