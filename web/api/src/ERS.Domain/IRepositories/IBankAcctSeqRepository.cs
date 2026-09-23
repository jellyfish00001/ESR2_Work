using System.Threading.Tasks;

namespace ERS.IRepositories
{
    /// <summary>
    /// 富邦虛擬帳號流水 bank_acct_seq
    /// </summary>
    public interface IBankAcctSeqRepository
    {
        /// <summary>
        /// 取得下一號 bank_acct_seq
        /// </summary>
        Task<int> NextAsync();
    }
}
