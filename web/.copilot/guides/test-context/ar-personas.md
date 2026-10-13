# AR Personas

> **需時才讀**；非 alwaysApply。禁帳密／連線字串。  
> **Scope**：AR Domain（線上繳款角色／權限身分）；**不**綁單一畫面。畫面級流程見 Scenario。  
> 架構：[cursor-agent-hitl-layers.md](../../records/governance/cursor-agent-hitl-layers.md) §4  
> 搭配：[ar-test-data.md](./ar-test-data.md)、[ar-submitted-scenarios.md](./ar-submitted-scenarios.md)、[ui-verify.md](../ui-verify.md)

## 共通可執行條件

| 欄位 | 預設 |
|------|------|
| Environment | DEV（本機 UI／API + DB target `dev` 優先） |
| Authentication | `SSO_REQUIRED`（既有 Browser／`pw-profile` session） |
| Role switching | `HUMAN_REQUIRED`（`/ers/auth-user-role` 換身或 SSO；見 login 停等） |
| Browser profile | `pw-profile`（`.copilot/temp/pw-profile`；可無） |
| If unavailable | `WAITING_FOR_HUMAN`（`error_class: auth`）；**不**自行填帳密 |

---

## TP-ADMIN

| 欄位 | 值 |
|------|-----|
| Role | `Admin`（`ERSConsts.UserRole`） |
| 用途 | 全模組；AR 查詢／管理可改查申請人 |
| Environment | DEV |
| Authentication | SSO_REQUIRED |
| Role switching | HUMAN_REQUIRED |
| If unavailable | WAITING_FOR_HUMAN |

預期：可開 AR 相關頁（含已申請報表等）；申請人欄可編輯（載入仍預設當前使用者）。

---

## TP-AR-FINANCE-ADMIN

| 欄位 | 值 |
|------|-----|
| Role | `AR_FinanceAdmin` |
| 用途 | AR 管理；Submitted／Approved Domain 管理角色白名單 |
| Environment | DEV |
| Authentication | SSO_REQUIRED |
| Role switching | HUMAN_REQUIRED |
| If unavailable | WAITING_FOR_HUMAN |

預期：同 Admin 之申請人可改查；AR 相關選單可見（依 menu／role_menu）。

---

## TP-AR-FINANCE

| 欄位 | 值 |
|------|-----|
| Role | `AR_Finance` |
| 用途 | AR 會計；可改查申請人（Submitted Domain `ManageRoles`） |
| Environment | DEV |
| Authentication | SSO_REQUIRED |
| Role switching | HUMAN_REQUIRED |
| If unavailable | WAITING_FOR_HUMAN |

---

## TP-APPLICANT

| 欄位 | 值 |
|------|-----|
| Role | 規格「其他角色」＝**非** `Admin`／`AR_Finance`／`AR_FinanceAdmin`（例：一般填單人或僅 `AR_Barcode` 等） |
| 用途 | 申請人欄唯讀；查詢申請人固定為當前登入工號 |
| Environment | DEV |
| Authentication | SSO_REQUIRED |
| Role switching | HUMAN_REQUIRED |
| If unavailable | WAITING_FOR_HUMAN |

預期（規格 §2.2）：申請人不可修改；公司別僅可填單公司。

---

## 換身提示（無帳密）

1. 已登入 → 需要目標 role 時請人於 `/ers/auth-user-role` 指派或切換身分後告知 Agent。  
2. 見 login／權限不足 → 立即停等，回報所需 Persona ID／rolekey。  
3. 工號僅可作本機對照註記，**不是** Persona 契約本體。
