import { Component, OnInit, Injector } from '@angular/core';
import { BdTransferOrder,checkFormResult} from './classes/data-item';
import { BdTransferOrderTableColum } from './classes/table-column';
import { FormGroup } from '@angular/forms';
import { RNO_STATUS_TAG_COLORS } from 'src/app/shared/classes/status-Tag';
import { BaseComponent } from '../base.component';
import { ActivatedRoute } from '@angular/router';
import { URLConst } from 'src/app/shared/const/url.const';
import { EmplidData } from '../../shared/classes/data-item'

@Component({
  standalone: false,
  selector: 'app-bd-transfer-order',
  templateUrl: './bd-transfer-order.component.html',
  styleUrl: './bd-transfer-order.component.scss'
})
export class BdTransferOrderComponent extends BaseComponent implements OnInit{
  readonly tagColors = RNO_STATUS_TAG_COLORS;

  // 控件
  isSpinning: boolean = false;
  isQueryLoading: boolean = false;
  transferOrderModal: boolean = false;
  checked = false;
  indeterminate = false;

  screenWidth: any;
  form: FormGroup; // 用於條件查詢的表單
  companyList: any[] = [];
  setOfCheckedRno = new Set<checkFormResult>();
  selectedUberId: EmplidData = null;

  // 表單 Table
  DetailData: BdTransferOrder[] = [];
  TableColumn = BdTransferOrderTableColum;

  // 分頁
  queryParam: any;
  pageIndex: number = 1;
  pageSize: number = 10;
  total: number = 0;

  /**
   * 表單自動提示訊息
   */
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
      date: this.translate.instant('can-not-be-future-date'),
      startdate: this.translate.instant('can-not-later-than-end-date'),
      enddate: this.translate.instant('can-not-earlier-than-start-date'),
    }
  };

  constructor(
    private route: ActivatedRoute,
    protected injector: Injector,
  ) { super(injector);}

  ngOnInit(): void {
    // 表單
    this.form = this.fb.group({
      emplid: [null],
      companyCode: [null]
    });

    this.screenWidth =
      window.innerWidth < 580 ? window.innerWidth * 0.9 + 'px' : '580px';

    this.getEmployeeInfo();
    this.getCompanyData();
  }

  // 模糊查詢申請人
  onSelectedUserChange(user: EmplidData | null): void {
    this.form.controls['emplid'].setValue(user);
  }


  // 模糊查詢申請人
  onSelectedUserChange_sec(user: EmplidData | null): void {
    this.selectedUberId = user;
  }

  /**
   * 獲取公司資料並合併兩個來源的公司清單
   */
  getCompanyData() {
    this.isSpinning = true;
    this.commonSrv.getCompanyListAdmin(this.userInfo?.emplid).subscribe({
      next: (res) => {
        // res 是 BDcompanyCategory[]，轉成 nzOptions 格式
        this.companyList = res.companyList.map(c => ({
          label: c.company,   // 顯示文字
          value: c.company    // 勾選值
        }));
        this.isSpinning = false;
      },
      error: () => {
        this.isSpinning = false;
      }
    });
  }

  // 單據查詢
  queryResultWithParam(): void {
    this.isSpinning = true;

    let paramValue = this.form.getRawValue();
    console.log(paramValue);
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        approverResigend: paramValue.emplid?.emplid,
        company: paramValue.companyCode
      }
    };

    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.QueryTransferOrder, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        this.total = res.body.total;

        let result: BdTransferOrder[] = [];
        if (Array.isArray(res.body.data)) {
          result = res.body.data.map((item, index) => ({
            ...item,
            signUser: `${item.emplid} ${item.name}`,
            signStatus: `${item.status} ${item.stepname}`
          })) as BdTransferOrder[];
        }
        this.DetailData = result;
        console.log(this.DetailData);
        this.isSpinning = false;
      } else {
        this.isSpinning = false;
        return this.errorMessage(res.body.message);
      }
    });
  }

  pageIndexChange(value) {
    this.pageIndex = value;
    this.queryResultWithParam();
  }

  pageSizeChange(value) {
    this.pageSize = value;
    this.queryResultWithParam();
  }

  /**
   * 檢查並開啟單據詳情頁面
   */
  checkForm(item) {
    if (!item || !item.rno) {
      // 如果数据无效，则弹出错误提示
      this.message.error(this.translate.instant('invalid-data'));
      return;
    }
    // 构建加密后的 rno 数据
    const data = {
      rno: this.crypto.encrypt(item.rno), // 使用加密工具处理 rno
    };
    // 动态确定目标页面路径
    const target = item.apid ? item.apid.toLowerCase() : 'default';
    // 构造完整目标 URL
    const url = `ers/${target}?data=${encodeURIComponent(JSON.stringify(data))}&preUrl=form104`;
    window.open(url, '_blank', 'noopener');
  }

  isChecked(data: any): boolean {
    return Array.from(this.setOfCheckedRno).some(x => x.id === data.id && x.emplid === data.emplid);
  }


  /**
   * 全選/全不選事件處理
   */
  onAllChecked(checked: boolean): void {
    if (checked) {
      this.DetailData.forEach(data => {
        this.setOfCheckedRno.add({ id: data.id, emplid: data.emplid });
      });
    } else {
      this.setOfCheckedRno.clear();
    }
    this.refreshCheckedStatus();
  }

  /**
   * 刷新勾選狀態
   */
  refreshCheckedStatus(): void {
    const allChecked = this.DetailData.every(data =>
      Array.from(this.setOfCheckedRno).some(x => x.id === data.id && x.emplid === data.emplid)
    );
    const someChecked = this.DetailData.some(data =>
      Array.from(this.setOfCheckedRno).some(x => x.id === data.id && x.emplid === data.emplid)
    );

    this.checked = allChecked;
    this.indeterminate = someChecked && !allChecked;
  }

  /**
   * 更新勾選集合
   */
  updateCheckedSet(data: any, checked: boolean): void {
    if (checked) {
      this.setOfCheckedRno.add({ id: data.id, emplid: data.emplid });
    } else {
      this.setOfCheckedRno.forEach(item => {
        if (item.id === data.id && item.emplid === data.emplid) {
          this.setOfCheckedRno.delete(item);
        }
      });
    }
  }

  /**
   * 單項勾選事件處理
   */
  onItemChecked(data: any, checked: boolean): void {
    this.updateCheckedSet(data, checked);
    this.refreshCheckedStatus();
  }

  //下載廠商與總務報銷的報銷描述
  transferOrder(emplid: string): void {
    this.isSpinning = true;
    this.isQueryLoading = true;

    const payload = {
      data: {
        changeList: Array.from(this.setOfCheckedRno), // 勾選的清單
        aassignedEmpild: emplid                      // 新簽核人員
      }
    };

    this.service.Post(URLConst.TransferOrder, payload).subscribe((res) => {
      if (res?.status === 200 && res.body != null) {
        this.isSpinning = true;
        this.queryResultWithParam();
        this.setOfCheckedRno.clear();
      }
      else if (res.body.message) {
        this.message.error(res.body.message);
      }

      this.isSpinning = false;
      this.isQueryLoading = false;
    });
  }

  // 開啟轉檔視窗
  openTransferOrderModal(): void {
    this.transferOrderModal = true;
  }

  // 確定轉檔
  handleOk(): void {
    this.transferOrderModal = false;
    this.transferOrder(this.selectedUberId.emplid);
  }

  // 關閉模態框
  handleCancel(): void {
    this.transferOrderModal = false;
    this.selectedUberId = null;
  }
}
