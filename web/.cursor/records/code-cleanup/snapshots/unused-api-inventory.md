# Unused API Inventory (Phase 2)

Generated: 2026-09-07 09:20:40
WebRoot: D:\ERS2.0\web
Total endpoints: **469**

## Tag summary

| Tag | Count | Disposition |
|-----|------:|-------------|
| `debug-only` | 3 | Hold (DEBUG / Demo) |
| `job-related` | 13 | Hold (Job/Domain) |
| `legacy-candidate` | 50 | A/B/C/D then delete only high-confidence |
| `mcp-app` | 13 | Hold (MCP / legacy app) |
| `ui-used` | 390 | Keep |

## Classification notes

- Jobs do not call HTTP Controllers; `job-related` means Domain/Service injected by the controller is used by `ERS.Job`.
- `mcp-app`: `MobileSignController`, MCP callback/ops endpoints, or hits from `d:/ERS2.0/app`.
- `#if DEBUG` only around `[AllowAnonymous]` is NOT `debug-only`; whole-file DEBUG (e.g. `StringEncryptController`) is.
- Full CSV: `unused-api-inventory.csv`
- A/B/C/D batch: [unused-api-abcd.md](./unused-api-abcd.md)
- **待你確認（方法層／後端先刪）**: [unused-api-confirm.md](./unused-api-confirm.md)
- Controllers without own `[Route]` inherit `BaseController` `[Route("api")]` (e.g. `/api/currencys`, `/api/Nickname/query`).
- **D 修正**：以 endpoint／方法為單位；檔案被其他變更碰過不自動擋刪。

## legacy-candidate (50)

| Id | HTTP | Path | Action | Controller | Reason |
|----|------|------|--------|------------|--------|
| API-0008 | POST | `/api/Account/accountlist/exportdata` | GetCarryDetailExcelData | AccountController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0009 | POST | `/api/Account/SaveAccountInfo` | SaveAccountInfo | AccountController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0056 | POST | `/api/ArBankStmt/exportdata` | GetExcelData | ArBankStmtController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0092 | GET | `/api/Auth/getIDMToken` | GetIDMToken | AuthController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0100 | POST | `/api/Auth/user/company/add` | AddUserCompay | AuthController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0101 | POST | `/api/Auth/user/company/edit` | EditUserCompay | AuthController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0099 | POST | `/api/Auth/user/company/remove` | RemoveUserCompay | AuthController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0111 | POST | `/api/BDAccount/exportdata` | GetBDExcelData | BDAccountController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0112 | POST | `/api/BDAccount/upload` | BatchUploadBDAccount | BDAccountController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0131 | POST | `/api/BDCompanyCategory/findByArea/{area}` | GetInfoByArea | BDCompanyCategoryController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0140 | POST | `/api/Nickname/BatchUpload` | BatchUploadNickName | BDCustomerNicknameController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0141 | GET | `/api/BDExp/acctcodes` | GetAccountantSubject | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0142 | GET | `/api/BDExp/classno` | GetClassNo | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0145 | PUT | `/api/BDExp/expcategory` | EditExpenseCategory | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0146 | DELETE | `/api/BDExp/expcategory` | DeleteExpenseCategory | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0144 | POST | `/api/BDExp/expcategory` | AddExpenseCategory | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0147 | POST | `/api/BDExp/expcategory/download` | DownloadExpCategory | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0143 | POST | `/api/BDExp/expcategory/query` | GetPageExpenseCategory | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0149 | POST | `/api/BDExp/expcategory/upload` | BatchUploadBDExp | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0148 | POST | `/api/BDExp/exportdata` | GetBDExpExcelData | BDExpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0163 | GET | `/api/BDExpenseSenario/{id}` | GetSenarioByExpenseCode | BDExpenseSenarioController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0173 | POST | `/api/BDInvoiceFolder/getPreviewLink/{filePath}` | GetPreviewLink | BDInvoiceFolderController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0172 | GET | `/api/BDInvoiceFolder/unpaid/{user}` | GetUnpaidInvInfoByUser | BDInvoiceFolderController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0176 | DELETE | `/api/BDInvoiceRail/delete` | DeleteTicketRails | BDInvoiceRailController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0187 | POST | `/api/BDMealArea/batchupload` | BatchUploadBDMealArea | BDMealAreaController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0211 | GET | `/api/BDVender/{vendorNo}` | QuerVendorDetail | BDVenderController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0233 | POST | `/api/Cash3A/DeferredQuery/{user}/{company}/{category?}` | DeferredQueryByUser | Cash3AController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0247 | POST | `/api/Cash3/ischangeapplicant` | IsChangeApplicant | Cash3Controller | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0240 | POST | `/api/Cash3/OverdueUser/{user}` | OverdueByUser | Cash3Controller | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0276 | POST | `/api/Cash/approval` | Approval | CashController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0277 | POST | `/api/Cash/reject` | Reject | CashController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0281 | POST | `/api/Cash/self/signs` | GetUnSignedList | CashController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0285 | POST | `/api/Cash/SendMail` | SendMail | CashController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0284 | POST | `/api/Cash/sign/isaccountant1` | IsAccountant1Sign | CashController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0318 | GET | `/api/permission/companys` | GetPermissionComapnyAsync | CompanyController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0324 | GET | `/api/site/companys` | GetComapnyBySite | CompanyController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0350 | GET | `/api/orgs` | GetPartDeptidList | EmporgController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0376 | POST | `/api/invoice/batchRecognition` | BatchRecognizeInvoice | InvoiceController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0374 | POST | `/api/invoice/updateInvoice` | UpdateInvoice | InvoiceController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0368 | POST | `/api/invoice/url/response` | GetResponse | InvoiceController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0360 | GET | `/api/querPAInvoice` | querPAInvoice | InvoiceController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0361 | POST | `/api/queryExpcode` | queryExpcode | InvoiceController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0400 | POST | `/api/PaymentList/paylist/details/query` | GetPaylistBySysNo | PaymentListController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0396 | POST | `/api/PaymentList/paylist/paid/query` | GetPagePayList | PaymentListController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0397 | POST | `/api/PaymentList/paylist/unpaid/query` | GetPageUnpaidList | PaymentListController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0404 | POST | `/api/PaymentList/paylist/update` | UpdatePaymentStatus | PaymentListController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0414 | GET | `/api/Copy` | CopyPjcode | PmcsPjCodeController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0418 | POST | `/api/Print/storeFormDetails` | StoreFormDetails | PrintController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0447 | POST | `/api/TransportationCorp/view` | Search | TransportationCorpController | No UI/app hit; not MobileSign; not Job-linked controller |
| API-0468 | POST | `/api/Upload` | UploadFile | UploadController | No UI/app hit; not MobileSign; not Job-linked controller |

## mcp-app (Hold) (13)

| Id | HTTP | Path | Action | Controller | Reason |
|----|------|------|--------|------------|--------|
| API-0282 | POST | `/api/Cash/sign/cancel` | Cancel | CashController | Legacy app path hit |
| API-0337 | GET | `/api/Employee` | QueryEmployeeAsync | EmployeeController | Legacy app path hit |
| API-0379 | POST | `/api/MobileSign/callback` | CallbackAsync | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0380 | POST | `/api/MobileSign/MCPTest` | MCPTTest | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0388 | POST | `/api/MobileSign/minioConnectionTest` | MinioConnectionTest | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0387 | POST | `/api/MobileSign/recalllByMessageId` | RecalllByMessageId | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0382 | POST | `/api/MobileSign/recalllForm` | RecalllForm | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0384 | POST | `/api/MobileSign/recalllFormAll` | RecalllFormAll | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0385 | POST | `/api/MobileSign/recalllFormAllByRnos` | RecalllFormAllByRnos | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0383 | POST | `/api/MobileSign/sendMobileSign` | SendMobileSignXMLData | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0381 | POST | `/api/MobileSign/test` | Test | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0386 | POST | `/api/MobileSign/testMail` | testMail | MobileSignController | MobileSign / MCP callback / mobile sign ops |
| API-0442 | GET | `/api/Report/payeeList` | QueryPayeeList | ReportController | Legacy app path hit |

## job-related and UI unused (Hold) (13)

| Id | HTTP | Path | Action | Controller | Reason |
|----|------|------|--------|------------|--------|
| API-0041 | GET | `/api/ApprovalFlow/getDummyOrganizationHeadList` | getDummyOrganizationHeadList | ApprovalFlowController | Controller Domain/Service used by ERS.Job |
| API-0034 | GET | `/api/ApprovalFlow/GetFinApprover` | GetFinApprover | ApprovalFlowController | Controller Domain/Service used by ERS.Job |
| API-0049 | GET | `/api/ApprovalFlow/GetOrganizationHeadList` | GetOrganizationHeadList | ApprovalFlowController | Controller Domain/Service used by ERS.Job |
| API-0046 | GET | `/api/ApprovalFlow/testurgeJob` | testurgeJob | ApprovalFlowController | Controller Domain/Service used by ERS.Job |
| API-0065 | POST | `/api/ArSysAccount/exportdata` |  | ArSysAccountController | Controller Domain/Service used by ERS.Job |
| API-0270 | POST | `/api/CashCarrydetail/HandleSapData` | HandleSapData | CashCarrydetailController | Controller Domain/Service used by ERS.Job |
| API-0269 | POST | `/api/CashCarrydetail/ProcessSingleRnoAsync` | ProcessSingleRnoAsync | CashCarrydetailController | Controller Domain/Service used by ERS.Job |
| API-0271 | POST | `/api/CashCarrydetail/SendToSap` | SendToSap | CashCarrydetailController | Controller Domain/Service used by ERS.Job |
| API-0338 | GET | `/api/Employee/{user}` | QueryEmployeeAsync | EmployeeController | Controller Domain/Service used by ERS.Job |
| API-0345 | GET | `/api/EmployeeInfo/{user}` | QueryEmployeeAsync | EmployeeInfoController | Controller Domain/Service used by ERS.Job |
| API-0347 | GET | `/api/EmployeeInfo/getTaxData` | GetTaxData | EmployeeInfoController | Controller Domain/Service used by ERS.Job |
| API-0437 | POST | `/api/Report/advoffsetreport/request` | GetAdvOffsetReport | ReportController | Controller Domain/Service used by ERS.Job |
| API-0466 | POST | `/api/Uber/approvalflow/new/wih` | newApprovalFlow | UberController | Controller Domain/Service used by ERS.Job |

## debug-only (Hold) (3)

| Id | HTTP | Path | Action | Controller | Reason |
|----|------|------|--------|------------|--------|
| API-0333 | GET | `/api/test2` | test2 | DemoController | DemoController manual test Hold |
| API-0334 | POST | `/api/testSendPaymentEmail` | TestSendPaymentEmail | DemoController | DemoController manual test Hold |
| API-0446 | POST | `/api/StringEncrypt/encrypt` | Encrypt | StringEncryptController | Controller wrapped in #if DEBUG |

## Controllers with zero ui-used endpoints (6)

| Controller | Endpoints | Tags | File |
|------------|----------:|------|------|
| BDExpController | 9 | legacy-candidate | `api/src/ERS.HttpApi/Controllers/BDExpController.cs` |
| BDMealAreaController | 1 | legacy-candidate | `api/src/ERS.HttpApi/Controllers/BDMealAreaController.cs` |
| DemoController | 2 | debug-only | `api/src/ERS.HttpApi/Controllers/DemoController.cs` |
| MobileSignController | 10 | mcp-app | `api/src/ERS.HttpApi/Controllers/MobileSignController.cs` |
| StringEncryptController | 1 | debug-only | `api/src/ERS.HttpApi/Controllers/StringEncryptController.cs` |
| UploadController | 1 | legacy-candidate | `api/src/ERS.HttpApi/Controllers/UploadController.cs` |

