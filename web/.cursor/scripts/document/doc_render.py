"""render：把文件逐頁輸出成 PNG，供 Agent 以圖片判讀版面"""
from __future__ import annotations

from pathlib import Path

from doc_common import (
    DEFAULT_OUT_DIR,
    DocError,
    detect_kind,
    ensure_dir,
    make_temp_dir,
    parse_page_range,
    readable_copy,
)

DEFAULT_MAX_PAGES = 5
RENDERABLE_KINDS = {"pdf", "word", "excel", "powerpoint", "html"}


def render_document(src: Path, pages: str | None, dpi: int, out_dir: Path | None, engine: str) -> dict:
    """非 PDF 先轉 PDF，再用 PyMuPDF 逐頁輸出 PNG"""
    import pymupdf

    kind = detect_kind(src)
    if kind not in RENDERABLE_KINDS:
        raise DocError(f"render 不支援 {kind}", hint="Markdown／純文字請直接 read")

    pdf_path = _as_pdf(src, kind, engine)
    target_dir = ensure_dir(out_dir.resolve() if out_dir else DEFAULT_OUT_DIR / "render" / src.stem)
    for old in target_dir.glob("page-*.png"):
        old.unlink()

    document = pymupdf.open(str(pdf_path))
    try:
        if document.needs_pass:
            raise DocError("PDF 有密碼保護，無法 render")
        indexes = parse_page_range(pages, document.page_count, DEFAULT_MAX_PAGES)
        outputs: list[str] = []
        for index in indexes:
            pixmap = document[index].get_pixmap(dpi=dpi)
            png_path = target_dir / f"page-{index + 1:03d}.png"
            pixmap.save(str(png_path))
            outputs.append(str(png_path))
        total = document.page_count
    finally:
        document.close()

    return {
        "file": str(src),
        "kind": kind,
        "pdf": str(pdf_path),
        "total_pages": total,
        "dpi": dpi,
        "images": outputs,
    }


def _as_pdf(src: Path, kind: str, engine: str) -> Path:
    """取得可 render 的 PDF 路徑（必要時轉檔到暫存目錄）"""
    if kind == "pdf":
        return readable_copy(src)
    from doc_convert import convert_file

    tmp_pdf = make_temp_dir("render-") / f"{src.stem}.pdf"
    return convert_file(src, "pdf", tmp_pdf, engine, force=True)
