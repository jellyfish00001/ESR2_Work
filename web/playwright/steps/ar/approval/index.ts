/**
 * 待簽核片段索引
 */
export {
  開啟待簽核頁,
  待簽核依單號查詢,
  待簽核點單號進入開立,
  待簽核下載分攤若可見,
  待簽核開啟上傳分攤若可見,
} from './pending';
export { 讀取單據待簽核人, 查詢單據簽核流程 } from './read-pending-approvers';
export type { 單據待簽核人 } from './read-pending-approvers';
export { 讀取繳款單狀態 } from './read-slip-status';
export {
  填寫簽核意見,
  同意簽核,
  駁回簽核,
  返回簽核,
  斷言返回鈕隱藏,
  斷言可見簽核動作鈕,
} from './approval-actions';
export {
  讀取繳款單明細虛擬帳號,
  斷言明細虛擬帳號,
  斷言開立頁可見虛擬帳號或QR,
} from './assert-detail-virtual-account';
export { 簽核流程是否含主管關, 目前待簽是否承辦關 } from './approval-step-check';
export {
  以Stub設定收款狀態,
  呼叫產生第二階段,
  呼叫產生第二階段取結果,
  以API駁回,
  以API返回,
} from './stage2-via-api';
export {
  開立送出並切至簽核人,
  待簽核點進並同意,
  斷言同意後關卡與虛擬帳號,
  連續同意至核准,
  切換至曾簽核人若可,
} from './approval-chain';
