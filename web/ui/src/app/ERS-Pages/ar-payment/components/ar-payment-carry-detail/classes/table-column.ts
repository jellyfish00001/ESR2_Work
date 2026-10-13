import { TableColumnModel } from 'src/app/shared/models';

/**
 * 入賬明細表格欄位（標題沿用入賬清單明細報表的 SAP 欄位名）
 */
export const ArCarryDetailTableColumn: TableColumnModel[] = [
  { title: 'Item', columnKey: 'item', columnWidth: '60px', align: 'center' },
  { title: 'Posting Key', columnKey: 'postKey', columnWidth: '80px', align: 'center' },
  { title: 'Account Number', columnKey: 'acctCode', columnWidth: '110px', align: 'center' },
  { title: 'Special GL Indicator', columnKey: 'specGl', columnWidth: '90px', align: 'center' },
  { title: 'Amount In Document Currency', columnKey: 'actamt1', columnWidth: '130px', align: 'right' },
  { title: 'Amount In Local Currency', columnKey: 'actamt2', columnWidth: '130px', align: 'right' },
  { title: 'Tax Base Amount', columnKey: 'taxAmt1', columnWidth: '110px', align: 'right' },
  { title: 'LC Tax Base Amount', columnKey: 'taxAmt2', columnWidth: '110px', align: 'right' },
  { title: 'Tax Code', columnKey: 'txtCode', columnWidth: '70px', align: 'center' },
  { title: 'Payment Method', columnKey: 'payTyp', columnWidth: '90px', align: 'center' },
  { title: 'Cost Center', columnKey: 'costCenter', columnWidth: '120px', align: 'center' },
  { title: 'Order', columnKey: 'orderNo', columnWidth: '120px', align: 'center' },
  { title: 'Profit Center', columnKey: 'profiCenter1', columnWidth: '120px', align: 'center' },
  { title: 'Line Text', columnKey: 'lineText', columnWidth: '240px', align: 'left' },
  { title: 'Assignment Number', columnKey: 'asinmnt', columnWidth: '160px', align: 'left' },
  { title: 'Customer Code Bill To Party', columnKey: 'custerCode', columnWidth: '120px', align: 'center' },
  { title: 'Trading Partner', columnKey: 'tradingPartner', columnWidth: '120px', align: 'center' },
  { title: 'Ref1', columnKey: 'ref1', columnWidth: '80px', align: 'center' },
  { title: 'Ref2', columnKey: 'ref2', columnWidth: '120px', align: 'center' },
  { title: 'Ref3', columnKey: 'ref3', columnWidth: '150px', align: 'center' },
];
