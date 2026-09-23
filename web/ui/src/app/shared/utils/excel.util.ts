/** Excel MIME（.xls） */
export const EXCEL_MIME_XLS = 'application/vnd.ms-excel';

/** Excel MIME（.xlsx） */
export const EXCEL_MIME_XLSX =
  'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';

const EXCEL_MIME_TYPES = [EXCEL_MIME_XLS, EXCEL_MIME_XLSX];

/**
 * 判斷檔案是否為 Excel（依 MIME 或副檔名）
 */
export function isExcelFile(file: { type?: string; name?: string } | null | undefined): boolean {
  if (!file) {
    return false;
  }
  const mime = file.type || '';
  if (EXCEL_MIME_TYPES.indexOf(mime) >= 0) {
    return true;
  }
  const name = (file.name || '').toLowerCase();
  return name.endsWith('.xlsx') || name.endsWith('.xls');
}

/**
 * nz-upload 用：過濾非 Excel 檔
 */
export function filterExcelUploadFiles<T extends { type?: string; name?: string }>(
  fileList: T[]
): T[] {
  return (fileList || []).filter((f) => isExcelFile(f));
}
