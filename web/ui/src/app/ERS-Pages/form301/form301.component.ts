import { Component,OnInit,Injector } from '@angular/core';
import { BaseComponent } from 'src/app/ERS-Pages/base.component';
import { FormDetail } from './classes/data-item'
import { singFlowTableColumn } from './classes/table-column'
import { URLConst } from 'src/app/shared/const/url.const';
import { format } from 'date-fns';
import { formatDateOnly } from 'src/app/shared/service/date';
import { Observable, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';

@Component({
  standalone: false,
  selector: 'app-form301',
  templateUrl: './form301.component.html',
  styleUrls: ['./form301.component.scss']
})
export class Form301Component extends BaseComponent implements OnInit {

  pageIndex: number = 1;
  pageSize: number = 10;
  queryParam: any;
  total: any;
  ApprovalFlowUberMonthModal: boolean = false;
  detailTableData: FormDetail[] = [];
  detailListTableColumn = singFlowTableColumn;
  setOfCheckedId = new Set<string>();
  approveloading = false;
  listOfCurrentPageData: FormDetail[] = [];
  checked = false;
  indeterminate = false;
  comment: string = '';
  selectRno: string = '';
  showSignBtn: boolean = true;

  constructor( injector: Injector) {
    super(injector);
  }

  ngOnInit(): void {
    this.isSpinning = true;
    this.getEmployeeInfo();
    this.queryResultWithParam();
  }


  // 清單列表
  queryResultWithParam(initial: boolean = false) {
    this.isSpinning = true;
    if (initial) {
      this.pageIndex = 1;
      this.pageSize = 10;
    }
    this.queryParam = {
      pageIndex: this.pageIndex,
      pageSize: this.pageSize,
      data: {
        emplid: this.userInfo.emplid,
      }
    }
    this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.GetUberFormToBeSigned, this.queryParam).subscribe((res) => {
      if (res && res.status === 200 && res.body != null) {
        if (res.body.status == 1)
        {
          this.total = res.body.total;
          let result: FormDetail[] = [];
          res.body.data?.map(o => {
            result.push({
              rno: o.rno,
              formType: o.formcode,
              formTypeName: o.formname,
              applicant: o.cemplid,
              applicantName: o.cname,
              appliedDate: o.cdate != null ? format(new Date(o.cdate), "yyyy/MM/dd") : '',
              step: o.stepname,
              apid: o.apid,
              status: o.status,
              disabled: false,
              program: o.program,
              destination: o.destination,
              origin: o.origin,
              rdate: formatDateOnly(o.rdate) ?? '',
              amount: o.amount,
              currency: o.currency,
              isUberApplyer: o.isUberApplyer,
            })
          });
          this.detailTableData = result;
          this.showSignBtn = !result.some(x => !x.isUberApplyer);
        }
        else {
          this.message.error(res.body.message);
        }
      }
      else this.message.error(this.translate.instant('server-error'));
    });

    this.isSpinning = false;
  }

  // 批量簽核 (含單筆)
  approve(rno: string = '', comment: string = ''): void {
    this.approveloading = true;
    this.isSpinning = true;

    // 準備處理的 rno 列表
    let rnoList: string[] = rno === '' ? Array.from(this.setOfCheckedId) : [rno];

    // 用於追蹤失敗的 rno
    let failedRnoList: string[] = [];
    let successCount = 0;

    let totalItems = rnoList.length; // 紀錄需要處理的總數

    // 批量處理每個 rno
    rnoList.forEach(rnoItem => {
      const data: any = {
        rno: rnoItem,                // 當前的 rno
        comment: 'Batch-' + comment,   // 審核意見
        approverEmplid: this.userInfo.emplid, // 簽核人工號（空值）
        paperSign: false             // 是否勾選紙本（固定 false）
      };

      // 發送 API 請求
      this.service.Post(this.environmentConfig.authConfig.ersUrl + URLConst.SignApi, data)
        .subscribe((res) => {
          if (res != null && res.status === 200) {
            var result = res.body;
            if (result.status == 1) {
              successCount++;  // 若成功，記錄成功次數
            } else {
              failedRnoList.push(rnoItem); // 若失敗，加入失敗列表
            }
          } else {
            failedRnoList.push(rnoItem); // 若 API 錯誤，加入失敗列表
          }

          // 如果所有請求都處理完（成功或失敗）
          if (successCount + failedRnoList.length === totalItems) {
            // 全部完成後，判斷有無失敗項目
            if (failedRnoList.length > 0) {
              this.message.error(
                `${this.translate.instant('Failed for RNOs')}: ${failedRnoList.join(', ')}`,
                { nzDuration: 5000 }
              );
            } else {
              this.message.success(this.translate.instant('submit-successfully'));
              this.queryResultWithParam();
            }

            this.approveloading = false;
          }
        });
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

  onCurrentPageDataChange(listOfCurrentPageData: FormDetail[]): void {
    this.listOfCurrentPageData = listOfCurrentPageData;
    this.refreshCheckedStatus();
  }

  refreshCheckedStatus(): void {
    const listOfEnabledData = this.listOfCurrentPageData.filter(({ disabled }) => !disabled);
    this.checked = listOfEnabledData.every(({ rno }) => this.setOfCheckedId.has(rno));
    this.indeterminate = listOfEnabledData.some(({ rno }) => this.setOfCheckedId.has(rno)) && !this.checked;
  }

  onAllChecked(checked: boolean): void {
    this.listOfCurrentPageData
      .filter(({ disabled, isUberApplyer }) => !disabled && !isUberApplyer)
      .forEach(({ rno }) => this.updateCheckedSet(rno, checked));

    this.refreshCheckedStatus();
  }

  onItemChecked(rno: string, checked: boolean): void {
    this.updateCheckedSet(rno, checked);
    this.refreshCheckedStatus();
  }

  updateCheckedSet(rno: string, checked: boolean): void {
    if (checked) {
      this.setOfCheckedId.add(rno);
    } else {
      this.setOfCheckedId.delete(rno);
    }
  }

  checkForm(item) {
    let data = {
      rno: this.crypto.encrypt(item.rno)
    };
    let target = item.apid.toLowerCase();
    this.router.navigate([`ers/${target}`], { queryParams: { data: JSON.stringify(data), preUrl: 'form301' } })
  }

  // 確定轉檔
  handleOk(): void {
    this.ApprovalFlowUberMonthModal = false;
    const rno = this.selectRno;
    this.approve(rno, this.comment);
    this.comment = '';
    this.selectRno = '';
  }

  // 關閉模態框
  handleCancel(): void {
    this.ApprovalFlowUberMonthModal = false;
    this.comment = '';
  }

  openModel(rno : string = ''): void {
    this.selectRno = rno;
    this.ApprovalFlowUberMonthModal = true;
  }
}
