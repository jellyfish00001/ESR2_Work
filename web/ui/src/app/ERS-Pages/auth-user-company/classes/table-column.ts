import { TableColumnModel } from 'src/app/shared/models';
import { AuthUserCompany } from './data-item';

export const UserCompanyTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserCompany, b: AuthUserCompany) => a.module.localeCompare(b.module),
  },
  {
    title: 'employee-id',
    columnKey: 'userkey',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserCompany, b: AuthUserCompany) => a.userkey.localeCompare(b.userkey),
  },
  {
    title: 'module',
    columnKey: 'module',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserCompany, b: AuthUserCompany) => a.module.localeCompare(b.module),
  }
];
