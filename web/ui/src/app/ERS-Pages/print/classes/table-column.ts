import { TableColumnModel } from 'src/app/shared/models';
import { PrintInfo } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.rno || '').localeCompare(b.rno || ''),
  },
  {
    title: 'Document Number',
    columnKey: 'documentNo',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.documentNo || '').localeCompare(b.documentNo || ''),
  },
  {
    title: 'Post Status',
    columnKey: 'postStatus',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.postStatus || '').localeCompare(b.postStatus || ''),
  },
  {
    title: 'formcode',
    columnKey: 'formcode',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.formcode || '').localeCompare(b.formcode || ''),
  },
  {
    title: 'formname',
    columnKey: 'formname',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.formname || '').localeCompare(b.formname || ''),
  },
  {
    title: 'cuser',
    columnKey: 'cuser',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.cuser || '').localeCompare(b.cuser || ''),
  },
  {
    title: 'cname',
    columnKey: 'cname',
    columnWidth: '90px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.cname || '').localeCompare(b.cname || ''),
  },
  {
    title: 'cdate',
    columnKey: 'cdate',
    columnWidth: '110px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.cdate || '').localeCompare(b.cdate || ''),
  },
  {
    title: 'stepname',
    columnKey: 'stepname',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.stepname || '').localeCompare(b.stepname || ''),
  },
  {
    title: 'payment',
    columnKey: 'payment',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.payment || '').localeCompare(b.payment || ''),
  },
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: PrintInfo, b: PrintInfo) => (a.company || '').localeCompare(b.company || ''),
  },
];
