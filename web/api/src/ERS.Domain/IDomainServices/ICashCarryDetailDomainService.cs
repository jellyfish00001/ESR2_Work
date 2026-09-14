
using ERS.DTO;
using ERS.DTO.CashCarryDetail;
using ERS.DTO.CashFile;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace ERS.IDomainServices
{
    public interface ICashCarryDetailDomainService : IDomainService
    {
        Task<Result<string>> UpdateCashCarrydetail([FromBody] RequestCashCarryDetailDto requestDetailDto, string userid);
        Task<Result<List<CashCarryDetailDto>>> GetCarryDetailByRno(string rno);
        Task SendToSap();
        Task<bool> CheckIsPostFailandFinance2(string rno, List<string> allowedUserIds, string type, string company);

        Task<bool> CheckIsFinance1or2(string rno, List<string> allowedUserIds, string company);

        /// <summary>
        /// 將前端傳入的 alluserid（逗號分隔）轉為 List；若為空則使用 currentUserId 作為單一元素。
        /// </summary>
        List<string> ToAllowedUserIds(string alluserid, string currentUserId);
        Task<bool> CheckAllReversedStatus(string rno);
        Task<bool> CheckStatusCanReject(string rno);
        Task<Result<string>> RePostToSAP(string rno, string userId);

        /// <summary>
        /// 檢核入帳明細欄位長度
        /// </summary>
        Task<Result<string>> ValidateCashCarrydetailFieldLength(string rno);
        Task ProcessSingleRnoAsync(string rno);
        Task<Result<string>> UpdateReverseDocno([FromBody] Request<CashCarryStatusDto> request, string userId);
        Task<Result<string>> CashCarryByFile([FromBody] Request<UpdateFileRequestDto> request, string userId);
    }
}
