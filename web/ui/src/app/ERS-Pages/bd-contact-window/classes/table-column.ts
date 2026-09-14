import { TableColumnModel } from 'src/app/shared/models';
import { contactWindowList } from './data-item';

export const contactTableColumn: TableColumnModel[] = [
  {
    title: ('module'),
    columnKey: 'module',
    columnWidth: '110px',
    align: 'center',
    customFilter: true,
    sortFn: (a: contactWindowList, b: contactWindowList) => a.module.localeCompare(b.module),
  },
  {
    title: ('companyCode'),
    columnKey: 'company',
    columnWidth: '110px',
    align: 'center',
    customFilter: true,
    sortFn: (a: contactWindowList, b: contactWindowList) => a.company.localeCompare(b.company),
  },
  {
    title: ('role'),
    columnKey: 'rolekey',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: contactWindowList, b: contactWindowList) => a.rolekey.localeCompare(b.rolekey),
  },
  {
    title: ('employee-id'),
    columnKey: 'emplid',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: contactWindowList, b: contactWindowList) => a.emplid.localeCompare(b.emplid),
  },
  {
    title: ('name'),
    columnKey: 'name',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: contactWindowList, b: contactWindowList) => a.name.localeCompare(b.name),
  },
  {
    title: ('EN-name'),
    columnKey: 'name_a',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: contactWindowList, b: contactWindowList) => a.name_a.localeCompare(b.name_a),
  },
  {
    title: ('col.remark'),
    columnKey: 'remark',
    columnWidth: '110px',
    align: 'center',
    sortFn: null,
  },
  {
    title: ('email'),
    columnKey: 'email',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: contactWindowList, b: contactWindowList) => a.email.localeCompare(b.email),
  }
];
