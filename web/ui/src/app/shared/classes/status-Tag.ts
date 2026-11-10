
/** Color List
 ************************
  "pink",     0
  "red",      1
  "yellow",   2
  "orange",   3
  "cyan",     4
  "green",    5
  "blue",     6
  "purple",   7
  "geekblue", 8
  "magenta",  9
  "volcano",  10
  "gold",     11
  "lime"      12
 ************************
*/

import { presetColors } from 'ng-zorro-antd/core/color';

export const RNO_STATUS_TAG_COLORS: Record<string, string> = {
  temporary: presetColors[4],                // 暫存
  pending_approval: presetColors[3],         // 簽核中
  approved: presetColors[5],                 // 已核准
  rejected: presetColors[1],                 // 駁回
  canceled: presetColors[0],                 // 取消
  posted: presetColors[6],                   // 已入賬
  confirmed_posted_approved: presetColors[8],         // 已確認入帳
  confirmed_posted_rejected: presetColors[10],         // 已確認入帳
  closed: presetColors[12],                            // 已結案
  pending_payment_approval: presetColors[6],// 待付款簽核
  payment_approved: presetColors[12],        // 付款簽核完成
  future_approval: presetColors[7],         // 未來簽核
  returned: presetColors[9],         // 返回
  invited: presetColors[0],         // 邀簽
};

export const INVOICE_TAG_COLORS: Record<string, string> = {
  unrequested: presetColors[5],         // 待請款
  recorded: presetColors[7],            // 已入賬
};

export const CashCarry_TAG_COLORS: Record<string, string> = {
  Unposted: 'default',           // 未入帳-灰色
  NoNeedPost: presetColors[4],         // 無需入帳-青色
  Posting: presetColors[3],             // 入帳中 - 橙色
  PostingFail: presetColors[1],         // 入帳失敗 - 紅色
  Posted: presetColors[5],            // 已入帳-綠色
  PostFail: presetColors[10],          // 入帳失敗 - 火山红（橘红色）
  Reversing: presetColors[3],          // 迴轉中  - 橙色
  ApprovedReversed: presetColors[8],  // 已核准迴轉-靛藍色
  Reversed: presetColors[12],           // 已迴轉-lime绿
  ChangeStatus: presetColors[5],      // 可變更狀態
};

export const ArBankStmt_TAG_COLORS: Record<string, string> = {
  unposted:  'default',           // 未開單
  posted: presetColors[5],          // 已開單
  exempt: presetColors[4],             // 無須開單
};

export const ArCheckStatus_TAG_COLORS: Record<string, string> = {
  Unpaid: 'default',              // 未繳款（表頭／明細）
  Paid: presetColors[5],          // 已繳款（表頭）
  IncorrectAmount: presetColors[3], // 金額不符（表頭；舊明細相容）
  Even: presetColors[5],          // 金額一致（明細）
  Overpaid: presetColors[4],      // 溢繳（明細）
  Shortfall: presetColors[3],     // 短缺（明細）
  Underpaid: presetColors[3],     // 舊別名→同 Shortfall
};
