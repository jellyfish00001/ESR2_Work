export interface AuthUserRole {
  id: string;
  userkey: string;
  rolekey: string;
  company: string;
  /** @deprecated 後端回 rolekey，保留相容舊欄位 */
  role?: string;
}
