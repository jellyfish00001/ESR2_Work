import { TableColumnModel } from "src/app/shared/models";
import { SignPreviewList } from "./data-item";


/**
 * 簽核歷史紀錄表格欄位定義
 */
export const SignPreviewTableColumn: TableColumnModel[] = [
  {
    title: 'signform.no',
    columnKey: 'step',
    columnWidth: '40px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.step - b.step,
  },
  {
    title: 'signform.step',
    columnKey: 'stepname',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.stepname.localeCompare(b.stepname),
  },
  {
    title: 'employee-id',
    columnKey: 'aassignedemplid',
    columnWidth: '120px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.aassignedemplid.localeCompare(b.aassignedemplid),
  },
  {
    title: 'signform.deptid',
    columnKey: 'assigneddeptid',
    columnWidth: '40px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.assigneddeptid.localeCompare(b.assigneddeptid),
  },
  {
    title: 'signform.signUser',
    columnKey: 'assignedname',
    columnWidth: '200px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.assignedname.localeCompare(b.assignedname),
  },
  {
    title: 'signform.status',
    columnKey: 'status',
    columnWidth: '80px',
    align: 'left',
    sortFn: (a: SignPreviewList, b: SignPreviewList) => a.status.localeCompare(b.status),
  }
];
