using System;
using System.Linq;
using System.Threading.Tasks;
using ERS.Dapper;
using ERS.IRepositories;
using Volo.Abp.DependencyInjection;

namespace ERS.Repositories
{
    /// <summary>
    /// 富邦虛擬帳號流水（PostgreSQL sequence）
    /// </summary>
    public class BankAcctSeqRepository : IBankAcctSeqRepository, ITransientDependency
    {
        private readonly IDapperFactory _dapperFactory;

        public BankAcctSeqRepository(IDapperFactory dapperFactory)
        {
            _dapperFactory = dapperFactory;
        }

        /// <summary>
        /// 取得下一號 bank_acct_seq
        /// </summary>
        public async Task<int> NextAsync()
        {
            DapperHelper dapper = _dapperFactory.CreateConnection();
            var rows = await dapper.QueryAsync<int>("SELECT nextval('bank_acct_seq') as no");
            int no = rows.FirstOrDefault();
            if (no <= 0)
            {
                throw new Exception("require bank_acct_seq error");
            }

            return no;
        }
    }
}
