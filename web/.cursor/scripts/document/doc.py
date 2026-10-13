"""Document Layer CLI：read／convert／render／validate 統一入口

用法（於 web/ 執行）：
  python .cursor/scripts/document/doc.py read     <檔案> [--format md|json] [--out 檔案|-]
  python .cursor/scripts/document/doc.py convert  <檔案> --to pdf|docx|xlsx|pptx|html|md|csv [--out 路徑]
  python .cursor/scripts/document/doc.py render   <檔案> [--pages 1-3|all] [--dpi 110]
  python .cursor/scripts/document/doc.py validate <檔案> [--against 原檔] [--strict]
  python .cursor/scripts/document/doc.py doctor
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from doc_common import (  # noqa: E402
    DEFAULT_OUT_DIR,
    EXIT_OK,
    EXIT_USAGE,
    EXIT_VALIDATION_ERROR,
    DocError,
    configure_stdout,
    default_out_path,
    emit_json,
    find_pandoc,
    find_soffice,
    has_office_com,
    resolve_input,
)

ENGINES = ["auto", "office", "libreoffice", "pandoc"]


def main(argv: list[str] | None = None) -> int:
    """解析參數並分派子命令；可預期錯誤以 JSON 輸出到 stderr"""
    configure_stdout()
    parser = _build_parser()
    args = parser.parse_args(argv)
    try:
        return args.handler(args)
    except DocError as exc:
        error = {"error": str(exc)}
        if exc.hint:
            error["hint"] = exc.hint
        print(json.dumps(error, ensure_ascii=False), file=sys.stderr)
        return exc.exit_code


def _build_parser() -> argparse.ArgumentParser:
    """建立 argparse 子命令"""
    parser = argparse.ArgumentParser(prog="doc", description="ERS Document Layer")
    sub = parser.add_subparsers(dest="command", required=True)

    read = sub.add_parser("read", help="讀成 Markdown 或 JSON")
    read.add_argument("file")
    read.add_argument("--format", choices=["md", "json"], default="md")
    read.add_argument("--out", help=f"輸出檔；預設 {DEFAULT_OUT_DIR / 'read'}/<檔名>.md；- 代表印到 stdout")
    read.add_argument("--sheet", help="Excel 只讀指定工作表")
    read.add_argument("--max-rows", type=int, default=200, help="Excel／CSV 每表最多列數")
    read.add_argument("--pages", help="PDF 頁碼範圍，如 1-3,5 或 all（預設前 50 頁）")
    read.add_argument("--formulas", action="store_true", help="Excel 顯示公式而非快取值")
    read.set_defaults(handler=_cmd_read)

    convert = sub.add_parser("convert", help="格式轉換")
    convert.add_argument("file")
    convert.add_argument("--to", required=True, help="pdf|docx|xlsx|pptx|html|md|csv")
    convert.add_argument("--out", help=f"輸出路徑；預設 {DEFAULT_OUT_DIR / 'convert'}")
    convert.add_argument("--engine", choices=ENGINES, default="auto")
    convert.add_argument("--force", action="store_true", help="允許覆蓋預設目錄以外的既有檔")
    convert.set_defaults(handler=_cmd_convert)

    render = sub.add_parser("render", help="逐頁輸出 PNG 供目視檢查")
    render.add_argument("file")
    render.add_argument("--pages", help="頁碼範圍，如 1-3 或 all（預設前 5 頁）")
    render.add_argument("--dpi", type=int, default=110)
    render.add_argument("--out-dir", help=f"輸出目錄；預設 {DEFAULT_OUT_DIR / 'render'}/<檔名>")
    render.add_argument("--engine", choices=ENGINES[:3], default="auto")
    render.set_defaults(handler=_cmd_render)

    validate = sub.add_parser("validate", help="結構與常見錯誤檢查")
    validate.add_argument("file")
    validate.add_argument("--against", help="與原檔比對文字差異（確認只改了預期範圍）")
    validate.add_argument("--strict", action="store_true", help="warn 也視為失敗（exit 1）")
    validate.set_defaults(handler=_cmd_validate)

    doctor = sub.add_parser("doctor", help="檢查可用引擎與套件")
    doctor.set_defaults(handler=_cmd_doctor)
    return parser


def _cmd_read(args: argparse.Namespace) -> int:
    """read 子命令"""
    from doc_read import read_document

    result = read_document(
        resolve_input(args.file),
        sheet=args.sheet,
        max_rows=args.max_rows,
        pages=args.pages,
        formulas=args.formulas,
    )
    if args.format == "json":
        output = json.dumps(result.to_dict(), ensure_ascii=False, indent=2, default=str)
        ext = ".json"
    else:
        output = result.to_markdown()
        ext = ".md"
    if args.out == "-":
        print(output)
        return EXIT_OK

    # 預設寫檔：Windows 主控台常以 cp950 解碼 stdout，中文內容改由讀檔取得才不會亂碼
    src = Path(result.file)
    out_path = Path(args.out).resolve() if args.out else default_out_path("read", src, ext)
    out_path.parent.mkdir(parents=True, exist_ok=True)
    out_path.write_text(output, encoding="utf-8")
    emit_json({"file": args.file, "out": str(out_path), "sections": len(result.sections), "meta": result.meta})
    return EXIT_OK


def _cmd_convert(args: argparse.Namespace) -> int:
    """convert 子命令"""
    from doc_convert import convert_file

    out = Path(args.out) if args.out else None
    produced = convert_file(resolve_input(args.file), args.to, out, args.engine, args.force)
    emit_json({"file": args.file, "to": args.to, "out": str(produced)})
    return EXIT_OK


def _cmd_render(args: argparse.Namespace) -> int:
    """render 子命令"""
    from doc_render import render_document

    out_dir = Path(args.out_dir) if args.out_dir else None
    emit_json(render_document(resolve_input(args.file), args.pages, args.dpi, out_dir, args.engine))
    return EXIT_OK


def _cmd_validate(args: argparse.Namespace) -> int:
    """validate 子命令；error 時 exit 1，--strict 下 warn 也 exit 1"""
    from doc_validate import validate_document

    against = resolve_input(args.against) if args.against else None
    src = resolve_input(args.file)
    report = validate_document(src, against)
    data = report.to_dict()
    report_path = default_out_path("validate", src, ".json")
    report_path.write_text(json.dumps(data, ensure_ascii=False, indent=2, default=str), encoding="utf-8")
    data["report"] = str(report_path)
    emit_json(data)
    if report.status == "error":
        return EXIT_VALIDATION_ERROR
    if args.strict and report.status == "warn":
        return EXIT_VALIDATION_ERROR
    return EXIT_OK


def _cmd_doctor(_: argparse.Namespace) -> int:
    """列出引擎與 Python 套件可用狀態"""
    import importlib.util

    modules = {"python-docx": "docx", "openpyxl": "openpyxl", "python-pptx": "pptx", "PyMuPDF": "pymupdf",
               "pywin32": "win32com"}
    packages = {name: importlib.util.find_spec(module) is not None for name, module in modules.items()}
    emit_json({
        "python": sys.version.split()[0],
        "packages": packages,
        "engines": {
            "office_com": has_office_com(),
            "libreoffice": find_soffice(),
            "pandoc": find_pandoc(),
        },
        "out_dir": str(DEFAULT_OUT_DIR),
    })
    missing = [name for name, ok in packages.items() if not ok and name != "pywin32"]
    if missing:
        return EXIT_USAGE
    return EXIT_OK


if __name__ == "__main__":
    sys.exit(main())
