using ERS.Entities;
using System;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace ERS.IRepositories
{
    /// <summary>
    /// 郵件範本（mailtemple）
    /// </summary>
    public interface IMailtemplateRepository : IRepository<Mailtemplate, Guid>
    {
        /// <summary>
        /// 依公司、mailtype、module 取得範本（公司列優先於 ALL）
        /// </summary>
        Task<Mailtemplate> GetTemplate(string company, int mailType, string module);
    }
}
