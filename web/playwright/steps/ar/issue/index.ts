/**
 * 開立步驟片段索引（供其他領域劇本 import）
 */
export { 開啟開立頁, 開啟既有開立頁 } from './open-issue-page';
export { 填寫開立表頭 } from './fill-issue-header';
export { 挑選含承辦之開立表頭 } from './pick-header-with-handler';
export { 讀取開立事項選項, 選取開立事項 } from './select-payment-item';
export type { PaymentOption } from './select-payment-item';
export { 新增一筆明細 } from './add-detail-line';
export { 暫存開立 } from './save-draft';
export { 送出開立 } from './submit-issue';
export {
  斷言開立表頭必填標示,
  斷言載具區域可見,
  斷言繳款對象可編輯,
  斷言未填表頭暫存應失敗,
} from './assert-issue-spec-fields';
export { 點暫存應失敗 } from './click-save-should-fail';
export { 逐步必填暫存阻擋 } from './stepwise-required-save-blocked';
export { 斷言事項長度上限 } from './assert-subject-max-length';
export { 斷言送出無明細應阻擋 } from './assert-submit-without-detail-blocked';
export { 斷言明細必填確認應失敗 } from './assert-detail-required-fails';
export { 斷言簽核意見長度上限 } from './assert-comment-max-length';
export { 開立客戶代碼關鍵字搜尋 } from './customer-server-search';
