import { TableColumnModel } from 'src/app/shared/models';

/**
 * 文字欄排序，與請款入賬明細表頭間距一致（有排序圖示）
 */
function byText(key: string): TableColumnModel['sortFn'] {
  return (a, b) => String(a?.[key] ?? '').localeCompare(String(b?.[key] ?? ''));
}

/**
 * 數值欄排序
 */
function byNumber(key: string): TableColumnModel['sortFn'] {
  return (a, b) => Number(a?.[key] ?? 0) - Number(b?.[key] ?? 0);
}

/**
 * 入賬明細欄位。與請款 CashCarrytable 相同的 DB 欄位沿用其顯示名稱、寬度與順序
 * 請款未顯示的欄位接在共用欄位之後
 */
export const ArCarryDetailTableColumn: TableColumnModel[] = [
  { title: 'Carry-No', columnKey: 'carryNo', columnWidth: '90px', align: 'left', sortFn: byText('carryNo') },
  { title: 'SeqNo', columnKey: 'seq', columnWidth: '70px', align: 'left', sortFn: byNumber('seq') },
  { title: 'Item', columnKey: 'carryItem', columnWidth: '60px', align: 'left', sortFn: byNumber('carryItem') },
  { title: 'Post status', columnKey: 'postStatus', columnWidth: '110px', align: 'left', sortFn: byText('postStatus') },
  { title: 'Document Number', columnKey: 'docNo', columnWidth: '160px', align: 'left', sortFn: byText('docNo') },
  { title: 'SAP error message', columnKey: 'sapMessage', columnWidth: '250px', align: 'left', sortFn: byText('sapMessage') },
  { title: 'Document Date', columnKey: 'docDate', columnWidth: '140px', align: 'left', sortFn: byText('docDate') },
  { title: 'Posting Date', columnKey: 'postDate', columnWidth: '130px', align: 'left', sortFn: byText('postDate') },
  { title: 'Company', columnKey: 'companySap', columnWidth: '90px', align: 'left', sortFn: byText('companySap') },
  { title: 'LC Currency', columnKey: 'baseCurr', columnWidth: '120px', align: 'left', sortFn: byText('baseCurr') },
  { title: 'Exchange Rate', columnKey: 'rate', columnWidth: '130px', align: 'right', sortFn: byNumber('rate') },
  { title: 'Reference', columnKey: 'ref', columnWidth: '160px', align: 'left', sortFn: byText('ref') },
  { title: 'Document Type', columnKey: 'docTyp', columnWidth: '140px', align: 'left', sortFn: byText('docTyp') },
  { title: 'Posting Key', columnKey: 'postKey', columnWidth: '110px', align: 'left', sortFn: byText('postKey') },
  { title: 'Account Number', columnKey: 'acctCode', columnWidth: '150px', align: 'right', sortFn: byText('acctCode') },
  { title: 'Special GL Indicator', columnKey: 'specGl', columnWidth: '170px', align: 'left', sortFn: byText('specGl') },
  { title: 'Amount in Document Currency', columnKey: 'actamt1', columnWidth: '230px', align: 'right', sortFn: byNumber('actamt1') },
  { title: 'Amount in Local Currency', columnKey: 'actamt2', columnWidth: '200px', align: 'right', sortFn: byNumber('actamt2') },
  { title: 'Payment Term', columnKey: 'payTerm', columnWidth: '130px', align: 'left', sortFn: byText('payTerm') },
  { title: 'Payment Method', columnKey: 'payTyp', columnWidth: '150px', align: 'left', sortFn: byText('payTyp') },
  { title: 'Base Line Date', columnKey: 'basLinDate', columnWidth: '140px', align: 'left', sortFn: byText('basLinDate') },
  { title: 'Tax Code', columnKey: 'txtCode', columnWidth: '100px', align: 'left', sortFn: byText('txtCode') },
  { title: 'Tax Base Amount', columnKey: 'taxAmt1', columnWidth: '150px', align: 'right', sortFn: byNumber('taxAmt1') },
  { title: 'LC Tax Base Amount', columnKey: 'taxAmt2', columnWidth: '170px', align: 'right', sortFn: byNumber('taxAmt2') },
  { title: 'Cost Center', columnKey: 'costCenter', columnWidth: '130px', align: 'left', sortFn: byText('costCenter') },
  { title: 'Order', columnKey: 'orderNo', columnWidth: '130px', align: 'left', sortFn: byText('orderNo') },
  { title: 'Line Text', columnKey: 'lineText', columnWidth: '300px', align: 'left', sortFn: byText('lineText') },
  { title: 'Assignment Number', columnKey: 'asinmnt', columnWidth: '170px', align: 'left', sortFn: byText('asinmnt') },
  { title: 'Profit Center', columnKey: 'profiCenter1', columnWidth: '150px', align: 'left', sortFn: byText('profiCenter1') },
  { title: 'Customer Code', columnKey: 'custerCode', columnWidth: '150px', align: 'left', sortFn: byText('custerCode') },
  { title: 'Trading Partner', columnKey: 'tradingPartner', columnWidth: '150px', align: 'left', sortFn: byText('tradingPartner') },
  { title: 'Reference 1', columnKey: 'ref1', columnWidth: '120px', align: 'left', sortFn: byText('ref1') },
  { title: 'Reference 2', columnKey: 'ref2', columnWidth: '120px', align: 'left', sortFn: byText('ref2') },
  { title: 'Reference 3', columnKey: 'ref3', columnWidth: '150px', align: 'left', sortFn: byText('ref3') },
  { title: 'Invoice Name', columnKey: 'pname', columnWidth: '160px', align: 'left', sortFn: byText('pname') },
  { title: 'Print Invoice Flag', columnKey: 'lieyi', columnWidth: '120px', align: 'center', sortFn: byText('lieyi') },
  { title: 'Charity ID', columnKey: 'zlhyd', columnWidth: '100px', align: 'left', sortFn: byText('zlhyd') },
];
