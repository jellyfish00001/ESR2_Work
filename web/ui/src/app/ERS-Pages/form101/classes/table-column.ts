import { TableColumnModel } from 'src/app/shared/models';
import { SignList } from './data-item';

const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

const toNumber = (value: string): number => {
  const normalized = (value ?? '').toString().split(',').join('');
  const parsed = Number(normalized);
  return Number.isNaN(parsed) ? 0 : parsed;
};

export const SignTableColumn: TableColumnModel[] = [
  {
    title: 'selfsignform.company',
    columnKey: 'company',
    columnWidth: '60px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.company, b.company),
  },
  {
    title: 'selfsignform.rno',
    columnKey: 'rno',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.rno, b.rno),
  },
  {
    title: 'selfsignform.formname',
    columnKey: 'formname',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.formname, b.formname),
    nzFilters: [],
    nzFilterFn: (values: string[], item: SignList) => !values.length || values.includes(item.formname),
    filterMultiple: true
  },
  {
    title: 'reimbursement-scene',
    columnKey: 'scenarioTypeName',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.scenarioTypeName, b.scenarioTypeName),
    nzFilters: [],
    nzFilterFn: (values: string[], item: SignList) => !values.length || values.includes(item.scenarioTypeName),
    filterMultiple: true
  },
  {
    title: 'selfsignform.requirespaperattachment',
    columnKey: 'requirespaperattachment',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.requirespaperattachment, b.requirespaperattachment),
    nzFilters: [],
    nzFilterFn: (values: string[], item: SignList) => {
      return !values.length || values.includes(item.requirespaperattachment);
    },
    filterMultiple: true
  },
  {
    title: 'selfsignform.currency',
    columnKey: 'currency',
    columnWidth: '70px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.currency, b.currency),
  },
  {
    title: 'selfsignform.amount',
    columnKey: 'amount',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => toNumber(a.amount) - toNumber(b.amount),
  },
  {
    title: 'selfsignform.cuser',
    columnKey: 'cuser',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.cuser, b.cuser),
  },
  {
    title: 'selfsignform.cname',
    columnKey: 'cname',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.cname, b.cname),
  },
    {
    title: 'applicant-dept',
    columnKey: 'applicantDeptId',
    columnWidth: '90px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.applicantDeptId, b.applicantDeptId),
  },
  {
    title: 'selfsignform.cdate',
    columnKey: 'cdate',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.cdate, b.cdate),
  },
  {
    title: 'selfsignform.stepname',
    columnKey: 'stepname',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.stepname, b.stepname),
  },
  {
    title: 'selfsignform.pendingDays',
    columnKey: 'pendingDays',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => a.pendingDays - b.pendingDays,
  },
  {
    title: 'selfsignform.vendor',
    columnKey: 'vendor',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => compareText(a.vendor, b.vendor),
  },
];

