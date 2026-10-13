import { formatDetailDate, toDetailItem, toFormStatusLabel } from './detail-mapper';
import { AccountReportDetailTableColumn } from './table-column';

describe('ar-account-report detail-mapper', () => {
  const dto = {
    carryNo: '0000183',
    seq: 1,
    item: 2,
    rno: '202610050000182',
    docNo: null,
    docDate: '2026-10-05T15:25:51.67',
    postDate: null,
    companySap: 'L600',
    baseCurr: 'NTD',
    rate: 1,
    ref: null,
    docHead: '202610050000182',
    docTyp: 'DR',
    postKey: '50',
    acctCode: '71260000',
    actamt2: '1000.00',
    actamt1: '1000.00',
    taxAmt1: null,
    costCenter: 'HQMLLF00',
    lineText: 'AGENT-TEST N5 39595',
    carryItem: 1,
    pstItem: 2,
    ref1: '1',
    ref2: '10050000182',
    ref3: '202610050000182',
    mtrlDiv: null,
    formCode: 'CASH_AR',
    stat: 'Y',
    acctant: '9904208',
    company: 'WHQ'
  };

  it('讀取 API camelCase 鍵並帶出值', () => {
    const item = toDetailItem(dto);
    expect(item.carryNo).toBe('0000183');
    expect(item.seq).toBe(1);
    expect(item.item).toBe(2);
    expect(item.rno).toBe('202610050000182');
    expect(item.companySap).toBe('L600');
    expect(item.baseCurr).toBe('NTD');
    expect(item.rate).toBe('1');
    expect(item.postKey).toBe('50');
    expect(item.acctCode).toBe('71260000');
    expect(item.actamt1).toBe('1000.00');
    expect(item.costCenter).toBe('HQMLLF00');
    expect(item.lineText).toBe('AGENT-TEST N5 39595');
  });

  it('帶出補充業務欄位，空值為空字串', () => {
    const item = toDetailItem(dto);
    expect(item.carryItem).toBe(1);
    expect(item.pstItem).toBe(2);
    expect(item.ref1).toBe('1');
    expect(item.ref2).toBe('10050000182');
    expect(item.ref3).toBe('202610050000182');
    expect(item.formCode).toBe('CASH_AR');
    expect(item.stat).toBe('Y');
    expect(item.acctant).toBe('9904208');
    expect(item.company).toBe('WHQ');
    expect(item.mtrlDiv).toBe('');
    expect(item.tradingPartner).toBe('');
  });

  it('識別欄位排在明細欄位最前面', () => {
    const leadingKeys = AccountReportDetailTableColumn.slice(0, 5).map((column) => column.columnKey);
    expect(leadingKeys).toEqual(['carryNo', 'carryItem', 'seq', 'item', 'pstItem']);
  });

  it('日期格式化為 yyyy-MM-dd，空值為空字串', () => {
    const item = toDetailItem(dto);
    expect(item.docDate).toBe('2026-10-05');
    expect(item.postDate).toBe('');
    expect(item.docNo).toBe('');
    expect(item.taxAmt1).toBe('');
    expect(formatDetailDate('not-a-date')).toBe('');
    expect(formatDetailDate(undefined)).toBe('');
  });

  it('PascalCase 或舊鍵名不會被誤讀', () => {
    const item = toDetailItem({ Rno: 'X', rNo: 'Y', companyCode: 'Z' });
    expect(item.rno).toBe('');
    expect(item.companySap).toBe('');
  });

  it('null 輸入回傳全空列', () => {
    const item = toDetailItem(null);
    expect(item.rno).toBe('');
    expect(item.seq).toBeNull();
  });

  it('明細欄位 columnKey 都存在於映射結果', () => {
    const item = toDetailItem(dto) as any;
    AccountReportDetailTableColumn.forEach((column) => {
      expect(Object.prototype.hasOwnProperty.call(item, column.columnKey))
        .withContext(column.columnKey)
        .toBeTrue();
    });
  });

  it('表單狀態轉多語系標籤，未知回原值', () => {
    const translate = (key: string) => `T:${key}`;
    expect(toFormStatusLabel('approved', translate)).toBe('T:approved');
    expect(toFormStatusLabel('pending_approval', translate)).toBe('T:signing');
    expect(toFormStatusLabel('unknown_status', translate)).toBe('unknown_status');
    expect(toFormStatusLabel('', translate)).toBe('');
    expect(toFormStatusLabel(null, translate)).toBe('');
  });
});
