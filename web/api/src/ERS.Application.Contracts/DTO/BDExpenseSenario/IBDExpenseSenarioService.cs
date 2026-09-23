using ERS.DTO.BDExp;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.DTO.BDExpenseSenario
{
    public interface IBDExpenseSenarioService
    {
        Task<Result<List<BDExpFormDto>>> GetPageExpenseCategory(Request<BDExpParamDto> request);
        Task<Result<List<string>>> GetAccountantSubject(string company);
        Task<Result<List<string>>> GetClassNo();
        Task<Result<string>> AddExpenseCategory(AddBDExpDto request, string userId);
        Task<Result<string>> EditExpenseCategory(EditBDExpDto request, string userId);
        Task<Result<string>> DeleteExpenseCategory(Guid id);
        Task<Byte[]> GetExpenseCategoryExcel(BDExpParamDto request);
        Task<Result<List<UploadBDExpDto>>> BatchUploadBDExp(IFormFile excelFile, string userId);
        Task<Result<List<BDExpDto>>> GetXZExp(string company);
        Task<Result<List<BDExpDto>>> GetExpenseCodes();

        Task<BDSenarioDto> GetSenarioById(Guid id);
        Task<List<BDSenarioOptionDto>> SearchSenarioOptionsByKeyword(BDSenarioOptionFilterDto bDSenarioOptionFilterDto);
        Task<Result<List<BDSenarioOptionDto>>> GetSenarioByExpenseCode(BDSenariCodeDto bDSenarioOptionDto);
    }
}