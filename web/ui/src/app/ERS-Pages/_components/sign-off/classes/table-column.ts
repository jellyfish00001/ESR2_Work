import { TableColumnModel } from "src/app/shared/models";
import { Accountant, SignList, SignLogList } from "./data-item";

/**
 * 簽核歷史紀錄表格欄位定義
 */
export const SignLogTableColumn: TableColumnModel[] = [
  {
    title: 'signform.step',
    columnKey: 'step',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: SignLogList, b: SignLogList) => a.step.localeCompare(b.step),
  },
  {
    title: 'signform.signUser',
    columnKey: 'signUser',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: SignLogList, b: SignLogList) => a.signUser.localeCompare(b.signUser),
  },
  {
    title: 'signform.signDate',
    columnKey: 'signDate',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: SignLogList, b: SignLogList) => a.signDate.localeCompare(b.signDate),
  },
  {
    title: 'signform.status',
    columnKey: 'status',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: SignLogList, b: SignLogList) => a.status.localeCompare(b.status),
  },
  {
    title: 'signform.remark',
    columnKey: 'remark',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: SignLogList, b: SignLogList) => a.remark.localeCompare(b.remark),
  },
];

/**
 * 當前及未來簽核步驟表格欄位定義
 */
export const SignTableColumn: TableColumnModel[] = [
  {
    title: 'signform.step',
    columnKey: 'step',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => a.step.localeCompare(b.step),
  },
  {
    title: 'signform.deptid',
    columnKey: 'deptid',
    columnWidth: '40px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => a.deptid.localeCompare(b.deptid),
  },
  {
    title: 'signform.signUser',
    columnKey: 'signUser',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignList, b: SignList) => a.signUser.localeCompare(b.signUser),
  },
  {
    title: 'signform.status',
    columnKey: 'status',
    columnWidth: '40px',
    align: 'center',
    sortFn: (a: SignList, b: SignList) => a.status.localeCompare(b.status),
  }
];

/**
 * 會計轉單彈窗表格欄位定義
 */
export const FinDetailListTableColumn: TableColumnModel[] = [
  {
    title: 'companyCode',
    columnKey: 'companyCode',
    columnWidth: '',
    align: 'left',
    sortFn: (a: Accountant, b: Accountant) => a.companyCode.localeCompare(b.companyCode),
  },
  {
    title: 'plant',
    columnKey: 'plant',
    columnWidth: '',
    align: 'left',
    sortFn: (a: Accountant, b: Accountant) => a.plant.localeCompare(b.plant),
  },
  {
    title: 'category',
    columnKey: 'fincategory',
    columnWidth: '',
    align: 'left',
    sortFn: (a: Accountant, b: Accountant) => a.fincategory.localeCompare(b.fincategory),
  },
  {
    title: 'rv1',
    columnKey: 'rv1',
    columnWidth: '',
    align: 'left',
    sortFn: (a: Accountant, b: Accountant) => a.rv1.localeCompare(b.rv1),
  },
  {
    title: 'rv2',
    columnKey: 'rv2',
    columnWidth: '',
    align: 'left',
    sortFn: (a: Accountant, b: Accountant) => a.rv2.localeCompare(b.rv2),
  },
];

