"""Document Layer 共用：格式判斷、輸出目錄、外部工具偵測、錯誤型別"""
from __future__ import annotations

import json
import os
import shutil
import sys
import tempfile
from dataclasses import dataclass, field
from pathlib import Path

CURSOR_DIR = Path(__file__).resolve().parents[2]
DEFAULT_OUT_DIR = CURSOR_DIR / "temp" / "document"

KIND_BY_EXT = {
    ".docx": "word",
    ".docm": "word",
    ".doc": "word",
    ".rtf": "word",
    ".odt": "word",
    ".xlsx": "excel",
    ".xlsm": "excel",
    ".xls": "excel",
    ".ods": "excel",
    ".pptx": "powerpoint",
    ".ppt": "powerpoint",
    ".odp": "powerpoint",
    ".pdf": "pdf",
    ".md": "markdown",
    ".markdown": "markdown",
    ".html": "html",
    ".htm": "html",
    ".txt": "text",
    ".csv": "csv",
}

MODERN_EXT = {"word": ".docx", "excel": ".xlsx", "powerpoint": ".pptx"}
LEGACY_EXTS = {".doc", ".rtf", ".odt", ".xls", ".ods", ".ppt", ".odp"}

EXIT_OK = 0
EXIT_VALIDATION_ERROR = 1
EXIT_USAGE = 2
EXIT_DEPENDENCY = 3


class DocError(Exception):
    """Document Layer 可預期錯誤（帶 exit code 與建議處置）"""

    def __init__(self, message: str, exit_code: int = EXIT_USAGE, hint: str | None = None):
        super().__init__(message)
        self.exit_code = exit_code
        self.hint = hint


@dataclass
class Section:
    """讀取結果的一個區段（頁、工作表、投影片或整份內文）"""

    title: str
    content: str
    meta: dict = field(default_factory=dict)


@dataclass
class ReadResult:
    """read 子命令的結構化結果"""

    file: str
    kind: str
    sections: list[Section]
    meta: dict = field(default_factory=dict)

    def to_markdown(self) -> str:
        """轉成單一 Markdown 字串"""
        parts: list[str] = [f"# {Path(self.file).name}", ""]
        for section in self.sections:
            if section.title:
                parts.append(f"## {section.title}")
                parts.append("")
            parts.append(section.content.rstrip())
            parts.append("")
        return "\n".join(parts).rstrip() + "\n"

    def to_dict(self) -> dict:
        """轉成可 JSON 序列化的 dict"""
        return {
            "file": self.file,
            "kind": self.kind,
            "meta": self.meta,
            "sections": [{"title": s.title, "content": s.content, "meta": s.meta} for s in self.sections],
        }


def configure_stdout() -> None:
    """Windows 主控台預設 cp950，統一改 UTF-8 避免中文輸出失敗"""
    for stream in (sys.stdout, sys.stderr):
        reconfigure = getattr(stream, "reconfigure", None)
        if reconfigure is not None:
            reconfigure(encoding="utf-8", errors="replace")


def resolve_input(path_text: str) -> Path:
    """解析輸入路徑並確認存在"""
    path = Path(path_text).expanduser().resolve()
    if not path.exists():
        raise DocError(f"找不到檔案：{path}")
    if not path.is_file():
        raise DocError(f"不是檔案：{path}")
    return path


def detect_kind(path: Path) -> str:
    """依副檔名判斷文件種類"""
    kind = KIND_BY_EXT.get(path.suffix.lower())
    if kind is None:
        supported = ", ".join(sorted(KIND_BY_EXT))
        raise DocError(f"不支援的副檔名：{path.suffix}", hint=f"支援：{supported}")
    return kind


def ensure_dir(path: Path) -> Path:
    """建立目錄（已存在則略過）"""
    path.mkdir(parents=True, exist_ok=True)
    return path


def default_out_path(sub: str, src: Path, new_ext: str) -> Path:
    """預設輸出到 .cursor/temp/document/<sub>/，不寫在原檔旁"""
    return ensure_dir(DEFAULT_OUT_DIR / sub) / f"{src.stem}{new_ext}"


def guard_overwrite(dst: Path, src: Path, force: bool) -> None:
    """避免覆蓋原檔或既有檔（預設輸出目錄內允許覆蓋）"""
    if dst.resolve() == src.resolve():
        raise DocError("輸出路徑與來源相同，拒絕覆蓋原檔")
    in_default_dir = DEFAULT_OUT_DIR.resolve() in dst.resolve().parents
    if dst.exists() and not in_default_dir and not force:
        raise DocError(f"輸出檔已存在：{dst}", hint="確認要覆蓋請加 --force")


def readable_copy(path: Path) -> Path:
    """檔案被 Office／預覽鎖住時複製到暫存再讀；可直接讀則回傳原路徑"""
    try:
        with path.open("rb"):
            return path
    except PermissionError:
        work_dir = ensure_dir(CURSOR_DIR / "temp" / "office-work")
        copy_path = work_dir / f"{path.stem}.read-copy{path.suffix}"
        try:
            shutil.copy2(path, copy_path)
        except PermissionError as exc:
            raise DocError(f"檔案被鎖定且無法複製：{path}", hint="關閉 Office／Cursor 預覽後重試") from exc
        return copy_path


def make_temp_dir(prefix: str) -> Path:
    """在預設輸出目錄下建立暫存子目錄"""
    base = ensure_dir(DEFAULT_OUT_DIR / "_tmp")
    return Path(tempfile.mkdtemp(prefix=prefix, dir=base))


def find_soffice() -> str | None:
    """尋找 LibreOffice headless 執行檔"""
    found = shutil.which("soffice") or shutil.which("soffice.exe")
    if found:
        return found
    candidates = [
        Path(os.environ.get("ProgramFiles", r"C:\Program Files")) / "LibreOffice" / "program" / "soffice.exe",
        Path(os.environ.get("ProgramFiles(x86)", r"C:\Program Files (x86)")) / "LibreOffice" / "program" / "soffice.exe",
    ]
    for candidate in candidates:
        if candidate.exists():
            return str(candidate)
    return None


def find_pandoc() -> str | None:
    """尋找 Pandoc 執行檔"""
    return shutil.which("pandoc")


def has_office_com() -> bool:
    """是否可用 Microsoft Office COM（需 Windows + pywin32）"""
    if sys.platform != "win32":
        return False
    try:
        import win32com.client  # noqa: F401
    except ImportError:
        return False
    return True


def emit_json(data: object) -> None:
    """以 UTF-8 JSON 輸出到 stdout"""
    print(json.dumps(data, ensure_ascii=False, indent=2, default=str))


def parse_page_range(text: str | None, total: int, default_max: int) -> list[int]:
    """解析 1-based 頁碼範圍（如 1-3,5 或 all），回傳 0-based 索引"""
    if total <= 0:
        return []
    if not text:
        return list(range(min(total, default_max)))
    if text.strip().lower() == "all":
        return list(range(total))
    pages: set[int] = set()
    for token in text.split(","):
        token = token.strip()
        if not token:
            continue
        if "-" in token:
            start_text, end_text = token.split("-", 1)
            start = int(start_text)
            end = int(end_text)
        else:
            start = int(token)
            end = start
        for number in range(start, end + 1):
            if 1 <= number <= total:
                pages.add(number - 1)
    if not pages:
        raise DocError(f"頁碼範圍無效：{text}（總頁數 {total}）")
    return sorted(pages)


def md_escape_cell(value: object) -> str:
    """Markdown 表格儲存格跳脫"""
    if value is None:
        return ""
    text = str(value)
    text = text.replace("|", "\\|").replace("\r\n", "\n").replace("\n", "<br>")
    return text.strip()


def md_table(rows: list[list[object]]) -> str:
    """二維陣列轉 Markdown 表格（首列當表頭）"""
    if not rows:
        return ""
    width = max(len(r) for r in rows)
    if width == 0:
        return ""
    normalized = [[md_escape_cell(c) for c in r] + [""] * (width - len(r)) for r in rows]
    header = normalized[0]
    lines = [
        "| " + " | ".join(header) + " |",
        "| " + " | ".join(["---"] * width) + " |",
    ]
    for row in normalized[1:]:
        lines.append("| " + " | ".join(row) + " |")
    return "\n".join(lines)
