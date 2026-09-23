import { TableColumnModel } from 'src/app/shared/models';
import { FormatService } from 'src/app/shared/service/format.service';
import { ArApproverInfo } from './data-item';

export const arApproverTableColumn: TableColumnModel[] = [
{
    title: 'col.category',
    columnKey: 'category',
    columnWidth: '140px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.category || '').localeCompare(b.category || ''),
  },
  {
    title: 'step',
    columnKey: 'step_name',
    columnWidth: '170px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.step_name || '').localeCompare(b.step_name || ''),
  },
  {
    title: 'company',
    columnKey: 'company',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.company || '').localeCompare(b.company || ''),
  },
  {
    title: 'plant',
    columnKey: 'plant',
    columnWidth: '120px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.plant || '').localeCompare(b.plant || ''),
  },
  {
    title: 'approver',
    columnKey: 'approver',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.approver || '').localeCompare(b.approver || ''),
  },
  {
    title: 'approval-level',
    columnKey: 'signlevel',
    columnWidth: '130px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.signlevel || '').localeCompare(b.signlevel || ''),
  },
  {
    title: 'update-date',
    columnKey: 'mdate',
    columnWidth: '150px',
    align: 'center',
    sortFn: (a: ArApproverInfo, b: ArApproverInfo) => (a.mdate || '').localeCompare(b.mdate || ''),
    formatter: FormatService.formatDateTime
  },
];
