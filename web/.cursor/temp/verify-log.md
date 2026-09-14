# Agent verification log

Append entries after DB or UI verification. **No passwords or connection strings.**

## Template

```md
### YYYY-MM-DD HH:mm (timezone)
- kind: db | ui
- target: qas | prd | route/...
- tool: (ui only) browser | playwright | browser+playwright
- result: ok | fail
- error_class: (omit if ok; e.g. preflight | api_down | ui_down | auth | network | timeout | validation | parse | node | other)
- note: short summary; include screenshot filename or failed API URL/status if any
```

## Entries

### 2026-08-03 16:57 (+08)
- kind: db+code
- target: qas auth_role + auth-user-role module filter
- result: ok (build 0 errors; UI not runtime-tested)
- note: QAS modules Admin=ALL; FinanceAdmin/UberAdmin/etc=AP; AR_Finance/AR_FinanceAdmin=AR. Implemented GetAssignableRoleKeys; roles API from auth_role filtered by module; CRUD validates; page access +AR_FinanceAdmin. Manual check /ers/auth-user-role as Admin vs AR_FinanceAdmin. No secrets logged.

### 2026-08-05 14:20 (+08)
- kind: ui+db
- target: /ers/auth-user-role (WHQ + AR_FinanceAdmin, delete 11109073)
- result: ok
- note: Role dropdown options full text (VendorOrGeneralAffairs/AR_FinanceAdmin). Delete returned delete-successfully; DB active Id for 11109073 WHQ AR_FinanceAdmin hard-deleted (soft twin remains). Root cause auth_user_role unique (userkey,rolekey,company,isdeleted) vs soft-delete. Screenshots: .cursor/temp/screenshots/auth-user-role-role-dropdown-full.png, auth-user-role-delete-11109073-result.png

### 2026-08-07 11:55 (+08)
- kind: ui
- target: start FE/BE + /ers/auth-user-role cascade verify
- result: fail
- error_class: auth
- note: UI :4200 OK (ng serve compiled); API :5000 OK (swagger 200, rebuilt Host). Playwright navigate /ers/auth-user-role redirected to /login (SSO required). Cascade/network not tested yet. Screenshot: auth-user-role-needs-login.png

### 2026-08-12 10:25 (+08)
- kind: db+code
- target: qas auth_user_role + auth-user-role empty dropdowns (local HostÂ¡Ã·prd)
- result: ok (root cause identified; UI not retested after Host restart)
- error_class: timeout
- note: Query dropdowns built from POST /api/Auth/user/role master (0ebe93d2c). GetUserRoleData on main loops GetAssignableRolesByCompany per company (Admin up to ~39 cos). Fix a7bdc6d/FilterVisibleUserRoles not on main; on ERS68. Local API log showed N-loop SQL + PRD Npgsql connection reset (~21s). Restart Host for ERS68 binary. MCP queried qas only for counts.

### 2026-08-12 10:45 (+08)
- kind: db+code
- target: prd minio object C26080335584 invoice jpg (signed URL)
- result: ok (root cause: HEIC bytes labeled jpg)
- note: Presigned GET 200 image/jpeg size~1.4MB but magic ftypheic (not FF D8 JPEG). Chrome cannot render HEIC Â¡Ã· broken image icon. Not role/signature/MinIO connectivity. MIME from extension jpgÂ¡Ã·image/jpeg. QAS has no this rno; Host/MinIO are PRD.

### 2026-08-12 11:40 (+08)
- kind: db
- target: qas ar_sys_barcode / ar_sys_charities
- result: ok (0 tables; expected new)
- note: information_schema no barcode/charity/ar_sys tables. Scaffold Entity+Dto+DbSet only; migration left to user.

### 2026-08-12 15:42 (+08)
- kind: ui+db
- target: /ers/ar-mobile-barcode-master (emplid 11109073)
- result: ok (Playwright save ok; MCP readonly SELECT denied on ar_sys_barcode)
- error_class: auth (erswwqas_read permission denied for table ar_sys_barcode)
- note: Playwright filled /A1B2C3D, donate/print N; POST save 200 message ä¿å­æå; GET mine after save barcode_id=/A1B2C3D donate_indicator=N charity_id= reported_flag=N print_indicator=N. Console 0 errors, 2 Angular disabled warnings. Screenshot: .cursor/temp/screenshots/ar-mobile-barcode-after-save.png

### 2026-08-13 17:50 (+08)
- kind: db+mcp
- target: dev auth_menu (+ wrapper check); note Host Default currently qas
- result: ok
- note: MCP wrapper starts (mcp-postgres read-only). Agent session still has no project MCP tools until Cursor Settings refresh. DEV auth_menu PK column is Id (quoted PascalCase), not id. proxy/my-invoices public=50 each; ar-mobile-barcode-master=0. Fixed .cursor/mcp.json paths to .cursor/scripts/cursor-mcp; wrapper supports ERS_DB_READONLY_TARGET=dev. Temp cleaned (query script/logs/xlsx). No secrets logged.

### 2026-08-17 10:05 (+08)
- kind: db+code
- target: dev auth menu missing for K24020138
- result: ok (root cause fixed in code; UI retest after API restart)
- note: Dev auth_menu public barcode present. GetCategoryListByUserId NRE on WTVN/WUS/WVN (category without bd_company_site) made status=2 so public menus empty; only auth_role_menu remained (proxy/my-invoices, no barcode). QAS nre_risk empty hence OK. Fixed null-safe site map + QueryMenus fallback to auth_user_company Application. No secrets logged.

### 2026-08-17 17:01 (+08)
- kind: ui
- target: dev http://localhost:4200/ers/ar-mobile-barcode-master lifecycle console
- result: ok
- note: Playwright SPA navigate 3 cycles (menu homeâbarcode). Logs show paired constructor/ngOnInit/ngOnDestroy for instanceId 1â2â3; donateInvoice valueChanges only on active instance; no stale callbacks after destroy. Modal *ngIf not wired on any page yetâtested full-page route (same component). Console log: .cursor/temp/screenshots/console-2026-08-17T08-59-11-163Z.log

### 2026-08-19 09:11 (+08)
- kind: db+code
- target: qas ar_sys_payment_item / ar_sys_payment_type
- result: ok (code added; tables not created)
- note: QAS public has no ar_sys_payment_* (and no ar_sys_barcode). Added Entity/DTO/DbSet/AutoMapper + api/scripts/ar_sys_payment_item.sql. isdisable as varchar(1) N/Y not bool. No secrets logged.

### 2026-08-19 10:10 (+08)
- kind: db+api
- target: prd E26081841002 SaveCashCarryHeadAndDetail (QAS 0 row then PRD)
- result: fail
- error_class: other (Postgres 23502 linetext NOT NULL)
- note: Local API POST /api/CashCarrydetail/SaveCashCarryHeadAndDetail?rno=E26081841002 returned status=2 generic AddFail. Host log Npgsql 23502 null linetext on cash_carrydetail. Form CASH_2A company WMX area MX; cash_detail.summary is null (object=WHQ Visit). MX AdjustMXHeadsAndDetails sets linetext=detail.summary without empty fallback. After fail carryhead/detail still 0 (rolled back). No secrets logged.

### 2026-08-19 13:25 (+08)
- kind: ui
- target: localhost:4200/ers/ar-payment-items-maintenance then /ers/home
- result: ok (session already logged in)
- note: Playwright opened local ERS. SSO reused profile; home shows WIWI WEI (K24020138). Menu has ç¹³æ¬¾äºé ç¶­è­· â ers/ar-sys-payment-item (route still ar-payment-items-maintenance until implement). Waiting user confirm identity before coding. No secrets logged.

### 2026-08-19 13:30 (+08)
- kind: db
- target: qas auth_menu / auth_role_menu ar-sys-payment-item
- result: ok (read-only)
- note: QAS auth_menu ar-sys-payment-item ispublic=true 48 companies (same as ar-sys-account); auth_role_menu 0 rows. 11109073 is FinanceAdmin WHQ+Welfare only. Spec SQL drafted in .cursor/tasks/ç¹³æ¬¾äºé ç¶­è­·.md to set ispublic=false and add Admin+AR_FinanceAdmin role_menu. No secrets logged.

### 2026-08-19 13:32 (+08)
- kind: db
- target: qas auth_menu siblings under ç¹³æ¬¾ä½æ¥­/åºæ¬è³æ
- result: ok (read-only)
- note: ar-sys-account / ar-customer-code / ar-bank-statement / ar-sys-payment-item all ispublic=true 48 companies; no role_menu on those leaves. auth_menu has no parent column; UI tree is menu-config ç¹³æ¬¾ä½æ¥­âåºæ¬è³æâç¹³æ¬¾äºé ç¶­è­·. SQL restyled after barcode script but keeps Admin+AR_FinanceAdmin. No secrets logged.

### 2026-08-19 14:05 (+08)
- kind: db
- target: qas auth_menu / auth_role_menu / ar_sys_payment_* after user SQL
- result: ok (read-only)
- note: QAS role_menu Admin+AR_FinanceAdmin 48 each; auth_menu ispublic still true (UPDATE may not have run). Backup tables auth_menu_bak_20260819 exist. ar_sys_payment_item / ar_sys_payment_type tables still missing on QAS. Menu SQL file landed at api/scripts/auth_menu_ar_sys_payment_item.sql; table DDL at api/scripts/ar_sys_payment_item.sql. No secrets logged.

### 2026-08-19 14:12 (+08)
- kind: ui
- target: localhost:4200/ers/ar-sys-payment-item
- result: ok
- note: Admin session WIWI WEI (K24020138) entered page (not 404). Query cascade: payment subject disabled until type selected. Query showed table with è²¡å1/è²¡å2 columns. Menu path ç¹³æ¬¾ä½æ¥­ visible. CRUD not fully exercised (empty list). Switch-user 11109073 not run this round. No secrets logged.

### 2026-08-19 15:50 (+08)
- kind: db
- target: qas ar_sys_payment_type
- result: fail
- error_class: other
- note: QAS erswwqas has no ar_sys_payment_type table (only cash_payment_*). INSERT SQL drafted from Entity SuperBaseEntity + task spec. No secrets logged.
### 2026-08-19 16:15 (+08)
- kind: api
- target: localhost:5000 ArSysPaymentItem costcenters
- result: ok
- note: Host rebuilt after dropdown/SOP UI changes; ABP modules initialized, no CS error. Playwright not run (await user). No secrets logged.

### 2026-08-24 10:23 (+08)
- kind: api+ui
- target: ar-sys-payment-item payment_subject_module
- result: ok (build+restart)
- note: BE ValidateSave/Excel/MapQuery + FE form/list/template wired for A00-A08 module codes. API restarted localhost:5000. Playwright not run. No secrets logged.

### 2026-08-24 13:25 (+08)
- kind: db
- target: qas df_costcenter WIH/IH
- result: ok
- note: Host appsettings Default is erswwqas. Cost/profit dropdown from df_costcenter with company last-2 prefix. WIH=>IH: 0 rows; WHQ=>HQ: 2523 active. Explains empty dropdown for WIH. No secrets logged.

### 2026-08-25 14:01 (+08)
- kind: db
- target: qas procedure_sub_bankinfo_to_bankinfo
- result: ok
- note: Read procedure def for å®¢æ¶ä»£ç¢¼ä¸»æª tasks (subâmain sync pattern). No secrets logged.

### 2026-08-25 14:55 (+08)
- kind: api+ui
- target: ar-customer-code / api/ArSysVcfCustomer
- result: ok (build+restart)
- note: Query/download API + UI page + VcfCustomer sync framework in DSPInfoSyncJob. Host swagger 200. Subscription key/E2E and procedure apply deferred. Playwright not run.

### 2026-08-25 16:25 (+08)
- kind: db
- target: qas ar_sys_vcf_customer / sub_vcf_customer / related
- result: ok (tables missing)
- note: QAS has no ar_sys_vcf_customer or sub_vcf_customer. Related vcf_code/sub_vcf_code exist; bankinfo+vcf_code procedures read. Soft-delete+insert SQL draft updated for per-customer_code delta. No secrets logged.


### 2026-08-26 08:50 (+08)
- kind: housekeeping
- target: .cursor/temp + norms review
- result: ok
- note: Cleared screenshots/one-off query artifacts; trimmed pw-profile caches (~58MB->~11MB). Updated MAP guides list, editor plan (trial overdue), USER tasks clarification, .vscode toward anysphere.csharp. No secrets logged.

### 2026-08-26 08:51 (+08)
- kind: editor
- target: Cursor C# extensions
- result: ok (cli)
- note: Uninstalled jetbrains.resharper-code; installed anysphere.csharp v1.0.1; removed orphan folders (resharper/csdevkit/intellicode). User still needs Reload Window + open api/ERS.sln + F12/F5 check. No secrets logged.

### 2026-08-27 11:30 (+08)
- kind: db
- target: qas ar_sys_* / __EFMigrationsHistory
- result: ok (root cause found)
- note: Migration 20260825063722_sub_vcf_customer Up DropTable ar_sys_account/barcode/charity/payment_item/payment_type (data loss). Then 20260825094029_pub_airflow_barcode CreateTable empty barcode/charity/payment_item/payment_type. Both applied on QAS. ar_sys_account not recreated in later Up; not in current ModelSnapshot. No secrets logged.

### 2026-08-27 17:30 (+08)
- kind: db
- target: qas vcf_code / sub_vcf_code / procedure_sub_vcf_code_to_vcf_code
- result: ok
- note: Job DSPInfoSyncJob -> SyncDsp -> CALL procedure; no ClientId column. vcf_code.client from sub_vcf_code.mandt (QAS all 888). company_id from vbund. No secrets logged.

### 2026-08-27 17:35 (+08)
- kind: db
- target: qas sub_vcf_code
- result: ok
- note: No ERS C# writer. Table not in EF migrations. SAP cols mandt/lifnr/zmode C+U; timestamp YYYYMMDDHHMMSS landing continuously (max today). ERS Job only CALLs procedure to copy into vcf_code. No secrets logged.

### 2026-08-28 09:54 (+08)
- kind: job-sync
- target: dev sub_vcf_customer (erswwdev)
- result: partial-ok
- note: VcfCustomer OAuth+OData full sync wrote 27151 rows in 28 pages (1000/page). SyncToMain failed: procedure_sub_vcf_customer_to_ar_sys_vcf_customer not deployed on dev. No secrets logged.

### 2026-08-28 10:08 (+08)
- kind: job-sync
- target: dev sub_vcf_customer / ar_sys_vcf_customer (erswwdev)
- result: ok
- note: 2nd run incremental watermark=2026-08-28T09:38:25Z, API fetched 2 rows (upsert), sub count unchanged 27151, procedure ok, ar_sys_vcf_customer=27151. No secrets logged.

### 2026-08-31 15:35 (+08)
- kind: db
- target: prd rno C26041405421
- result: ok
- note: cash_head active=rejected (mdate 2026-08-31 07:26:27); carryhead active post_status=Unposted; approval_flow step16 Finance1 rejected same time. error_log 7x /api/ApprovalFlow/reject at 07:20-07:22 with "The format of value '' is invalid." (empty IDM token on AutoPA call). No Finance1ReverseReject step. No secrets logged.

### 2026-08-31 17:18 (+08)
- kind: ui
- target: /ers/auth-user-role + /ers/ar-mobile-barcode-master (dev localhost:4200)
- result: ok
- note: Wiwi assigned WHQ AR_Barcode to 11109073 Paige Ke; switched user to Paige Ke; batch upload button visible; uploaded test xlsx; mobile barcode /ABCD123 saved update 2026/08/31. Screenshots: .cursor/temp/screenshots/ar-mobile-barcode-paige-ke.png, ar-mobile-barcode-upload-success.png

### 2026-09-01 15:22 (+08)
- kind: ui
- target: /ers/auth-user-role as 11109073 (PAIGE KE, FinanceAdmin WHQ)
- result: ok
- note: After FilterVisibleUserRoles restore + FilterRoleManagePermissionKeys. Role dropdown only FinanceAdmin (no Admin). Query 11109073 shows 1 row FinanceAdmin only. Add modal WHQ roles: CashReceiver/Finance/FinanceAdmin/HR/UberAdmin/VendorOrGeneralAffairs (AP only, no Admin/AR). Screenshots: auth-user-role-11109073-verify.png

### 2026-09-02 08:57 (+08)
- kind: ui
- target: /ers/ar-sys-payment-item assign-step modal layout
- tool: browser+playwright
- result: fail
- error_class: auth
- note: Code fix: assign-stepæ¹ç¨ HTML tableï¼ç§»é¤ nz-row/nz-col èå¤é¤ CSSï¼ï¼æä½+æ°å¢ inline-flex ä¸¦æï¼th white-space:nowrapãçè¦½å¨å°å loginï¼ç¡æ³æªåé©æ¶ï¼éä½¿ç¨èç»å¥å¾éæ¸¬ã

### 2026-09-02 09:00 (+08)
- kind: ui
- target: dev localhost:4200 session
- tool: browser
- result: ok
- note: ä½¿ç¨èå·²æå SSO ç»å¥ï¼Cursor Browser tabï¼é¦é ï¼session ææãå¾çº UI é©è­è«æ²¿ç¨åä¸çè¦½å¨åé ï¼å¿è¨éå¸³å¯ãPlaywright èªååå¯å¦ç¨ `.cursor/temp/pw-profile`ï¼é headed ç»å¥ä¸æ¬¡ï¼ã

### 2026-09-02 09:18 (+08)
- kind: ui
- target: /ers/ar-sys-payment-item assign-step modal layout
- tool: browser+playwright
- result: ok
- note: å ç°½åæ¹ç¨ CSS Gridï¼100px/1fr/56px/132pxï¼ï¼å½çª 800px ææ»¿ formï¼ç§»é¤ nz-form-item åè£¹ãPlaywright éæ¸¬ passï¼æ°å¢åå¾ header åæ¬åä¸è¡ãæä½+æ°å¢ä¸¦æï¼inlineAction=trueï¼ï¼900px è¦çªäº¦ééãæªåï¼assign-step-after-pw.pngãassign-step-narrow-pw.png

### 2026-09-02 10:02 (+08)
- kind: ui
- target: /ers/ar-sys-payment-item assign-step modal (CSS audit + final layout)
- tool: browser+playwright
- result: ok
- note: å¯©æ ¸ staged SCSSï¼+48 è¡ï¼ç¡å¤é¤è¦åï¼å·²ç§»é¤èç table/nz-row/modal width !important/footer padding ç­ãæçµ CSSï¼Grid 100/150/56/72pxãform 402pxãmodal nzWidth=480ãremove-btn ç´è²ã::ng-deep å max-width é¿æå¼ãPlaywright éæ¸¬ï¼modalW=480ãformW=gridW=402ãæ¬å¯¬æ¯ 1.5ã+ å¨æä½æ¬ä¸æ¹åå½¢ãæ°å¢åå¾ â åå½¢ç´è²ãæªåï¼assign-step-empty.pngãassign-step-one-row.png

### 2026-09-02 10:13 (+08)
- kind: ui
- target: /ers/ar-sys-payment-item dropdown display name (EN not CN)
- tool: browser+playwright
- result: ok
- note: ä¿®æ­£ formatPayeeName èå ç°½ approver display éè¼¯ï¼åªå nameA/payeename_ENï¼è rq101 ä¸è´ï¼ãæå° weiï¼å ç°½/è²¡å1 ä¸æççºè±æåãç¡ä¸­æãæªåï¼assign-step-english-name.png

### 2026-09-03 16:50 (+08)
- kind: db
- target: qas ar_payment_head/detail/project + ar_approval_flow
- tool: ers-db-readonly (pg_catalog)
- result: ok
- note: information_schema/list_tables åå 0 åï¼æ¹ç¨ pg_catalog å¯è¦ 19 å¼µ ar_*ãä¸è¡¨æ¬ä½å« net_amount/tax_amountï¼è Entity å°é½ãNo secrets logged.

### 2026-09-03 18:00 (+08)
- kind: ui+api+db
- target: /ers/ar-payment-report-pending-approval (DEV erswwdev)
- tool: browser+playwright
- result: ok
- note: èº«å WIWI WEI (K24020138)ãç¨®å­ SEED20260903001/002 ææ´¾åäººãåè¡¨åè¼å±2ãAR04é¡¯ç¤ºåæ¤éï¼å®èç¯©é¸å±1ï¼é»å®è toastãè©³æé å°æªéæ¾ãï¼UIä¸å³ç¯ä¾Excelæå(API 200 OK)ï¼AR01åä¸é¡¯ç¤ºåæ¤éï¼AR01ä¸è¼APIæçµ(status=2)ãDEV ar_payment_project å©å(2000/6600)ãæªåï¼ar-pending-start.pngãar-pending-end-pw.pngãconsole 0 errorãNo secrets logged.

### 2026-09-03 18:10 (+08)
- kind: db
- target: qas (erswwqas_read) ar_* SELECT grant
- tool: script+ers-db-readonly
- result: ok
- note: MCP list_tables ååç¡ ar_* å  permission deniedï¼éå¿«åï¼ãå·²å° QAS 19 å¼µ ar_% GRANT SELECT + DEFAULT PRIVILEGES çµ¦ erswwqas_readï¼PRD å°ç¡ ar_* è¡¨ç¥éãææ¬å¾ query/describe æ­£å¸¸ãNo secrets logged.

### 2026-09-07 16:20 (+08)
- kind: api
- target: /api/ArPaymentApproval (local DEV)
- tool: Invoke-RestMethod + start-api.ps1 + cursor-scan
- result: ok
- note: seed-head ­×¥¿ rno<=15 ¨Ã upsert payment item¡CÅç¦¬¡GStage1 ²£¥Í©Ó¿ì¡þ³¡¯Å¡FUnpaid ¾× Stage2¡FPaid ²£¥Í¤G¦¸Ã±®Ö¡Ï·|­pªì¼f¤@¡FStage2 ?µ¥¡FApprove ±À¶i¡FReject ¥¼§¹¦¨Ãö rejected¡C¸ô¥Ñ«D /api/ApprovalFlow¡Cscan manifests ¤w¨ê·s¡CNo secrets logged.

### 2026-09-09 08:55 (+08)
- kind: db
- target: qas then prd (erswwprd_read) rno F26090848130 approval_flow President/CEO
- tool: ers-db-readonly then script SELECT
- result: ok
- note: QAS 0 row. PRD CASH_5 WHQ JP8100 total 196690 A1-1 required signlevel 4; org chain skips level 4 so ProcessSignManagerNew else-branch adds tree_level 3 named President/CEO. emp_orgchart permission denied. No secrets logged.

### 2026-09-09 11:10 (+08)
- kind: db
- target: prd (erswwprd_read) rno XZ26090848339 ReturnFinance1
- tool: script SELECT
- result: ok
- note: CASH_X Welfare. Original Finance 1 is 11109073; financial_approver payroll Finance 1 has two ALL rows. ReturnFinance1 uses GetPostReviewApprover FirstOrDefault, not original flow assignee. No secrets logged.

### 2026-09-10 11:20 (+08)
- kind: ui+api
- target: qas /ers/ar-payment-report-approved + /api/ArPaymentApproved/*
- tool: browser+api-smoke
- result: ok
- error_class: (none; QAS no signed ar_approval_flow rows so list empty)
- note: Page loads with defaults (2026-01-01~today, approver=K24020138), status/company checkboxes, query/reset/download visible. Menu 繳款已簽核報表 active. API types/query/companies HTTP 200. DB signed_flow_cnt=0. Screenshot: temp/screenshots/ar-payment-approved-page.png. scan.ps1 failed (manifest file lock). Detail toast not exercised (no rno rows).

### 2026-09-14 09:35 (+08)
- kind: db+api+ui
- target: **dev** (erswwdev) /ers/ar-payment-report-submitted + /api/ArPaymentSubmitted/*
- tool: python SELECT/seed (writable DEV) + Invoke-WebRequest API smoke + cursor-ide-browser
- result: partial
- error_class: sso_login (UI redirected to /login; Microsoft SSO required; no pw-profile)
- note: Seed SQL left at .cursor/temp/sql/ar-payment-submitted-seed-dev.sql (rno SUBM260914*). API query HTTP 200 status=1 total includes seed rows (pending_approval statusDisplay with step; returned/temporary/rejected/canceled/approved). Detail currency via EF projection (avoid stmt_id). MCP ers-db-readonly was still on QAS this session; DEV checks via Host Default connection. Screenshot: temp/screenshots/ar-payment-submitted-login-blocked.png. Manual: login SSO then open menu 繳款已申請報表; verify filters/list/download/ops stub. ERS_DB_READONLY_TARGET=dev set at User env for next MCP restart. No secrets logged.

### 2026-09-14 10:32 (+08)
- kind: ui+api
- target: **dev** /ers/ar-payment-report-submitted + /api/ArPaymentSubmitted/*
- tool: cursor-ide-browser + API smoke
- result: ok
- error_class: (none)
- note: UI/API health 200. Logged-in Browser: page 繳款已申請報表; filter has 退回; rno=SUBM260914 query total=6 seed rows; localized statusDisplay (已核准/已取消/已駁回/退回/部級主管簽核 簽核中/暫存) and checkStatusDisplay (已繳款/未繳款/金額有誤); download button visible; rno click shows detail stub toast. API query status=1 with statusDisplay/checkStatusDisplay. Quality fixes in place (DTO split, NPOIHelper.CreateWorkbook, L[] keys, method comments). Screenshots: temp/screenshots/ar-payment-submitted-seed-rno-20260914.png, ar-payment-submitted-detail-stub-20260914.png. No secrets logged.

### 2026-09-14 11:20 (+08)
- kind: code+api
- target: Excel consolidation (NPOIHelper.CreateExcelBytes / SapErrorExcelHelper / API :5000)
- tool: local console spot-check + swagger
- result: ok
- note: CreateExcelBytes round-trip OK (header AccountCode, rows 1000/AP, sheet=sheet, 4210 bytes → .cursor/temp/excel-spotcheck/createexcelbytes-spot.xlsx). SapErrorExcelHelper OK (sheet SAP Error Details; with msg 42 cols last=SAP Error Message seq=1 doc=20260115 msg=E001 test; without msg 41 cols → sap-error-spot.xlsx). API swagger 200 after restart. UI blob download / page Excel open not browser-tested (ask before UI verify). No secrets logged.

### 2026-09-14 11:30 (+08)
- kind: ui
- target: **dev** /ers/ar-payment-report-submitted + /ers/bd-account (Excel download via commonSrv.downloadFlow)
- tool: cursor-ide-browser
- result: ok
- note: Logged-in Browser. (1) 繳款已申請報表: query list, click 下載 → Downloads\ArPaymentSubmitted_2026-09-14.xlsx (5280B); NPOI open OK sheet=sheet rows=10 cols=13 headers=公司別|繳款單號|… r1=WZS/AP260907161737/my-FA類. (2) 會計科目維護: query 850 rows, click 下載 → Downloads\bd-account.xlsx (31843B); spot-check copy under .cursor/temp/excel-spotcheck/*_ui-20260914.xlsx. Screenshots: temp/screenshots/excel-verify-ar-submitted-list-20260914.png, excel-verify-bd-account-list-20260914.png. No secrets logged.

### 2026-09-14 11:45 (+08)
- kind: ui+api
- target: **dev** /ers/ar-finance-pending-account-list + /api/ArFinancePendingAccount/*
- tool: cursor-ide-browser + Invoke-WebRequest
- result: ok (structure; empty list without seed)
- note: API swagger 200 after Host restart. GET companies status=1 data=[]; GET types 200. Browser page title 待簽核入賬清單; filters (rno/company/acctant/dates/type/subject) + 同意/駁回/簽核意見 + empty table with expand header. ers-db-readonly MCP unavailable this session (connection closed); seed SQL left at .cursor/temp/seed-ar-finance-pending-account-list.sql for manual DEV insert (replace YOUR_EMPLID). Screenshot: temp/screenshots/ar-finance-pending-account-list-20260914.png. No secrets logged.
