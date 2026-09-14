# Unused SERVICE method inventory (Phase 2 revised)

Generated: 2026-09-07 10:29:29
Method-body cutoff (12 months): **2025-09-07** (comment-only changes ignored; file-level touches ignored)
Total methods scanned: **1104**

## Rules

- Do **not** judge unused from Controller/UI alone.
- Controllers may exist only for Swagger; if Service is called elsewhere, keep Service.
- Delete-candidate = `unused-service` (or test-only) **and** method body has no non-comment code change since cutoff.
- `controller-only` = Service still used by HttpApi (HTTP/Swagger facade) ??separate review, not auto unused.

## Tag summary

| Tag | Count | Meaning |
|-----|------:|---------|
| `controller-only` | 340 | |
| `svc-used` | 704 | |
| `unused-service` | 60 | |

## Eligible delete candidates (unused + aged 12mo): 38

| Id | Layer | Type | Method | Last code date | File |
|----|-------|------|--------|----------------|------|
| SVC-0303 | Application | AppConfigService | `GetValueByKey` | 2025-08-07 | `api/src/ERS.Application/Services/Config/AppConfigService.cs:18-21` |
| SVC-0017 | Application | ApprovalFlowService | `AddApprover` | 2025-08-07 | `api/src/ERS.Application/Services/ApprovalFlowService.cs:202-208` |
| SVC-0007 | Application | ApprovalFlowService | `DeleteApprovalFlow` | 2025-05-09 | `api/src/ERS.Application/Services/ApprovalFlowService.cs:159-162` |
| SVC-0006 | Application | ApprovalFlowService | `ForwardApprovalFlow` | 2025-05-09 | `api/src/ERS.Application/Services/ApprovalFlowService.cs:154-157` |
| SVC-0142 | Application | BDTicketRailService | `GetBDTicketRailsByUserCompany` | 2025-01-24 | `api/src/ERS.Application/Services/BDTicketRailService.cs:40-43` |
| SVC-0234 | Application | Cash2AService | `add` | 2024-11-25 | `api/src/ERS.Application/Services/Application/Cash2AService.cs:27-30` |
| SVC-0304 | Application | CashDataSyncService | `testSync` | 2024-11-25 | `api/src/ERS.Application/Services/DataSync/CashDataSyncService.cs:15-18` |
| SVC-0302 | Application | CompanyService | `GetCompanyBySite` | 2025-02-10 | `api/src/ERS.Application/Services/Company/CompanyService.cs:78-81` |
| SVC-0167 | Application | EmpChsService | `UploadBankAccountName` | 2024-11-25 | `api/src/ERS.Application/Services/EmpChsService.cs:16-19` |
| SVC-0308 | Application | EmployeeService | `GetCompanyCodeAsync` | 2024-11-25 | `api/src/ERS.Application/Services/Employee/EmployeeService.cs:31-34` |
| SVC-0176 | Application | InvoiceService | `getInvoiceTax` | 2024-11-25 | `api/src/ERS.Application/Services/InvoiceService.cs:131-134` |
| SVC-0170 | Application | InvoiceService | `invoiceStat` | 2024-11-25 | `api/src/ERS.Application/Services/InvoiceService.cs:43-46` |
| SVC-0173 | Application | InvoiceService | `UpdatePaInvoiceStat` | 2024-11-25 | `api/src/ERS.Application/Services/InvoiceService.cs:97-100` |
| SVC-0329 | Application | MobileSignService | `ConvertFileInfoToBinaryString` | 2024-11-25 | `api/src/ERS.Application/Services/MobileSign/MobileSignService.cs:627-632` |
| SVC-0333 | Application | MobileSignService | `getFileInfoList` | 2025-09-01 | `api/src/ERS.Application/Services/MobileSign/MobileSignService.cs:754-825` |
| SVC-0352 | Application | MobileSignService | `GetFileStreamAsync` | 2024-11-25 | `api/src/ERS.Application/Services/MobileSign/MobileSignService.cs:1758-1771` |
| SVC-0198 | Application | PaperService | `queryPaper` | 2025-08-05 | `api/src/ERS.Application/Services/PaperService.cs:22-30` |
| SVC-0428 | Domain | AccountDomainService | `f_getrno` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/AccountDomainService.cs:905-917` |
| SVC-0435 | Domain | AccountDomainService | `SaveCashXAccInfo` | 2025-06-17 | `api/src/ERS.Domain/DomainServices/AccountDomainService.cs:1773-1828` |
| SVC-0497 | Domain | ApprovalFlowDomainService | `UpdateNextFlowId` | 2025-07-17 | `api/src/ERS.Domain/DomainServices/ApprovalFlowDomainService.cs:4490-4509` |
| SVC-0546 | Domain | ApprovalPaperDomainService | `UpdatePaper` | 2025-08-05 | `api/src/ERS.Domain/DomainServices/ApprovalPaperDomainService.cs:328-333` |
| SVC-0631 | Domain | BDExpDomainService | `GetGeneralCostExp` | 2025-08-07 | `api/src/ERS.Domain/DomainServices/BDExpDomainService.cs:65-99` |
| SVC-0654 | Domain | BDExpenseSenarioDomainService | `GetGeneralCostExp` | 2025-08-07 | `api/src/ERS.Domain/DomainServices/BDExpenseSenarioDomainService.cs:82-106` |
| SVC-0730 | Domain | BPMDomainService | `BPMCancel` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/BPMDomainService.cs:97-129` |
| SVC-0732 | Domain | BPMDomainService | `BPMCreateSign` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/BPMDomainService.cs:174-196` |
| SVC-0735 | Domain | BPMDomainService | `BPMQueryHaveSign` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/BPMDomainService.cs:232-253` |
| SVC-0729 | Domain | BPMDomainService | `BPMTransform` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/BPMDomainService.cs:62-93` |
| SVC-0825 | Domain | CompanyDomainService | `GetCompanyBySite` | 2025-08-07 | `api/src/ERS.Domain/DomainServices/CompanyDomainService.cs:238-247` |
| SVC-0819 | Domain | CompanyDomainService | `GetCompanybySite` | 2025-06-17 | `api/src/ERS.Domain/DomainServices/CompanyDomainService.cs:60-63` |
| SVC-0820 | Domain | CompanyDomainService | `GetConpanyCodeBySite` | 2025-06-17 | `api/src/ERS.Domain/DomainServices/CompanyDomainService.cs:64-67` |
| SVC-0844 | Domain | EmployeeDomainService | `deptIdEmployees` | 2025-07-24 | `api/src/ERS.Domain/DomainServices/EmployeeDomainService.cs:45-48` |
| SVC-0851 | Domain | EmployeeDomainService | `GetCashProxy` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/EmployeeDomainService.cs:78-90` |
| SVC-0845 | Domain | EmployeeDomainService | `GetDefaultCompanyAsync` | 2025-06-17 | `api/src/ERS.Domain/DomainServices/EmployeeDomainService.cs:49-53` |
| SVC-0868 | Domain | InvoiceDomainService | `UpdateInvoiceToRequested` | 2024-11-25 | `api/src/ERS.Domain/DomainServices/InvoiceDomainService.cs:189-197` |
| SVC-0873 | Domain | InvoiceDomainService | `UpdateInvPayInfo` | 2025-07-28 | `api/src/ERS.Domain/DomainServices/InvoiceDomainService.cs:238-257` |
| SVC-0958 | Domain | MobileSignSyncDomainService | `ConvertFileInfoToBinaryString` | 2025-07-21 | `api/src/ERS.Domain/DomainServices/MobileSignSyncDomainService.cs:1379-1384` |
| SVC-0962 | Domain | MobileSignSyncDomainService | `getFileInfoList` | 2025-09-01 | `api/src/ERS.Domain/DomainServices/MobileSignSyncDomainService.cs:1544-1615` |
| SVC-0988 | Domain | MobileSignSyncDomainService | `GetFileStreamAsync` | 2025-07-21 | `api/src/ERS.Domain/DomainServices/MobileSignSyncDomainService.cs:2335-2348` |

## unused-service but RECENT code change (do not delete yet): 22

| Id | Type | Method | Last code date | Reason |
|----|------|--------|----------------|--------|
| SVC-0432 | AccountDomainService | `DownloadAccountListold` | 2026-03-07 | recent body change |
| SVC-0229 | AppConfigNewService | `GetValueBykey` | 2025-12-10 | recent body change |
| SVC-0461 | ApprovalDomainService | `AddFinanceSign` | 2026-07-14 | recent body change |
| SVC-0458 | ApprovalDomainService | `AddPayeeSign` | 2026-07-14 | recent body change |
| SVC-0472 | ApprovalDomainService | `CreateCashXSigns` | 2026-07-14 | recent body change |
| SVC-0457 | ApprovalDomainService | `CreateSignSummary` | 2026-07-14 | recent body change |
| SVC-0518 | ApprovalFlowDomainService | `CheckInvoiceNo` | 2025-09-25 | recent body change |
| SVC-0023 | ApprovalFlowService | `getDummyOrganizationHeadList` | 2025-12-02 | recent body change |
| SVC-0547 | ApprovalPaperDomainService | `addPaperNew` | 2025-11-18 | recent body change |
| SVC-0875 | InvoiceDomainService | `checkInvoicePaid` | 2026-06-23 | recent body change |
| SVC-0890 | InvoiceDomainService | `GetFont` | 2026-01-28 | recent body change |
| SVC-0889 | InvoiceDomainService | `ResolveTypeface` | 2026-01-28 | recent body change |
| SVC-0189 | InvoiceService | `getOcrId` | 2025-12-11 | recent body change |
| SVC-0927 | MailDomainService | `PaymentNextLevelApprovalEmail` | 2026-04-15 | recent body change |
| SVC-0922 | MailDomainService | `SendMailToUserForPaymenttest` | 2026-03-26 | recent body change |
| SVC-0940 | MinioDomainService | `PutHelpAsync` | 2026-08-10 | recent body change |
| SVC-0939 | MinioDomainService | `PutOcrAsync` | 2026-08-10 | recent body change |
| SVC-1023 | PaymentDomainService | `IsValidEmail` | 2026-07-06 | recent body change |
| SVC-1014 | PaymentDomainService | `QueryPageDetailList1` | 2026-07-06 | recent body change |
| SVC-1013 | PaymentDomainService | `QueryPageDetailList2` | 2026-07-06 | recent body change |
| SVC-1060 | ReportDomainService | `ConvertToCompanyTimeZone` | 2025-10-27 | recent body change |
| SVC-1070 | UberDomainService | `RejectMail` | 2026-02-24 | recent body change |

## controller-only (Service used by Controller/Swagger; NOT unused-service): 340

These need UI/Swagger judgment separately. Deleting Controller may be OK only if you accept losing Swagger entry **and** no other caller exists (already true for this tag).

| Id | Type | Method | Controller hits | File |
|----|------|--------|----------------:|------|
| SVC-0217 | AccountService | `BatchDeleteAccountlist` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0222 | AccountService | `DetailReport` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0218 | AccountService | `DownloadAccountList` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0223 | AccountService | `ExportDetailReport` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0214 | AccountService | `GenerateAccountList` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0211 | AccountService | `GetBanksBySite` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0212 | AccountService | `GetBanksWithCode` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0219 | AccountService | `GetCarryDetailExcelData` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0216 | AccountService | `GetPageAccountList` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0213 | AccountService | `GetPageAccountReceipts` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0210 | AccountService | `GetQueryBanks` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0221 | AccountService | `HeadReport` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0226 | AccountService | `HeadReportAll` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0215 | AccountService | `UpdateAccountList` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0227 | AccountService | `UpdateCashCarryStatus` | 1 | `api/src/ERS.Application/Services/Account/AccountService.cs` |
| SVC-0231 | AppConfigNewService | `GetNoNeedCheckBankCompany` | 1 | `api/src/ERS.Application/Services/AppConfig/AppConfigNewService.cs` |
| SVC-0228 | AppConfigNewService | `GetValueBycompany` | 1 | `api/src/ERS.Application/Services/AppConfig/AppConfigNewService.cs` |
| SVC-0230 | AppConfigNewService | `getVCFCodeMaintainGroup` | 1 | `api/src/ERS.Application/Services/AppConfig/AppConfigNewService.cs` |
| SVC-0025 | ApprovalFlowService | `AllReverseReject` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0000 | ApprovalFlowService | `ApplyApprovalFlowPreview` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0027 | ApprovalFlowService | `CanOperableType` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0032 | ApprovalFlowService | `DownloadSelfPendingList` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0012 | ApprovalFlowService | `GetHistoryApprovalFlow` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0030 | ApprovalFlowService | `GetOrganizationHeadList` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0028 | ApprovalFlowService | `GetPendingApprovalCompany` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0029 | ApprovalFlowService | `GetSignedApprovalCompany` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0010 | ApprovalFlowService | `OperableTypeReject` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0020 | ApprovalFlowService | `OperableTypeReturn` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0021 | ApprovalFlowService | `OperableTypeReview` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0026 | ApprovalFlowService | `PartReverseReturn` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0031 | ApprovalFlowService | `RemindPaper` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0018 | ApprovalFlowService | `Return` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0024 | ApprovalFlowService | `ReturnFinance1` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0019 | ApprovalFlowService | `UberReturn` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0013 | ApprovalFlowService | `WaytwoAddPostReview` | 1 | `api/src/ERS.Application/Services/ApprovalFlowService.cs` |
| SVC-0260 | ArBankStmtService | `GetArBankStmtExcel` | 1 | `api/src/ERS.Application/Services/ArBankStmt/ArBankStmtService.cs` |
| SVC-0261 | ArBankStmtService | `GetArBankStmtExcelData` | 1 | `api/src/ERS.Application/Services/ArBankStmt/ArBankStmtService.cs` |
| SVC-0257 | ArBankStmtService | `QueryPageArBankStmt` | 1 | `api/src/ERS.Application/Services/ArBankStmt/ArBankStmtService.cs` |
| SVC-0259 | ArBankStmtService | `UploadAsync` | 1 | `api/src/ERS.Application/Services/ArBankStmt/ArBankStmtService.cs` |
| SVC-0556 | ArPaymentPendingDomainService | `DownloadAllocateExcel` | 1 | `api/src/ERS.Domain/DomainServices/ArPaymentPendingDomainService.cs` |
| SVC-0554 | ArPaymentPendingDomainService | `GetPendingCompanies` | 1 | `api/src/ERS.Domain/DomainServices/ArPaymentPendingDomainService.cs` |
| SVC-0553 | ArPaymentPendingDomainService | `QueryPendingList` | 1 | `api/src/ERS.Domain/DomainServices/ArPaymentPendingDomainService.cs` |
| SVC-0557 | ArPaymentPendingDomainService | `UploadAllocateExcel` | 1 | `api/src/ERS.Domain/DomainServices/ArPaymentPendingDomainService.cs` |
| SVC-0034 | ArSysAccountService | `AddArSysAccount` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0036 | ArSysAccountService | `DeleteArSysAccount` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0035 | ArSysAccountService | `EditArSysAccount` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0037 | ArSysAccountService | `GetArSysAccountExcel` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0038 | ArSysAccountService | `GetArSysAccountExcelData` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0033 | ArSysAccountService | `GetPageArSysAccount` | 1 | `api/src/ERS.Application/Services/ArSysAccountService.cs` |
| SVC-0042 | ArSysBarcodeService | `BatchUpload` | 1 | `api/src/ERS.Application/Services/ArSysBarcodeService.cs` |
| SVC-0040 | ArSysBarcodeService | `GetCharities` | 1 | `api/src/ERS.Application/Services/ArSysBarcodeService.cs` |
| SVC-0039 | ArSysBarcodeService | `GetMine` | 1 | `api/src/ERS.Application/Services/ArSysBarcodeService.cs` |
| SVC-0051 | ArSysPaymentItemService | `AddArSysPaymentItem` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0056 | ArSysPaymentItemService | `BatchUploadArSysPaymentItem` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0054 | ArSysPaymentItemService | `DeleteArSysPaymentItem` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0052 | ArSysPaymentItemService | `EditArSysPaymentItem` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0048 | ArSysPaymentItemService | `GetAccountCodes` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0055 | ArSysPaymentItemService | `GetArSysPaymentItemExcel` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0046 | ArSysPaymentItemService | `GetCostCenters` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0049 | ArSysPaymentItemService | `GetCustomers` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0043 | ArSysPaymentItemService | `GetPageArSysPaymentItem` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0050 | ArSysPaymentItemService | `GetPaymentSubjectModules` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0045 | ArSysPaymentItemService | `GetPaymentSubjects` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0044 | ArSysPaymentItemService | `GetPaymentTypes` | 2 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0047 | ArSysPaymentItemService | `GetProfitCenters` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0053 | ArSysPaymentItemService | `UploadArSysPaymentItemSop` | 1 | `api/src/ERS.Application/Services/ArSysPaymentItemService.cs` |
| SVC-0058 | ArSysVcfCustomerService | `GetArSysVcfCustomerExcel` | 1 | `api/src/ERS.Application/Services/ArSysVcfCustomerService.cs` |
| SVC-0057 | ArSysVcfCustomerService | `GetPageArSysVcfCustomer` | 1 | `api/src/ERS.Application/Services/ArSysVcfCustomerService.cs` |
| SVC-0263 | AuditorService | `AddAuditor` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0265 | AuditorService | `DeleteAuditors` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0264 | AuditorService | `EditAuditor` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0266 | AuditorService | `GetEFormCodeName` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0267 | AuditorService | `GetEFormCodeNameByArea` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0268 | AuditorService | `GetFormTypeByUser` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0262 | AuditorService | `GetPageAuditors` | 1 | `api/src/ERS.Application/Services/Auditor/AuditorService.cs` |
| SVC-0280 | AuthService | `AddUserCompay` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0282 | AuthService | `AddUserRole` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0281 | AuthService | `EditUserCompay` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0276 | AuthService | `GetAppConfig` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0277 | AuthService | `GetCompanyByUserid` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0269 | AuthService | `GetCompanys` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0287 | AuthService | `GetRolesByCompany` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0278 | AuthService | `GetUserCompanyAll` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0285 | AuthService | `GetUserRoleData` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0270 | AuthService | `GetUserRoleManageableCompanys` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0275 | AuthService | `QueryMenus` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0279 | AuthService | `RemoveUserCompay` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0284 | AuthService | `RemoveUserRole` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0283 | AuthService | `UpdateUserRole` | 1 | `api/src/ERS.Application/Services/Auth/AuthService.cs` |
| SVC-0060 | BDAccountService | `AddBDAccount` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0065 | BDAccountService | `BatchUploadBDAccount` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0062 | BDAccountService | `DeleteBDAccount` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0061 | BDAccountService | `EditBDAccount` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0063 | BDAccountService | `GetBDAccountExcel` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0059 | BDAccountService | `GetPageBDAcct` | 1 | `api/src/ERS.Application/Services/BDAccountService.cs` |
| SVC-0067 | BDAllowedDepartmentsService | `AddBDAllowedDepartment` | 1 | `api/src/ERS.Application/Services/BDAllowedDepartmentsService.cs` |
| SVC-0072 | BDAllowedDepartmentsService | `BatchUploadBDAllowedDepartment` | 1 | `api/src/ERS.Application/Services/BDAllowedDepartmentsService.cs` |
| SVC-0069 | BDAllowedDepartmentsService | `DeleteBDAllowedDepartment` | 1 | `api/src/ERS.Application/Services/BDAllowedDepartmentsService.cs` |
| SVC-0068 | BDAllowedDepartmentsService | `EditBDAllowedDepartment` | 1 | `api/src/ERS.Application/Services/BDAllowedDepartmentsService.cs` |
| SVC-0071 | BDAllowedDepartmentsService | `GetBDAllowedDepartmentExcelData` | 1 | `api/src/ERS.Application/Services/BDAllowedDepartmentsService.cs` |

