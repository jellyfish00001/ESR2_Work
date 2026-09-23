import { Component, OnInit, Injector, ChangeDetectorRef } from '@angular/core';
import { ERSConstants } from 'src/app/common/constant';
import { URLConst } from 'src/app/shared/const/url.const';
import { NzModalService } from 'ng-zorro-antd/modal';
import { formatDateOnly, formatDateTimeOnly } from 'src/app/shared/service/date';
import { debounceTime, Subject, Observable, of, map, catchError } from 'rxjs';
import { tap, finalize } from 'rxjs/operators'; // tap 用於執行副作用，finalize 確保 Observable 完成後執行
import { CommonService } from 'src/app/shared/service/common.service';
import { ApprovalParams } from 'src/app/ERS-Pages/rq204/classes/data-item';
import { CashUberDetail,sharddept } from './classes/data-item';
import { DetailTableColumn,sharedeptTable } from './classes/table-column';
import { BaseComponent } from '../base.component';
import { FormatService } from '../../shared/service/format.service'
import { TableColumnModel } from 'src/app/shared/models';
import { Validators } from '@angular/forms';

@Component({
  standalone: false,
  selector: 'app-sign-uber-fare',
  templateUrl: './sign-uber-fare.component.html',
  styleUrls: ['./sign-uber-fare.component.scss'],
})
export class SignUberFareComponent extends BaseComponent implements OnInit  {
  nzFilterOption = () => true;
  ERSConstants = ERSConstants;

  isSpinning: boolean;
  isFirstLoading: boolean;
  isSignMember: boolean;
  showResendButton: boolean = false;
  isSaveLoading: boolean;
  CompanyIsWIH: boolean = false;
  DepthModal: boolean = false;
  emplidClock: string ='';
  startDate: string = '';

  // 是否使用者與申請人相同
  isCuser: boolean = false;
  // 是否可編輯
  isEdite: boolean = false;
  // 使用者編輯
  isUserEdite : boolean = false;
  // 單據是否被返回、取消、駁回
  isReturned: boolean = false;
  // 使用者補件
  isApplicantSupplement: boolean = false;
  checkprojectCodeWarning: string = '';

  projectCodeList: any[] = [];
  getPJCodeTerms = new Subject<string>();
  buslineList: any[] = [];

  displayedFields: string[] = [];
  fieldMapping: { [key: string]: string } = {
    applicationReason: 'creatReason',
    buslineid: 'busLine',
    passengers: 'uberPassengers',
    projectCode: 'project-code',
    businessTripNo: 'business-trip-number',
    remarks: 'remarks'
  };
  requiredFields: { [key: string]: boolean } = {};
  reasonList: any[] = [];
  applicationReasonAsInput: boolean = false;
  isHoliday: boolean = false;
  holidaydescr: string = '';
  // 明細金額加總為負數提醒
  isNegativeTotalAmount: boolean = false;
  // 後端查詢到的對應異常明細（TripId、單據號、金額）
  negativeAmountDetailMessage: string = '';

  // Cash_detail
  detailListTableColumn = DetailTableColumn;
  detailTableData: CashUberDetail[] = [];
  sharedeptData: sharddept[] = [];
  sharedeptTableColumn = sharedeptTable;
  deptList: any[] = [];
  totalAmount: number = 0;

  // sign
  isFinUser: boolean = false;
  showTransformButton: boolean = false;
  preUrl: string;

  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    },
  };

  private hasFormData = false;
  private hasSignLog = false;

  constructor(
    protected injector: Injector,
    private cdr: ChangeDetectorRef,
    public formatService: FormatService,
    private modal: NzModalService,) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = true;
    this.isFirstLoading = false;

    this.getEmployeeInfo();
    this.infoForm = this.fb.group({
      companyCode: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      applicantEmplid: [{ value: null, disabled: true }],
      applicantName: [{ value: null, disabled: true }],
      totalAmt: [{ value: 0, disabled: true }],
      actualAmt: [{ value: 0, disabled: true }],
      program: [{ value: null, disabled: true }],
      applicationReason: [null],  // 申請原因
      buslineid: [null], // 交通車路線
      passengers: [{ value: 1,}], // 搭乘人數
      remarks: [null], // 備註
      businessTripNo: [null], // 出差單號
      projectCode: [null],
    });

    this.getRnoInfo().subscribe((res) => {
      if (res) {
        this.assembleFromData(res);
        this.hasFormData = true;
        this.tryUpdateFieldStatus();
      }
    });

    this.getPJCodeTerms.pipe(debounceTime(1000)).subscribe((term) => {
      this.getProjectCode(term);
    });
  }

  getProjectCode(value) {
    if (!this.infoForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value.length > 0) {
      const params = {
        code: value,
        company: this.infoForm.controls.companyCode.value,
      };
      this.service.doGet(
        this.environmentConfig.authConfig.ersUrl + URLConst.GetProjectCode, params
      ).subscribe((res) => {
        if (res && res.status === 200) {
          this.projectCodeList = res.body.map(
            (item) => `${item.code}-${item.description}`
          );
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      });
    } else this.projectCodeList = [];
  }

  inputProjectCode(value) {
    this.getPJCodeTerms.next(value);
  }

  dataInitial(): void {
    if (!this.isFirstLoading) {
      this.ngOnInit();
    }
  }

  assembleFromData(value): void {
    let headData = value.head;
    let listData = value.detail;
    let amount = value.amount;

    if (headData != null) {
      this.infoForm.controls.applicantEmplid.setValue(headData.cuser); // 申請人工號
      this.infoForm.controls.applicantName.setValue(headData.cname); // 申請人姓名
      this.infoForm.controls.rno.setValue(headData.rno); // 申請單號
      this.infoForm.controls.program.setValue(headData.program); // 方案
      this.infoForm.controls.companyCode.setValue(headData.company); // 公司別
      this.infoForm.controls.businessTripNo.setValue(headData.businessTripNo); // 出差單號
      this.infoForm.controls.projectCode.setValue(headData.projectcode); // Project Code
      this.infoForm.controls.passengers.setValue(headData.passengers); // 搭乘人數
      this.infoForm.controls.businessTripNo.setValue(headData.businessTripNo); // 出差單號

      // 確認乘車日期是否為假日
      this.CheckTravelDay(headData.rno);

      // 交通車路線
      if (headData.program == ERSConstants.UberProgramType.FULL_SHUTTLE) {
        this.commonSrv.getBDBusLineList().subscribe(res => {
          if (res) {
            this.buslineList = res
          }
        });
        this.infoForm.controls.buslineid.setValue(headData.buslineid);
      }
      else if (headData.program == ERSConstants.UberProgramType.GENERAL_BUSINESS) {
        this.reasonList = ERSConstants.UberProgramType.reasonList.GENERAL_BUSINESS;
      }
      else if (headData.program == ERSConstants.UberProgramType.FULL_SHUTTLE) {
        this.infoForm.controls.applicationReason.setValue(headData.applicationReason);
      }
      this.infoForm.controls.applicationReason.setValue(headData.applicationReason); // 申請原因

      if (headData.projectcode != null) {
        this.projectCodeList.push(headData.projectcode);
        this.infoForm.controls.projectCode.setValue(headData.projectcode);
      };

      // 申請人 & 使用者
      if (this.userInfo?.alluserid?.includes(headData.cuser)) {
        this.isCuser = true;
      }

      // 單據狀態是否被 返回 取消 駁回
      if ([ERSConstants.FormStatus.Returned, ERSConstants.FormStatus.Canceled, ERSConstants.FormStatus.Temporary].includes(headData.status)) {
        this.isReturned = true;
      }

      if (headData.company == ERSConstants.CompanyList.WIH) {
        this.CompanyIsWIH = true;
      }

      if (headData?.projectcode?.trim()) {
        this.showProjectCodeWarning(headData.projectcode).subscribe(res => {
          if(res)
          {
            this.checkprojectCodeWarning = 'true';
          }
          else
          {
            this.checkprojectCodeWarning = 'false';
          }
        });
      }

      // 根據 program 更新動態欄位
      this.updateDynamicFields(headData.program, this.CompanyIsWIH);
    }

    if (listData != null) {
      // 備註記錄在  Detail 中
      const lastRecord = listData[listData.length - 1];
      this.infoForm.controls.remarks.setValue(lastRecord.remarks ?? '');
      this.detailTableData = [];
      listData.map((o) => {
        this.startDate = formatDateOnly(o.rdate);
        this.detailTableData.push({
          id: o.id,
          formCode: o.formCode,
          rno: o.rno,
          item: o.item,
          startDate: formatDateTimeOnly(o.rdate),
          destination: o.destination,
          origin: o.origin,
          status: o.status,
          amount: o.amount ?? null,
          reason: o.billNoAndSummary,
          expCode: o.expCode,
          emplid: o.cuser,
          name: o.passenger,
          deptid: o.deptid,
        });
      });

      const firstRow = this.detailTableData[0];
      if (firstRow) {
        let deptArray: any[] = [];

        if (typeof firstRow.deptid === 'string') {
          try {
            const parsed = JSON.parse(firstRow.deptid);

            if (Array.isArray(parsed)) {
              deptArray = parsed;
            } else if (parsed) {
              deptArray = [parsed];
            }
          } catch {
            deptArray = [{ deptid: firstRow.deptid }];
          }
        } else if (Array.isArray(firstRow.deptid)) {
          deptArray = firstRow.deptid;
        } else if (firstRow.deptid) {
          deptArray = [firstRow.deptid];
        }

        this.sharedeptData = deptArray.map(d => ({
          deptId: d.deptId ?? d.deptid ?? '',
          percent: d.percent ?? 100,
          amount: d.amount ?? (firstRow.amount ?? 0),
          baseamount: d.baseamount ?? (firstRow.amount ?? 0),
          DeductableTaxAmount: d.DeductableTaxAmount ?? 0,
          BasedeductableTaxAmount: d.BasedeductableTaxAmount ?? 0,
          TaxLoss: d.TaxLoss ?? 0,
          BaseTaxLoss: d.BaseTaxLoss ?? 0
        } as sharddept));
      }
      else {
        this.sharedeptData = [];
      }

      this.detailTableData = [...this.detailTableData];
      // 確認員工打卡時間
      this.GetEmplidClock(headData.cuser);

      // 明細金額加總為負數才需要向後端確認對應異常明細
      const isTotalNegative = listData.reduce((sum, o) => sum + (o.amount ?? 0), 0) < 0;
      if (isTotalNegative && headData?.rno) {
        this.checkNegativeAmountDetail(headData.rno);
      } else {
        this.isNegativeTotalAmount = false;
      }
    }

    if (amount != null)
    {
      this.totalAmount = amount.amount;
    }

    this.isSpinning = false;
  }

  /**
  * 送單
  */
  submit(): Observable<any> {
    this.isSpinning = true;
    console.log(this.infoForm.controls.remarks.value);
    const deptData = this.detailTableData.map(x => ({
      id: x.id,
      deptId: x.deptid,
      percent: 100,
      amount: x.amount ?? 0,
      baseamount: x.amount ?? 0,
      DeductableTaxAmount: 0,
      BasedeductableTaxAmount: 0,
      TaxLoss: 0,
      BaseTaxLoss: 0
    }));

    const formData = {
      Emplid: this.userInfo.emplid,
      program: this.infoForm.controls.program.value,
      applicationReason: this.infoForm.controls.applicationReason.value,
      buslineid: this.infoForm.controls.buslineid.value,
      businessTripNo: this.infoForm.controls.businessTripNo.value,
      projectCode: this.infoForm.controls.projectCode.value,
      rno: this.infoForm.controls.rno.value,
      passengers: this.infoForm.controls.passengers.value,
      remarks: this.infoForm.controls.remarks.value,
      company: this.infoForm.controls.companyCode.value,
      deptid: this.CompanyIsWIH ? JSON.stringify(this.sharedeptData) : JSON.stringify(deptData),
    };

    if (!this.validateForm()) {
      this.isSpinning = false;
      return of(null);
    }

    return this.service.Post(
      this.environmentConfig.authConfig.ersUrl + URLConst.UberSubmit,
      formData
    ).pipe(
      tap((res) => {
        // 處理提交成功情況
        if (res?.status === 200 && res.body?.status === 1) {
          this.message.success(this.translate.instant('submit-successfully'));
        }
      }),
      finalize(() => {
      })
    );
  }

  /**
   * 簽核
   */
  approve(data: ApprovalParams): void {
    if (this.isEditable) {
      // 先檢查百分比與金額
      if (!this.validateAndAdjustAmounts()) {
        return; // 檢查失敗就直接 return，不送出
      }
      // 再送單
      this.submit().subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
          if (res.body.status == 1) {
            this.isSpinning = true;
            this.commonSrv.Approval(data, this.preUrl, null, () => {
              this.isSpinning = false;
            });
          } else {
            this.isSpinning = false;
            this.message.error(res.body.message, { nzDuration: 6000 });
          }
        }
      });
    } else if (this.isCuser && this.isEdite) {
      this.submit().subscribe((res) => {
        if (res && res.status === 200 && !!res.body) {
            if (res.body.status == 1) {
              this.isSpinning = true;
              this.commonSrv.Approval(data, this.preUrl, null, () => {
                this.isSpinning = false;
              });
            } else {
              this.isSpinning = false;
              this.message.error(res.body.message, { nzDuration: 6000 });
            }
          }
        });
    } else {
      this.isSpinning = true;
      this.commonSrv.Approval(data, this.preUrl, null, () => {
        this.isSpinning = false;
      });
    }
  }

  /**
  * 駁回
  */
  reject(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Reject(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  /**
  * sign-off 傳來的「返回」事件
  */
  return(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.UberReturn(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  /**
   * 判斷當前簽核人與使用者
   */
  isSignMemberChange(state: boolean): void {
    this.isSignMember = state;
  }

  /**
   * 是否顯示按鈕
   */
  handleShowResendButtonChange(showResend: boolean): void {
    this.showResendButton = showResend;
  }

  /**
   * 判斷簽核人是否有簽核紀錄
   */
  signLogChange(logdata: any[]): void {
    if (logdata && logdata.length > 0) {
      const matchingItem = logdata.find(
        item => item.status === ERSConstants.FormStatus.PendingApproval
      );

      const isUberApplyer =
        matchingItem?.step === ERSConstants.FlowStep.UberApplyer;

      const isApplicantSupplement =
        matchingItem?.step === ERSConstants.FlowStep.ApplicantSupplement;

      // 使用者可編輯 (含補件)
      this.isEdite = isUberApplyer || isApplicantSupplement;

      // 使用者可編輯 (不含補件)
      this.isUserEdite = isUberApplyer;

      // 使用者補件
      this.isApplicantSupplement = isApplicantSupplement;

      this.hasSignLog = true;
      this.tryUpdateFieldStatus();
    }
  }


  private tryUpdateFieldStatus(): void {
    if (this.hasFormData && this.hasSignLog) {
        this.informEnableChange();
      }
    }

  private informEnableChange(): void {
    const fields = [
      'passengers',
      'applicationReason',
      'buslineid',
      'businessTripNo',
      'projectCode',
      'remarks'
    ];
    console.log(this.isCuser);
    console.log(this.isEdite);
    fields.forEach(field => {
      const control = this.infoForm.get(field);
      if (!control) return;
      if (this.isCuser && this.isEdite) {
        // passengers 額外條件
        if (field === 'passengers' && this.isApplicantSupplement && this.CompanyIsWIH) {
          control.disable({ emitEvent: false });
        }
        else {
          control.enable({ emitEvent: false });
        }
      } else {
        control.disable({ emitEvent: false });
      }
    });
  }

  get isEditable(): boolean {
    return this.isCuser && this.isEdite && this.CompanyIsWIH;
  }

  get isEditableWHQ(): boolean {
    return this.isCuser && this.isApplicantSupplement && !this.CompanyIsWIH;
  }

  /**
   * 取得員工打卡資訊
   */
  GetEmplidClock(userid: string): void {
    this.service.doGet(`${this.environmentConfig.authConfig.ersUrl + URLConst.GetEmplidClockList}` + `?emplid=${userid}&baselineDate=${this.startDate}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
          const data = res?.body?.data;

          if (data && data.length > 0) {
            this.emplidClock = data
              .map(item => {
                const start = `${item.f_punch_date ?? ''} ${item.f_punch_time ?? ''}`;
                const end = `${item.l_punch_date ?? ''} ${item.l_punch_time ?? ''}`;

                return `${start.trim() || this.translate.instant('no-clock-in')} ~ ${
                  end.trim() || this.translate.instant('no-clock-out')
                }`;
              })
              .join('\n');

          } else {

            this.emplidClock = this.translate.instant('emplid-Clock-null');

          }
        } else {
          this.emplidClock= `${this.translate.instant('no-clock-in')} \~ ${this.translate.instant('no-clock-out')}`;
        }
      } else {
        this.errorMessage(res.message ?? this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 確認搭乘日期是否為假日
   */
  CheckTravelDay(rno: string): void {
    this.service.doGet(`${this.environmentConfig.authConfig.ersUrl + URLConst.CheckTravelDay}` + `?rno=${rno}`, null).subscribe((res) => {
      if (res && res.status === 200 && !!res.body) {
        if (res.body.status == 1) {
            if (res?.body?.data) {
              this.isHoliday = true;
              this.holidaydescr = res.body.data;
            } else {
              this.isHoliday = false;
            }
        } else {
          this.errorMessage(res.body.message);
        }
      } else {
        this.errorMessage(res.message ?? this.translate.instant('server-error'));
      }
    });
  }

  /**
   * 驗證表單的通用方法
   */
  private validateForm(): boolean {
    const invalidFieldNames: string[] = [];

    Object.entries(this.infoForm.controls).forEach(([key, control]) => {
      const isRequired = this.requiredFields[key]; // 检查 requiredFields 是否标记为必填字段

      // 触发验证状态更新
      if (control && isRequired) {
        // 手动标记为编辑并更新验证状态
        control.markAsDirty();
        control.updateValueAndValidity({ onlySelf: true });
      }

      // 拿到无效字段的名称
      if (control.invalid) {
        invalidFieldNames.push(key); // 收集无效的字段
      }

      // 调试输出字段状态
      console.log(`Field: ${key}, Value: ${control.value}, Valid: ${control.valid}, Invalid: ${control.invalid}, Errors: `, control.errors);
    });

    // 输出验证结果与无效字段
    if (invalidFieldNames.length > 0) {
      console.error('Invalid Fields:', invalidFieldNames);

      // 提示错误信息
      const invalidFieldsText = invalidFieldNames.join(', ');
      this.errorMessage(this.translate.instant('fill-in-form'));
      return false;
    }

    return true;
  }


  /**
   * 根據 programType 更新動態欄位（顯示及驗證規則）
   */
  private updateDynamicFields(programType: string, isCompanyWIH: boolean): void {
    // 清空動態欄位規則
    this.clearDynamicValidation();

    // WIH　公司不論方案皆顯示相同欄位及驗證規則
    if (isCompanyWIH)
    {
      this.displayedFields = ['projectCode','applicationReason','passengers','remarks'];
      this.setFieldRequired('applicationReason');
      this.setFieldRequired('passengers');
      this.setFieldRequired('remarks');
      switch (programType) {
        case ERSConstants.UberProgramType.FULL_SHUTTLE:
          this.reasonList = [
            'DormitoryShuttleBusUnavailable',
            'OuterStationShuttleBusUnavailable',
            'Other'
          ];
          break;
        case ERSConstants.UberProgramType.GENERAL_BUSINESS:
          this.reasonList = [
            'BusinessTrip',
            'Other'
          ];
          break;
        default:
          this.reasonList = ERSConstants.UberProgramType.reasonList.WIH;
          break;
      }
    } else {
      // 根據 programType 更新顯示及驗證
      switch (programType) {
        case ERSConstants.UberProgramType.FULL_SHUTTLE:
          this.reasonList = ERSConstants.UberProgramType.reasonList.FULL_SHUTTLE;
          this.displayedFields = ['applicationReason', 'buslineid', 'passengers'];
          this.setFieldRequired('applicationReason');
          this.setFieldRequired('buslineid');
          break;
        case ERSConstants.UberProgramType.DOMESTIC_TRIP:
          this.applicationReasonAsInput = true // 將申請原因改為輸入框
          this.displayedFields = ['projectCode','applicationReason','businessTripNo'];
          this.setFieldRequired('businessTripNo');
          break;
        case ERSConstants.UberProgramType.GENERAL_BUSINESS:
          this.reasonList = ERSConstants.UberProgramType.reasonList.GENERAL_BUSINESS;
          this.displayedFields = ['projectCode','applicationReason','remarks'];
          this.setFieldRequired('applicationReason');
          this.setFieldRequired('remarks');
          break;
        default:
          this.displayedFields = ['projectCode'];
          break;
      }
    }
  }

  /**
   * 清除動態欄位的驗證規則
   */
  private clearDynamicValidation(): void {
    ['applicationReason', 'buslineid', 'passengers', 'businessTripNo', 'projectCode','remarks'].forEach(field => {
      this.infoForm.get(field)?.clearValidators();
      this.infoForm.get(field)?.updateValueAndValidity();
    });
    this.requiredFields = {}; // 清空所有欄位的必填規則
    this.applicationReasonAsInput = false;
  }

  /**
   * 設定某欄位為必填
   */
  private setFieldRequired(fieldName: string): void {
    this.infoForm.get(fieldName)?.setValidators(Validators.required);
    this.infoForm.get(fieldName)?.updateValueAndValidity();
    this.requiredFields[fieldName] = true;
  }


  /**
   * 依據 program
   */
  get checkProgram(): boolean {
    // 深夜加班 & 一般車資
    if(this.infoForm.controls.program.value === ERSConstants.UberProgramType.LATE_NIGHT_OVERTIME ||
      this.infoForm.controls.program.value === ERSConstants.UberProgramType.GENERAL_BUSINESS)
    {
      return true;
    }
    else
    {
      return false;
    }
  }

  /**
   * 取得部門清單
   */
  async getDeptList(value) {
    if (!this.infoForm.controls.companyCode.value) {
      this.message.error('Please choose company first!', { nzDuration: 6000 });
      return;
    }
    if (value) {
      const params = {
        deptid: value,
        company: this.infoForm.controls.companyCode.value,
      };
      this.service.doGet(
        this.environmentConfig.authConfig.ersUrl + URLConst.GetDeptList,
        params
      ).toPromise().then(((res) => {
        if (res && res.status === 200) {
          this.deptList = res.body.map(
            (item) => `${item.deptid} : ${item.descr}`
          );
        } else {
          this.message.error(res.message, { nzDuration: 6000 });
        }
      }));
    } else this.deptList = [];
  }

  addDept() {
    this.sharedeptData.push({
      deptId: '',
      percent: 0,
      amount: 0,
      baseamount: 0,
      DeductableTaxAmount: 0,
      BasedeductableTaxAmount: 0,
      TaxLoss: 0,
      BaseTaxLoss: 0
    });
  }

  removeDept(index: number) {
    this.sharedeptData.splice(index, 1);
  }

  recalcAmounts() {
    const normalizedTotal = Number(this.totalAmount ?? 0);

    this.sharedeptData.forEach((item) => {
      const percent = Number(item?.percent ?? 0);
      // 單純依百分比算金額，四捨五入
      item.amount = Math.round(normalizedTotal * percent * 0.01);
    });
  }

  private validateAndAdjustAmounts(): boolean {
    const totalPercent = this.sharedeptData
      .map(item => Number(item.percent) || 0)
      .reduce((sum, val) => sum + val, 0);

    const normalizedTotal = Number(this.totalAmount ?? 0);

    // 百分比必須等於 100
    if (totalPercent !== 100) {
      this.message.error(this.translate.instant('tips.percent-not-full'));
      return false;
    }

    // 計算金額加總
    let totalAmountCheck = this.sharedeptData
      .map(item => Number(item.amount) || 0)
      .reduce((sum, val) => sum + val, 0);

    // 如果金額不等於 totalAmount，重新計算最後一筆
    if (totalAmountCheck !== normalizedTotal && this.sharedeptData.length > 0) {
      const sumExceptLast = this.sharedeptData
        .slice(0, this.sharedeptData.length - 1)
        .map(item => Number(item.amount) || 0)
        .reduce((sum, val) => sum + val, 0);

      // 最後一筆金額 = 總額 - 前面所有金額
      this.sharedeptData[this.sharedeptData.length - 1].amount = normalizedTotal - sumExceptLast;

      // 再次檢查
      totalAmountCheck = this.sharedeptData
        .map(item => Number(item.amount) || 0)
        .reduce((sum, val) => sum + val, 0);

      if (totalAmountCheck !== normalizedTotal) {
        this.message.error(this.translate.instant('server-error'));
        return false;
      }
    }

    return true;
  }


  get displayDetailListTableColumn(): TableColumnModel[] {
    return this.CompanyIsWIH
      ? this.detailListTableColumn.filter(column => column.columnKey !== 'deptid')
      : this.detailListTableColumn;
  }

  private showProjectCodeWarning(projectCode : string): Observable<boolean> {
    return this.service.doGet(
      this.environmentConfig.authConfig.ersUrl + URLConst.CheckProjectCode + `?code=${projectCode}`, null
    ).pipe(
      map(res => res?.body ?? false),
      catchError(() => of(false))
    );
  }

  /**
   * 金額異常提醒：依 rno 查詢 Uber 日結資料，拼成 TripId、單據號、金額，供 nz-alert 顯示
   */
  private checkNegativeAmountDetail(rno: string): void {
    if (!rno) { return; }
    this.service.doGet(
      this.environmentConfig.authConfig.ersUrl + URLConst.GetUberdayQueryByRno, { rno }
    ).subscribe((res) => {
      if (res && res.status === 200 && res.body?.status === 1 && res.body.data) {
        const data = res.body.data;
        this.negativeAmountDetailMessage =
          `${this.translate.instant('tripId')}: ${data.tripId ?? ''}, ` +
          `${this.translate.instant('expense-account-no')}: ${data.rno ?? ''}, ` +
          `${this.translate.instant('transactionAmountInHomeCurrency')}: ${data.transactionAmountInHomeCurrency ?? ''}`;
        this.isNegativeTotalAmount = true;
      } else {
        this.isNegativeTotalAmount = false;
      }
    });
  }

}
