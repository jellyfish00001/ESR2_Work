import { TableColumnModel } from 'src/app/shared/models';
import { FormDetail } from './data-item';
import { TranslateService } from '@ngx-translate/core';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'company-code',
    columnKey: 'companyCode',
    columnWidth: '70px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.companyCode.localeCompare(b.companyCode),
  },
  {
    title: 'application-number',
    columnKey: 'rno',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.rno.localeCompare(b.rno),
  },
  {
    title: 'form-type-name',
    columnKey: 'formTypeName',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.formTypeName.localeCompare(b.formTypeName),
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
    nzFilters: [],
    nzFilterFn: (values: string[], item: FormDetail) => !values.length || values.includes(null) || values.includes(item.scenarioTypeName),
    filterMultiple: false
  },
  {
    title: 'state',
    columnKey: 'step',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.step.localeCompare(b.step),
  },
  {
    title: 'applied-dept',
    columnKey: 'appliedDept',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.appliedDept.localeCompare(b.appliedDept),
  },
  {
    title: 'applicant',
    columnKey: 'applicant',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.applicant.localeCompare(b.applicant),
  },
  {
    title: 'applicant-name',
    columnKey: 'applicantName',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.applicantName.localeCompare(b.applicantName),
  },
  {
    title: 'applied-date',
    columnKey: 'appliedDate',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.appliedDate.localeCompare(b.appliedDate),
  },
  {
    title: 'col.expense-attribution-department',
    columnKey: 'dept',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.dept.localeCompare(b.dept),
  },
  {
    title: 'col.currency',
    columnKey: 'curr',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.curr.localeCompare(b.curr),
  },
  {
    title: 'actual-amount',
    columnKey: 'actualAmount',
    columnWidth: '100px',
    align: 'right',
    sortFn: (a: FormDetail, b: FormDetail) => a.actualAmount.localeCompare(b.actualAmount),
  },
  {
    title: 'payment-date',
    columnKey: 'payment',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: FormDetail, b: FormDetail) => a.payment.localeCompare(b.payment),
  },
  {
    title: 'vendor-name',
    columnKey: 'vendorCodeName',
    columnWidth: '110px',
    align: 'left',
    sortFn: (a: FormDetail, b: FormDetail) => a.vendorCodeName.localeCompare(b.vendorCodeName),
    nzFilters: [],
    nzFilterFn: (values: string[], item: FormDetail) => !values.length || values.includes(item.vendorCodeName),
    filterMultiple: true
  },
  {
    title: 'rdate',
    columnKey: 'rdate',
    columnWidth: '150px',
    align: 'left',
    sortFn: (a: FormDetail, b: FormDetail) => a.rdate.localeCompare(b.rdate),
    nzFilters: [],
    nzFilterFn: (values: string[], item: FormDetail) => !values.length || values.includes(item.rdate),
    filterMultiple: true
  },
];

