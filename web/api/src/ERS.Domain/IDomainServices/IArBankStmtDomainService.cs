using ERS.DTO;
using ERS.DTO.ArBankStmt;
using ERS.DTO.ArPayment;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.IDomainServices
{
    /// <summary>
    /// ArBankStmt DomainService Interface - 定義業務服務方法簽名
    /// </summary>
    public interface IArBankStmtDomainService
    {
        /// <summary>
        /// 查詢對賬單分頁數據
        /// </summary>
        Task<Result<ArBankStmtDto>> QueryPageArBankStmt(Request<ArBankStmtQueryParamDto> request, bool isExcel = false);

        /// <summary>
        /// 更新狀態（無須開單）
        /// </summary>
        Task<Result<string>> UpdateStatusAsync(ArBankStmtUpdateStatusParamDto input, string userid);

        /// <summary>
        /// 上傳對賬單
        /// </summary>
        Task<Result<List<ArBankStmtUploadErrorDto>>> UploadAsync(ArBankStmtUploadParamDto input, string userId);

        /// <summary>
        /// 下載對賬單 Excel
        /// </summary>
        Task<byte[]> GetArBankStmtExcel(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 取得 Excel 匯入數據
        /// </summary>
        Task<Result<ExcelDto<dynamic>>> GetArBankStmtExcelData(Request<ArBankStmtQueryParamDto> request);

        /// <summary>
        /// 查詢已支付銀行單據（用於支付單據編輯）
        /// 根據支付方式查詢相應的已支付銀行單據
        /// </summary>
        Task<Result<ArBankStmtDto>> QueryPaidDocumentsAsync(ArBankStmtPaidDocumentsQueryDto queryParam);

        /// <summary>
        /// 將繳款單號寫入對帳單 rno；若已綁定其他單號則報錯
        /// </summary>
        Task<Result<string>> BindPaymentSlipRnoAsync(Guid stmtId, string rno);

        /// <summary>
        /// 繳款單取消時釋放對帳單 rno（依繳款單號清除綁定）
        /// </summary>
        Task<Result<string>> UnbindPaymentSlipRnoAsync(string rno);
        
        Task<Result<string>> GetActialAmount(ArPaymentDetailDto detailDto);

        /// <summary>
        /// 依對帳單所在資料表回傳非 TW 銀行名稱
        /// </summary>
        Task<string> ResolveMatchedBankName(Guid stmtId);


        /// <summary>
        /// 依對帳單所在資料表回傳非 TW 收款帳號（寫入 d.bank_account）
        /// </summary>
        Task<string> ResolveMatchedBankAccount(Guid stmtId);

        /// <summary>
        /// Ar_Paymeny_Detail 富邦入帳金額加總
        /// </summary>
        Task<decimal> GetFubonAmount(List<string> bankList);

        /// <summary>
        /// 上傳富邦帳號金額 (DEV)
        /// </summary>
        Task<Result<string>> fubonUpload(IFormFile file, string userid);
    }
}
