"""validate：檢查文件可開啟、結構與常見錯誤；可與原檔比對文字差異"""
from __future__ import annotations

import difflib
import re
import zipfile
from dataclasses import dataclass, field
from pathlib import Path

from doc_common import DocError, detect_kind, readable_copy

EXCEL_ERROR_VALUES = {"#REF!", "#DIV/0!", "#N/A", "#VALUE!", "#NAME?", "#NUM!", "#NULL!", "#SPILL!", "#CALC!"}
OOXML_EXTS = {".docx", ".docm", ".xlsx", ".xlsm", ".pptx"}
MAX_LISTED = 20
MAX_DIFF_LINES = 60


@dataclass
class ValidationReport:
    """validate 結果（status：ok／warn／error）"""

    file: str
    kind: str
    checks: list[dict] = field(default_factory=list)
    stats: dict = field(default_factory=dict)
    diff: dict | None = None

    def add(self, level: str, check: str, message: str, detail: object = None) -> None:
        """新增一筆檢查結果（level：ok／warn／error）"""
        item = {"level": level, "check": check, "message": message}
        if detail is not None:
            item["detail"] = detail
        self.checks.append(item)

    @property
    def status(self) -> str:
        """整體狀態取最嚴重等級"""
        levels = {c["level"] for c in self.checks}
        if "error" in levels:
            return "error"
        if "warn" in levels:
            return "warn"
        return "ok"

    def to_dict(self) -> dict:
        """轉成 JSON dict"""
        data = {"file": self.file, "kind": self.kind, "status": self.status, "stats": self.stats,
                "checks": self.checks}
        if self.diff is not None:
            data["diff"] = self.diff
        return data


def validate_document(src: Path, against: Path | None) -> ValidationReport:
    """執行通用檢查＋依種類的結構檢查；有 against 時附文字差異"""
    kind = detect_kind(src)
    report = ValidationReport(file=str(src), kind=kind)
    readable = readable_copy(src)

    size = readable.stat().st_size
    report.stats["bytes"] = size
    if size == 0:
        report.add("error", "size", "檔案大小為 0")
        return report

    if not _check_signature(readable, report):
        return report

    try:
        if kind == "word":
            _validate_word(readable, report)
        elif kind == "excel":
            _validate_excel(readable, report)
        elif kind == "powerpoint":
            _validate_powerpoint(readable, report)
        elif kind == "pdf":
            _validate_pdf(readable, report)
        else:
            text = readable.read_text(encoding="utf-8", errors="strict")
            report.stats["chars"] = len(text)
            report.add("ok", "open", "可用 UTF-8 讀取")
    except UnicodeDecodeError:
        report.add("error", "encoding", "不是有效 UTF-8 文字檔")
    except DocError:
        raise
    except Exception as exc:  # noqa: BLE001 — 函式庫開檔失敗即代表檔案損壞，需回報而非中斷
        report.add("error", "open", f"函式庫無法開啟：{type(exc).__name__}: {exc}")

    if against is not None:
        report.diff = _text_diff(against, src)
    return report


def _check_signature(path: Path, report: ValidationReport) -> bool:
    """檢查檔頭與 ZIP 完整性（OOXML 是 ZIP、PDF 以 %PDF 開頭）"""
    suffix = path.suffix.lower()
    with path.open("rb") as handle:
        head = handle.read(8)
    if suffix in OOXML_EXTS:
        if not head.startswith(b"PK"):
            report.add("error", "signature", "副檔名是 OOXML 但檔頭不是 ZIP（可能是舊格式改名或損壞）")
            return False
        try:
            with zipfile.ZipFile(path) as archive:
                bad_member = archive.testzip()
                if bad_member is not None:
                    report.add("error", "zip", f"ZIP 成員損壞：{bad_member}")
                    return False
                names = set(archive.namelist())
        except zipfile.BadZipFile as exc:
            report.add("error", "zip", f"ZIP 結構損壞：{exc}")
            return False
        if "[Content_Types].xml" not in names:
            report.add("error", "zip", "缺少 [Content_Types].xml")
            return False
        report.add("ok", "signature", "ZIP／OOXML 結構完整")
    elif suffix == ".pdf":
        if not head.startswith(b"%PDF"):
            report.add("error", "signature", "檔頭不是 %PDF")
            return False
        report.add("ok", "signature", "PDF 檔頭正確")
    return True


def _validate_word(path: Path, report: ValidationReport) -> None:
    """Word：可開啟、內容非空、追蹤修訂與註解提示"""
    if path.suffix.lower() not in (".docx", ".docm"):
        report.add("warn", "format", "舊格式僅檢查檔頭，建議先 convert --to docx 再驗")
        return
    from docx import Document

    document = Document(str(path))
    text_chars = sum(len(p.text) for p in document.paragraphs)
    report.stats.update({
        "paragraphs": len(document.paragraphs),
        "tables": len(document.tables),
        "inline_images": len(document.inline_shapes),
        "text_chars": text_chars,
    })
    report.add("ok", "open", "python-docx 可開啟")
    if text_chars == 0 and not document.tables:
        report.add("warn", "content", "文件沒有文字內容")

    with zipfile.ZipFile(path) as archive:
        body = archive.read("word/document.xml").decode("utf-8", errors="replace")
        has_comments = "word/comments.xml" in archive.namelist()
    revisions = len(re.findall(r"<w:(?:ins|del) ", body))
    if revisions:
        report.add("warn", "revisions", f"含 {revisions} 處追蹤修訂（交付前確認是否接受）")
    if has_comments:
        report.add("warn", "comments", "含註解")


def _validate_excel(path: Path, report: ValidationReport) -> None:
    """Excel：錯誤值、公式缺快取值、內部超連結與已定義名稱指向不存在的工作表"""
    if path.suffix.lower() not in (".xlsx", ".xlsm"):
        report.add("warn", "format", "舊格式僅檢查檔頭，建議先 convert --to xlsx 再驗")
        return
    from openpyxl import load_workbook

    formula_book = load_workbook(str(path), data_only=False)
    value_book = load_workbook(str(path), data_only=True)
    sheet_names = set(formula_book.sheetnames)
    report.stats["sheets"] = formula_book.sheetnames
    report.add("ok", "open", "openpyxl 可開啟")

    error_cells: list[str] = []
    uncached: list[str] = []
    broken_links: list[str] = []
    formula_count = 0
    for worksheet in formula_book.worksheets:
        value_sheet = value_book[worksheet.title]
        for row in worksheet.iter_rows():
            for cell in row:
                ref = f"{worksheet.title}!{cell.coordinate}"
                cached = value_sheet[cell.coordinate].value
                if isinstance(cell.value, str) and cell.value.startswith("="):
                    formula_count += 1
                    if cached is None:
                        uncached.append(ref)
                if isinstance(cached, str) and cached.strip() in EXCEL_ERROR_VALUES:
                    error_cells.append(f"{ref}={cached.strip()}")
                if cell.hyperlink is not None:
                    target_sheet = _hyperlink_sheet(cell.hyperlink)
                    if target_sheet is not None and target_sheet not in sheet_names:
                        broken_links.append(f"{ref}→{target_sheet}")

    report.stats["formulas"] = formula_count
    if error_cells:
        report.add("error", "cell-errors", f"{len(error_cells)} 個儲存格為錯誤值", error_cells[:MAX_LISTED])
    if broken_links:
        report.add("error", "hyperlinks", f"{len(broken_links)} 個內部連結指向不存在的工作表",
                   broken_links[:MAX_LISTED])
    if uncached:
        report.add("warn", "formula-cache",
                   f"{len(uncached)} 個公式沒有快取值（以函式庫存檔後未經 Excel 重算；開啟 Excel 存檔一次即可）",
                   uncached[:MAX_LISTED])

    broken_names = [name for name, defined in formula_book.defined_names.items()
                    if defined.attr_text and "#REF!" in defined.attr_text]
    if broken_names:
        report.add("error", "defined-names", "已定義名稱含 #REF!", broken_names[:MAX_LISTED])

    formula_book.close()
    value_book.close()


def _hyperlink_sheet(hyperlink) -> str | None:
    """取出內部超連結指向的工作表名；外部連結回傳 None"""
    location = hyperlink.location
    if not location and hyperlink.target and hyperlink.target.startswith("#"):
        location = hyperlink.target[1:]
    if not location or "!" not in location:
        return None
    sheet = location.rsplit("!", 1)[0]
    return sheet.strip("'").replace("''", "'")


def _validate_powerpoint(path: Path, report: ValidationReport) -> None:
    """PowerPoint：可開啟、投影片數、空白投影片"""
    if path.suffix.lower() != ".pptx":
        report.add("warn", "format", "舊格式僅檢查檔頭，建議先 convert --to pptx 再驗")
        return
    from pptx import Presentation

    presentation = Presentation(str(path))
    empty_slides: list[int] = []
    for index, slide in enumerate(presentation.slides, start=1):
        has_content = any(
            (shape.has_text_frame and shape.text_frame.text.strip()) or shape.shape_type == 13
            for shape in slide.shapes
        )
        if not has_content:
            empty_slides.append(index)
    report.stats["slides"] = len(presentation.slides)
    report.add("ok", "open", "python-pptx 可開啟")
    if len(presentation.slides) == 0:
        report.add("warn", "content", "沒有投影片")
    if empty_slides:
        report.add("warn", "empty-slides", f"{len(empty_slides)} 張投影片沒有文字或圖片", empty_slides)


def _validate_pdf(path: Path, report: ValidationReport) -> None:
    """PDF：可開啟、加密、前幾頁是否可抽文字"""
    import pymupdf

    document = pymupdf.open(str(path))
    try:
        if document.needs_pass:
            report.add("error", "encrypted", "需要密碼才能開啟")
            return
        report.stats["pages"] = document.page_count
        report.add("ok", "open", "PyMuPDF 可開啟")
        if document.is_encrypted:
            report.add("warn", "encrypted", "PDF 有加密（權限限制）")
        if document.page_count == 0:
            report.add("error", "content", "沒有頁面")
            return
        sample = range(min(3, document.page_count))
        if not any(document[i].get_text("text").strip() for i in sample):
            report.add("warn", "text-layer", "前 3 頁無文字層（可能為掃描影像，read 會抽不到字）")
    finally:
        document.close()


def _text_diff(original: Path, changed: Path) -> dict:
    """以 read 輸出的 Markdown 比對兩份文件文字差異"""
    from doc_read import read_document

    before = read_document(original).to_markdown().splitlines()
    after = read_document(changed).to_markdown().splitlines()
    lines = list(difflib.unified_diff(before[1:], after[1:], fromfile=original.name, tofile=changed.name,
                                      lineterm="", n=1))
    added = sum(1 for line in lines if line.startswith("+") and not line.startswith("+++"))
    removed = sum(1 for line in lines if line.startswith("-") and not line.startswith("---"))
    return {
        "against": str(original),
        "added_lines": added,
        "removed_lines": removed,
        "unified": lines[:MAX_DIFF_LINES],
        "truncated": len(lines) > MAX_DIFF_LINES,
    }
