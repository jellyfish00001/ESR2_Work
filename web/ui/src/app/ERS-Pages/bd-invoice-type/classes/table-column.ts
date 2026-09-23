import { TableColumnModel } from 'src/app/shared/models';
import { InvTypeInfo } from './data-item';

export const BDInfoTableColumn: TableColumnModel[] = [
  {
    title: 'area',
    columnKey: 'area',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) => a.invtype.localeCompare(b.area),
  },
  {
    title: 'invoice-type-code',
    columnKey: 'invtypecode',
    columnWidth: '10%',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      a.invtypecode.localeCompare(b.invtypecode),
  },
  {
    title: 'exp-invoicecategory',
    columnKey: 'invtype',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      a.invtype.localeCompare(b.invtype),
  },
  {
    title: 'col-category',
    columnKey: 'railinvtype',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      a.railinvtype.localeCompare(b.railinvtype),
  },
  {
    title: 'taxcode',
    columnKey: 'taxcode',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      (a.taxcode).localeCompare(b.taxcode),
  },
  {
    title: 'needCheckRail',
    columnKey: 'needcheckrail',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      a.invtype.localeCompare(b.railinvtype),
  },
  {
    title: 'needExistPool',
    columnKey: 'needexistpool',
    columnWidth: '',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) =>
      a.needexistpool.localeCompare(b.needexistpool),
  },
  {
    title: 'create-user',
    columnKey: 'cuser',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) => a.cuser.localeCompare(b.cuser),
  },
  {
    title: 'create-date',
    columnKey: 'cdate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) => a.cdate.localeCompare(b.cdate),
  },
  {
    title: 'update-user',
    columnKey: 'muser',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) => a.muser.localeCompare(b.muser),
  },
  {
    title: 'update-date',
    columnKey: 'mdate',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: InvTypeInfo, b: InvTypeInfo) => a.mdate.localeCompare(b.mdate),
  },
];
