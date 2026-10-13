import { Component, OnInit, ChangeDetectorRef, ViewChild } from '@angular/core';
import {
  UntypedFormBuilder,
  UntypedFormGroup,
  Validators,
  FormGroup,
} from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, } from 'ng-zorro-antd/upload';
import { format } from 'date-fns';
import { Guid } from 'guid-typescript';
import { firstValueFrom, Observable, Observer } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import {
  ExpenseTableColumn,
  OvertimeMealExpenseTableColumn,
  DriveFuelExpenseTableColumn,
  UberCashHeadDtoColumn
} from './classes/table-column';
import { GeneralExpenseInfo, UberCashHeadDto } from './classes/data-item';
import { ERSConstants } from 'src/app/common/constant';
import { AuthService } from 'src/app/shared/service/auth.service';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { LocalDateTimeService } from 'src/app/shared/service/localDateTime.service';
import { dateToString2, convertToAsiaTime, formatDateOnly, formatDateTimeOnly } from 'src/app/shared/service/date';
import { SignOffTemplateComponent } from '../_components/sign-off/sign-off.component';
import Decimal from 'decimal.js';
@Component({
  standalone: false,
  selector: 'app-rq104',
  templateUrl: './rq104.component.html',
  styleUrls: ['./rq104.component.scss'],
})
export class RQ104Component implements OnInit {
  @ViewChild(SignOffTemplateComponent) signOffComponent: SignOffTemplateComponent;
  readonly tagColors = RNO_STATUS_TAG_COLORS;
  nzFilterOption = () => true;
  rno: string;
  company: string;
  screenHeight: any;
  screenWidth: any;
  infoForm: UntypedFormGroup;
  companyList: any[] = [];
  detailListTableColumn = ExpenseTableColumn;
  isCanOperableType: boolean = false;

  // 依 area 等條件過濾後實際要顯示的明細表欄位
  get visibleDetailListTableColumn() {
    const hiddenColumnKeys: string[] = [];
    if (this.area === 'TW') {
      hiddenColumnKeys.push('expenseAmt', 'actualAmt');
    }
    if (hiddenColumnKeys.length === 0) return this.detailListTableColumn;
    return this.detailListTableColumn.filter(
      (col) => !hiddenColumnKeys.includes(col.columnKey)
    );
  }
  /** TW 時是否隱藏「含稅總金額」欄位（不含稅、稅額在 TW 改為明細來源故仍顯示） */
  get showInvoiceTaxColumns(): boolean {
    return this.area !== 'TW';
  }
  /** 不含稅金額：優先使用明細 exclusiveTaxAmt（DB）；若無則依發票或 amount1 */
  getDetailPriceExcludingTax(data: GeneralExpenseInfo): number {
    if (data?.exclusiveTaxAmt != null) return data.exclusiveTaxAmt;
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null) {
      const amt = inv.amount ?? (inv.oamount != null && inv.taxamount != null ? Number(inv.oamount) - Number(inv.taxamount) : null);
      if (amt != null) return Number(amt);
    }
    return new Decimal(data?.expenseAmt ?? 0).toNumber();
  }
  /** 稅額：優先使用明細 taxexpense（DB）；若無則依發票 */
  getDetailTaxAmount(data: GeneralExpenseInfo): number {
    if (data?.taxexpense != null) return data.taxexpense;
    const inv = data?.invoiceDetailList?.length === 1 ? data.invoiceDetailList[0] : null;
    if (inv != null && inv.taxamount != null) return Number(inv.taxamount);
    return 0;
  }
  /** 明細表「不含稅金額」「稅額」顯示用 number 格式：NTD 為整數 '1.0-0'，非 NTD 為有小數再顯示最多兩位 '1.0-2' */
  getDetailTaxNumberFormat(data: GeneralExpenseInfo): string {
    const curr = (data?.curr ?? '').toString().toUpperCase();
    return curr === 'NTD' ? '1.0-0' : '1.0-2';
  }
  detailTableData: GeneralExpenseInfo[] = [];
  isSpinning = false;
  queryParam: any;
  userInfo: any;
  invoiceFileList: any[] = [];
  attachmentList: any[] = [];
  fileList: any[] = [];
  isSaveLoading = false;
  employeeList: any[] = [];
  exTotalWarning: any[] = [];
  isFinUser: boolean = false;
  type: string = null;
  preUrl: string;
  showTransformButton: boolean = false;
  currency: string = '';
  needPaper: string = '';
  addFileList: any[] = [];
  addAttachmentList: any[] = [];

  accountingDetailsForm!: FormGroup;
  editId: string | null = null;
  editRDId: string | null = null;
  attachList: NzUploadFile[] = [];
  editloading = false;
  showModal = false;
  editForm: UntypedFormGroup = null;
  showEditAccountingDetails: boolean = false;

  modifiedAccountingDetaliList: any[] = [];
  showEditReimbursementDetail: boolean = false;
  modifiedReimbursementDetaliList: any[] = [];
  ADCurrency: string = '';
  ADAccountNumber: string = '';
  ADCostCenter: string = '';
  ADOrder: string = '';
  ADLineText: string = '';
  currList: any[] = [];
  editRowId: string | null = null;
  hasFinance1Role: boolean = false;
  isSignMember: boolean = false;
  showResendButton: boolean = false;
  isFinance1Pending: boolean = false;
  // 發票編輯相關屬性
  showInvoiceEditModal: boolean = false;
  currentInvoiceList: any[] = [];
  currentEditRowId: number | null = null;
  // 入賬明細相關屬性
  carryDetailData: any[] = [];
  /** 入賬明細中 post_status=Posted 的 CarryItem(去重)；對應報銷明細 seq，用於禁用發票編輯 */
  postedCarryItemSeqSet = new Set<number>();
  cashCarryValidationResult: any = null;
  // 查詢 Uber 單據
  UberCashHead: UberCashHeadDto[] = [];
  UberCashHeadColumn = UberCashHeadDtoColumn;
  uberQueryParam: any;
  showUberTable: boolean = false;
  area: string = '';
  canEditAmountArea: boolean = false;
  paymentway: any[] = [];
  detailNoNeedUploadFile: boolean = false;
  userTimeZone: string = '';
  useMile: boolean = false;
  canUploadAttachment = false; // 根据签核步骤赋值
  selectedFile: File | null = null;
  supplementAttachmentList: NzUploadFile[] = [];
  signList: any[] = [];
  previewImage: string | undefined = '';
  previewVisible = false;
  frameSrc: SafeResourceUrl;
  drawerVisible: boolean = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: true,
  };
  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private authService: AuthService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    private commonSrv: CommonService,
    public formatService: FormatService,
    private cdr: ChangeDetectorRef,
    private localDateTimeService: LocalDateTimeService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;

    this.previewImage = '';
    this.previewVisible = false;

    this.infoForm = this.fb.group({
      applicantEmplid: [{ value: null, disabled: true }],
      cname: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      companyCode: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: true }],
      payeeId: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      expenseProject: [{ value: null, disabled: true }],
      projectCode: [{ value: null, disabled: true }],
      paymentway: [{ value: null, disabled: true }],
      requestAmount: [{ value: 0, disabled: true }],
      deductionAmount: [{ value: 0, disabled: true }],
      actualReimbursementAmount: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }],
      borrowedAmount: [{ value: 0, disabled: true }],
    });

    this.getEmployeeInfo();
    this.getRnoInfo();
    this.getCurrency();
    this.authService.CheckPermissionByRole([ERSConstants.AuthRole.Admin, ERSConstants.AuthRole.FinanceAdmin, ERSConstants.AuthRole.Finance]).subscribe(hasPermission => {
      this.hasFinance1Role = hasPermission;
    });
    this.userTimeZone = this.localDateTimeService.getUTCOffset();
  }
  /**
     * ng-zorro 表單自動提示的翻譯配置
     */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };
  /**
   * 使用者資訊
   */
  getEmployeeInfo() {
    this.userInfo = this.commonSrv.getUserInfo;
    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
  }
  /**
     * 檢查當前使用者是否為財務角色 (isFinUser)
     * 並決定是否顯示轉單按鈕和啟用相關欄位
     */
  getRnoRole() {
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.CheckIsAccount,
      null
    ).subscribe((res) => {
      if (!!res && res.status === 200 && !!res.body) {
        if (res.body.status != 1) {
          this.message.error(res.body.message, { nzDuration: 6000 });
        } else {
          this.isFinUser = res.body.data;
          this.showTransformButton = res.body.data == 1;
          if (this.isFinUser) {
            this.infoForm.controls.actualAmt.enable();
          }
        }
      } else if (res?.status !== 200) {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 表單資料
   */
  async getRnoInfo() {
    this.actRoute.queryParams.subscribe(async (res) => {
      if (res && res.data && JSON.parse(res.data)) {
        let data = JSON.parse(res.data);
        let rno: string = this.crypto.decrypt(data.rno);
        this.rno = rno;
        this.getRnoRole();
        this.preUrl = data.preUrl;
        this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetFormData, { rno: rno }
        ).subscribe({
          next: async (res2) => {
            if (res2 != null && res2.status === 200 && !!res2.body) {
              if (res2.body.status == 1 && res2.body.data != null) {
                this.assembleFromData(res2.body.data);
                this.cdr.detectChanges();

                // 如果是 車資(計程車) 才去查Uber單據
                if (this.showUberTable) {
                  this.getUberData();
                }
                this.getSceneList();
              } else {
                if (res2.body.status != 1) {
                  this.message.error(res2.body?.message ?? this.translate.instant('server-error'), { nzDuration: 6000 });
                }
              }
            } else {
              this.message.error(
                res2?.message ?? this.translate.instant('server-error'),
                { nzDuration: 6000 }
              );
            }
          },
          error: () => {
            this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
          },
          complete: () => {
            this.isSpinning = false;
            this.cdr.detectChanges();
          }
        });
      }
    });
  }
  /**
     * 後端資料組裝重組填充
     */
  assembleFromData(value): void {
    if (value == null) {
      return;
    }
    let headData = value.head;
    let listData = value.detail;
    this.attachmentList = value.file;
    let summaryAtmData = value.amount;

    // 保存needPaper字段
    if (headData && headData.needPaper !== undefined) {
      this.needPaper = headData.needPaper;
    }

    if (headData != null) {
      this.infoForm.controls.borrowedAmount.setValue(headData.amount);
      this.company = headData.company;
      this.infoForm.patchValue({
        applicantEmplid: headData.cuser,
        cname: headData.cname,
        dept: headData.deptid,
        companyCode: headData.company,
        ext: headData.ext,
        payeeId: headData.payeeId,
        applicantName: headData.payeename,
        rno: headData.rno,
        expenseProject: headData.dtype,
        projectCode: headData.projectcode,
        paymentway: headData.paymentname,
      });
      this.commonSrv.CheckAppconfigByCompany('detailNoNeedUploadFile', headData.company).subscribe((result) => {
        this.detailNoNeedUploadFile = result;
      });

      this.uberQueryParam = {
        data: {
          // 後端改為依據傳入 rno 的明細 rdate 區間計算「近一個月」
          rno: headData.rno,
          cname: headData.cname,
          deptid: headData.deptid,
          company: headData.company,
          payeeId: headData.payeeId,
          payeename: headData.payeename,
          requestAmount: headData.amount,
          currency: headData.currency,
        }
      };

      // 單獨處理 'paymentway'
      this.commonSrv.getDataDictionaryByDetail(headData.paymentway, ERSConstants.DataDictionary.PaymentMethod).subscribe(
        (data) => {
          let localizedPaymentName = null;

          if (data) {
            localizedPaymentName = this.commonSrv.getLocalizedName(
              data.name,
              data.nameZhcn,
              data.nameZhtw,
              data.nameEs,
              data.nameVn,
              data.nameCz
            );
          }

          // 如果語系處理後的 Result 為 NULL，使用 headData.paymentname
          const finalPaymentway = localizedPaymentName || headData.paymentname;

          // 單獨更新表單 'paymentway'
          this.infoForm.patchValue({
            paymentway: finalPaymentway,
          });
        },
      );
    }

    if (summaryAtmData != null) {
      this.infoForm.controls.requestAmount.setValue(summaryAtmData.amount);
      if (value.invList.length > 0 && value.invList[0]) {
        if (value.invList[0].undertaker == 'self')//個人承擔才需顯示稅損
          this.infoForm.controls.deductionAmount.setValue(summaryAtmData.taxloss);
        else
          this.infoForm.controls.deductionAmount.setValue(0);
      }
      this.infoForm.controls.actualReimbursementAmount.setValue(summaryAtmData.actamt);
      this.currency = summaryAtmData.currency;
    }


    this.attachmentList.map(async (o) => {
      o.id = o.id,
        o.uid = o.id,
        o.name = o.filename,
        o.status = 'done',
        o.url = this.commonSrv.changeDomain(o.url),
        o.type = o.filetype,
        o.originFileObj = await this.commonSrv.getFileData(o.url, o.filename, o.type);
    });

    if (listData != null) {
      if (listData?.[0].expDigest) {
        this.exTotalWarning.push(listData?.[0].expDigest);
      }

      let exInfoList: any = [];
      listData.map((o) => {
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
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              originFileObj: null,
              category: f.category,
              invno: f.invoiceno,
              cdate: f.cdate
            };
          });
        let attachList = o.fileList
          .filter((f) => f.ishead == 'N' && f.status == 'F')
          .sort((a, b) => b.item - a.item)
          .map((f) => {
            return {
              id: f.seq,
              uid: Guid.create().toString(),
              name: f.filename,
              filename: f.tofn,
              status: 'done',
              url: this.commonSrv.changeDomain(f.url),
              type: f.filetype,
              category: f.category,
              source: '',
              originFileObj: null,
              cdate: f.cdate
            };
          });
        let selfTaxAmt = 0;
        o.invList.map((i) => {
          if (i.expcode != null && i.expcode != '') {
            this.exTotalWarning.push(i.expcode);
          }
          //發票承擔方選擇個人承擔，個人承擔稅金才計算
          if (i.undertaker == 'self') {
            selfTaxAmt += i.taxloss;
          }
        });
        o.deptList?.map((i) => {
          i.amount = Number((o.amount1 * i.percent * 0.01).toFixed(2));
          i.baseamount = Number((o.baseamt * i.percent * 0.01).toFixed(2));
        });
        this.detailTableData.push({
          seq: o.seq,
          advanceRno: o.advancerno,
          advanceAmount: o.advanceamount,
          scene: o.expcode,
          scenarioTypeName: o.senarioname,
          senarioid: o.senarioid,
          attribDept: o.deptList?.map((i) => i.deptId).join(','),
          attribDeptList: o.deptList,
          startingPlace: o.location,
          cityOnBusiness: o.city,
          feeDate: formatDateOnly(o.rdate),
          carType: o.cartype,
          carTypeName: null,
          kil: o.journey,
          digest: o.summary,
          startingTime: format(new Date(o.gotime), 'HH:mm'),
          backTime: format(new Date(o.backtime), 'HH:mm'),
          curr: o.currency,
          expenseAmt: o.amount1,
          exchangeRate: o.rate,
          toLocalAmt: o.baseamt,
          attachList: attachList,
          fileList: fileList,
          invoiceDetailList: o.invList,
          fileCategory: attachList.length > 0 ? attachList[0].category : null,
          id: o.seq,
          disabled: false,
          selfTaxAmt: selfTaxAmt,
          actualAmt: o.amount,
          accountingRemarks: o.remarks,
          taxexpense: o.taxexpense,
          exclusiveTaxAmt: o.exclusiveTaxAmt,
          invoiceNo: o.invoice,
          companyCode: o.companycode,
          cashDetailId: o.id,
          remarks: o.remarks,
        });
      });
      this.detailTableData = this.detailTableData?.sort((a, b) => a.id - b.id);
      this.detailTableData = [...this.detailTableData];

      // 判斷是否需顯示Uber表格
      if (this.detailTableData.some((item) => item.scenarioTypeName === '車資(計程車)')) {
        this.showUberTable = true;
      } else {
        this.showUberTable = false;
      }
    }

    this.area = headData.area;
    // 設定地區編輯權限 - TW 或 MY 地區可以編輯
    this.canEditAmountArea = (
      this.area == ERSConstants.Area.TW ||
      this.area == ERSConstants.Area.MY ||
      this.area == ERSConstants.Area.SG ||
      this.area == ERSConstants.Area.PH
    );
    // 是否可以編輯實際報銷金額
    this.AmountIsEdit();

    this.isSpinning = false;
  }
  /**
   * 報銷情景
   */
  async getSceneList() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioByExpenseCode,
      { Companycategory: this.infoForm.controls.companyCode.value, Keyword: '' }
    ).subscribe(async (res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          var sceneList = res.body.data;
          if (this.detailTableData.length > 0) {
            // 與 rq101 一致：使用 senarioid(id) 比對
            let sceneData = sceneList.filter((o) => o.id == this.detailTableData[0].senarioid)[0];
            const sceneRes = await this.getSenarioById(sceneData?.id);
            const sceneExtra = sceneRes?.body?.data;
            if (sceneExtra?.extraformcode == 0) {
              this.type = 'default';
              this.detailListTableColumn = ExpenseTableColumn;
            } else if (sceneExtra?.extraformcode == 1) {
              this.type = 'overtimeMeal';
              this.detailListTableColumn = OvertimeMealExpenseTableColumn;
            } else {
              this.type = 'drive';
              this.commonSrv.CheckAppconfigByCompany('use_mile', this.infoForm.controls.companyCode.value).subscribe((result) => {
                this.useMile = result;
                this.refreshDriveTableColumns();
              });
              this.getCarType();
            }
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
     * 如果費用場景為 'drive' 取車型列表
     */
  getCarType() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetCarTypeList,
      { company: this.infoForm.controls.companyCode.value }
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          var carTypeList = res.body.data;
          if (this.detailTableData.length > 0) {
            this.detailTableData
              .filter((o) => o.carTypeName == null)
              .map((o) => {
                o.carTypeName = carTypeList.filter(
                  (f) => f.type == o.carType
                )[0]?.name;
              });
          }
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 更新Table標題，英里 & 公里
   */
  private refreshDriveTableColumns(): void {
    this.detailListTableColumn = DriveFuelExpenseTableColumn.map((column) => {
      const nextColumn = { ...column };
      if (nextColumn.columnKey === 'kil') {
        nextColumn.title = this.useMile ? 'Mile' : 'kil';
      }
      return nextColumn;
    });
  }
  /**
   * 點發票明細
   */
  checkInvoiceDetail(id: number): void {
    let rowData = this.detailTableData.filter((o) => o.id == id);
    rowData[0].invoiceDetailList.forEach(item => {
      item.scenarioTypeName = rowData[0].scenarioTypeName;
    });
    if (rowData.length > 0) this.fileList = rowData[0].invoiceDetailList;
  }

  /**
   * 查看發票圖片
   */
  viewInvoiceImage(id: number): void {
    let rowData = this.detailTableData.filter((o) => o.id == id);
    if (rowData.length > 0) this.fileList = rowData[0].invoiceDetailList;

    if (this.fileList.length > 0) {
      this.fileList.forEach(item => {
        void this.openInvoiceFile(item);
      });
    }
    else {
      this.message.warning(
        this.translate.instant('fileNotExists'),
        { nzDuration: 6000 }
      );
    }
  }

  private async openInvoiceFile(item: any): Promise<void> {
    const fileUrl = item?.fileurl ?? item?.fileUrl ?? item?.url;
    if (!fileUrl || fileUrl.toString().length === 0) {
      this.message.warning(this.translate.instant('fileNotExists'), { nzDuration: 6000 });
      return;
    }

    const fileName = this.getInvoiceDownloadFileName(item);
    await this.commonSrv.openFileWithHeicDirectDownload(fileUrl, fileName);
  }

  private getInvoiceDownloadFileName(item: any): string {
    const rawName = item?.filename ?? item?.name ?? item?.invno ?? 'invoice-file';
    const fileName = rawName.toString().trim();
    return fileName || 'invoice-file';
  }

  /**
   * 點附件明細
   */
  checkAttachDetail(id: number): void {
    if (this.detailTableData.filter((o) => o.id == id).length > 0) {
      this.fileList = this.detailTableData.filter(
        (o) => o.id == id
      )[0].invoiceDetailList;
      this.attachList = this.detailTableData.filter(
        (o) => o.id == id
      )[0].attachList;
    }
  }
  /**
   * 驗證入帳31/39（扣除21）的金額和單據實際申請金額是否相同
   * @returns {boolean} 驗證通過返回 true，否則返回 false
   */
  private validateAmountIsCorrect(): boolean {

    // 如果沒有入帳明細，不需要驗證
    if (!this.carryDetailData || this.carryDetailData.length === 0) {
      return true;
    }

    // 驗證入賬明細
    const validation = this.cashCarryValidationResult;
    if (!validation || !validation.isValid) {
      this.message.error(validation?.errorMessage || this.translate.instant('amount-is-not-correct'));
      return false;
    }

    // 驗證入賬明細31/39分錄總和（扣除21）與實際報銷金額是否一致
    const carryDetail31Data = this.carryDetailData.filter(item => item.postkey === '31' || item.postkey === '39');
    if (carryDetail31Data.length === 0) {
      // 如果沒有31分錄，不需要驗證
      return true;
    }

    const carryDetail21Data = this.carryDetailData.filter(item => item.postkey === '21');

    const sumActAmt = (items: any[], field: 'actamt1' | 'actamt2') =>
      items.reduce((sum, item) => sum.plus(new Decimal(item[field] || 0)), new Decimal(0));

    // 外幣 - 31/39 合計減去 21 合計
    const total31Amount = sumActAmt(carryDetail31Data, 'actamt1').minus(sumActAmt(carryDetail21Data, 'actamt1'));

    // 本位幣 - 31/39 合計減去 21 合計
    const totalLocal31Amount = sumActAmt(carryDetail31Data, 'actamt2').minus(sumActAmt(carryDetail21Data, 'actamt2'));

    // 實際報銷總計金額 - 使用 Decimal.js 進行精確計算
    const actualAmount = new Decimal(this.infoForm.controls.actualReimbursementAmount.value || 0);

    // 比較金額外部或本位幣是否與報銷金額相等（比較到小數第二位）
    const isAmountMatch = total31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2)) ||
      totalLocal31Amount.toDecimalPlaces(2).equals(actualAmount.toDecimalPlaces(2));

    if (!isAmountMatch) {
      this.message.error(this.translate.instant('cash-carry-detail-31-amount-not-match'));
      return false;
    }

    return true;
  }
  /**
   * sign-off 傳來的「批准」事件
   */
  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    // Finance 1 步驟：一定要有入帳明細，不可為空
    if (this.isFinance1Pending && (!this.carryDetailData || this.carryDetailData.length === 0)) {
      this.message.error(this.translate.instant('missing-accounting-details'));
      this.isSpinning = false;
      return;
    }
    // 若有入帳明細需檢核金額，且實際報銷金額已修改未存檔，則不允許批准（避免檢核用表單值但 DB 仍為舊值）
    if (this.carryDetailData?.length > 0 && this.infoForm.controls.actualReimbursementAmount.dirty) {
      this.message.error(this.translate.instant('save-actual-amount-before-approve'));
      this.isSpinning = false;
      return;
    }
    // 判断finance1签核人时linetext长度
    const invalid = this.carryDetailData.some(item => item.linetext && item.linetext.length > 50);
    if (this.isFinUser && invalid) {
      this.message.error(this.translate.instant('linetext-length-limit'));
      this.isSpinning = false;
      return;
    }
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      this.isSpinning = false;
      return;
    }
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.accountingRemarks,
          taxexpense: o.taxexpense,
        };
      });
    }
    this.commonSrv.Approval(data, this.preUrl, null, () => {
      this.isSpinning = false;
    });
  }

  /**
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }

  /**
   * sign-off 傳來的「駁回」事件
   */
  reject(data: ApprovalParams): void {
    this.isSpinning = true;
    if (!this.isCanOperableType) {
      this.commonSrv.Reject(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    } else {
      this.commonSrv.OperableTypeReject(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    }
  }
  /**
   * sign-off 傳來的「返回」事件
   */
  return(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.accountingRemarks,
          taxexpense: o.taxexpense,
        };
      });
    }

    if (!this.isCanOperableType) {
      this.commonSrv.Return(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    } else {
      this.commonSrv.OperableTypeReturn(data, this.preUrl, () => {
        this.isSpinning = false;
      });
    }
  }

  /**
  * 重新簽核
  */
  review(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Review(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  /**
  * 是否為簽核成員
  */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
    this.AmountIsEdit();
  }
  /**
   * 是否顯示按鈕
   */
  handleShowResendButtonChange(showResend: boolean): void {
    this.showResendButton = showResend;
  }
  /**
   * 簽核流程
   */
  handleSignStepsChange(steps: any[]): void {
    this.signList = steps;
    // 確保陣列存在且有內容
    if (steps && steps.length > 0) {
      // 找 "Finance 1" 或 "Finance1 Confirm Reverse Resend" 步驟並狀態為待簽核
      const currentStep = steps.find(
        step => (step.step == ERSConstants.FlowStep.Finance1 &&
          step.status == ERSConstants.FormStatus.PendingApproval) ||
          (step.step == ERSConstants.FlowStep.Finance1ReverseResend &&
            step.status == ERSConstants.FormStatus.PendingApproval)
      );
      this.isFinance1Pending = !!currentStep;

      // 判断是否有 ReverseReturnApplicant 步骤
      if (Array.isArray(steps) && steps.some(item => item.step === ERSConstants.FlowStep.ReverseReturnApplicant && item.status === ERSConstants.FormStatus.PendingApproval)) {
        this.canUploadAttachment = true;
      } else {
        this.canUploadAttachment = false;
      }

      // 財務入帳後後返回需要可以修正附件功能
      if (Array.isArray(steps) && steps.some(item => item.step === ERSConstants.FlowStep.ApplicantSupplement && item.status === ERSConstants.FormStatus.PendingApproval)) {
        this.canUploadAttachment = true;
      } else {
        this.canUploadAttachment = false;
      }

    } else {
      this.isFinance1Pending = false;
      this.canUploadAttachment = false;
    }
    // 更新實際報銷金額欄位的啟用狀態
    this.AmountIsEdit();
  }
  /**
   * 檢查簽核流程中是否有 Finance 1 步驟且不是 future_approval 狀態
   * @returns {boolean} 如果有任何 Finance 1 步驟不是 future_approval，返回 true
   */
  showCarryDetail(): boolean {
    if (!this.company) return false;
    // 如果沒有 Finance 1 角色，則不顯示入帳明細
    if (!this.hasFinance1Role) {
      return false;
    }
    // 如果簽核流程為空，則不顯示入帳明細
    if (!this.signList || !Array.isArray(this.signList) || this.signList.length === 0) {
      return false;
    }
    // 查找所有 Finance 1 步驟
    const finance1Steps = this.signList.filter(
      step => step.step == ERSConstants.FlowStep.Finance1 || step.stepname == ERSConstants.FlowStep.Finance1
    );
    // 只要有一個不是 future_approval 就返回 true
    const isToFinance1 = finance1Steps.some(
      step => step.status !== ERSConstants.FormStatus.FutureApproval
    );
    // 有些step會用,區分多個signUser，需要拆分後比對
    // 以 , 或 ; 拆成單一簽核人（格式：userId/UserName）
    const signUserArray = this.signList
      .map(step => step.signUser.split(/[,;]/).map(s => s.trim()))
      .flat()
      .filter(s => s.length > 0);
    const signUserIdArray = signUserArray.map(signUser => signUser.split('/')[0].trim());
    const isRnoSignUser = signUserIdArray.some(signUserId => this.userInfo?.alluserid?.includes(signUserId));

    // 有簽到會計一 & 是該單據Signer且有會計角色，才顯示入帳明細
    return isToFinance1 && isRnoSignUser;
  }
  /**
   * 是當前簽核人且流程在 Finance 1 待簽核，實際報銷金額欄位可編輯
   */
  private AmountIsEdit(): void {
    if (this.isSignMember && this.isFinance1Pending && this.canEditAmountArea) {
      this.infoForm.controls.actualReimbursementAmount.enable();
    } else {
      this.infoForm.controls.actualReimbursementAmount.disable();
    }
  }
  /**
   * 保存實際報銷金額
   */
  saveCashAmount(): void {
    // 驗證入帳31的金額和單據實際申請金額是否相同
    if (!this.validateAmountIsCorrect()) {
      return;
    }

    this.isSpinning = true;
    // 組合要傳送的參數
    const cashAmountDto = {
      rno: this.infoForm.controls.rno.value,
      amount: this.formatService.roundMoneyByCurrency(Number(this.infoForm.controls.requestAmount.value), this.currency),
      actamt: this.formatService.roundMoneyByCurrency(Number(this.infoForm.controls.actualReimbursementAmount.value), this.currency),
      cuser: this.userInfo.emplid,
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl + URLConst.UpdateCashAmount,
      cashAmountDto
    ).subscribe({
      next: (res) => {
        if (res && res.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('save-successfully'));
          // 標記實際報銷金額已寫入 DB，避免 approve 時誤用未存檔的表單值檢核
          this.infoForm.controls.actualReimbursementAmount.markAsPristine();
          // 重新載入簽核流程以取得最新的流程和簽核意見
          if (this.signOffComponent) {
            this.signOffComponent.refreshSignLog();
          }
        } else {
          this.message.error(res.body?.message || this.translate.instant('save-failed'));
        }
        this.isSpinning = false;
      },
      error: (err) => {
        this.message.error(err.message || this.translate.instant('server-error'));
        this.isSpinning = false;
      }
    });
  }
  /**
   * sign-off 傳來的「轉單」事件
   */
  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    if (this.isFinUser) {
      data['detail'] = this.detailTableData.map((o) => {
        return {
          seq: o.id,
          assignment: o.accountingRemarks,
          taxexpense: o.taxexpense,
        };
      });
    }
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }
  /**
   * 根據ID獲取報銷情景
   */
  async getSenarioById(id: string): Promise<any> {
    return firstValueFrom(
      this.Service.doGet(
        this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetSenarioById + id,
        null
      )
    );
  }

  editRow(data: any): void {
    this.editForm = this.fb.group({
      scenarioTypeName: [data.scenarioTypeName],
      feeDate: [data.feeDate], // date-of-expense
      curr: [data.curr], // col.currency
      attribDept: [data.attribDept], // col.expense-attribution-department
      percent: [data.attribDeptList?.[0].percent], // percent
      expenseAmt: [0, [Validators.required]], // reimbursement-amount
      toLocalAmt: [data.toLocalAmt], // col.conversion-to-local-currency
      exchangeRate: [data.exchangeRate], // col.exchange-rate
      digest: [data.digest], // digest
      selfTaxAmt: [data.selfTaxAmt], // individual-responsibility-for-taxes
      actualAmt: [data.actualAmt], // actual-reimbursable-amount
      advanceRno: [data.advanceRno], // advance-fund-no
      invoiceNo: [data.invoiceDetailList.length === 1 ? (data.invoiceDetailList[0].invno || data.invoiceDetailList[0].invoiceNo) : '-'], // invoice-no
      amount: [data.invoiceDetailList.length === 1 ? (data.invoiceDetailList[0].amount || data.invoiceDetailList[0].oamount - data.invoiceDetailList[0].taxLoss) : '-'], // price-excluding-tax
      taxamount: [data.invoiceDetailList.length === 1 ? (data.invoiceDetailList[0].taxamount || data.invoiceDetailList[0].taxLoss) : '-'], // tax-amount
      oamount: [data.invoiceDetailList.length === 1 ? data.invoiceDetailList[0].oamount : '-'], // total-amount-including-tax
      paymentNo: [data.invoiceDetailList.length === 1 ? data.invoiceDetailList[0].paymentNo : '-'], // seller-tax-number
      taxexpense: [data.taxexpense], // col-tax-deductible
      accountingRemarks: [data.accountingRemarks, [Validators.required]], // accountingRemarks
      id: [data.cashDetailId], // id
    });
    this.editForm.controls.expenseAmt.setValue(data.expenseAmt);
    this.editForm.disable();
    this.editForm.controls.accountingRemarks.enable();
    this.editForm.controls.expenseAmt.enable();
    this.editloading = true;
  }
  /**
     * 處理編輯備註彈窗的「取消」事件
     */
  handleCancel() {
    this.showModal = false;
    this.editloading = false;
  }
  /**
     * 編輯備註彈窗的「確定」事件
     */
  handleOk() {
    if (this.editForm.controls.expenseAmt.value === null || !this.editForm.controls.accountingRemarks.value) {
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }
    let param = {
      id: this.editForm.controls.id.value,
      remarks: this.editForm.controls.accountingRemarks.value,
    };
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.UpdateCashDetailRemark,
      param
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          this.showModal = false;
          //更新成功后刷新资料

        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 入帳明細子表單
   */
  createChildForm(child?: any) {
    return this.fb.group({
      sequenceNo: [child?.sequenceNo || null],
      documentDate: [child?.documentDate || null],
      postingDate: [child?.postingDate || null],
      company: [child?.company || null],
      currency: [child?.currency || null],
      exchangeRate: [child?.exchangeRate || null],
      reference: [child?.reference || null],
      documentHeaderText: [child?.documentHeaderText || null],
      documentType: [child?.documentType || null],
      postingKey: [child?.postingKey || null],
      accountNumber: [child?.accountNumber || null],
      specialGLIndicator: [child?.specialGLIndicator || null],
      amountInDocumentCurrency: [child?.amountInDocumentCurrency || null],
      amountInLocalCurrency: [child?.amountInLocalCurrency || null],
      paymentTerm: [child?.paymentTerm || null],
      paymentMethod: [child?.paymentMethod || null],
      baseLineDate: [child?.baseLineDate || null],
      taxCode: [child?.taxCode || null],
      taxBaseAmount: [child?.taxBaseAmount || null],
      LCTaxBaseAmount: [child?.LCTaxBaseAmount || null],
      withholdingTaxType: [child?.withholdingTaxType || null],
      withholdingTaxCode: [child?.withholdingTaxCode || null],
      withholdingTaxBaseAmount: [child?.withholdingTaxBaseAmount || null],
      withholdingtaxamount: [child?.withholdingtaxamount || null],
      costCenter: [child?.costCenter || null],
      order: [child?.order || null],
      lineText: [child?.lineText || null], // Line Text
      assignmentNumber: [child?.assignmentNumber || null], // Assignment number
      profitCenter: [child?.profitCenter || null], // Profit Center
      partnerProfitCenter: [child?.partnerProfitCenter || null], // Partner Profit Center
      customerCode: [child?.customerCode || null], // Customer Code (ie. Bill-to Party)
      plant: [child?.plant || null], // Plant
      businessType: [child?.businessType || null], // Business Type
      endCustomer: [child?.endCustomer || null], // End customer
      materialDivision: [child?.materialDivision || null], // Material Division
      salesDivision: [child?.salesDivision || null], // Sales Division
      reference1: [child?.reference1 || null], // Reference 1
      reference2: [child?.reference2 || null], // Reference 2
      reference3: [child?.reference3 || null], // Reference 3
      unifyCode: [child?.unifyCode || null], // UNIFYCODE
      certificate: [child?.certificate || null], // CERTIFICATE
    })
  }
  /**
   * 報銷明細編輯彈窗"取消"
   */
  handleRDCancel() {
    this.showEditReimbursementDetail = false;
  }
  /**
   * 報銷明細編輯彈窗"確定"
   */
  handleRDOk() {
    let pass = true;
    this.detailTableData.forEach((item) => {
      if (item.expenseAmt === null || item.expenseAmt === undefined) {
        pass = false;
        return;
      }
    });
    if (!pass) {
      this.message.error(this.translate.instant('fill-in-form'));
      return;
    }

    let params: any[] = [];
    this.detailTableData.forEach((item) => {
      let param = {
        Id: item.cashDetailId,
        amount1: item.expenseAmt,
      };
      params.push(param);
    })
    const formData = new FormData();
    formData.append('data', JSON.stringify(params));
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.UpdateCashDetailData,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          //更新成功后刷新资料
          this.showEditReimbursementDetail = false;
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 編輯明細表格中的某一行
   */
  startEditRD(id: string): void {
    this.editRDId = id;
    if (this.modifiedReimbursementDetaliList.indexOf(id) === -1) {
      this.modifiedReimbursementDetaliList.push(id);
    }
  }
  /**
   * 停止編輯某一行
   */
  stopEditRD(): void {
    this.editRDId = null;
  }
  /**
   * 批量編輯彈窗
   */
  editReimbursementDetails() {
    this.showEditReimbursementDetail = true;
  }
  /**
   * 修改發票資料
   */
  modifiedInvList(value: any) {
    // 将每次更新的invoice内容更新回detailTableData里的invoiceDetailList
    this.fileList = value;
    //api 更新invoiceDetailList
    let params: any[] = [];
    this.fileList.forEach((item) => {
      let param = {
        id: item.id,
        amount: item.amount,
        oamount: item.oamount,
        sellerTaxId: item.paymentNo,
        taxamount: item.taxamount,
        invno: item.invno,
        invtype: item.invtype,
      };
      params.push(param);
    })
    const formData = new FormData();
    formData.append('data', JSON.stringify(params));
    this.Service.Post(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.UpdateInvoiceData,
      formData
    ).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          this.message.success(this.translate.instant('save-successfully'));
          //更新成功后刷新资料
        } else {
          this.message.error(res.body.message, { nzDuration: 6000 });
        }
      } else {
        this.message.error(
          res.message ?? this.translate.instant('server-error'),
          { nzDuration: 6000 }
        );
      }
    });
  }
  /**
   * 幣別
   */
  getCurrency() {
    this.Service.doGet(
      this.EnvironmentconfigService.authConfig.ersUrl +
      URLConst.GetCurrencyList,
      null
    ).subscribe((res) => {
      if (res && res.status === 200) {
        this.currList = res.body.map((item) => item.currency);
      } else {
        this.message.error(res.message, { nzDuration: 6000 });
      }
    });
  }
  /**
   * 檢查該明細是否有發票號碼
   */
  hasInvoiceNo(data: any): boolean {
    if (!data.invoiceDetailList || data.invoiceDetailList.length === 0) {
      return false;
    }
    return data.invoiceDetailList.some(invoice => {
      const invno = invoice.invno || invoice.invoiceNo || invoice.invoiceid || '';
      return invno && invno.trim() !== '';
    });
  }

  /**
   * 編輯發票資訊
   */
  editInvoice(data: any): void {
    // 設定當前編輯的列ID
    this.currentEditRowId = data.id;

    // 準備發票資料，將invoiceDetailList轉換為編輯元件需要的格式
    this.currentInvoiceList = data.invoiceDetailList.map(invoice => ({
      id: invoice.id,
      sellertaxid: invoice.sellerTaxId || '',
      invno: invoice.invno || '',
      invdate: invoice.invdate || '',
      // 保留原始資料的其他屬性
      ...invoice
    }));

    // 顯示編輯彈窗
    this.showInvoiceEditModal = true;
  }
  /**
   * 發票編輯彈窗顯示
   */
  handleInvoiceEditVisibleChange(visible: boolean): void {
    this.showInvoiceEditModal = visible;
    if (!visible) {
      this.currentInvoiceList = [];
      this.currentEditRowId = null;
    }
  }
  /**
   * 發票編輯儲存
   */
  handleInvoiceEditSaved(updatedInvoices: any[]): void {
    if (this.currentEditRowId !== null) {
      // 找對應資料列更新發票資訊
      const rowIndex = this.detailTableData.findIndex(item => item.id === this.currentEditRowId);
      if (rowIndex !== -1) {
        // 更新該列的invoiceDetailList
        this.detailTableData[rowIndex].invoiceDetailList = updatedInvoices.map(invoice => ({
          ...invoice,
          invoiceNo: invoice.invno,
          // 明細表「賣方稅號」為 collectionNo；
          collectionNo: invoice.collectionNo,
          paymentNo: invoice.paymentNo,
          sellerTaxId: invoice.sellerTaxId,
          sellertaxid: invoice.sellertaxid
        }));

        if (updatedInvoices.length > 0) {
          const firstInv = updatedInvoices[0];
          if (firstInv != null && firstInv.invdate != null) {
            this.detailTableData[rowIndex].feeDate = dateToString2(
              convertToAsiaTime(new Date(firstInv.invdate), false)
            );
          }
        }

        // 觸發變更檢測
        this.detailTableData = [...this.detailTableData];

        this.message.success(this.translate.instant('save-successfully'));

        // 重新載入簽核流程以取得最新的流程和簽核意見
        if (this.signOffComponent) {
          this.signOffComponent.refreshSignLog();
        }
      }
    }

    // 重置狀態
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }
  /**
   * 處理發票編輯取消
   */
  handleInvoiceEditCancel(): void {
    this.currentInvoiceList = [];
    this.currentEditRowId = null;
  }
  /**
   * 入賬明細資料
   */
  handleCashCarryDataChange(data: any[]): void {
    this.carryDetailData = data;
    const postedCarryItems = (data || [])
      .filter((r: any) => r.post_status === 'Posted')
      .map((r: any) => r.CarryItem)
      .filter((v: any) => Number.isFinite(v));
    this.postedCarryItemSeqSet = new Set<number>(postedCarryItems);
  }

  /** 若入賬明細存在 Posted 且 CarryItem 對應此 seq，則禁止編輯發票 */
  canEditInvoiceByCarryStatus(detailRow: any): boolean {
    const seq = Number(detailRow?.seq);
    return !Number.isFinite(seq) || !this.postedCarryItemSeqSet.has(seq);
  }
  /**
   * 入賬明細驗證
   */
  handleCashCarryValidation(validation: any): void {
    this.cashCarryValidationResult = validation;
  }

  getUberData(checkOneMonthAgo: boolean = true): void {
    const urlWithQuery = `${this.EnvironmentconfigService.authConfig.ersUrl}${URLConst.GetUberMonthAgo}?checkoneMonthAgo=${checkOneMonthAgo}`;
    // 避免初始化 uberQueryParam 時沒帶到 rno（或 rno 後續才生成）
    if (!this.uberQueryParam) this.uberQueryParam = { data: {} };
    if (!this.uberQueryParam.data) this.uberQueryParam.data = {};
    this.uberQueryParam.data.rno = this.infoForm?.controls?.rno?.value ?? this.uberQueryParam.data.rno;
    this.Service.Post(urlWithQuery, this.uberQueryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        const responsedata = res.body.data;
        if (responsedata && Array.isArray(responsedata)) {
          this.UberCashHead = responsedata.map(item => {
            const head = item.head as UberCashHeadDto;
            return {
              ...head,
              travelDate: item.detail && item.detail.length > 0
                ? formatDateTimeOnly(item.detail[0].rdate)
                : null,
              origin: item.detail && item.detail.length > 0
                ? item.detail[0].origin
                : null,
              destination: item.detail && item.detail.length > 0
                ? item.detail[0].destination
                : null
            };
          });
        }
      } else {
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error')),
          { nzDuration: 6000 }
        );
      }
    }, (error) => {
      console.error('HTTP Error:', error);
      if (error && error.status === 403) {
        this.message.error(this.translate.instant('system.permission-denied'), { nzDuration: 6000 });
      }
      else {
        this.message.error(this.translate.instant('server-error'), { nzDuration: 6000 });
      }
    });
  }

  /**
   * 通用数字格式化函数，根据场景决定是否显示货币代号
   */
  formatter = (value: number | null | undefined, noCurr: boolean = false): string => {
    if (value === undefined || value === null) {
      // 如果 value 为 null 或 undefined，根据 noCurr 返回适当的值
      return noCurr ? '' : `${this.currency}:`;
    }

    // 如果是 TW 地区
    if (this.area === ERSConstants.Area.TW) {
      const roundedValue = Math.round(value); // 四舍五入
      return noCurr ? roundedValue.toLocaleString() : `${this.currency}: ${roundedValue.toLocaleString()}`;
    }

    // 对其他地区执行格式化（保留小数）
    return noCurr ? value.toLocaleString() : `${this.currency}: ${value.toLocaleString()}`;
  };

  /**
   * 數字解析函數（使用格式化服務）
   */
  parser = this.formatService.formatNumberParser;

  DownloadInvs() {
    let totalDetailTableData = [];
    this.detailTableData.map((o) => {
      o.invoiceDetailList.map((i) => {
        i.scenarioTypeName = o.scenarioTypeName;
      });
      totalDetailTableData = totalDetailTableData.concat(o.invoiceDetailList);
    });
    this.commonSrv.DownloadInvs(totalDetailTableData);
  }



  // 上传前校验，直接对attachmentList和supplementAttachmentList操作
  beforeUpload = (file: NzUploadFile, _fileList: NzUploadFile[]) => {
    return new Observable((observer: Observer<boolean>) => {
      let uploadedFile = this.supplementAttachmentList.filter(
        (o) => o.originFileObj?.name == file.name
      );
      let upload = uploadedFile.length == 0;
      if (!upload) {
        this.message.error(
          this.commonSrv.FormatString(
            this.translate.instant('has-been-uploaded-that'),
            uploadedFile[0].originFileObj?.name,
            uploadedFile[0].name
          ),
          { nzDuration: 6000 }
        );
      }
      observer.next(upload);
      observer.complete();
    });
  };

  // 上传文件，只操作supplementAttachmentList
  handleChange(info: NzUploadChangeParam): void {
    let fileList = [...info.fileList];
    fileList = fileList.map((file) => {
      file.status = 'done';
      if (!file.url) file.url = '...';
      return file;
    });
    this.supplementAttachmentList = fileList;
  }


  /**
   * 檔案預覽（圖片或 PDF）
   */
  handlePreview = async (file: NzUploadFile): Promise<void> => {
    if (file.type.indexOf('image') !== -1) {
      if (!file.preview && file.url == '...') {
        file.preview = await this.commonSrv.getPicBase64(file.originFileObj!);
      }
      this.previewImage = file.url == '...' ? file.preview : file.url;
      this.previewVisible = true;
    } else if (file.type.indexOf('application/pdf') !== -1) {
      file.safeUrl = this.commonSrv.getFileUrl(file.originFileObj);
      this.frameSrc = file.safeUrl;
      this.drawerVisible = true;
    } else {
      const objectUrl = URL.createObjectURL(file.originFileObj);
      const a = document.createElement('a');
      document.body.appendChild(a);
      a.setAttribute('style', 'display:none');
      a.setAttribute('href', objectUrl);
      a.setAttribute('download', file.name);
      a.click();
      URL.revokeObjectURL(objectUrl);
    }
  };
  /**
   * 手动上传所有补资料附件（点击按钮时调用）
   */
  async uploadAllFiles() {
    if (!this.supplementAttachmentList || this.supplementAttachmentList.length === 0) {
      this.message.warning('请选择要上传的文件');
      return;
    }
    for (const file of this.supplementAttachmentList) {
      if (!file.originFileObj) continue;
      const formData = new FormData();
      formData.append('file', file.originFileObj);
      formData.append('rno', this.rno);
      try {
        await firstValueFrom(
          this.Service.Post(
            this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SupplementFile,
            formData
          )
        );
      } catch (err) {
        this.message.error('上传失败: ' + (file.name || ''));
      }
    }
    this.message.success('上传成功');
    this.reloadCashFile(this.rno);
    this.supplementAttachmentList = [];
    this.cdr.markForCheck();
  }

  /**
   * 重新抓取附件
   */
  reloadCashFile(rno: string): void {
    this.commonSrv.getCashFile(rno).subscribe((data: any[]) => {
      this.attachmentList = data;
      this.attachmentList.map(i => i.url = this.commonSrv.changeDomain(i.url));
      this.attachmentList = [...this.attachmentList];
    });
  }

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
    } else if (listName === 'attachList') {
      this.attachList = this.attachList.filter((item) => item.uid !== file.uid);
    }
  }

  /*
  ** 錯誤警示
  */
  errorMessage(error: string, dynamicParams: any[] = []): void {
    const formattedMessage = dynamicParams.length
      ? this.commonSrv.FormatString(this.translate.instant(error), ...dynamicParams)
      : this.translate.instant(error);

    this.message.error(formattedMessage, { nzDuration: 6000 });
    this.isSpinning = false
  }

  print() {
    this.commonSrv.print(new Set<string>([this.rno]))
  }

}
