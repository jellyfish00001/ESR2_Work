import { TableColumnModel } from 'src/app/shared/models';

export const FileTableColumn: TableColumnModel[] = [
  {
    title: ('dictionaryName'),  //名稱
    columnKey: 'filename',
    columnWidth: '70%',
    align: 'center',
    sortFn: null
  },
  {
    title: ('category'), //類別
    columnKey: 'filetype',
    columnWidth: '30%',
    align: 'center',
    sortFn: null
  }
];
