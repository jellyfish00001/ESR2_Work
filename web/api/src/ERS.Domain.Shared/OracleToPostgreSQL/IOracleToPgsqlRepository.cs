namespace ERS.OracleToPostgreSQL
{
    public interface IOracleToPgsqlRepository
    {
        void OracleToPgsqlDataSync(string xmlFileName, string db = "PSDB");
        void OracleToPgsqlDataSyncForBankAccount(string xmlFileName, string db = "PSDB");
    }
}
