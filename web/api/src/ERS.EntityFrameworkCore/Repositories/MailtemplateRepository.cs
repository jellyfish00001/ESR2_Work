using ERS.Entities;
using ERS.EntityFrameworkCore;
using ERS.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using static ERS.ERSConsts;

namespace ERS.Repositories
{
    /// <summary>
    /// 郵件範本（mailtemple）
    /// </summary>
    public class MailtemplateRepository : EfCoreRepository<ERSDbContext, Mailtemplate, Guid>, IMailtemplateRepository
    {
        private const string CompanyAll = "ALL";

        public MailtemplateRepository(IDbContextProvider<ERSDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 依公司、mailtype、module 取得一筆郵件範本
        /// </summary>
        public async Task<Mailtemplate> GetTemplate(string company, int mailType, string module)
        {
            // 呼叫端應傳 AP／AR；未傳時視為現行費用報銷 AP
            string normalizedModule = NormalizeModule(module);
            var dbSet = await GetDbSetAsync();

            // 公司：該公司列或共用 ALL；再依信件類型、未刪除列
            IQueryable<Mailtemplate> query = dbSet.AsNoTracking()
                .Where(x => (x.company == CompanyAll || x.company == company)
                    && x.mailtype == mailType
                    && !x.isdeleted);

            // AP：相容尚未填 module 的舊資料；AR 等其他模組只取完全相符列，避免誤用 AP 範本
            if (string.Equals(normalizedModule, MailTemplateModule.Ap, StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.module == null || x.module == MailTemplateModule.Ap);
            }
            else
            {
                query = query.Where(x => x.module == normalizedModule);
            }

            // company desc：該公司列（如 WIH）會排在 ALL 前面，優先用公司專屬範本
            Mailtemplate template = await query
                .OrderByDescending(x => x.company)
                .FirstOrDefaultAsync();

            // 內文 @Helpdesk 換成欄位 helpdesk；mailtype=13 錯誤日誌信維持原文
            ApplyHelpdeskReplace(template, mailType);
            return template;
        }

        /// <summary>
        /// 正規化 module；空白視為 AP
        /// </summary>
        private static string NormalizeModule(string module)
        {
            if (string.IsNullOrWhiteSpace(module))
            {
                return MailTemplateModule.Ap;
            }

            return module.Trim().ToUpperInvariant();
        }

        /// <summary>
        /// 將 mailmsg 的 @Helpdesk 換成 helpdesk（mailtype=13 維持原文）
        /// </summary>
        private static void ApplyHelpdeskReplace(Mailtemplate template, int mailType)
        {
            if (template == null)
            {
                return;
            }

            if (mailType == (int)MailTemplateType.ErrorMail)
            {
                return;
            }

            if (string.IsNullOrEmpty(template.mailmsg))
            {
                return;
            }

            string helpdesk = template.helpdesk ?? string.Empty;
            template.mailmsg = template.mailmsg.Replace("@Helpdesk", helpdesk);
        }
    }
}
