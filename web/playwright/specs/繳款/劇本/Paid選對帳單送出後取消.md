# Paid選對帳單送出後取消

> 對應：`繳款/劇本/Paid選對帳單送出後取消.spec.ts`

## 案例

- `Paid選對帳單送出後取消`

## 步驟

1. 開立 check_status=Paid，選對帳單列
2. 送出 → 已申請取消 → head=`canceled`

## 缺測資

無已繳款查詢鈕／無對帳單列 → skip。
