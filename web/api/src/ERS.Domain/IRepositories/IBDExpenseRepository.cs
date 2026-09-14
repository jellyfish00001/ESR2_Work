using ERS.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    public interface IBDExpenseRepository : IRepository<BDExpense, Guid>
    {
        Task<List<BDExpense>> GetExpenseCodes();

        Task<BDExpense> GetExpenseByCode(string expenseCode);

        /// <summary>
        /// 依 expenseCode + area 取得對應語系的費用名稱。
        /// area: CN, MX, MY, PH, SG, TW, US, VN
        /// </summary>
        Task<string> GetExpenseNameByCodeAndArea(string expenseCode, string area);
    }
}
