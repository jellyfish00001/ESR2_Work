using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERS.UberToERS
{
    public interface IUberToERSRepository
    {
        //获取昨天交易数据生成签核
        Task TransactionToSign();

        //駁回單據
        Task TransactionToReject();

        void test();

        Task SyncSignStatus();

        string GetDeptIdToCsv(string company);
        IList<Model.uber_employees> GetAllEmployees();
        string GetEmployeesToCsv(IList<Model.uber_employees> uber_Employees, bool isReMove = false);
        void CsvInsDB(string csvFiledName, string csvContent, bool isDailly = true, string company = "", string minioPath = "");
        IList<Model.uber_group> GetUberGroup();
    }
}