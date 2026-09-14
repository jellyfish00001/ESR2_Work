import { TableColumnModel } from 'src/app/shared/models';
import { ExceptionDetail } from './data-item';

export const DetailTableColumn: TableColumnModel[] = [
    {
      title: 'company-code',
      columnKey: 'companyCode',
      columnWidth: '70px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) =>
        a.companyCode.localeCompare(b.companyCode),
    },
    {
      title: 'application-number',
      columnKey: 'rno',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.rno.localeCompare(b.rno),
    },
    {
      title: 'form-type-name',
      columnKey: 'formTypeName',
      columnWidth: '110px',
      align: 'left',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.formTypeName.localeCompare(b.formTypeName),
    },
    {
      title: 'applied-dept',
      columnKey: 'appliedDept',
      columnWidth: '90px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.appliedDept.localeCompare(b.appliedDept),
    },
    {
      title: 'applicant',
      columnKey: 'applicant',
      columnWidth: '100px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.applicant.localeCompare(b.applicant),
    },
    {
      title: 'applicant-name',
      columnKey: 'applicantName',
      columnWidth: '110px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.applicantName.localeCompare(b.applicantName),
    },
    {
      title: 'applied-date',
      columnKey: 'appliedDate',
      columnWidth: '90px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.appliedDate.localeCompare(b.appliedDate),
    },
    {
      title: 'reimbursement-scene',
      columnKey: 'scenarioTypeName',
      columnWidth: '140px',
      align: 'left',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.scenarioTypeName.localeCompare(b.scenarioTypeName),
    },
    {
      title: 'col.expense-attribution-department',
      columnKey: 'dept',
      columnWidth: '120px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.dept.localeCompare(b.dept),
    },
    {
      title: 'col.currency',
      columnKey: 'curr',
      columnWidth: '60px',
      align: 'center',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.curr.localeCompare(b.curr),
    },
    {
      title: 'actual-amount',
      columnKey: 'actualAmount',
      columnWidth: '110px',
      align: 'right',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.actualAmount.localeCompare(b.actualAmount),
    },
    {
      title: 'step',
      columnKey: 'step',
      columnWidth: '150px',
      align: 'left',
      sortFn: (a: ExceptionDetail, b: ExceptionDetail) => a.step.localeCompare(b.step),
    },
    ];
