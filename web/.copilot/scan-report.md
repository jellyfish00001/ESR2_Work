# ERS Cursor Scan Report

Generated: 2026-09-17 11:58:14

Human map: [MAP.md](MAP.md) | Agent entry: [AGENTS.md](AGENTS.md) | Manifests: [manifests/README.md](manifests/README.md)

## Summary

| Item | Count |
|------|-------|
| UI pages (ERS-Pages dirs) | 82 |
| Crosswalk entries | 13 |
| API controllers | 74 |
| Controllers with DomainService file | 56 |
| God files (>= 1500 lines) | 22 |
| Shared components | 22 |

## UI pages by category

| Category | Count |
|----------|-------|
| base-data | 17 |
| finance | 17 |
| other | 18 |
| report | 6 |
| requisition | 24 |

## Shared components by layer

| Layer | Count |
|-------|-------|
| atoms | 10 |
| common | 9 |
| molecules | 3 |

## Hands / eyes (MCP)

| Need | MCP id | Guide |
|------|--------|-------|
| DB / rno check | `ers-db-readonly` | [guides/db-readonly.md](guides/db-readonly.md) |
| UI screenshot / verify | health check ??`cursor-ide-browser` + `ers-playwright` | [guides/ui-verify.md](guides/ui-verify.md) |
| Angular CLI docs | `angular-cli` | scripts/cursor-mcp |
| Library docs | `context7` | - |

Env split: [guides/environment-parameters.md](guides/environment-parameters.md)

## God Files (top 15)

| Lines | Path |
|-------|------|
| 7056 | api/src/ERS.Domain/DomainServices/ApprovalFlowDomainService.cs |
| 5185 | ui/src/app/ERS-Pages/rq101/rq101.component.ts |
| 3628 | ui/src/app/ERS-Pages/rq501/rq501.component.ts |
| 3495 | ui/src/app/ERS-Pages/rq201a/rq201a-form/rq201a-form.component.ts |
| 3339 | api/src/ERS.Domain/DomainServices/CashCarryHeadDetailDomainService.cs |
| 3157 | ui/src/app/ERS-Pages/rq201/rq201.component.ts |
| 2926 | api/src/ERS.Domain/DomainServices/AccountDomainService.cs |
| 2901 | api/src/ERS.Domain/DomainServices/InvoiceDomainService.cs |
| 2630 | ui/src/app/ERS-Pages/rq701/rq701.component.ts |
| 2496 | api/src/ERS.Domain/DomainServices/PrintDomainService.cs |
| 2420 | api/src/ERS.Domain/DomainServices/PaymentDomainService.cs |
| 2408 | api/src/ERS.Domain/DomainServices/MobileSignSyncDomainService.cs |
| 2223 | api/src/ERS.Domain/DomainServices/UberDomainService.cs |
| 2187 | api/src/ERS.Domain/DomainServices/ReportDomainService.cs |
| 2165 | api/src/ERS.Domain/DomainServices/MailDomainService.cs |

## Crosswalk (rq / sign / cashcarry)

| Page | UI | Controller | Domain |
|------|-----|------------|--------|
| bd002 | ui/src/app/ERS-Pages/bd002/bd002.component.ts | FinReviewController | FinApproverDomainService |
| cashcarry | ui/src/app/shared/components/common/CashCarrytable/CashCarrytable.component.ts | CashCarrydetailController | CashCarryDetailDomainService, CashCarryHeadDetailDomainService |
| rq101 | ui/src/app/ERS-Pages/rq101/rq101.component.ts | Cash1Controller | Cash1DomainService |
| rq104 | ui/src/app/ERS-Pages/rq104/rq104.component.ts | CashController, ApprovalFlowController, ApplicationController | ApplicationDomainService, ApprovalFlowDomainService, CashCarryDetailDomainService |
| rq201 | ui/src/app/ERS-Pages/rq201/rq201.component.ts | Cash2Controller | Cash2DomainService |
| rq201a | ui/src/app/ERS-Pages/rq201a/rq201a.component.ts | Cash2aController | Cash2aDomainService |
| rq204 | ui/src/app/ERS-Pages/rq204/rq204.component.ts | ApprovalFlowController, CashController | ApprovalFlowDomainService |
| rq401 | ui/src/app/ERS-Pages/rq401/rq401.component.ts | Cash3Controller | Cash3DomainService |
| rq401a | ui/src/app/ERS-Pages/rq401a/rq401a.component.ts | Cash3aController | Cash3aDomainService |
| rq501 | ui/src/app/ERS-Pages/rq501/rq501.component.ts | Cash4Controller | Cash4DomainService |
| rq601 | ui/src/app/ERS-Pages/rq601/rq601.component.ts | Cash6Controller | Cash6DomainService |
| rq701 | ui/src/app/ERS-Pages/rq701/rq701.component.ts | CashXController | CashXDomainService |
| rq801 | ui/src/app/ERS-Pages/rq801/rq801.component.ts | Cash5Controller | Cash5DomainService |

## UI pages (all ERS-Pages)

| pageId | route | category | lines | BaseComponent | path |
|--------|-------|----------|-------|---------------|------|
| bd002 | bd002 | base-data | 492 | N | ui/src/app/ERS-Pages/bd002/bd002.component.ts |
| bd003 | bd003 | base-data | 322 | N | ui/src/app/ERS-Pages/bd003/bd003.component.ts |
| bd004 | bd004 | base-data | 387 | N | ui/src/app/ERS-Pages/bd004/bd004.component.ts |
| bd009 | bd009 | base-data | 211 | N | ui/src/app/ERS-Pages/bd009/bd009.component.ts |
| bd-account | bd-account | base-data | 292 | N | ui/src/app/ERS-Pages/bd-account/bd-account.component.ts |
| bdalloweddepartment | - | base-data | 326 | N | ui/src/app/ERS-Pages/bdalloweddepartment/bdalloweddepartment.component.ts |
| bdCompanyCategory | - | base-data | 447 | N | ui/src/app/ERS-Pages/bdCompanyCategory/bdCompanyCategory.component.ts |
| bd-contact-window | bd-contact-window | base-data | 98 | Y | ui/src/app/ERS-Pages/bd-contact-window/bd-contact-window.component.ts |
| bd-customer-nickname | bd-customer-nickname | base-data | 274 | N | ui/src/app/ERS-Pages/bd-customer-nickname/bd-customer-nickname.component.ts |
| bdexpensedept | - | base-data | 367 | N | ui/src/app/ERS-Pages/bdexpensedept/bdexpensedept.component.ts |
| bd-expense-senario | bd-expense-senario | base-data | 947 | N | ui/src/app/ERS-Pages/bd-expense-senario/bd-expense-senario.component.ts |
| bd-invoice-rail | bd-invoice-rail | base-data | 458 | N | ui/src/app/ERS-Pages/bd-invoice-rail/bd-invoice-rail.component.ts |
| bd-invoice-type | bd-invoice-type | base-data | 385 | N | ui/src/app/ERS-Pages/bd-invoice-type/bd-invoice-type.component.ts |
| bdsignlevel | - | base-data | 507 | N | ui/src/app/ERS-Pages/bdsignlevel/bdsignlevel.component.ts |
| bd-ticket-rail | bd-ticket-rail | base-data | 356 | N | ui/src/app/ERS-Pages/bd-ticket-rail/bd-ticket-rail.component.ts |
| bd-transfer-order | bd-transfer-order | base-data | 237 | Y | ui/src/app/ERS-Pages/bd-transfer-order/bd-transfer-order.component.ts |
| bdvirtualdepartment | - | base-data | 362 | N | ui/src/app/ERS-Pages/bdvirtualdepartment/bdvirtualdepartment.component.ts |
| account-report | account-report | finance | 836 | Y | ui/src/app/ERS-Pages/account-report/account-report.component.ts |
| advance-payment-detail | advance-payment-detail | finance | 316 | N | ui/src/app/ERS-Pages/advance-payment-detail/advance-payment-detail.component.ts |
| ar-account-report | ar-account-report | finance | 520 | Y | ui/src/app/ERS-Pages/ar-account-report/ar-account-report.component.ts |
| ar-finance-pending-account-list | ar-finance-pending-account-list | finance | 432 | Y | ui/src/app/ERS-Pages/ar-finance-pending-account-list/ar-finance-pending-account-list.component.ts |
| ar-finance-pending-reverse-list | ar-finance-pending-reverse-list | finance | 434 | Y | ui/src/app/ERS-Pages/ar-finance-pending-reverse-list/ar-finance-pending-reverse-list.component.ts |
| ar-payment-item | - | finance | 1250 | Y | ui/src/app/ERS-Pages/ar-payment-item/ar-payment-item.component.ts |
| ar-payment-report-approved | ar-payment-report-approved | finance | 365 | Y | ui/src/app/ERS-Pages/ar-payment-report-approved/ar-payment-report-approved.component.ts |
| ar-payment-report-pending-approval | ar-payment-report-pending-approval | finance | 298 | Y | ui/src/app/ERS-Pages/ar-payment-report-pending-approval/ar-payment-report-pending-approval.component.ts |
| ar-payment-report-submitted | ar-payment-report-submitted | finance | 401 | Y | ui/src/app/ERS-Pages/ar-payment-report-submitted/ar-payment-report-submitted.component.ts |
| ar-sys-account | ar-sys-account | finance | 216 | Y | ui/src/app/ERS-Pages/ar-sys-account/ar-sys-account.component.ts |
| finance-advance-payment-clearance | finance-advance-payment-clearance | finance | 424 | N | ui/src/app/ERS-Pages/finance-advance-payment-clearance/finance-advance-payment-clearance.component.ts |
| finance-payment-list-maintenance | finance-payment-list-maintenance | finance | 527 | N | ui/src/app/ERS-Pages/finance-payment-list-maintenance/finance-payment-list-maintenance.component.ts |
| finance-payment-list-report | finance-payment-list-report | finance | 477 | N | ui/src/app/ERS-Pages/finance-payment-list-report/finance-payment-list-report.component.ts |
| finance-pending-account-list | finance-pending-account-list | finance | 733 | N | ui/src/app/ERS-Pages/finance-pending-account-list/finance-pending-account-list.component.ts |
| finance-pending-account-report | finance-pending-account-report | finance | 505 | N | ui/src/app/ERS-Pages/finance-pending-account-report/finance-pending-account-report.component.ts |
| finance-pending-payment-list | finance-pending-payment-list | finance | 322 | N | ui/src/app/ERS-Pages/finance-pending-payment-list/finance-pending-payment-list.component.ts |
| finance-pending-reverse-list | finance-pending-reverse-list | finance | 636 | N | ui/src/app/ERS-Pages/finance-pending-reverse-list/finance-pending-reverse-list.component.ts |
| add-invoices | add-invoices | other | 1078 | N | ui/src/app/ERS-Pages/add-invoices/add-invoices.component.ts |
| ar-approver | ar-approver | other | 374 | Y | ui/src/app/ERS-Pages/ar-approver/ar-approver.component.ts |
| ar-bank-stmt | ar-bank-stmt | other | 413 | Y | ui/src/app/ERS-Pages/ar-bank-stmt/ar-bank-stmt.component.ts |
| ar-customer-code | ar-customer-code | other | 121 | Y | ui/src/app/ERS-Pages/ar-customer-code/ar-customer-code.component.ts |
| ar-mobile-barcode-master | ar-mobile-barcode-master | other | 361 | N | ui/src/app/ERS-Pages/ar-mobile-barcode-master/ar-mobile-barcode-master.component.ts |
| auth-user-company | auth-user-company | other | 260 | Y | ui/src/app/ERS-Pages/auth-user-company/auth-user-company.component.ts |
| auth-user-role | auth-user-role | other | 449 | Y | ui/src/app/ERS-Pages/auth-user-role/auth-user-role.component.ts |
| corporate-registration-info | - | other | 131 | N | ui/src/app/ERS-Pages/corporate-registration-info/corporate-registration-info.component.ts |
| home | home | other | 487 | Y | ui/src/app/ERS-Pages/home/home.component.ts |
| invoiceQuery | invoiceQuery | other | 400 | N | ui/src/app/ERS-Pages/invoiceQuery/invoiceQuery.component.ts |
| invoiceUpload | invoiceUpload | other | 770 | N | ui/src/app/ERS-Pages/invoiceUpload/invoiceUpload.component.ts |
| my-invoices | my-invoices | other | 1196 | N | ui/src/app/ERS-Pages/my-invoices/my-invoices.component.ts |
| permission | permission | other | 195 | N | ui/src/app/ERS-Pages/permission/permission.component.ts |
| print | print | other | 612 | N | ui/src/app/ERS-Pages/print/print.component.ts |
| proxy | proxy | other | 359 | N | ui/src/app/ERS-Pages/proxy/proxy.component.ts |
| py001 | py001 | other | 439 | N | ui/src/app/ERS-Pages/py001/py001.component.ts |
| sign-uber-fare | sign-uber-fare | other | 764 | Y | ui/src/app/ERS-Pages/sign-uber-fare/sign-uber-fare.component.ts |
| supplier-info | - | other | 372 | N | ui/src/app/ERS-Pages/supplier-info/supplier-info.component.ts |
| report-applied-form-query | report-applied-form-query | report | 709 | N | ui/src/app/ERS-Pages/report-applied-form-query/report-applied-form-query.component.ts |
| report-applied-form-query-detail | report-applied-form-query-detail | report | 378 | N | ui/src/app/ERS-Pages/report-applied-form-query-detail/report-applied-form-query-detail.component.ts |
| report-signed-form-query | report-signed-form-query | report | 437 | N | ui/src/app/ERS-Pages/report-signed-form-query/report-signed-form-query.component.ts |
| report-signed-form-query-detail | report-signed-form-query-detail | report | 415 | N | ui/src/app/ERS-Pages/report-signed-form-query-detail/report-signed-form-query-detail.component.ts |
| report-uber-month-query | report-uber-month-query | report | 304 | Y | ui/src/app/ERS-Pages/report-uber-month-query/report-uber-month-query.component.ts |
| report-uber-transactional-query | report-uber-transactional-query | report | 351 | N | ui/src/app/ERS-Pages/report-uber-transactional-query/report-uber-transactional-query.component.ts |
| form101 | form101 | requisition | 516 | N | ui/src/app/ERS-Pages/form101/form101.component.ts |
| form103 | form103 | requisition | 224 | N | ui/src/app/ERS-Pages/form103/form103.component.ts |
| form105 | form105 | requisition | 384 | N | ui/src/app/ERS-Pages/form105/form105.component.ts |
| form106 | form106 | requisition | 120 | N | ui/src/app/ERS-Pages/form106/form106.component.ts |
| form201 | form201 | requisition | 219 | N | ui/src/app/ERS-Pages/form201/form201.component.ts |
| form301 | form301 | requisition | 198 | Y | ui/src/app/ERS-Pages/form301/form301.component.ts |
| rq101 | rq101 | requisition | 5185 | N | ui/src/app/ERS-Pages/rq101/rq101.component.ts |
| rq104 | rq104 | requisition | 1511 | N | ui/src/app/ERS-Pages/rq104/rq104.component.ts |
| rq201 | rq201 | requisition | 3157 | N | ui/src/app/ERS-Pages/rq201/rq201.component.ts |
| rq201a | rq201a | requisition | 39 | N | ui/src/app/ERS-Pages/rq201a/rq201a.component.ts |
| rq204 | rq204 | requisition | 962 | N | ui/src/app/ERS-Pages/rq204/rq204.component.ts |
| rq204a | rq204a | requisition | 713 | N | ui/src/app/ERS-Pages/rq204a/rq204a.component.ts |
| rq401 | rq401 | requisition | 1663 | N | ui/src/app/ERS-Pages/rq401/rq401.component.ts |
| rq401a | rq401a | requisition | 606 | N | ui/src/app/ERS-Pages/rq401a/rq401a.component.ts |
| rq404 | rq404 | requisition | 503 | N | ui/src/app/ERS-Pages/rq404/rq404.component.ts |
| rq404a | rq404a | requisition | 177 | N | ui/src/app/ERS-Pages/rq404a/rq404a.component.ts |
| rq501 | rq501 | requisition | 3628 | N | ui/src/app/ERS-Pages/rq501/rq501.component.ts |
| rq504 | rq504 | requisition | 963 | N | ui/src/app/ERS-Pages/rq504/rq504.component.ts |
| rq601 | rq601 | requisition | 1740 | Y | ui/src/app/ERS-Pages/rq601/rq601.component.ts |
| rq604 | rq604 | requisition | 693 | N | ui/src/app/ERS-Pages/rq604/rq604.component.ts |
| rq701 | rq701 | requisition | 2630 | N | ui/src/app/ERS-Pages/rq701/rq701.component.ts |
| rq704 | rq704 | requisition | 1148 | N | ui/src/app/ERS-Pages/rq704/rq704.component.ts |
| rq801 | rq801 | requisition | 1198 | Y | ui/src/app/ERS-Pages/rq801/rq801.component.ts |
| rq804 | rq804 | requisition | 884 | Y | ui/src/app/ERS-Pages/rq804/rq804.component.ts |

## API controllers

| Controller | Route base | Domain (if file exists) |
|------------|------------|-------------------------|
| CashXController | /api/CashX | CashXDomainService |
| CompanyController | - | CompanyDomainService |
| CashFileController | /api/CashFile | CashFileDomainService |
| CashReturnController | /api/CashReturn | - |
| CorporateRegistrationController | /api/CorporateRegistration | CorporateRegistrationDomainService |
| DemoController | - | DemoDomainService |
| EmployeeController | - | EmployeeDomainService |
| CurrencyController | - | CurrencyDomainService |
| DataDictionaryController | /api/DataDictionary | DataDictionaryDomainService |
| Cash3AController | /api/Cash3A | Cash3ADomainService |
| Cash3Controller | /api/Cash3 | Cash3DomainService |
| Cash2AController | /api/Cash2A | Cash2ADomainService |
| Cash2Controller | /api/Cash2 | Cash2DomainService |
| Cash4Controller | /api/Cash4 | Cash4DomainService |
| CashCarrydetailController | /api/CashCarrydetail | CashCarrydetailDomainService |
| CashController | /api/Cash | - |
| Cash5Controller | /api/Cash5 | Cash5DomainService |
| Cash6Controller | /api/Cash6 | Cash6DomainService |
| EmployeeInfoController | /api/EmployeeInfo | - |
| ProxyCashController | /api/ProxyCash | ProxyCashDomainService |
| ProxyController | /api/Proxy | ProxyDomainService |
| PmcsPjCodeController | - | - |
| PrintController | /api/Print | PrintDomainService |
| ReportController | /api/Report | ReportDomainService |
| UberController | /api/Uber | UberDomainService |
| VCFCodeController | /api/VCFCode | - |
| StringEncryptController | /api/StringEncrypt | - |
| TransportationCorpController | /api/TransportationCorp | TransportationCorpDomainService |
| HelpManualController | /api/HelpManual | - |
| HolidayController | /api/Holiday | HolidayDomainService |
| EmporgController | - | - |
| FinReviewController | /api/FinReview | - |
| InvoiceController | - | InvoiceDomainService |
| PaymentListController | /api/PaymentList | - |
| PermissionController | /api/Permission | - |
| MobileSignController | /api/MobileSign | - |
| PaperController | /api/Paper | - |
| ArPaymentSubmittedController | /api/ArPaymentSubmitted | ArPaymentSubmittedDomainService |
| ArSysAccountController | /api/ArSysAccount | ArSysAccountDomainService |
| ArPaymentApprovedController | /api/ArPaymentApproved | ArPaymentApprovedDomainService |
| ArPaymentPendingController | /api/ArPaymentPending | ArPaymentPendingDomainService |
| ArSysBarcodeController | /api/ArSysBarcode | ArSysBarcodeDomainService |
| AuditorController | /api/Auditor | AuditorDomainService |
| AuthController | /api/Auth | - |
| ArSysPaymentItemController | /api/ArSysPaymentItem | ArSysPaymentItemDomainService |
| ArSysVcfCustomerController | /api/ArSysVcfCustomer | ArSysVcfCustomerDomainService |
| ApprovalFlowController | /api/ApprovalFlow | ApprovalFlowDomainService |
| ArAccountReportController | /api/ArAccountReport | ArAccountReportDomainService |
| AccountController | /api/Account | AccountDomainService |
| AppConfigController | /api/AppConfig | - |
| ArApproverController | /api/ArApprover | ArApproverDomainService |
| ArFinancePendingReverseController | /api/ArFinancePendingReverse | ArFinancePendingReverseDomainService |
| ArPaymentApprovalController | /api/ArPaymentApproval | ArPaymentApprovalDomainService |
| ArBankStmtController | /api/ArBankStmt | ArBankStmtDomainService |
| ArFinancePendingAccountController | /api/ArFinancePendingAccount | ArFinancePendingAccountDomainService |
| BaseController | api | - |
| BDPaperSignController | /api/BDPaperSign | - |
| BDSignlevelController | /api/BDSignlevel | BDSignlevelDomainService |
| BDInvoiceTypeController | /api/BDInvoiceType | BDInvoiceTypeDomainService |
| BDMealAreaController | /api/BDMealArea | BDMealAreaDomainService |
| BDTicketRailController | /api/BDTicketRail | BDTicketRailDomainService |
| BDVirtualDepartmentController | /api/BDVirtualDepartment | BDVirtualDepartmentDomainService |
| Cash1Controller | /api/Cash1 | Cash1DomainService |
| BDTreelevelController | /api/BDTreelevel | BDTreelevelDomainService |
| BDVenderController | /api/BDVender | BDVenderDomainService |
| BDCompanyCategoryController | /api/BDCompanyCategory | BDCompanyCategoryDomainService |
| BDContactWindowController | /api/BDContactWindow | BDContactWindowDomainService |
| BDAccountController | /api/BDAccount | BDAccountDomainService |
| BDBuslineController | /api/BDBusline | BDBuslineDomainService |
| BDCustomerNicknameController | - | - |
| BDInvoiceFolderController | /api/BDInvoiceFolder | BDInvoiceFolderDomainService |
| BDInvoicerailController | /api/BDInvoicerail | BDInvoicerailDomainService |
| BDExpenseDeptController | /api/BDExpenseDept | BDExpenseDeptDomainService |
| BDExpenseSenarioController | /api/BDExpenseSenario | BDExpenseSenarioDomainService |

## Suggested .cursorignore

```
ui/dist/
ui/node_modules/
api/**/bin/
api/**/obj/
api/**/Migrations/
**/*.min.js
ui/src/**/*.spec.ts
```

## Regenerate

```powershell
powershell -ExecutionPolicy Bypass -File .copilot/scripts/cursor-scan/scan.ps1
```

