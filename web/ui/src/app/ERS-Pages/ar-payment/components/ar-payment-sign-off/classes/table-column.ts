import { TableColumnModel } from 'src/app/shared/models';
import { ArSignFlowRow, ArSignLogRow } from './data-item';

/**
 * 簽核紀錄表格欄位（已完成關卡）
 */
export const ArSignLogTableColumn: TableColumnModel[] = [
  {
    title: 'signform.step',
    columnKey: 'step',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: ArSignLogRow, b: ArSignLogRow) => a.step.localeCompare(b.step),
  },
  {
    title: 'signform.signUser',
    columnKey: 'signUser',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: ArSignLogRow, b: ArSignLogRow) => a.signUser.localeCompare(b.signUser),
  },
  {
    title: 'signform.signDate',
    columnKey: 'signDate',
    columnWidth: '100px',
    align: 'left',
    sortFn: (a: ArSignLogRow, b: ArSignLogRow) => a.signDate.localeCompare(b.signDate),
  },
  {
    title: 'signform.status',
    columnKey: 'status',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArSignLogRow, b: ArSignLogRow) => a.status.localeCompare(b.status),
  },
  {
    title: 'signform.remark',
    columnKey: 'remark',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: ArSignLogRow, b: ArSignLogRow) => a.remark.localeCompare(b.remark),
  },
];

/**
 * 簽核流程表格欄位（待簽／未來關）
 */
export const ArSignFlowTableColumn: TableColumnModel[] = [
  {
    title: 'signform.step',
    columnKey: 'step',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: ArSignFlowRow, b: ArSignFlowRow) => a.step.localeCompare(b.step),
  },
  {
    title: 'signform.deptid',
    columnKey: 'deptid',
    columnWidth: '40px',
    align: 'left',
    sortFn: (a: ArSignFlowRow, b: ArSignFlowRow) => a.deptid.localeCompare(b.deptid),
  },
  {
    title: 'signform.signUser',
    columnKey: 'signUser',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: ArSignFlowRow, b: ArSignFlowRow) => a.signUser.localeCompare(b.signUser),
  },
  {
    title: 'signform.status',
    columnKey: 'status',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: ArSignFlowRow, b: ArSignFlowRow) => a.status.localeCompare(b.status),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: ArSignFlowRow, b: ArSignFlowRow) => a.company.localeCompare(b.company),
  },
];
