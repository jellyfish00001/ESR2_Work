import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { CryptoService } from 'src/app/shared/service/crypto.service';
import { DelayInfo } from '../rq401a/classes/data-item';
import { format } from 'date-fns';
import { ApprovalParams } from '../rq204/classes/data-item';
import { CommonService } from 'src/app/shared/service/common.service';
import { NzMessageService } from 'ng-zorro-antd/message';
import { OvertimeMealExpenseTableColumn} from '../rq401a/classes/table-column';

@Component({
  standalone: false,
  selector: 'app-rq404a',
  templateUrl: './rq404a.component.html',
  styleUrls: ['./rq404a.component.scss']
})
export class RQ404AComponent implements OnInit {
  headForm: UntypedFormGroup;
  rno: string;
  preUrl: string;
  needPaper: string = '';
  listTableData: DelayInfo[] = [];
  isSpinning = false;
  listTableColumn = OvertimeMealExpenseTableColumn;
  isCanOperableType: boolean = false;
  isSignMember: boolean = false;

  constructor(
    private fb: UntypedFormBuilder,
    private actRoute: ActivatedRoute,
    private crypto: CryptoService,
    public translate: TranslateService,
    private commonSrv: CommonService,
    private message: NzMessageService,
  ) { }

  ngOnInit(): void {
    this.isSpinning = true;
    this.headForm = this.fb.group({
      emplid: [{ value: null, disabled: true }],
      dept: [{ value: null, disabled: true }],
      rno: [{ value: null, disabled: true }],
      payee: [{ value: null, disabled: true }],
      ext: [{ value: null, disabled: true }],
      companyCode: [{ value: null, disabled: true }],
    });
    this.getRnoInfo();
  }
  autoTips: Record<string, Record<string, string>> = {
    default: {
      required: this.translate.instant('can-not-be-null'),
    }
  };

  // 預設 Head Detail 資料
  getRnoInfo(): void {
    this.actRoute.queryParams.subscribe(params => {
      const data = params?.data ? JSON.parse(params.data) : null;
      const rno = data?.rno ? this.crypto.decrypt(data.rno) : null;

      if (!rno) return;

      this.headForm.controls.rno.setValue(rno);
      this.rno = rno;

      this.commonSrv.getRnoInfo(rno).subscribe({
        next: (formData) => {
          this.assembleFromData(formData);
        },
        error: (err) => {
          this.message.error(err.message, { nzDuration: 6000 });
        }
      });
    });
  }

  // 組裝表單數據
  assembleFromData(value): void {
    let headData = value.head;
    let listData = value.detail;
    let summaryAtmData = value.amount;
    if (headData != null) {
      this.needPaper = headData?.needPaper ?? '';
      this.headForm.controls.companyCode.setValue(headData.company);
      this.headForm.controls.payee.setValue(headData.cname);
      this.headForm.controls.ext.setValue(headData.ext);
      this.headForm.controls.dept.setValue(headData.deptid);
      this.headForm.controls.emplid.setValue(headData.cuser);
    }

    if (listData != null) {
      listData.map(o => {
        let afterDate = new Date(o.revsdate);
        afterDate.setDate(afterDate.getDate() + o.delaydays);
        this.listTableData.push({
          id: o.seq,
          rno: o.advancerno,
          digest: o.summary,
          appliedAmt: o.amount1,
          notChargeAgainstAmt: o.amount2,
          scheduledDebitDate: format(new Date(o.revsdate), 'yyyy/MM/dd'),
          openDays: Math.ceil((Number(new Date()) - Number(new Date(o.cdate))) / (1000 * 3600 * 24)),
          delayChargeAgainstDays: o.delaydays,
          afterDate: format(afterDate, 'yyyy/MM/dd'),
          delayReason: o.delayreason,
          disabled: false,
          cdate: o.cdate,
          expcode: o.expcode ?? '',
          expname: o.expname ?? '',
          senarioname: o.senarioname ?? '',
          senarioid: o.senarioid ?? '',
        });
      });
      this.listTableData = this.listTableData.sort((a, b) => a.id - b.id);
      this.listTableData = [...this.listTableData];
    }
    this.isSpinning = false;
  }

  approve(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Approval(data, this.preUrl, null, () => {
      this.isSpinning = false;
    });
  }
  reject(data: ApprovalParams): void {
    this.isSpinning = true;
    if(!this.isCanOperableType)
    {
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
    if(!this.isCanOperableType)
    {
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
   * 是否簽核成員
   */
  handleIsSignMemberChange(isMember: boolean): void {
    this.isSignMember = isMember;
  }

  transform(data: ApprovalParams): void {
    this.isSpinning = true;
    this.commonSrv.Transform(data, this.preUrl, () => {
      this.isSpinning = false;
    });
  }

  /**
   * 入賬後財物還可操作
   */
  handleOperableTypeChange(isOperable: boolean) {
    this.isCanOperableType = isOperable
  }

  print(){
    this.commonSrv.print(new Set<string>([this.headForm.controls.rno.value]))
  }
}
