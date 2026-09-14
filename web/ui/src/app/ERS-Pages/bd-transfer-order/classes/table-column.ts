import { TableColumnModel } from 'src/app/shared/models';
import { BdTransferOrder } from './data-item';

const compareText = (left: string, right: string): number => {
  const a = (left ?? '').toString();
  const b = (right ?? '').toString();
  return a.localeCompare(b);
};

const compareDate = (left: Date | null | undefined, right: Date | null | undefined): number => {
  if (!left && !right) return 0;
  if (!left) return -1;
  if (!right) return 1;

  return left.getTime() - right.getTime();
};

export const BdTransferOrderTableColum: TableColumnModel[] = [
  {
    title: 'rno',
    columnKey: 'rno',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: BdTransferOrder, b: BdTransferOrder) => compareText(a.rno, b.rno),
  },
  {
    title: 'signform2.title',
    columnKey: 'signStatus',
    columnWidth: '200px',
    align: 'center',
    sortFn: (a: BdTransferOrder, b: BdTransferOrder) => compareText(a.signStatus, b.signStatus),
  },
  {
    title: 'signform.signUser',
    columnKey: 'signUser',
    columnWidth: '100px',
    align: 'center',
    sortFn: (a: BdTransferOrder, b: BdTransferOrder) => compareText(a.signUser, b.signUser),
  },
  {
    title: 'termination_DT',
    columnKey: 'termination_dt',
    columnWidth: '80px',
    align: 'center',
    sortFn: (a: BdTransferOrder, b: BdTransferOrder) => compareDate(a.termination_dt, b.termination_dt),
  },
  {
    title: 'company-code',
    columnKey: 'company',
    columnWidth: '60px',
    align: 'center',
    sortFn: (a: BdTransferOrder, b: BdTransferOrder) => compareText(a.company, b.company),
  },
]

