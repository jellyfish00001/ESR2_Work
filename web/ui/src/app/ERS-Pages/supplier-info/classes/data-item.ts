export interface VenderInfo {
  Id: string;
  UnifyCode: string;
  VenderCode: string;
  VenderName: string;
  VendorTax: string;
  Iscarry: string;
  cuser: string;
  cdate: string;
  muser: string;
  mdate: string;
  disabled: boolean;
  PassInvalid: boolean;
  IsInvalid: boolean;
}

/**
 * 無效狀態排序權重：無效(2) > 跳過(1) > 有效(0)
 */
export function getInvalidSortWeight(vender: VenderInfo): number {
  if (!vender.IsInvalid) {
    return 0;
  }
  if (vender.PassInvalid) {
    return 1;
  }
  return 2;
}
