using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IFinreviewRepository : IRepository<FinancialApprover, Guid>
    {
        Task<IList<FinancialApprover>> GetFinanceByPlant(string company, string plant);
        Task<IList<FinancialApprover>> ReadOnlyByCompany(string company, List<string> stepnames);
        Task<bool> IsAccountantOrNot(string userId);
        Task<FinancialApprover> GetFinreviewById(Guid? Id);
        Task<List<FinancialApprover>> GetFinreviewsByIds(List<Guid?> Ids);
        Task<IList<FinancialApprover>> GetCashXFinanceByCompany(string companycode);
        Task<IList<FinancialApprover>> GetFinanceApprover(string company, string plant, string category, string stepName);

    }
}
