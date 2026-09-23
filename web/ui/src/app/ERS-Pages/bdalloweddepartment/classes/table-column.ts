import { TableColumnModel } from 'src/app/shared/models';
import { AllowedDepartmentInfo } from './data-item';

/** BD 允許部門列表表格欄位定義 */
export const BdAllowedDepartmentTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '30%',
    align: 'center',
    sortFn: (a: AllowedDepartmentInfo, b: AllowedDepartmentInfo) =>
      a.company.localeCompare(b.company),
  },
  {
    title: 'dept-code',
    columnKey: 'deptid',
    columnWidth: '30%',
    align: 'center',
    sortFn: (a: AllowedDepartmentInfo, b: AllowedDepartmentInfo) =>
      a.deptid.localeCompare(b.deptid),
  },
  {
    title: 'dept-name',
    columnKey: 'deptname',
    columnWidth: '30%',
    align: 'center',
    sortFn: (a: AllowedDepartmentInfo, b: AllowedDepartmentInfo) =>
      a.deptname.localeCompare(b.deptname),
  },
];
