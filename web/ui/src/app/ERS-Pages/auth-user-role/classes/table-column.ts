import { TableColumnModel } from 'src/app/shared/models';
import { AuthUserRole } from './data-item';

export const UserRoleTableColumn: TableColumnModel[] = [
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserRole, b: AuthUserRole) => a.company.localeCompare(b.company),
  },
  {
    title: 'employee-id',
    columnKey: 'userkey',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserRole, b: AuthUserRole) => a.userkey.localeCompare(b.userkey),
  },
  {
    title: 'role',
    columnKey: 'rolekey',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: AuthUserRole, b: AuthUserRole) => (a.rolekey || '').localeCompare(b.rolekey || ''),
  }
];
