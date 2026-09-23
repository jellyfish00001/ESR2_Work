import { TableColumnModel } from "src/app/shared/models";
import { detailInfo } from "./data-item";

export const BdaccountInfoTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      a.company.localeCompare(b.company),
  },
  {
    title: 'dept-code',
    columnKey: 'deptid',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.deptid || '').localeCompare(b.deptid || ''),
  },
  {
    title: 'approval-item',
    columnKey: 'item',
    columnWidth: '150',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      a.item.localeCompare(b.item)
  },
  {
    title: 'approval-level',
    columnKey: 'signlevelLabel',
    columnWidth: '150',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      a.signlevel.localeCompare(b.signlevel),
  },
  {
    title: 'approval-amount',
    columnKey: 'money',
    columnWidth: '150',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      Number(a.money) - Number(b.money),
  },
  {
    title: 'selfsignform.currency',
    columnKey: 'currency',
    columnWidth: '150',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      a.currency.localeCompare(b.currency),
  },
  {
    title: 'mdate',
    columnKey: 'mdate',
    columnWidth: '150',
    align: 'center',
    sortFn: (a: detailInfo, b: detailInfo) =>
      (a.mdate || '').localeCompare(b.mdate || ''),
  }
];
