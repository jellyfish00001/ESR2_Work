using Analysis_Document.Models.DataFormat;
using azure_ocr_api.src.Analysis_Document.DTOs;

namespace Analysis_Document.Respositories
{
    public class DataFormatDbHandle
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DataFormatDbHandle> _logger;
        public DataFormatDbHandle(AppDbContext context, ILogger<DataFormatDbHandle> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<RuleBase>> GetRuleBase()
        {
            List<RuleBase> ruleBases = new List<RuleBase>();
            try
            {
                var sql = @"SELECT id, rule_name, description, create_user, create_time FROM rule_base";
                ruleBases = await _context.MyFromSqlRawAsync<RuleBase>(sql);
                return ruleBases;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving rule base from database.");
                throw;
            }
        }
        public async Task<List<DataFormattingBase>> GetDataFormattingBase(DataFormattingBase dataFormattingBase)
        {
            List<DataFormattingBase> dataFormats = new List<DataFormattingBase>();
            try
            {
                Console.WriteLine("GetDataFormattingBase called with parameters: " + dataFormattingBase);
                var sql = "";
                if (dataFormattingBase == null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split, 
                source_format, target_format, string_length, create_user, create_time 
                FROM data_formatting_base";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(sql);
                }
                else if (dataFormattingBase.model_id != null && dataFormattingBase.source_keyname != null
                && dataFormattingBase.target_keyname != null && dataFormattingBase.rule_name != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base 
                WHERE model_id = {0} AND source_keyname = {1}
                AND target_keyname = {2} AND rule_name = {3}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                        sql,
                        dataFormattingBase.model_id,
                        dataFormattingBase.source_keyname,
                        dataFormattingBase.target_keyname,
                        dataFormattingBase.rule_name
                    );
                }
                else if (dataFormattingBase.model_id != null && dataFormattingBase.source_keyname != null
                && dataFormattingBase.target_keyname != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base 
                WHERE model_id = {0} AND source_keyname = {1}
                AND target_keyname = {2}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                        sql,
                        dataFormattingBase.model_id,
                        dataFormattingBase.source_keyname,
                        dataFormattingBase.target_keyname
                    );
                }
                else if (dataFormattingBase.model_id != null && dataFormattingBase.source_keyname != null
                && dataFormattingBase.rule_name != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base 
                WHERE model_id = {0} AND source_keyname = {1}
                AND rule_name = {2}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.model_id,
                            dataFormattingBase.source_keyname,
                            dataFormattingBase.rule_name
                        );
                }
                else if (dataFormattingBase.model_id != null && dataFormattingBase.target_keyname != null
                && dataFormattingBase.rule_name != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base 
                WHERE model_id = {0} AND target_keyname = {1}
                AND rule_name = {2}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.model_id,
                            dataFormattingBase.target_keyname,
                            dataFormattingBase.rule_name
                        );
                }
                else if (dataFormattingBase.source_keyname != null && dataFormattingBase.target_keyname != null
                && dataFormattingBase.rule_name != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base WHERE source_keyname = {0}
                AND target_keyname = {1} AND rule_name = {2}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.source_keyname,
                            dataFormattingBase.target_keyname,
                            dataFormattingBase.rule_name
                        );
                } else if (dataFormattingBase.model_id != null && dataFormattingBase.source_keyname != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base 
                WHERE model_id = {0} AND source_keyname = {1}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.model_id,
                            dataFormattingBase.source_keyname
                        );
                }
                else if (dataFormattingBase.model_id != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base WHERE model_id = {0}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.model_id
                        );
                }
                else if (dataFormattingBase.source_keyname != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base WHERE source_keyname = {0}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.source_keyname
                        );
                }
                else if (dataFormattingBase.target_keyname != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base WHERE target_keyname = {0}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.target_keyname
                        );
                }
                else if (dataFormattingBase.rule_name != null)
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base WHERE rule_name = {0}";
                    dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                            sql,
                            dataFormattingBase.rule_name
                        );
                }
                else
                {
                    sql = @"SELECT id, model_id, source_keyname, target_keyname, rule_name, 
                    split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time
                FROM data_formatting_base";
                dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                        sql
                    );
                }
               /* dataFormats = await _context.MyFromSqlRawAsync<DataFormattingBase>(
                    sql,
                    dataFormattingBase.model_id,
                    dataFormattingBase.source_keyname,
                    dataFormattingBase.target_keyname,
                    dataFormattingBase.rule_name
                );*/
                _logger.LogInformation("Retrieved {Count} data formatting records from the database.",
                 dataFormats.Count);

                return dataFormats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving data formatting base from database.");
                return new List<DataFormattingBase>();
            }
        }

        public async Task AddDataFormattingBase(DataFormattingBase dataFormattingBase)
        {
            try
            {
                var sql = @"INSERT INTO data_formatting_base 
                (model_id, source_keyname, target_keyname, rule_name, split_by, number_of_split,
                source_format, target_format, string_length, create_user, create_time)
                VALUES ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10})";
                await _context.MyExecuteSqlRawAsync(sql,
                dataFormattingBase.model_id ?? string.Empty,
                dataFormattingBase.source_keyname ?? string.Empty,
                dataFormattingBase.target_keyname ?? string.Empty,
                dataFormattingBase.rule_name ?? string.Empty,
                dataFormattingBase.split_by ?? string.Empty,
                dataFormattingBase.number_of_split ?? string.Empty,
                dataFormattingBase.source_format ?? string.Empty,
                dataFormattingBase.target_format ?? string.Empty,
                dataFormattingBase.string_length ?? string.Empty,
                dataFormattingBase.create_user ?? string.Empty,
                dataFormattingBase.create_time ?? DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding data formatting base to database.");
                throw;
            }
        }

        public async Task UpdateDataFormattingBase(DataFormattingBase dataFormattingBase)
        {
            try
            {
                var sql = @"UPDATE data_formatting_base SET model_id = {0}, 
                source_keyname = {1}, target_keyname = {2},
                rule_name = {3}, split_by = {4}, number_of_split = {5},
                source_format = {6}, target_format = {7}, string_length = {8},
                create_user = {9}, create_time = {10}
                WHERE id = {11}";
                await _context.MyExecuteSqlRawAsync(sql, 
                    dataFormattingBase.model_id ?? string.Empty,
                    dataFormattingBase.source_keyname ?? string.Empty,
                    dataFormattingBase.target_keyname ?? string.Empty,
                    dataFormattingBase.rule_name ?? string.Empty,
                    dataFormattingBase.split_by ?? string.Empty,
                    dataFormattingBase.number_of_split ?? string.Empty,
                    dataFormattingBase.source_format ?? string.Empty,
                    dataFormattingBase.target_format ?? string.Empty,
                    dataFormattingBase.string_length ?? string.Empty,
                    dataFormattingBase.create_user ?? string.Empty,
                    dataFormattingBase.create_time ?? DateTime.UtcNow,
                    dataFormattingBase.id ?? 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating data formatting base in database.");
                throw;
            }
        }
        public async Task DeleteDataFormattingBase(long id)
        {
            try
            {
                var sql = @"DELETE FROM data_formatting_base WHERE id = {0}";
                await _context.MyExecuteSqlRawAsync(sql, id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting data formatting base from database.");
                throw;
            }
        }

        public async Task SaveDataFormattingBaseLog(long id, string flag, string user)
        {
            try
            {
                var sql = @"INSERT INTO data_formatting_base_log
                (id,model_id, source_keyname, target_keyname, rule_name, split_by, number_of_split, 
                source_format, target_format, string_length, create_user, create_time, 
                delete_user, delete_time, operation_flag)
                SELECT id, model_id, source_keyname, target_keyname, rule_name, split_by, number_of_split, 
                source_format, target_format, string_length, create_user, create_time,{2}, now(), {1}
                FROM data_formatting_base where id = {0}";
                await _context.MyExecuteSqlRawAsync(sql, id, flag, user );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving data formatting base log to database.");
                throw;
            }
        }

    }
}