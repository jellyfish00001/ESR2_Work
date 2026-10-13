"""convert：格式轉換（LibreOffice headless → Office COM → Pandoc；轉 md/csv 走內建讀取）"""
from __future__ import annotations

import csv
import subprocess
from pathlib import Path

from doc_common import (
    EXIT_DEPENDENCY,
    MODERN_EXT,
    DocError,
    default_out_path,
    detect_kind,
    ensure_dir,
    find_pandoc,
    find_soffice,
    guard_overwrite,
    has_office_com,
    make_temp_dir,
    readable_copy,
)

WORD_FORMATS = {".pdf": 17, ".docx": 16, ".html": 10}
EXCEL_FORMATS = {".xlsx": 51}
POWERPOINT_FORMATS = {".pdf": 32, ".pptx": 24}
PANDOC_SOURCES = {"markdown", "html", "word"}
PANDOC_TARGETS = {".docx", ".html", ".md"}


def convert_file(src: Path, to: str, out: Path | None, engine: str, force: bool) -> Path:
    """依來源種類與目標格式選擇轉換引擎，回傳輸出路徑"""
    kind = detect_kind(src)
    target_ext = "." + to.lower().lstrip(".")
    if target_ext == ".markdown":
        target_ext = ".md"

    if target_ext == ".md" and kind != "markdown" and engine != "pandoc":
        return _convert_to_markdown(src, out, force)
    if target_ext == ".csv":
        return _convert_excel_to_csv(src, out, force)

    dst = out.resolve() if out else default_out_path("convert", src, target_ext)
    guard_overwrite(dst, src, force)
    ensure_dir(dst.parent)

    if kind == "markdown" or engine == "pandoc":
        return _convert_with_pandoc(src, dst, kind, target_ext)

    return _convert_office(src, dst, kind, target_ext, engine)


def ensure_modern_format(src: Path) -> Path:
    """舊格式（doc/xls/ppt/odt…）先轉成 OOXML 供函式庫讀取"""
    kind = detect_kind(src)
    modern_ext = MODERN_EXT.get(kind)
    if modern_ext is None or src.suffix.lower() == modern_ext:
        return src
    if src.suffix.lower() in {".docm", ".xlsm"}:
        return src
    tmp_dir = make_temp_dir("modern-")
    dst = tmp_dir / f"{src.stem}{modern_ext}"
    return _convert_office(src, dst, kind, modern_ext, "auto")


def _convert_to_markdown(src: Path, out: Path | None, force: bool) -> Path:
    """用內建 read 產生 Markdown"""
    from doc_read import read_document

    dst = out.resolve() if out else default_out_path("convert", src, ".md")
    guard_overwrite(dst, src, force)
    ensure_dir(dst.parent)
    result = read_document(src)
    dst.write_text(result.to_markdown(), encoding="utf-8")
    return dst


def _convert_excel_to_csv(src: Path, out: Path | None, force: bool) -> Path:
    """每個工作表各輸出一個 UTF-8 BOM CSV（Excel 開啟不亂碼），回傳輸出目錄"""
    if detect_kind(src) != "excel":
        raise DocError("轉 csv 僅支援 Excel 來源")
    from openpyxl import load_workbook

    modern = ensure_modern_format(src)
    out_dir = out.resolve() if out else ensure_dir(default_out_path("convert", src, "").parent / src.stem)
    ensure_dir(out_dir)
    workbook = load_workbook(readable_copy(modern), read_only=True, data_only=True)
    try:
        for sheet in workbook.worksheets:
            sheet_file = out_dir / f"{src.stem}.{_safe_name(sheet.title)}.csv"
            guard_overwrite(sheet_file, src, force)
            with sheet_file.open("w", encoding="utf-8-sig", newline="") as handle:
                writer = csv.writer(handle)
                for row in sheet.iter_rows(values_only=True):
                    writer.writerow(["" if v is None else v for v in row])
    finally:
        workbook.close()
    return out_dir


def _convert_with_pandoc(src: Path, dst: Path, kind: str, target_ext: str) -> Path:
    """Markdown／HTML／Word 之間轉換交給 Pandoc"""
    if kind not in PANDOC_SOURCES or target_ext not in PANDOC_TARGETS:
        raise DocError(f"Pandoc 不支援 {src.suffix} → {target_ext}")
    pandoc = find_pandoc()
    if pandoc is None:
        raise DocError(
            "需要 Pandoc 才能轉換 Markdown",
            exit_code=EXIT_DEPENDENCY,
            hint="安裝：winget install --id JohnMacFarlane.Pandoc；或改用 Word 開啟 HTML 後另存",
        )
    command = [pandoc, str(src), "-o", str(dst)]
    _run(command, "Pandoc")
    return dst


def _convert_office(src: Path, dst: Path, kind: str, target_ext: str, engine: str) -> Path:
    """Office 類轉換：優先 LibreOffice headless，其次 Microsoft Office COM"""
    soffice = find_soffice()
    use_libreoffice = engine == "libreoffice" or (engine == "auto" and soffice is not None)
    if use_libreoffice:
        if soffice is None:
            raise DocError("找不到 LibreOffice（soffice）", exit_code=EXIT_DEPENDENCY,
                           hint="安裝 LibreOffice 或改用 --engine office")
        return _convert_with_libreoffice(soffice, src, dst, target_ext)

    if engine in ("auto", "office"):
        if not has_office_com():
            raise DocError(
                "沒有可用的 Office 轉換引擎",
                exit_code=EXIT_DEPENDENCY,
                hint="安裝 LibreOffice，或在 Windows 安裝 Office 並 pip install pywin32",
            )
        return _convert_with_office_com(src, dst, kind, target_ext)

    raise DocError(f"未知引擎：{engine}")


def _convert_with_libreoffice(soffice: str, src: Path, dst: Path, target_ext: str) -> Path:
    """LibreOffice headless 轉檔（輸出檔名固定為來源檔名，轉完再搬到目標）"""
    tmp_dir = make_temp_dir("lo-")
    command = [soffice, "--headless", "--norestore", "--convert-to", target_ext.lstrip("."),
               "--outdir", str(tmp_dir), str(readable_copy(src))]
    _run(command, "LibreOffice")
    produced = next(tmp_dir.glob(f"*{target_ext}"), None)
    if produced is None:
        raise DocError(f"LibreOffice 未產生 {target_ext}")
    if dst.exists():
        dst.unlink()
    produced.replace(dst)
    return dst


def _convert_with_office_com(src: Path, dst: Path, kind: str, target_ext: str) -> Path:
    """Microsoft Office COM 轉檔（DispatchEx 獨立程序＋唯讀開啟，不影響使用者已開的文件）"""
    import pythoncom
    import pywintypes

    if kind == "word" or kind == "html":
        save_as = _word_save_as
    elif kind == "excel":
        save_as = _excel_save_as
    elif kind == "powerpoint":
        save_as = _powerpoint_save_as
    else:
        raise DocError(f"Office COM 不支援 {src.suffix} → {target_ext}")

    pythoncom.CoInitialize()
    try:
        for attempt in range(1, COM_ATTEMPTS + 1):
            try:
                save_as(src, dst, target_ext)
                break
            except pywintypes.com_error as exc:
                # Office 啟動期（增益集／敏感度標籤）偶發長時間忙碌，換新程序重試一次通常即可
                if exc.hresult not in COM_BUSY_HRESULTS or attempt == COM_ATTEMPTS:
                    raise DocError(f"Office COM 失敗：{exc}", hint="關閉其他 Office 視窗後重試，或安裝 LibreOffice") from exc
    finally:
        pythoncom.CoUninitialize()
    if not dst.exists():
        raise DocError(f"Office 未產生輸出：{dst}")
    return dst


def _word_save_as(src: Path, dst: Path, target_ext: str) -> None:
    """Word 另存（pdf／docx／html）"""
    file_format = WORD_FORMATS.get(target_ext)
    if file_format is None:
        raise DocError(f"Word 不支援轉成 {target_ext}")
    session = _OfficeSession("Word.Application", "WINWORD.EXE")
    try:
        app = session.start()
        _com_call(lambda: setattr(app, "Visible", False))
        _com_call(lambda: setattr(app, "DisplayAlerts", 0))
        document = _com_call(lambda: app.Documents.Open(
            str(src), ConfirmConversions=False, ReadOnly=True, AddToRecentFiles=False))
        session.opened = document
        _com_call(lambda: document.SaveAs2(str(dst), FileFormat=file_format))
    finally:
        session.close(lambda doc: doc.Close(False))


def _excel_save_as(src: Path, dst: Path, target_ext: str) -> None:
    """Excel 另存（pdf 走 ExportAsFixedFormat）"""
    file_format = EXCEL_FORMATS.get(target_ext)
    if target_ext != ".pdf" and file_format is None:
        raise DocError(f"Excel 不支援轉成 {target_ext}")
    session = _OfficeSession("Excel.Application", "EXCEL.EXE")
    try:
        app = session.start()
        _com_call(lambda: setattr(app, "Visible", False))
        _com_call(lambda: setattr(app, "DisplayAlerts", False))
        workbook = _com_call(lambda: app.Workbooks.Open(str(src), UpdateLinks=0, ReadOnly=True))
        session.opened = workbook
        if target_ext == ".pdf":
            _com_call(lambda: workbook.ExportAsFixedFormat(0, str(dst)))
        else:
            _com_call(lambda: workbook.SaveAs(str(dst), FileFormat=file_format))
    finally:
        session.close(lambda book: book.Close(False))


def _powerpoint_save_as(src: Path, dst: Path, target_ext: str) -> None:
    """PowerPoint 另存（pdf／pptx；WithWindow=False 不彈視窗）"""
    file_format = POWERPOINT_FORMATS.get(target_ext)
    if file_format is None:
        raise DocError(f"PowerPoint 不支援轉成 {target_ext}")
    session = _OfficeSession("PowerPoint.Application", "POWERPNT.EXE")
    try:
        app = session.start()
        presentation = _com_call(lambda: app.Presentations.Open(
            str(src), ReadOnly=True, Untitled=False, WithWindow=False))
        session.opened = presentation
        _com_call(lambda: presentation.SaveAs(str(dst), file_format))
    finally:
        session.close(lambda pres: pres.Close())


COM_BUSY_HRESULTS = {-2147418111, -2147417846}
COM_CALL_TIMEOUT = 60
COM_CLOSE_TIMEOUT = 10
COM_ATTEMPTS = 2


def _com_call(action, timeout: float = COM_CALL_TIMEOUT):
    """Office 忙碌（RPC_E_CALL_REJECTED／SERVERCALL_RETRYLATER）時重試，逾時才拋出"""
    import time

    import pywintypes

    deadline = time.monotonic() + timeout
    while True:
        try:
            return action()
        except pywintypes.com_error as exc:
            if exc.hresult not in COM_BUSY_HRESULTS or time.monotonic() >= deadline:
                raise
            time.sleep(0.5)


class _OfficeSession:
    """管理一次 DispatchEx 啟動的 Office 程序；關閉逾時則只結束本次新開的程序"""

    def __init__(self, prog_id: str, exe_name: str):
        self.prog_id = prog_id
        self.exe_name = exe_name
        self.app = None
        self.opened = None
        self._new_pids: set[int] = set()

    def start(self):
        """啟動 Office 並記錄新產生的程序 PID"""
        import win32com.client

        before = _pids_of(self.exe_name)
        self.app = win32com.client.DispatchEx(self.prog_id)
        self._new_pids = _pids_of(self.exe_name) - before
        return self.app

    def close(self, close_document) -> None:
        """關閉文件與程式；忙碌逾時改強制結束本次程序"""
        if self.opened is not None:
            _best_effort(lambda: close_document(self.opened))
        if self.app is not None:
            _best_effort(self.app.Quit)
        self.opened = None
        self.app = None
        _terminate(self._new_pids)


def _best_effort(action) -> None:
    """短時間重試；失敗不影響已產生的輸出"""
    import pywintypes

    try:
        _com_call(action, timeout=COM_CLOSE_TIMEOUT)
    except pywintypes.com_error:
        pass


def _pids_of(exe_name: str) -> set[int]:
    """列出指定執行檔名稱的 PID"""
    import win32api
    import win32con
    import win32process

    pids: set[int] = set()
    access = win32con.PROCESS_QUERY_INFORMATION | win32con.PROCESS_VM_READ
    for pid in win32process.EnumProcesses():
        try:
            handle = win32api.OpenProcess(access, False, pid)
        except win32api.error:
            continue
        try:
            path = win32process.GetModuleFileNameEx(handle, 0)
        except win32api.error:
            path = ""
        finally:
            win32api.CloseHandle(handle)
        if path.lower().endswith(exe_name.lower()):
            pids.add(pid)
    return pids


def _terminate(pids: set[int]) -> None:
    """等待程序自行結束，仍存活則強制結束"""
    import time

    import win32api
    import win32con

    deadline = time.monotonic() + 5
    while pids and time.monotonic() < deadline:
        if not _alive_pids(pids):
            return
        time.sleep(0.5)
    for pid in _alive_pids(pids):
        try:
            handle = win32api.OpenProcess(win32con.PROCESS_TERMINATE, False, pid)
            win32api.TerminateProcess(handle, 1)
            win32api.CloseHandle(handle)
        except win32api.error:
            pass


def _alive_pids(pids: set[int]) -> set[int]:
    """篩出仍存活的 PID"""
    import win32process

    running = set(win32process.EnumProcesses())
    return {pid for pid in pids if pid in running}


def _run(command: list[str], tool_name: str) -> None:
    """執行外部工具；逾時或非 0 結束轉成 DocError"""
    try:
        completed = subprocess.run(command, capture_output=True, text=True, timeout=300)
    except subprocess.TimeoutExpired as exc:
        raise DocError(f"{tool_name} 逾時（300 秒）") from exc
    if completed.returncode != 0:
        detail = (completed.stderr or completed.stdout or "").strip()[:500]
        raise DocError(f"{tool_name} 失敗（exit {completed.returncode}）：{detail}")


def _safe_name(text: str) -> str:
    """工作表名轉成安全檔名"""
    return "".join("_" if ch in '\\/:*?"<>|' else ch for ch in text).strip() or "sheet"
