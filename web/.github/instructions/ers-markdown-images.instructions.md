---
applyTo: ".copilot/tasks/**/*.md,.copilot/guides/**/*.md"
description: "Markdown 參考圖插入—固定寬度、連續圖併排"
---

# Markdown 圖片插入（規格／tasks 筆記）

適用於 `.copilot/tasks/` 等需求筆記、guides 說明中插入參考截圖。圖檔慣放 `.copilot/image/`（相對路徑依 md 所在目錄調整）

## 尺寸

| 情境 | 寫法 | 寬度 |
|------|------|------|
| **單張** | `<img … width="480" />` | **480** |
| **連續參考圖（2 張一組）** | HTML `<table>` 左右併排，每格一張 | 每張 **380** |

勿用裸 `![](...)` 不加寬度（預覽會依原圖忽大忽小、佔版面）

## 範例

單張：

```html
<img src="../image/範例.png" alt="範例" width="480" />
```

連續兩張併排：

```html
<table>
  <tr>
    <td><img src="../image/範例1.png" alt="範例1" width="380" /></td>
    <td><img src="../image/範例2.png" alt="範例2" width="380" /></td>
  </tr>
</table>
```

## 放置與命名

- 圖插在對應說明文字**之後**；檔名宜對應文中關鍵句（如 `…介面如下1.png`）
- 3 張以上連續參考圖：兩兩併排；奇數末張維持單張 `480`
- 避免破碎粗體（如 `**E**mpl**ID**`）；識別字用 `` `code` ``
