"""read：把 Word／Excel／PowerPoint／PDF／Markdown／HTML／CSV 讀成 Markdown 或 JSON"""
from __future__ import annotations

import csv
from html.parser import HTMLParser
from pathlib import Path

from doc_common import (
    DocError,
    ReadResult,
    Section,
    detect_kind,
    md_table,
    parse_page_range,
    readable_copy,
)

DEFAULT_MAX_ROWS = 200
DEFAULT_MAX_PAGES = 50


def read_document(
    src: Path,
    sheet: str | None = None,
    max_rows: int = DEFAULT_MAX_ROWS,
    pages: str | None = None,
    formulas: bool = False,
) -> ReadResult:
    """依文件種類分派讀取器"""
    from doc_convert import ensure_modern_format

    kind = detect_kind(src)
    readable = readable_copy(ensure_modern_format(src))

    if kind == "word":
        sections, meta = _read_word(readable)
    elif kind == "excel":
        sections, meta = _read_excel(readable, sheet, max_rows, formulas)
    elif kind == "powerpoint":
        sections, meta = _read_powerpoint(readable)
    elif kind == "pdf":
        sections, meta = _read_pdf(readable, pages)
    elif kind == "html":
        sections, meta = _read_html(readable)
    elif kind == "csv":
        sections, meta = _read_csv(readable, max_rows)
    else:
        text = readable.read_text(encoding="utf-8", errors="replace")
        sections, meta = [Section("", text)], {"chars": len(text)}

    return ReadResult(file=str(src), kind=kind, sections=sections, meta=meta)


def _read_word(path: Path) -> tuple[list[Section], dict]:
    """Word：依文件順序輸出段落（標題轉 #、清單轉 -）與表格"""
    from docx import Document
    from docx.table import Table

    document = Document(str(path))
    lines: list[str] = []
    table_count = 0
    for block in document.iter_inner_content():
        if isinstance(block, Table):
            table_count += 1
            lines.append(md_table(_word_table_rows(block)))
            lines.append("")
            continue
        text = block.text.strip()
        if not text:
            continue
        lines.append(_word_paragraph_prefix(block.style.name if block.style is not None else "") + text)
        lines.append("")

    image_count = len(document.inline_shapes)
    meta = {
        "paragraphs": len(document.paragraphs),
        "tables": table_count,
        "inline_images": image_count,
        "sections": len(document.sections),
    }
    return [Section("", "\n".join(lines))], meta


def _word_paragraph_prefix(style_name: str) -> str:
    """依段落樣式決定 Markdown 前綴"""
    lowered = style_name.lower()
    for token in ("heading", "標題"):
        if lowered.startswith(token):
            level_text = lowered.replace(token, "").strip()
            if level_text.isdigit():
                level = min(int(level_text) + 1, 6)
                return "#" * level + " "
            return "### "
    if lowered == "title":
        return "## "
    if "list" in lowered or "清單" in lowered:
        return "- "
    return ""


def _word_table_rows(table) -> list[list[str]]:
    """Word 表格轉二維陣列（合併儲存格只保留一次）"""
    rows: list[list[str]] = []
    for row in table.rows:
        seen: set[int] = set()
        cells: list[str] = []
        for cell in row.cells:
            cell_id = id(cell._tc)
            if cell_id in seen:
                cells.append("")
                continue
            seen.add(cell_id)
            cells.append(cell.text.strip())
        rows.append(cells)
    return rows


def _read_excel(path: Path, sheet: str | None, max_rows: int, formulas: bool) -> tuple[list[Section], dict]:
    """Excel：每個工作表一段 Markdown 表格（預設讀快取值；--formulas 讀公式）"""
    from openpyxl import load_workbook

    workbook = load_workbook(str(path), read_only=True, data_only=not formulas)
    try:
        names = workbook.sheetnames
        if sheet is not None and sheet not in names:
            raise DocError(f"找不到工作表：{sheet}", hint=f"可用：{', '.join(names)}")
        sections: list[Section] = []
        for worksheet in workbook.worksheets:
            if sheet is not None and worksheet.title != sheet:
                continue
            rows, truncated, total = _sheet_rows(worksheet, max_rows)
            content = md_table(rows) if rows else "_（空白工作表）_"
            if truncated:
                content += f"\n\n_（僅顯示前 {max_rows} 列，共 {total} 列；用 --max-rows 調整）_"
            sections.append(Section(
                f"工作表：{worksheet.title}",
                content,
                {"rows": total, "dimensions": _sheet_dimension(worksheet)},
            ))
    finally:
        workbook.close()
    return sections, {"sheets": names, "mode": "formulas" if formulas else "values"}


def _sheet_dimension(worksheet) -> str:
    """工作表範圍（唯讀模式下檔案未記錄範圍時回傳 unknown）"""
    try:
        return worksheet.calculate_dimension()
    except ValueError:
        return "unknown"


def _sheet_rows(worksheet, max_rows: int) -> tuple[list[list[object]], bool, int]:
    """取出工作表列資料，去掉尾端空欄與空列"""
    rows: list[list[object]] = []
    total = 0
    for values in worksheet.iter_rows(values_only=True):
        total += 1
        if len(rows) < max_rows:
            rows.append(list(values))
    while rows and all(v is None for v in rows[-1]):
        rows.pop()
    width = 0
    for row in rows:
        for index, value in enumerate(row):
            if value is not None:
                width = max(width, index + 1)
    trimmed = [row[:width] for row in rows]
    return trimmed, total > max_rows, total


def _read_powerpoint(path: Path) -> tuple[list[Section], dict]:
    """PowerPoint：每張投影片一段（文字框依位置排序、表格、備註）"""
    from pptx import Presentation

    presentation = Presentation(str(path))
    sections: list[Section] = []
    for index, slide in enumerate(presentation.slides, start=1):
        title = ""
        if slide.shapes.title is not None and slide.shapes.title.has_text_frame:
            title = slide.shapes.title.text_frame.text.strip()
        lines: list[str] = []
        shapes = sorted(slide.shapes, key=lambda s: ((s.top or 0), (s.left or 0)))
        for shape in shapes:
            if shape.has_text_frame:
                text = shape.text_frame.text.strip()
                if text and text != title:
                    lines.append(text)
            if getattr(shape, "has_table", False) and shape.has_table:
                rows = [[cell.text.strip() for cell in row.cells] for row in shape.table.rows]
                lines.append(md_table(rows))
        if slide.has_notes_slide:
            notes = slide.notes_slide.notes_text_frame.text.strip()
            if notes:
                lines.append(f"> 備註：{notes}")
        heading = f"投影片 {index}"
        if title:
            heading = f"{heading}：{title}"
        sections.append(Section(heading, "\n\n".join(lines) or "_（無文字）_"))
    return sections, {"slides": len(presentation.slides)}


def _read_pdf(path: Path, pages: str | None) -> tuple[list[Section], dict]:
    """PDF：逐頁抽文字（掃描檔無文字時標示）"""
    import pymupdf

    document = pymupdf.open(str(path))
    try:
        if document.needs_pass:
            raise DocError("PDF 有密碼保護，無法讀取")
        indexes = parse_page_range(pages, document.page_count, DEFAULT_MAX_PAGES)
        sections: list[Section] = []
        for index in indexes:
            text = document[index].get_text("text").strip()
            sections.append(Section(f"第 {index + 1} 頁", text or "_（此頁無可抽取文字，可能為掃描影像）_"))
        meta = {"pages": document.page_count, "read_pages": [i + 1 for i in indexes]}
    finally:
        document.close()
    return sections, meta


class _HtmlTextParser(HTMLParser):
    """簡易 HTML 轉純文字（略過 script／style）"""

    BLOCK_TAGS = {"p", "div", "br", "li", "tr", "h1", "h2", "h3", "h4", "h5", "h6", "table", "section"}

    def __init__(self) -> None:
        super().__init__()
        self.parts: list[str] = []
        self._skip = 0

    def handle_starttag(self, tag, attrs):
        """進入標籤"""
        if tag in ("script", "style"):
            self._skip += 1
        elif tag in self.BLOCK_TAGS:
            self.parts.append("\n")

    def handle_endtag(self, tag):
        """離開標籤"""
        if tag in ("script", "style") and self._skip > 0:
            self._skip -= 1

    def handle_data(self, data):
        """文字節點"""
        if self._skip == 0:
            self.parts.append(data)


def _read_html(path: Path) -> tuple[list[Section], dict]:
    """HTML：抽純文字"""
    parser = _HtmlTextParser()
    parser.feed(path.read_text(encoding="utf-8", errors="replace"))
    lines = [line.strip() for line in "".join(parser.parts).splitlines()]
    text = "\n".join(line for line in lines if line)
    return [Section("", text)], {"chars": len(text)}


def _read_csv(path: Path, max_rows: int) -> tuple[list[Section], dict]:
    """CSV：轉 Markdown 表格"""
    rows: list[list[str]] = []
    total = 0
    with path.open(encoding="utf-8-sig", errors="replace", newline="") as handle:
        for row in csv.reader(handle):
            total += 1
            if len(rows) < max_rows:
                rows.append(row)
    content = md_table(rows)
    if total > max_rows:
        content += f"\n\n_（僅顯示前 {max_rows} 列，共 {total} 列）_"
    return [Section("", content)], {"rows": total}
