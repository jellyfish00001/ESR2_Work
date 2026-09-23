import { MyInvoicesComponent } from "src/app/ERS-Pages/my-invoices/my-invoices.component";

export const AccountingDetailEditableColumns: string[] = [
  'acctcode',
  'linetext',
  'asinmnt',
  'txtcode',
  'docdate',
  'postdate',
  'costcenter',
];

export const AccountingDetailAmountColumns: string[] = [
  'actamt1',
  'actamt2',
  'taxamt1',
  'taxamt2',
];

export const AccountingDetailDateColumns: string[] = [
  'docdate',
  'baslindate',
  'postdate'
];

export const AccountingDetailSelectColumns: string[] = [
  'basecurr',
  'order'
];

export const AccountingDetailAreaEditableConfig: Record<string, string[]> = {
  MX: ['actamt1', 'actamt2', 'order'],
  US: ['actamt1', 'actamt2', 'order'],
  CN: ['postkey', 'actamt1', 'actamt2', 'taxamt1', 'taxamt2', 'proficenter1'],
  TW: ['ref', 'postkey', 'actamt1', 'actamt2', 'taxamt1', 'taxamt2', 'unifycode', 'certificate'],
  SG: ['order', 'actamt1', 'actamt2', 'taxamt1', 'taxamt2'],
  MY: ['ref', 'specgl', 'actamt1', 'actamt2', 'taxamt1', 'taxamt2'],
  PH: ['actamt1', 'actamt2', 'taxamt1', 'taxamt2'],
  VN: ['actamt1', 'actamt2', 'taxamt1', 'taxamt2', 'ref1', 'ref3'],
};
