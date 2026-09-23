import { TableColumnModel } from 'src/app/shared/models';
import { AccountantInfo } from './data-item';

export const BDInfoTableColumn: TableColumnModel[] = [
  {
    title: 'col.category',
    columnKey: 'category',
    columnWidth: '',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.category.localeCompare(b.category),
  },
  {
    title: 'step',
    columnKey: 'step_name',
    columnWidth: '',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.step_name.localeCompare(b.step_name),
  },
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.company.localeCompare(b.company),
  },
  {
    title: 'plant',
    columnKey: 'plant',
    columnWidth: '',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.plant.localeCompare(b.plant),
  },
  {
    title: 'approver',
    columnKey: 'emplid_level',
    columnWidth: '250px',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.approver_emplid.localeCompare(b.approver_emplid),
  },
  {
    title: 'approval-level',
    columnKey: 'signlevelLabel',
    columnWidth: '250px',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.approver_emplid.localeCompare(b.approver_emplid),
  },
  {
    title: 'update-date',
    columnKey: 'updateDate',
    columnWidth: '',
    align: 'center',
    sortFn: (a: AccountantInfo, b: AccountantInfo) => a.updateDate.localeCompare(b.updateDate),
  },

];
