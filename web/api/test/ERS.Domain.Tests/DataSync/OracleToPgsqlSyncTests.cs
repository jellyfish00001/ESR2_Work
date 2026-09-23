using ERS.OracleToPostgreSQL;

namespace ERS.DataSync
{
    public class OracleToPgsqlSyncTests : ERSDomainTestBase
    {
        private IOracleToPgsqlRepository _oracleToPgsqlRepository;

        public OracleToPgsqlSyncTests()
        {
            _oracleToPgsqlRepository = GetRequiredService<IOracleToPgsqlRepository>();
        }

    }
}
