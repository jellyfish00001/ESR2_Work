import { Component, OnInit, ChangeDetectorRef, Injector } from '@angular/core';
import { CheckStatusDetail, UberMonth, FormDetail} from '../classes/data-item';
import { CheckUberMonthTableColum } from '../classes/table-column';
import { FormGroup, FormBuilder } from '@angular/forms';
import { statusList, UBER } from 'src/app/shared/constants/formData.constans';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { format } from 'date-fns';
import { BaseComponent } from '../../base.component';
import { ActivatedRoute } from '@angular/router';
import { URLConst } from 'src/app/shared/const/url.const';

@Component({
  standalone: false,
  selector: 'app-uber-month-checkdetail',
  templateUrl: './uber-month-checkdetail.component.html',
  styleUrl: './uber-month-checkdetail.component.scss'
})
export class UberMonthCheckdetailComponent extends BaseComponent implements OnInit {

  readonly tagColors = RNO_STATUS_TAG_COLORS;

  fileRno: string = '';
  monthly: string = '';
  company: string = '';

  // 狀態
  isSpinning: boolean = false;
  isQueryLoading: boolean = false;

  // 分頁
  queryParam: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  total: number = 0;

  // Table
  form: FormGroup; // 用於條件查詢的表單
  records: UberMonth[] = [];
  DetailData: CheckStatusDetail[] = [];
  TableColumn = CheckUberMonthTableColum;
  downloadData: FormDetail[] = [];

  // checkbox
  checkList: any[] = [];
  stateList: any[] = [];
  programList: any[] = [];
  UberIsList: any[] = [];

  constructor(
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef,
    protected injector: Injector,
  ) { super(injector);}

  ngOnInit(): void {
    this.dataInit();

    const fileRnoRaw = this.route.snapshot.queryParamMap.get('fileRno');
    const monthlyRaw = this.route.snapshot.queryParamMap.get('monthly');
    const companyRaw = this.route.snapshot.queryParamMap.get('company');

    this.fileRno = JSON.parse(fileRnoRaw!);
    this.monthly = JSON.parse(monthlyRaw!);
    this.company = JSON.parse(companyRaw!);

    if (!this.fileRno || !this.monthly) {
      this.errorMessage('未获取到 fileRno 或 monthly，无法进行后端数据请求');
      return;
    }
    this.queryResultWithParam(this.fileRno);
  }

  /**
   * 初始化狀態數據（多語言）使用 formData.constans
   */
  dataInit(): void {
    // 表單
    this.form = this.fb.group({
      rno: [null],
      tripId: [null],
      checkStatus: [null],
      program: [null],
      signState: [null],
      isRecognized: [null]
    });

    // 狀態
    this.checkList = [
      { label: this.translate.instant('Mismatch'), value: false },
      { label: this.translate.instant('Match'), value: true }
    ];

    const allowedSignStatuses = ['temporary', 'pending_approval', 'approved', 'rejected', 'canceled', 'returned'];
    this.stateList = statusList
      .filter(item => allowedSignStatuses.includes(item.value))
      .map(item => ({
        ...item,
        label: this.translate.instant(item.label)
      }));

    // uber 用單據狀態
    this.stateList.push(
      { label: this.translate.instant('unrecognized'), value: 'unrecognized', checked: false },
      { label: this.translate.instant('monthAdjustment'), value: 'monthAdjustment', checked: false }
    );

    // 搭乘方案
    this.programList = UBER.map(item => ({
      ...item,
      label: this.translate.instant(item.label)
    }));

    // 是否認列
    this.UberIsList = [
      { label: 'Y', value: true },
      { label: 'N', value: false }
    ];
  }

  queryResultWithParam(fileRno: string): void {
    this.isSpinning = true;

    let paramValue = this.form.getRawValue();
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        fileRno : fileRno,
        rno: paramValue.rno,
        status: paramValue.checkStatus,
        tripId: paramValue.tripId,
        program: paramValue.program,
        signState: paramValue.signState,
        isRecognized: paramValue.isRecognized
      }
    };

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.GetUberMonthQueryDetil, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;

        // 自动映射后端数据到 UberMonth
        const detailData: CheckStatusDetail[] = res.body.data ?? [];
        const result: CheckStatusDetail[] = detailData.map((item, index) => ({
          ...item,
          seq: index + 1, // 添加序号字段，值为顺序 1, 2, 3 ...
        })) as CheckStatusDetail[];
        this.DetailData = result
        this.isSpinning = false;
      } else {
        this.isSpinning = false;
        return this.errorMessage(res.body.message);
      }
    });
  }

  // 获取状态多语言label
  getStatusLabel(status: string): string {
    const found = this.stateList.find(s => s.value === status);
    return found ? found.label : status;
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam(this.fileRno);
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam(this.fileRno);
  }

  backToUberMonthQuery(): void {
    this.router.navigate(['ers/report-uber-month-query']);
  }

  reload(): void {
    this.isSpinning = true;
    const formData = new FormData();
    const reloadUrl = this.environmentConfig.authConfig.ersUrl + URLConst.ReloadUberMonth;
    formData.append('fileRno', this.fileRno);

    this.service.Post(reloadUrl, formData).subscribe((res) => {
      if (res && res.status === 200 && res.body != null && res.body.status === 1) {
        this.message.success(this.translate.instant('operate-successfully'));
        this.queryResultWithParam(this.fileRno);
      } else {
        this.errorMessage(res.body.message);
        this.isSpinning = false;
      }
    });
  }

  download(fileRno: string)
  {
    this.isSpinning = true;
    const formData = new FormData();
    const transformationUrl = this.environmentConfig.authConfig.ersUrl + URLConst.DownloadUberMonthDetail;
    let paramValue = this.form.getRawValue();
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        fileRno : fileRno,
        status: paramValue.checkStatus,
        program: paramValue.program,
        signState: paramValue.signState,
      }
    };

    this.service.doPost(transformationUrl, this.queryParam, true).subscribe({
      next: (res: Blob) => {
        // 成功返回文件，直接下載
        this.commonSrv.downloadFlow(res, `${this.translate.instant('UberTransactional')}-${format(new Date(), 'yyyyMMdd')}-${this.company}.xlsx`);
        this.isSpinning = false;
      },
      error: (err) => {
        console.error('文件下載失敗', err);
        this.isSpinning = false;
      }
    });
  }

  // 檔案下載

}
