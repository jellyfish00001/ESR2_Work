# ERS Cursor Scan Report

Generated: 2026-08-12 14:38:24

Human map: [MAP.md](MAP.md) | Agent entry: [AGENTS.md](AGENTS.md) | Manifests: [manifests/README.md](manifests/README.md)

## Summary

| Item | Count |
|------|-------|
| UI pages (ERS-Pages dirs) | 72 |
| Crosswalk entries | 13 |
| API controllers | 63 |
| Controllers with DomainService file | 45 |
| God files (>= 1500 lines) | 21 |
| Shared components | 22 |

## UI pages by category

| Category | Count |
|----------|-------|
| base-data | 17 |
| finance | 10 |
| other | 15 |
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
| UI click-test / screenshot | `ers-playwright` | [guides/ui-verify.md](guides/ui-verify.md) |
| Angular CLI docs | `angular-cli` | scripts/cursor-mcp |
| Library docs | `context7` | - |

Env split: [guides/environment-parameters.md](guides/environment-parameters.md)

## God Files (top 15)

| Lines | Path |
|-------|------|
| 7305 | api/src/ERS.Domain/DomainServices/ApprovalFlowDomainService.cs |
| 5269 | ui/src/app/ERS-Pages/rq101/rq101.component.ts |
| 3717 | ui/src/app/ERS-Pages/rq501/rq501.component.ts |
| 3637 | ui/src/app/ERS-Pages/rq201a/rq201a-form/rq201a-form.component.ts |
| 3350 | api/src/ERS.Domain/DomainServices/CashCarryHeadDetailDomainService.cs |
| 3301 | ui/src/app/ERS-Pages/rq201/rq201.component.ts |
| 3153 | api/src/ERS.Domain/DomainServices/InvoiceDomainService.cs |
| 3011 | api/src/ERS.Domain/DomainServices/AccountDomainService.cs |
| 2632 | ui/src/app/ERS-Pages/rq701/rq701.component.ts |
| 2581 | api/src/ERS.Domain/DomainServices/PaymentDomainService.cs |
| 2469 | api/src/ERS.Domain/DomainServices/PrintDomainService.cs |
| 2415 | api/src/ERS.Domain/DomainServices/MobileSignSyncDomainService.cs |
| 2297 | api/src/ERS.Domain/DomainServices/MailDomainService.cs |
| 2275 | api/src/ERS.Domain/DomainServices/ReportDomainService.cs |
| 1989 | ui/src/app/shared/components/common/CashCarrytable/CashCarrytable.component.ts |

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
| bd002 | bd002 | base-data | 508 | N | ui/src/app/ERS-Pages/bd002/bd002.component.ts |
| bd003 | bd003 | base-data | 361 | N | ui/src/app/ERS-Pages/bd003/bd003.component.ts |
| bd004 | bd004 | base-data | 391 | N | ui/src/app/ERS-Pages/bd004/bd004.component.ts |
| bd009 | bd009 | base-data | 212 | N | ui/src/app/ERS-Pages/bd009/bd009.component.ts |
| bd-account | bd-account | base-data | 311 | N | ui/src/app/ERS-Pages/bd-account/bd-account.component.ts |
| bdalloweddepartment | - | base-data | 340 | N | ui/src/app/ERS-Pages/bdalloweddepartment/bdalloweddepartment.component.ts |
| bdCompanyCategory | - | base-data | 454 | N | ui/src/app/ERS-Pages/bdCompanyCategory/bdCompanyCategory.component.ts |
| bd-contact-window | bd-contact-window | base-data | 98 | Y | ui/src/app/ERS-Pages/bd-contact-window/bd-contact-window.component.ts |
| bd-customer-nickname | bd-customer-nickname | base-data | 274 | N | ui/src/app/ERS-Pages/bd-customer-nickname/bd-customer-nickname.component.ts |
| bdexpensedept | - | base-data | 380 | N | ui/src/app/ERS-Pages/bdexpensedept/bdexpensedept.component.ts |
| bd-expense-senario | bd-expense-senario | base-data | 978 | N | ui/src/app/ERS-Pages/bd-expense-senario/bd-expense-senario.component.ts |
| bd-invoice-rail | bd-invoice-rail | base-data | 465 | N | ui/src/app/ERS-Pages/bd-invoice-rail/bd-invoice-rail.component.ts |
| bd-invoice-type | bd-invoice-type | base-data | 390 | N | ui/src/app/ERS-Pages/bd-invoice-type/bd-invoice-type.component.ts |
| bdsignlevel | - | base-data | 523 | N | ui/src/app/ERS-Pages/bdsignlevel/bdsignlevel.component.ts |
| bd-ticket-rail | bd-ticket-rail | base-data | 356 | N | ui/src/app/ERS-Pages/bd-ticket-rail/bd-ticket-rail.component.ts |
| bd-transfer-order | bd-transfer-order | base-data | 237 | Y | ui/src/app/ERS-Pages/bd-transfer-order/bd-transfer-order.component.ts |
| bdvirtualdepartment | - | base-data | 375 | N | ui/src/app/ERS-Pages/bdvirtualdepartment/bdvirtualdepartment.component.ts |
| account-report | account-report | finance | 865 | Y | ui/src/app/ERS-Pages/account-report/account-report.component.ts |
| advance-payment-detail | advance-payment-detail | finance | 332 | N | ui/src/app/ERS-Pages/advance-payment-detail/advance-payment-detail.component.ts |
| ar-payment-items-maintenance | ar-payment-items-maintenance | finance | 226 | N | ui/src/app/ERS-Pages/ar-payment-items-maintenance/ar-payment-items-maintenance.component.ts |
| finance-advance-payment-clearance | finance-advance-payment-clearance | finance | 425 | N | ui/src/app/ERS-Pages/finance-advance-payment-clearance/finance-advance-payment-clearance.component.ts |
| finance-payment-list-maintenance | finance-payment-list-maintenance | finance | 531 | N | ui/src/app/ERS-Pages/finance-payment-list-maintenance/finance-payment-list-maintenance.component.ts |
| finance-payment-list-report | finance-payment-list-report | finance | 495 | N | ui/src/app/ERS-Pages/finance-payment-list-report/finance-payment-list-report.component.ts |
| finance-pending-account-list | finance-pending-account-list | finance | 762 | N | ui/src/app/ERS-Pages/finance-pending-account-list/finance-pending-account-list.component.ts |
| finance-pending-account-report | finance-pending-account-report | finance | 515 | N | ui/src/app/ERS-Pages/finance-pending-account-report/finance-pending-account-report.component.ts |
| finance-pending-payment-list | finance-pending-payment-list | finance | 325 | N | ui/src/app/ERS-Pages/finance-pending-payment-list/finance-pending-payment-list.component.ts |
| finance-pending-reverse-list | finance-pending-reverse-list | finance | 653 | N | ui/src/app/ERS-Pages/finance-pending-reverse-list/finance-pending-reverse-list.component.ts |
| add-invoices | add-invoices | other | 1101 | N | ui/src/app/ERS-Pages/add-invoices/add-invoices.component.ts |
| ar-mobile-barcode-master | ar-mobile-barcode-master | other | 250 | N | ui/src/app/ERS-Pages/ar-mobile-barcode-master/ar-mobile-barcode-master.component.ts |
| auth-user-company | auth-user-company | other | 277 | Y | ui/src/app/ERS-Pages/auth-user-company/auth-user-company.component.ts |
| auth-user-role | auth-user-role | other | 449 | Y | ui/src/app/ERS-Pages/auth-user-role/auth-user-role.component.ts |
| corporate-registration-info | - | other | 136 | N | ui/src/app/ERS-Pages/corporate-registration-info/corporate-registration-info.component.ts |
| home | home | other | 502 | Y | ui/src/app/ERS-Pages/home/home.component.ts |
| invoiceQuery | invoiceQuery | other | 422 | N | ui/src/app/ERS-Pages/invoiceQuery/invoiceQuery.component.ts |
| invoiceUpload | invoiceUpload | other | 788 | N | ui/src/app/ERS-Pages/invoiceUpload/invoiceUpload.component.ts |
| my-invoices | my-invoices | other | 1199 | N | ui/src/app/ERS-Pages/my-invoices/my-invoices.component.ts |
| permission | permission | other | 238 | N | ui/src/app/ERS-Pages/permission/permission.component.ts |
| print | print | other | 612 | N | ui/src/app/ERS-Pages/print/print.component.ts |
| proxy | proxy | other | 370 | N | ui/src/app/ERS-Pages/proxy/proxy.component.ts |
| py001 | py001 | other | 445 | N | ui/src/app/ERS-Pages/py001/py001.component.ts |
| sign-uber-fare | sign-uber-fare | other | 726 | Y | ui/src/app/ERS-Pages/sign-uber-fare/sign-uber-fare.component.ts |
| supplier-info | - | other | 379 | N | ui/src/app/ERS-Pages/supplier-info/supplier-info.component.ts |
| report-applied-form-query | report-applied-form-query | report | 749 | N | ui/src/app/ERS-Pages/report-applied-form-query/report-applied-form-query.component.ts |
| report-applied-form-query-detail | report-applied-form-query-detail | report | 397 | N | ui/src/app/ERS-Pages/report-applied-form-query-detail/report-applied-form-query-detail.component.ts |
| report-signed-form-query | report-signed-form-query | report | 465 | N | ui/src/app/ERS-Pages/report-signed-form-query/report-signed-form-query.component.ts |
| report-signed-form-query-detail | report-signed-form-query-detail | report | 431 | N | ui/src/app/ERS-Pages/report-signed-form-query-detail/report-signed-form-query-detail.component.ts |
| report-uber-month-query | report-uber-month-query | report | 289 | Y | ui/src/app/ERS-Pages/report-uber-month-query/report-uber-month-query.component.ts |
| report-uber-transactional-query | report-uber-transactional-query | report | 321 | N | ui/src/app/ERS-Pages/report-uber-transactional-query/report-uber-transactional-query.component.ts |
| form101 | form101 | requisition | 523 | N | ui/src/app/ERS-Pages/form101/form101.component.ts |
| form103 | form103 | requisition | 227 | N | ui/src/app/ERS-Pages/form103/form103.component.ts |
| form105 | form105 | requisition | 436 | N | ui/src/app/ERS-Pages/form105/form105.component.ts |
| form106 | form106 | requisition | 124 | N | ui/src/app/ERS-Pages/form106/form106.component.ts |
| form201 | form201 | requisition | 221 | N | ui/src/app/ERS-Pages/form201/form201.component.ts |
| form301 | form301 | requisition | 198 | Y | ui/src/app/ERS-Pages/form301/form301.component.ts |
| rq101 | rq101 | requisition | 5269 | N | ui/src/app/ERS-Pages/rq101/rq101.component.ts |
| rq104 | rq104 | requisition | 1510 | N | ui/src/app/ERS-Pages/rq104/rq104.component.ts |
| rq201 | rq201 | requisition | 3301 | N | ui/src/app/ERS-Pages/rq201/rq201.component.ts |
| rq201a | rq201a | requisition | 41 | N | ui/src/app/ERS-Pages/rq201a/rq201a.component.ts |
| rq204 | rq204 | requisition | 965 | N | ui/src/app/ERS-Pages/rq204/rq204.component.ts |
| rq204a | rq204a | requisition | 714 | N | ui/src/app/ERS-Pages/rq204a/rq204a.component.ts |
| rq401 | rq401 | requisition | 1698 | N | ui/src/app/ERS-Pages/rq401/rq401.component.ts |
| rq401a | rq401a | requisition | 606 | N | ui/src/app/ERS-Pages/rq401a/rq401a.component.ts |
| rq404 | rq404 | requisition | 511 | N | ui/src/app/ERS-Pages/rq404/rq404.component.ts |
| rq404a | rq404a | requisition | 177 | N | ui/src/app/ERS-Pages/rq404a/rq404a.component.ts |
| rq501 | rq501 | requisition | 3717 | N | ui/src/app/ERS-Pages/rq501/rq501.component.ts |
| rq504 | rq504 | requisition | 965 | N | ui/src/app/ERS-Pages/rq504/rq504.component.ts |
| rq601 | rq601 | requisition | 1746 | Y | ui/src/app/ERS-Pages/rq601/rq601.component.ts |
| rq604 | rq604 | requisition | 698 | N | ui/src/app/ERS-Pages/rq604/rq604.component.ts |
| rq701 | rq701 | requisition | 2632 | N | ui/src/app/ERS-Pages/rq701/rq701.component.ts |
| rq704 | rq704 | requisition | 1218 | N | ui/src/app/ERS-Pages/rq704/rq704.component.ts |
| rq801 | rq801 | requisition | 1198 | Y | ui/src/app/ERS-Pages/rq801/rq801.component.ts |
| rq804 | rq804 | requisition | 890 | Y | ui/src/app/ERS-Pages/rq804/rq804.component.ts |

## API controllers

| Controller | Route base | Domain (if file exists) |
|------------|------------|-------------------------|
| DemoController | - | DemoDomainService |
| DataDictionaryController | /api/DataDictionary | DataDictionaryDomainService |
| CurrencyController | - | CurrencyDomainService |
| EmployeeController | - | EmployeeDomainService |
| FinReviewController | /api/FinReview | - |
| EmporgController | - | - |
| EmployeeInfoController | /api/EmployeeInfo | - |
| CorporateRegistrationController | /api/CorporateRegistration | CorporateRegistrationDomainService |
| CashController | /api/Cash | - |
| CashCarrydetailController | /api/CashCarrydetail | CashCarrydetailDomainService |
| Cash6Controller | /api/Cash6 | Cash6DomainService |
| CashFileController | /api/CashFile | CashFileDomainService |
| CompanyController | - | CompanyDomainService |
| CashXController | /api/CashX | CashXDomainService |
| CashReturnController | /api/CashReturn | - |
| HelpManualController | /api/HelpManual | - |
| ReportController | /api/Report | ReportDomainService |
| ProxyController | /api/Proxy | ProxyDomainService |
| ProxyCashController | /api/ProxyCash | ProxyCashDomainService |
| TransportationCorpController | /api/TransportationCorp | TransportationCorpDomainService |
| VCFCodeController | /api/VCFCode | - |
| UploadController | /api/Upload | - |
| UberController | /api/Uber | UberDomainService |
| PrintController | /api/Print | PrintDomainService |
| MobileSignController | /api/MobileSign | - |
| InvoiceController | - | InvoiceDomainService |
| HolidayController | /api/Holiday | HolidayDomainService |
| PaperController | /api/Paper | - |
| PmcsPjCodeController | - | - |
| PermissionController | /api/Permission | - |
| PaymentListController | /api/PaymentList | - |
| Cash5Controller | /api/Cash5 | Cash5DomainService |
| BDContactWindowController | /api/BDContactWindow | BDContactWindowDomainService |
| BDCompanyCategoryController | /api/BDCompanyCategory | BDCompanyCategoryDomainService |
| BDBuslineController | /api/BDBusline | BDBuslineDomainService |
| BDCustomerNicknameController | - | - |
| BDExpenseSenarioController | /api/BDExpenseSenario | BDExpenseSenarioDomainService |
| BDExpenseDeptController | /api/BDExpenseDept | BDExpenseDeptDomainService |
| BDExpController | /api/BDExp | BDExpDomainService |
| BDAccountController | /api/BDAccount | BDAccountDomainService |
| ApprovalFlowController | /api/ApprovalFlow | ApprovalFlowDomainService |
| AppConfigController | /api/AppConfig | - |
| AccountController | /api/Account | AccountDomainService |
| ArSysBarcodeController | /api/ArSysBarcode | ArSysBarcodeDomainService |
| BaseController | api | - |
| AuthController | /api/Auth | - |
| AuditorController | /api/Auditor | AuditorDomainService |
| BDInvoiceFolderController | /api/BDInvoiceFolder | BDInvoiceFolderDomainService |
| Cash2AController | /api/Cash2A | Cash2ADomainService |
| Cash1Controller | /api/Cash1 | Cash1DomainService |
| BDVirtualDepartmentController | /api/BDVirtualDepartment | BDVirtualDepartmentDomainService |
| Cash2Controller | /api/Cash2 | Cash2DomainService |
| Cash4Controller | /api/Cash4 | Cash4DomainService |
| Cash3Controller | /api/Cash3 | Cash3DomainService |
| Cash3AController | /api/Cash3A | Cash3ADomainService |
| BDVenderController | /api/BDVender | BDVenderDomainService |
| BDMealAreaController | /api/BDMealArea | BDMealAreaDomainService |
| BDInvoiceTypeController | /api/BDInvoiceType | BDInvoiceTypeDomainService |
| BDInvoicerailController | /api/BDInvoicerail | BDInvoicerailDomainService |
| BDPaperSignController | /api/BDPaperSign | - |
| BDTreelevelController | /api/BDTreelevel | BDTreelevelDomainService |
| BDTicketRailController | /api/BDTicketRail | BDTicketRailDomainService |
| BDSignlevelController | /api/BDSignlevel | BDSignlevelDomainService |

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
powershell -ExecutionPolicy Bypass -File .cursor/scripts/cursor-scan/scan.ps1
```

