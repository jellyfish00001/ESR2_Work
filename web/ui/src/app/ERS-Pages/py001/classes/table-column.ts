import { TableColumnModel } from "src/app/shared/models";
import { AccountQueryForm, AccountForm } from "./data-item";

export const QueryDetailListTableColumn: TableColumnModel[] = [
  {
    title: 'accountRno',
    columnKey: 'rno',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.rno.localeCompare(b.rno),
  },
  {
    title: 'formname',
    columnKey: 'formname',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.formname.localeCompare(b.formname),
  },
  {
    title: 'cuser',
    columnKey: 'cuser',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.cuser.localeCompare(b.cuser),
  },
  {
    title: 'cname',
    columnKey: 'cname',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.cname.localeCompare(b.cname),
  },
  {
    title: 'cdate',
    columnKey: 'cdate',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.cdate.localeCompare(b.cdate),
  },
  {
    title: 'amount',
    columnKey: 'amount',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.amount.localeCompare(b.amount),
  },
  {
    title: 'currency',
    columnKey: 'currency',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.currency.localeCompare(b.currency),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.company.localeCompare(b.company),
  },
  {
    title: 'accountant',
    columnKey: 'signAccount',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.signAccount.localeCompare(b.signAccount),
  },
  {
    title: 'bank',
    columnKey: 'bank',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: AccountQueryForm, b: AccountQueryForm) =>
      a.bank.localeCompare(b.bank),
  },
];

export const AccountDetailListTableColumn: TableColumnModel[] = [
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '',
    align: 'left',
    sortFn: (a: AccountForm, b: AccountForm) =>
      a.rno.localeCompare(b.rno),
  },
  {
    title: 'settleAccountDate',
    columnKey: 'date',
    columnWidth: '',
    align: 'left',
    sortFn: (a: AccountForm, b: AccountForm) =>
      a.date.localeCompare(b.date),
  },
  {
    title: 'signAccount',
    columnKey: 'signAccount',
    columnWidth: '',
    align: 'left',
    sortFn: (a: AccountForm, b: AccountForm) =>
      a.signAccount.localeCompare(b.signAccount),
  },
];
