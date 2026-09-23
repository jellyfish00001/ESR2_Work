import { TableColumnModel } from 'src/app/shared/models';
import { FormDetail } from './data-item'

export const singFlowTableColumn: TableColumnModel[] = [
    {
      title: ('application-number'),
      columnKey: 'rno',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.rno.localeCompare(b.rno),
    },
    {
      title: ('form-type-name'),
      columnKey: 'formTypeName',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.formTypeName.localeCompare(b.formTypeName),
    },
    {
      title: ('program'),
      columnKey: 'program',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.program.localeCompare(b.program),
    },
    {
      title: ('applicant'),
      columnKey: 'applicant',
      columnWidth: '90px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.applicant.localeCompare(b.applicant),
    },
    {
      title: ('applicant-name'),
      columnKey: 'applicantName',
      columnWidth: '90px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.applicantName.localeCompare(b.applicantName),
    },
    {
      title: ('applied-date'),
      columnKey: 'appliedDate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.appliedDate.localeCompare(b.appliedDate),
    },
    {
      title: ('selfsignform.amount'),
      columnKey: 'amount',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.amount - b.amount,
    },
    {
      title: ('col.currency'),
      columnKey: 'currency',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.currency.localeCompare(b.currency),
    },
    {
      title: 'departure', // 起點
      columnKey: 'origin',
      columnWidth: '200px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => (a.origin || '').localeCompare(b.origin || ''),
    },
    {
      title: 'destination', // 終點
      columnKey: 'destination',
      columnWidth: '200px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => (a.destination || '').localeCompare(b.destination || ''),
    },
    {
      title: ('travel-date'),
      columnKey: 'rdate',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.rdate.localeCompare(b.rdate),
    },
    {
      title: ('step'),
      columnKey: 'step',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: FormDetail, b: FormDetail) => a.step.localeCompare(b.step),
    },
  ];
