import { TableColumnModel } from 'src/app/shared/models';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArPaymentDetailDto, ArPaymentProjectDto } from './data-item';

export interface ArPaymentTableColumnModel extends TableColumnModel {
  module?: string;
  /** 僅 WZS/WTZS 公司顯示 */
  issueReceiptOnly?: boolean;
}

const numberFormatter = (value: number): string =>
  value == null ? '' : Number(value).toLocaleString('en-US');

export const arPaymentDetailTableColumns: ArPaymentTableColumnModel[] = [
  {
    title: 'payee-department',
    columnKey: 'payee_dept',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.payee_dept || '').localeCompare(b.payee_dept || ''),
  },
  {
    title: 'ar-payment-approved.rno',
    columnKey: 'rno',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'ar-payment-date',
    columnKey: 'payment_date',
    columnWidth: '140px',
    align: 'center',
    formatter: FormatService.formatDateOnly,
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.payment_date || '').localeCompare(b.payment_date || ''),
  },
  {
    title: 'payer-name',
    columnKey: 'payer_name',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.payer_name || '').localeCompare(b.payer_name || ''),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.currency || '').localeCompare(b.currency || ''),
  },
  {
    title: 'amount',
    columnKey: 'amount',
    columnWidth: '140px',
    align: 'center',
    formatter: numberFormatter,
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.amount || 0) - (b.amount || 0),
  },

  // --- 根據自訂模組 (payment_subject_module) 動態顯示的額外欄位 ---
  // A01: 預付款還款
  {
    title: 'advance-agent',
    columnKey: 'advance_agent',
    columnWidth: '150px',
    align: 'center',
    module: 'A01',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.advance_agent || '').localeCompare(b.advance_agent || ''),
  },
  {
    title: 'advance-item',
    columnKey: 'advance_item',
    columnWidth: '150px',
    align: 'center',
    module: 'A01',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.advance_item || '').localeCompare(b.advance_item || ''),
  },
  {
    title: 'advance-rno',
    columnKey: 'advance_rno',
    columnWidth: '150px',
    align: 'center',
    module: 'A01',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.advance_rno || '').localeCompare(b.advance_rno || ''),
  },

  // A02: 社保代扣
  {
    title: 'social-agent',
    columnKey: 'social_agent',
    columnWidth: '150px',
    align: 'center',
    module: 'A02',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.social_agent || '').localeCompare(b.social_agent || ''),
  },
  {
    title: 'social-agent-dept',
    columnKey: 'social_agent_dept',
    columnWidth: '150px',
    align: 'center',
    module: 'A02',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.social_agent_dept || '').localeCompare(b.social_agent_dept || ''),
  },

  // A03: 廠商名稱
  {
    title: 'ar-vendor-name',
    columnKey: 'vendor_name',
    columnWidth: '180px',
    align: 'center',
    module: 'A03',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.vendor_name || '').localeCompare(b.vendor_name || ''),
  },

  // A04: 雇主責任險理賠
  {
    title: 'claim-person',
    columnKey: 'claim_person',
    columnWidth: '150px',
    align: 'center',
    module: 'A04',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.claim_person || '').localeCompare(b.claim_person || ''),
  },
  {
    title: 'claim-person-dept',
    columnKey: 'claim_person_dept',
    columnWidth: '150px',
    align: 'center',
    module: 'A04',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.claim_person_dept || '').localeCompare(b.claim_person_dept || ''),
  },

  // A05: 員工外訓報銷
  {
    title: 'training-dept',
    columnKey: 'training_dept',
    columnWidth: '150px',
    align: 'center',
    module: 'A05',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.training_dept || '').localeCompare(b.training_dept || ''),
  },

  // A06: 材料賠償
  {
    title: 'material-no',
    columnKey: 'material_no',
    columnWidth: '150px',
    align: 'center',
    module: 'A06',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.material_no || '').localeCompare(b.material_no || ''),
  },
  {
    title: 'scrap-rno',
    columnKey: 'scrap_rno',
    columnWidth: '150px',
    align: 'center',
    module: 'A06',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.scrap_rno || '').localeCompare(b.scrap_rno || ''),
  },

  // A07: 政府補助
  {
    title: 'gov-unit',
    columnKey: 'gov_unit',
    columnWidth: '180px',
    align: 'center',
    module: 'A07',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.gov_unit || '').localeCompare(b.gov_unit || ''),
  },
  {
    title: 'subsidy-item',
    columnKey: 'subsidy_item',
    columnWidth: '180px',
    align: 'center',
    module: 'A07',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.subsidy_item || '').localeCompare(b.subsidy_item || ''),
  },

  // A08: 內部銷售
  {
    title: 'order-no',
    columnKey: 'order_no',
    columnWidth: '150px',
    align: 'center',
    module: 'A08',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.order_no || '').localeCompare(b.order_no || ''),
  },
  {
    title: 'product-name',
    columnKey: 'product_name',
    columnWidth: '180px',
    align: 'center',
    module: 'A08',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.product_name || '').localeCompare(b.product_name || ''),
  },

  {
    title: 'description',
    columnKey: 'description',
    columnWidth: '240px',
    align: 'center',
    sortFn: (a: ArPaymentDetailDto, b: ArPaymentDetailDto) => (a.description || '').localeCompare(b.description || ''),
  },
  // 規格：開立收據欄僅 WZS/WTZS；body visibleColumns 依 issueReceiptOnly 過濾
  {
    title: 'issue-receipt',
    columnKey: 'issue_receipt',
    columnWidth: '120px',
    align: 'center',
    issueReceiptOnly: true,
    formatter: (value: string) => (value === 'Y' ? 'Y' : 'N'),
  },
];

export const arPaymentProjectDetailTableColumns: TableColumnModel[] = [
  {
    title: 'line-no',
    columnKey: 'line_no',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.line_no || '').localeCompare(b.line_no || ''),
  },
  {
    title: 'project-code',
    columnKey: 'project_code',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.project_code || '').localeCompare(b.project_code || ''),
  },
  {
    title: 'deptid',
    columnKey: 'deptid',
    columnWidth: '140px',
    align: 'center',
    formatter: FormatService.formatDateOnly,
    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.deptid || '').localeCompare(b.deptid || ''),
  },
  {
    title: 'amount',
    columnKey: 'amount',
    columnWidth: '180px',
    align: 'center',
    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.amount ?? 0).toString().localeCompare((b.amount ?? 0).toString()),
  },
  {
    title: 'tax_amount',
    columnKey: 'tax_amount',
    columnWidth: '100px',
    align: 'center',

    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.tax_amount ?? 0).toString().localeCompare((b.tax_amount ?? 0).toString()),
  },
  {
    title: 'net_amount',
    columnKey: 'net_amount',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: ArPaymentProjectDto, b: ArPaymentProjectDto) => (a.net_amount ?? 0).toString().localeCompare((b.net_amount ?? 0).toString()),
  },
];