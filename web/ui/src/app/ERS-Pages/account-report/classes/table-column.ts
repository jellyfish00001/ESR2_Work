import { TableColumnModel } from 'src/app/shared/models';
import { CashHeadDto } from './data-item'

export const CashCarryTableColumn: TableColumnModel[] = [
      {
        title: ('rno'),
        columnKey: 'rno',
        columnWidth: '130px',
        align: 'center',
      },{
        title: ('formname'),
        columnKey: 'formname',
        columnWidth: '130px',
        align: 'center',
      },{
        title: ('reimbursement-scene'),
        columnKey: 'scenarioTypeName',
        columnWidth: '130px',
        align: 'center',
      },{
        title: ('cuser'),
        columnKey: 'cuser',
        columnWidth: '130px',
        align: 'center',
      },
      {
        title: ('cname'),
        columnKey: 'cname',
        columnWidth: '130px',
        align: 'center',
      },
      {
        title: ('sysNo'),
        columnKey: 'sysNo',
        columnWidth: '120px',
        align: 'center',
      },
      {
        title: ('reference'),
        columnKey: 'reference',
        columnWidth: '120px',
        align: 'center',
      },
      {
        title: 'docno',
        columnKey: 'docNo',
        columnWidth: '120px',
        align: 'center',
        sortFn: (a: CashHeadDto, b: CashHeadDto) => a?.docNo?.localeCompare(b?.docNo),
      },
      {
        title: ('poststate'),
        columnKey: 'postStatus',
        columnWidth: '110px',
        align: 'center',
      },
      {
        title: ('formstate'),
        columnKey: 'formStatus',
        columnWidth: '160px',
        align: 'center',
      },
      {
        title: ('signAccount'),
        columnKey: 'acctant',
        columnWidth: '150px',
        align: 'center',
      },{
        title: ('signform.signDate'),
        columnKey: 'signtime',
        columnWidth: '150px',
        align: 'center',
        sortFn: (a: CashHeadDto, b: CashHeadDto) => {
        const tA = new Date(a?.signtime ?? 0).getTime();
        const tB = new Date(b?.signtime ?? 0).getTime();
        return tA - tB;}
      },
      {
        title: ('col-company'),
        columnKey: 'companyCode',
        columnWidth: '80px',
        align: 'center',
      },
      {
        title: ('bank'),
        columnKey: 'bank',
        columnWidth: '150px',
        align: 'center',
      },
      {
        title: ('actual-amount'),
        columnKey: 'actamt',
        columnWidth: '100px',
        align: 'center',
      },
      {
        title: ('baseCurrency'),
        columnKey: 'baseCurr',
        columnWidth: '80px',
        align: 'center',
      },
      {
        title: ('col.exchange-rate'),
        columnKey: 'rate',
        columnWidth: '120px',
        align: 'center',
      },
  ];
