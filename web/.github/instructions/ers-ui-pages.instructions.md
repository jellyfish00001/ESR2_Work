---
applyTo: "ui/src/app/ERS-Pages/**/*"
description: "ERS 業務頁面（ERS-Pages）結構與命名慣例"
---

# ERS-Pages 規則

## 目錄結構

- 主元件：`{dir}/{dir}.component.ts`（歷史例外見同目錄）
- 資料模型：`classes/data-item.ts`、`classes/table-column.ts`
- 共用子元件：`_components/`（sign-off、invoices-modal 等）
- 路由：`ERSPages-routing.module.ts`

## 繼承

多數頁面繼承 `base.component.ts`（`CommonService`、`WebApiService`、`TranslateService`）。

## 前後端對照

申請/簽核頁對照見 `.copilot/manifests/crosswalk.json`；API URL 見 `shared/const/url.const.ts`。

## 列表表格與資料映射

新增或改寫表格時適用；既有頁面未動到的表格不強制回改。

1. **欄位單一來源**：`<th>` 與 `<td>` 都由同一份 `table-column.ts` 迴圈產生，不逐欄硬寫 `<td>`；特殊欄位（連結、tag、金額）用 `ngSwitch`；`colspan` 依欄位數計算
2. **映射不原樣複製**：API 欄位名與前端 model 相同時用 spread，只覆寫需轉換的欄位；日期／金額顯示優先用 pipe
3. 同一頁多張表（主表、展開明細）寫法一致

```html
<!-- ❌ BAD：表頭跑迴圈、內容手寫，欄位順序兩處維護 -->
<th *ngFor="let column of columns">{{ column.title | translate }}</th>
<td>{{ data.company }}</td>
<td>{{ data.rno }}</td>

<!-- ✅ GOOD -->
<td *ngFor="let column of columns" [nzAlign]="column.align">
  <ng-container [ngSwitch]="column.columnKey">
    <a *ngSwitchCase="'rno'" (click)="open(data)">{{ data.rno }}</a>
    <ng-container *ngSwitchCase="'amount'">{{ data.amount | number:'1.2-2' }}</ng-container>
    <ng-container *ngSwitchDefault>{{ data[column.columnKey] }}</ng-container>
  </ng-container>
</td>
<td [attr.colspan]="columns.length + 2">…</td>
```

```typescript
// ❌ BAD：逐欄原樣複製，新增欄位漏改時靜默顯示空白
rows.map((d) => ({ rno: d.rno, docNo: d.docNo, companyCode: d.companyCode /* …數十欄 */ }));

// ✅ GOOD
rows.map((d) => ({ ...d, postDate: this.formatDate(d.postDate) }));
```

## 歷史命名例外

`rq101`、`bd002`、`CashCarrytable`、`invoiceUpload` 等—與同目錄一致，勿大範圍改名。

## God-file

`rq101`、`rq501` 等超大檔：只改相關方法，不重構全檔。
