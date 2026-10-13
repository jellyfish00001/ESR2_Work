# 開立送出核准案例

## 名稱對照

| 英文檔名 | 原中文名稱 | 說明 |
|---|---|---|
| `issue-save-submit-approved.spec.ts` | 開立送出核准案例 | ISS-74 pending 再產 Stage1、ISS-76 pending API Save、ISS-83 附件關聯 RNO |

## 案例

| 編號 | Test 標題 | 步驟與斷言 |
|---|---|---|
| ISS-74 | duplicate stage1 on pending slip returns FlowOngoing | 先以正式 save/submit 建單，再重複 Stage1；回 FlowOngoing 且狀態仍 pending |
| ISS-76 | saving a pending slip returns NotEditable | 先正常建立 pending 單，再以真實 DTO 呼叫 Save；回 NotEditable 且狀態不變 |
| ISS-83 | draft attachment is stored with the generated rno | UI 選擇非機密附件並暫存；查詢 files 驗 filename/path/rno |

執行：`npm run test:case -- ISS-74 ISS-76 ISS-83`