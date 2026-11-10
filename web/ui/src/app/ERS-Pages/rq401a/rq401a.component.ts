import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators, } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { NzModalService } from 'ng-zorro-antd/modal';
import { URLConst } from 'src/app/shared/const/url.const';
import { WebApiService } from 'src/app/shared/service/webapi.service';
import { EnvironmentconfigService } from '../../shared/service/environmentconfig.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzShowUploadList, NzUploadChangeParam, NzUploadFile, UploadFilter, } from 'ng-zorro-antd/upload';
import { TableColumnModel } from 'src/app/shared/models';
import { AdvanceExpenseFields, DelayInfo, OverdueChargeAgainstDetail } from './classes/data-item';
import { format } from 'date-fns';
import { Observable, Observer } from 'rxjs';
import { CommonService } from 'src/app/shared/service/common.service';
import { FormatService } from 'src/app/shared/service/format.service';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ExpenseTableColumn, OvertimeMealExpenseTableColumn } from './classes/table-column';
import { BDcompanyCategory } from 'src/app/shared/classes/data-item'

@Component({
  standalone: false,
  selector: 'app-rq401a',
  templateUrl: './rq401a.component.html',
  styleUrls: ['./rq401a.component.scss'],
})
export class RQ401AComponent implements OnInit, OnDestroy {
  navigationSubscription;
  chargeAgainstTableColumn = ExpenseTableColumn;
  DelayInfoTableColumn = OvertimeMealExpenseTableColumn;


  //#region 参数
  nzFilterOption = () => true;
  screenWidth: any;
  headForm: UntypedFormGroup;
  listForm: UntypedFormGroup;
  companyList = [] as BDcompanyCategory[];
  curr: string;
  showDelayInfoModal: boolean = false;
  isSaveLoading: boolean = false;
  showChargeAgainst: boolean = false;
  overdueTableColumn = this.chargeAgainstTableColumn;
  listTableColumn = this.DelayInfoTableColumn;
  chargeAgainstTableData: OverdueChargeAgainstDetail[] = [];
  chargeAgainstShowTableData: OverdueChargeAgainstDetail[] = [];
  listTableData: DelayInfo[] = [];
  keyId: number = 0;
  isSpinning = false;
  fileList: NzUploadFile[] = [];
  attachmentList: NzUploadFile[] = [];
  previewVisible = false;
  uploadIcons: NzShowUploadList = {
    showPreviewIcon: true,
    showRemoveIcon: true,
    showDownloadIcon: false,
  };
  showPicList: boolean = false;
  isFirstLoading: boolean = true;
  frameSrc: SafeResourceUrl;

  selectedRno: string = null;
  applicantInfo: any;
  userInfo: any;
  userIdList: string[] = [];
  cuser: string;
  checked = false;
  addloading = false;
  editloading = false;
  deleteloading = false;
  indeterminate = false;
  listOfCurrentPageData: DelayInfo[] = [];
  setOfCheckedId = new Set<number>();
  canSave: boolean = true;
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };
  unCheckBankCompanyLs: string[] = [];
  isReturned: boolean = false;

  constructor(
    private fb: UntypedFormBuilder,
    private Service: WebApiService,
    private modal: NzModalService,
    public translate: TranslateService,
    private EnvironmentconfigService: EnvironmentconfigService,
    private message: NzMessageService,
    private commonSrv: CommonService,
    private formatService: FormatService,
    private router: Router,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public domSanitizer: DomSanitizer
  ) {
    this.navigationSubscription = this.router.events.subscribe((event: any) => {
      if (event instanceof NavigationEnd) {
      }
    });
  }

  async ngOnInit() {
    this.isSpinning = false;
    this.isFirstLoading = false;
    this.screenWidth = window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';

    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: true }],
      ext: [null],
      applicationReason: [null],
      companyCode: [null, [Validators.required]],
      totalCost: [null],
      status: [{ value: null, disabled: true }],
    });

    this.listForm = this.fb.group({
      id: [this.keyId],
      delayDays: [null, [Validators.required]],
      delayReason: [null, [Validators.required]],
    });

    // 使用者預設基本資料
    this.userInfo = this.commonSrv.getUserInfo;

    if (!this.userInfo) {
      this.message.error(
        'Can not get user information. Please refresh the page...',
        { nzDuration: 6000 }
      );
    }
    let unCheckBankCompany = await this.commonSrv.getNoNeedCheckBankCompany();
    this.unCheckBankCompanyLs = unCheckBankCompany?.body?.data?.split(',') || [];

    await this.getCompanyData();
    this.initApplicantData();
  }

  ngOnDestroy() {
    if (this.navigationSubscription) {
      this.navigationSubscription.unsubscribe();
    }
  }

  // 預設HeadForm資料
  setHeadForm(info: any): void {
    this.headForm.controls.emplid.setValue(info.emplid ?? info.cuser);
    this.headForm.controls.dept.setValue(info.deptid);
    this.headForm.controls.payee.setValue(info.cname);
    this.headForm.controls.ext.setValue(info.phone ?? info.ext);
    this.getChargeAgainstTableData();
  }

  // 舊代碼 待確認 userIdList 功能
  updateUserIdList(emplid: string): void {
    this.userIdList = this.commonSrv.getUserInfo?.proxylist ?? [];
    if (!this.userIdList.includes(emplid)) {
      this.userIdList.push(emplid);
    }
  }

  // 單據預設數據 (含編輯)
  initApplicantData(): void {
    this.isSpinning = true;
    this.actRoute.queryParams.subscribe((params) => {
      const data = params?.data ? JSON.parse(params.data) : null;
      const rno = data?.rno ? this.crypto.decrypt(data.rno) : null;

      if (rno) {
        this.commonSrv.getRnoInfo(rno).subscribe((res) => {
          if (res) {
            this.assembleFromData(res);
          }
        });
      } else {
        this.setHeadForm(this.userInfo);
        this.updateUserIdList(this.userInfo.emplid);
      }
    });

    this.isSpinning = false;
  }

  /** 從預支金 API 或已存明細解析費用四欄（沿用原 CASH_3 內容） */
  private resolveAdvanceExpenseFields(source: {
    expcode?: string;
    expname?: string;
    senarioname?: string;
    scenarioTypeName?: string;
    senarioid?: string;
  } | null | undefined): AdvanceExpenseFields {
    return {
      expcode: source?.expcode ?? '',
      expname: source?.expname ?? '',
      senarioname: source?.senarioname ?? source?.scenarioTypeName ?? '',
      senarioid: source?.senarioid ?? '',
    };
  }

  // 組裝數據到表單
  assembleFromData(value: any): void {
    const headData = value.head;
    const listData = value.detail;

    if (headData) {
      if (!['temporary', 'rejected', 'canceled'].includes(headData.status)) {
        this.canSave = false;
      }
      if (headData.status == 'returned') {
        this.isReturned = true;
        this.headForm.get('ext').disable();
        this.headForm.controls.status.setValue(headData.status);
      }
      this.setHeadForm(headData);
      this.headForm.controls.companyCode.setValue(headData.company);
      this.headForm.controls.applicationReason.setValue(headData?.applicationReason ?? '');

      this.curr = headData.currency;
      this.cuser = headData.cuser;
      this.headForm.controls.rno.setValue(headData.rno);
      this.updateUserIdList(headData.emplid ?? headData.cuser);
    }

    if (listData?.length) {
      this.listTableData = listData.map((o) => {
        const afterDate = new Date(o.revsdate);
        afterDate.setDate(afterDate.getDate() + o.delaydays);
        o.url = this.commonSrv.changeDomain(o.url);

        const expenseFields = this.resolveAdvanceExpenseFields(o);

        return {
          id: o.seq,
          rno: o.advancerno,
          digest: o.summary,
          appliedAmt: o.amount1,
          notChargeAgainstAmt: o.amount2,
          scheduledDebitDate: format(new Date(o.revsdate), 'yyyy/MM/dd'),
          openDays: Math.ceil((Date.now() - new Date(o.cdate).getTime()) / (1000 * 3600 * 24)),
          delayChargeAgainstDays: o.delaydays,
          afterDate: format(afterDate, 'yyyy/MM/dd'),
          delayReason: o.delayreason,
          disabled: false,
          cdate: o.cdate,
          ...expenseFields,
        };
      });

      this.keyId = Math.max(...this.listTableData.map((d) => d.id));
      this.listTableData.sort((a, b) => a.id - b.id);
      this.listTableData = [...this.listTableData];
    }
  }


  // 預支金明細(CASH_3)
  getChargeAgainstTableData() {
    console.log('get in=====')
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.GetDefferredData + `/${this.userInfo.emplid}` + `/${this.headForm.controls.companyCode.value}`, null
    ).subscribe((res) => {
      this.chargeAgainstTableData = [];
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          let rnoList = this.listTableData.map((o) => {
            return o.rno;
          });

          res.body.data?.map((o) => {
            const expenseFields = this.resolveAdvanceExpenseFields(o);
            this.chargeAgainstTableData.push({
              companyCode: o.company,
              advanceFundRno: o.rno,
              digest: o.remark,
              appliedAmt: o.amount,
              notChargeAgainstAmt: o.actamt,
              openDays: o.opendays,
              delayTimes: o.delay,
              advanceDate: o.revsdate != null ? new Date(o.revsdate) : null,
              disabled: rnoList.includes(o.rno),
              cdate: o.cdate,
              ...expenseFields,
            });
          });
          if (this.chargeAgainstTableData.length > 0) {
            this.chargeAgainstTableData = [...this.chargeAgainstTableData];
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

  // 公司別
  async getCompanyData() {
    await this.commonSrv.getCompanyList(this.userInfo.emplid).toPromise().then(
      (data) => {
        this.companyList = this.commonSrv.excludeWHKHFromFormCompanyList(data || []) as BDcompanyCategory[];
        if (this.companyList.length > 0) {
          this.companyList.sort((a, b) => {
            // 按 primary 排序，true 的排在前面
            if (a.primary !== b.primary) {
              return a.primary === true ? -1 : 1;
            }
            // 如果 primary 相同，则按 companyCategory 排序（假设是字符串）
            if (a.companyCategory < b.companyCategory) {
              return -1;
            } else if (a.companyCategory > b.companyCategory) {
              return 1;
            }
            // 如果 primary 和 companyCategory 都相同，保持原顺序
            return 0;
          });
          if (this.companyList[0].primary && !this.headForm.controls.rno.value) {
            this.headForm.controls.companyCode.setValue(this.companyList[0].companyCategory);
            this.curr = this.companyList[0].baseCurrency;
          }
        }
      });
  }


  // 預支金明細選取視窗顯示
  showChargeAgainstModal() {
    this.chargeAgainstShowTableData = JSON.parse(
      JSON.stringify(this.chargeAgainstTableData.filter((o) => !o.disabled))
    );
    this.chargeAgainstShowTableData
      .filter(
        (o) =>
          o.companyCode != this.headForm.controls.companyCode.value ||
          o.delayTimes > 0
      )
      .map((o) => (o.disabled = true));
    this.chargeAgainstShowTableData = [...this.chargeAgainstShowTableData];
    this.selectedRno = null;
    this.showChargeAgainst = true;
  }

  // 控制只能單選一個明細
  selectRnoOnChange(rno: string, value) {
    if (value) {
      if (rno != this.selectedRno) this.selectedRno = rno;
    } else {
      if (rno == this.selectedRno) this.selectedRno = null;
    }
  }

  // 確定 顯示填寫延遲原因是窗
  addItem(): void {
    this.addloading = true;
    if (this.selectedRno == null) {
      this.message.error(this.translate.instant('select-one-item'));
      this.addloading = false;
      return;
    }
    this.keyId++;
    this.listForm.reset({ id: this.keyId });
    this.showDelayInfoModal = true;
  }

  handleOk(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;
    if (!this.listForm.valid) {
      Object.values(this.listForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return;
    }

    let listFormData = this.listForm.getRawValue();
    let rowInfo = this.chargeAgainstTableData.filter(
      (o) => o.advanceFundRno == this.selectedRno
    )[0];
    rowInfo.disabled = true;
    this.listTableData = this.listTableData.filter(
      (o) => o.id != listFormData.id
    );
    if (rowInfo != null) {
      let afterDate = new Date(rowInfo.advanceDate);
      afterDate.setDate(rowInfo.advanceDate.getDate() + listFormData.delayDays);
      this.listTableData.push({
        id: listFormData.id,
        rno: rowInfo.advanceFundRno,
        digest: rowInfo.digest,
        appliedAmt: rowInfo.appliedAmt,
        notChargeAgainstAmt: rowInfo.notChargeAgainstAmt,
        scheduledDebitDate:
          rowInfo.advanceDate == null
            ? ''
            : format(rowInfo.advanceDate, 'yyyy/MM/dd'),
        openDays: rowInfo.openDays,
        delayChargeAgainstDays: listFormData.delayDays,
        afterDate: format(afterDate, 'yyyy/MM/dd'),
        delayReason: listFormData.delayReason,
        disabled: false,
        cdate: rowInfo.cdate,
        expcode: rowInfo.expcode,
        expname: rowInfo.expname,
        senarioname: rowInfo.senarioname,
        senarioid: rowInfo.senarioid,
      });
    }

    this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
    this.listTableData = [...this.listTableData]; // 刷新表格

    this.showDelayInfoModal = false;
    this.showChargeAgainst = false;
    this.isSaveLoading = false;
    this.addloading = false;
    this.editloading = false;
    this.isSpinning = false;
  }

  handleCancel(): void {
    this.showDelayInfoModal = false;
    this.addloading = false;
    this.editloading = false;
  }

  deleteRow(id: number = -1): void {
    this.deleteloading = true;
    if (id == -1) {
      //多选操作
      let rnoList = this.listTableData
        .filter((d) => this.setOfCheckedId.has(d.id))
        .map((o) => o.rno);
      this.chargeAgainstTableData
        .filter((o) => rnoList.indexOf(o.advanceFundRno) !== -1)
        .map((o) => (o.disabled = false));
      this.listTableData = this.listTableData.filter(
        (d) => !this.setOfCheckedId.has(d.id)
      );
      this.setOfCheckedId.clear();
    } else {
      let rno = this.listTableData.filter((d) => d.id == id)[0].rno;
      this.chargeAgainstTableData.filter(
        (o) => o.advanceFundRno == rno
      )[0].disabled = false;
      this.listTableData = this.listTableData.filter((d) => d.id != id);
      this.setOfCheckedId.delete(id);
    }
    if (this.listTableData.length == 0) {
      this.headForm.controls.emplid.enable({ emitEvent: false });
    }
    this.deleteloading = false;
  }

  updateCheckedSet(id: number, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(id);
    } else {
      this.setOfCheckedId.delete(id);
    }
  }

  onCurrentPageDataChange(listOfCurrentPageData: DelayInfo[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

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

  onItemChecked(id: number, checked: boolean): void {
    this.updateCheckedSet(id, checked);
    this.refreshCheckedStatus();
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled }) => !disabled)
      .forEach(({ id }) => this.updateCheckedSet(id, checked));
    this.refreshCheckedStatus();
  }


  // 檢查是否可以提交
  checkParam(): boolean {
    // 舊代碼 需確認 isaccount 是否還有需要判斷
    if (!this.userInfo?.isaccount && this.unCheckBankCompanyLs.indexOf(this.headForm.controls.companyCode.value) === -1 && this.headForm.controls.companyCode.value) {
      this.message.error(this.translate.instant('have-not-bank-card'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 檢查 HeadForm 是否有效
    if (!this.headForm.valid) {
      Object.values(this.headForm.controls).forEach((control) => {
        if (control.invalid) {
          control.markAsDirty();
          control.updateValueAndValidity({ onlySelf: true });
        }
      });
      this.message.error(this.translate.instant('fill-in-form'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }

    // 檢查 TableData 是否有效
    if (this.listTableData.length == 0) {
      this.message.error(this.translate.instant('fill-in-detail'));
      this.isSpinning = false;
      this.isSaveLoading = false;
      return false;
    }
    return true;
  }

  // 儲存提交
  submit(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;

    if (!this.checkParam()) return;

    let formData = this.SetParam();
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SubmitRq401a, formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        let tips = res.body.message;
        this.modal.success({
          nzTitle: this.translate.instant('submit-successfully'),
          nzContent: `<p>Request NO: ${res.body.data.rno}</p>`,
          nzOkText: this.translate.instant('createNew'),
          nzClosable: false,
          nzOnOk: () => this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
            this.router.navigate(['/ers/rq401a']);
          })   // reset form data
        });
      } else
        this.message.error(
          this.translate.instant('submit-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }

  // 暫存
  save(): void {
    this.isSpinning = true;
    this.isSaveLoading = true;

    if (!this.checkParam()) return;

    let formData = this.SetParam();
    this.Service.Post(this.EnvironmentconfigService.authConfig.ersUrl + URLConst.SaveRq401a, formData
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body.status === 1) {
        this.message.success(
          this.translate.instant('save-successfully') + `Request NO: ${res.body.data.rno}`
        );
        this.headForm.controls.rno.setValue(res.body.data.rno);
      } else {
        this.message.error(
          this.translate.instant('save-failed') +
          (res.status === 200
            ? res.body.message
            : this.translate.instant('server-error'))
        );
      }
      this.isSpinning = false;
      this.isSaveLoading = false;
    });
  }

  // 數據組裝
  SetParam(): FormData {
    const formData = new FormData();
    let rno = this.headForm.controls.rno.value;
    let selectedCompanySap = this.companyList.find((o) => o.companyCategory == this.headForm.controls.companyCode.value)?.companySap;

    // 組裝 HeadForm 數據
    let headData = {
      rno: rno,
      cname: this.headForm.controls.payee.value,
      deptid: this.headForm.controls.dept.value,
      ext: this.headForm.controls.ext.value,
      company: this.headForm.controls.companyCode.value,
      payeeId: this.headForm.controls.emplid.value,
      payeename: this.headForm.controls.payee.value,
      applicationReason: this.headForm.controls.applicationReason.value,
      currency: this.curr,
      companySap: selectedCompanySap,
      companycode: this.headForm.controls.companyCode.value,
      status: this.headForm.controls.status.value,
    };
    formData.append('head', JSON.stringify(headData));

    // 組裝 TableData 數據
    let listData = this.listTableData.map((o) => {
      return {
        rno: rno,
        seq: o.id,
        advancerno: o.rno,
        summary: o.digest,
        amount1: o.appliedAmt,
        amount2: o.notChargeAgainstAmt,
        rdate: o.cdate ? new Date(o.cdate) : new Date(),
        revsdate: o.scheduledDebitDate,
        cdate: new Date(o.cdate),
        delaydays: o.delayChargeAgainstDays,
        delayreason: o.delayReason,
        basecurr: this.curr,
        deptid: this.headForm.controls.dept.value,
        companycode: this.headForm.controls.companyCode.value,
        expcode: o.expcode,
        expname: o.expname,
        senarioname: o.senarioname,
        senarioid: o.senarioid,
      };
    });
    formData.append('detail', JSON.stringify(listData));

    let total = 0;   // 计算费用总计
    let actamt = 0
    this.listTableData.map(item => total += Number(item.appliedAmt));
    this.listTableData.map(item => actamt += Number(item.notChargeAgainstAmt));
    this.headForm.controls.totalCost.setValue(total);

    let amountData = {
      rno: rno,
      currency: this.curr,
      amount: this.formatService.roundMoneyByCurrency(Number(total), this.curr),
      actamt: this.formatService.roundMoneyByCurrency(Number(actamt), this.curr),
    }
    formData.append('amount', JSON.stringify(amountData));

    return formData;
  }

  print() {
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }
}
