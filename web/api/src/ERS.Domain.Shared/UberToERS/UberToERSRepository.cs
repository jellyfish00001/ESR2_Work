﻿using ERS.OracleToPostgreSQL;
using ERS.UberToERS.Model;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using System.Text;

namespace ERS.UberToERS
{
    public class UberToERSRepository : IUberToERSRepository, IScopedDependency
    {
        private IConfiguration _Configuration;

        public UberToERSRepository(IConfiguration Configuration)
        {
            _Configuration = Configuration;
        }

        /// <summary>
        /// 获取昨天数据生成签核
        /// </summary>
        public async Task TransactionToSign()
        {
            string rno = "";
            string tripId = "";
            try
            {
                Console.WriteLine("Uber_TransactionToSign----------------start----------------" + System.DateTime.Now);
                DataTable dataTable = new DataTable();
                string sql = "";

                // ERS 2.0 DEV DB 
                string erswwdb = _Configuration.GetSection("PS:PSDB").Value.Trim();
                NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);

                // 取得待生成申請單的 UBER 單據
                sql = "SELECT * FROM uber_transactional_day WHERE rno IS NULL AND sign_status=:status AND isdeleted = false";
                dataTable = ersww.GetDataTable(sql, new { status = "temporary" });

                Console.WriteLine("Uber_TransactionToSign----------------待生成申请单行数： " + dataTable.Rows.Count);
                if (dataTable.Rows.Count > 0)
                {
                    // 取得國定假日 (依據公司別)
                    List<uber_holiday> holidataList = GetCompanyHoliday(dataTable);

                    // ERS 1.0 QAS DB
                    string erswihdb = _Configuration.GetSection("PS:ERSWIHDB").Value.Trim();
                    OracleHelp erswih = new OracleHelp(erswihdb);

                    // 定義資料型別 uber_transactional
                    List<uber_transactional_day> transactionalDays = new List<uber_transactional_day>();
                    foreach (DataRow row in dataTable.Rows)
                    {
                        uber_transactional_day uberdetail = DataRowToModel<uber_transactional_day>(row);
                        transactionalDays.Add(uberdetail);
                    }

                    // 針對為申請單據進行處理
                    foreach (var item in transactionalDays)
                    {
                        // 检查 EmployeeId 是否为空或无效
                        sql = "select * from CASH.EMPLOYEE where MAIL=:mail";
                        DataTable employee = erswih.GetDataTable(sql, new { mail = item.email });
                        if (employee.Rows.Count == 0)
                        {
                            Console.WriteLine($"Skipping transaction as EmployeeId is not valid for index: {item.email}");
                            continue;
                        }
                        else
                        {
                            item.employee_id = employee.Rows[0]["EMPLID"].ToString();
                        }

                        // 检查 Distance距离 是否为0
                        if (item.distance <= 0) // 检查 Distance 是否为 0 或小于 0
                        {
                            Console.WriteLine($"Skipping transaction as Distance is invalid (<= 0) for EmployeeId: {item.distance}");
                            continue;
                        }

                        // 检查 TransactionType 是否等于 "Adjustment"
                        if (item.transaction_type == "Adjustment")
                        {
                            Console.WriteLine($"Skipping transaction as TransactionType is 'Adjustment' for EmployeeId: {item.transaction_type}");
                            continue;
                        }

                        // 檢查方案若為 深夜加班 則多判斷是否為國定假日或者是六日
                        if (item.program == "深夜加班")
                        {
                            // 國定假日清單
                            var holidays = holidataList.Where(w => w.HolidaySchedule == item.company);

                            // 交易時間戳
                            DateTime transactionDateTime = item.transaction_timestamp.Value.DateTime;

                            // 檢查是否為 六日
                            if (transactionDateTime.DayOfWeek == DayOfWeek.Saturday || transactionDateTime.DayOfWeek == DayOfWeek.Sunday)
                            {
                                Console.WriteLine($"Transaction date falls on a weekend for index: {item.trip_id}. Skipping...");
                                continue; // 跳过到下一个
                            }

                            // 檢查是否為 國定假日
                            if (holidays.Any(h => h.HolidayDate.HasValue && h.HolidayDate.Value.Date == transactionDateTime.Date))
                            {
                                Console.WriteLine($"Transaction date is a holiday for index: {item.trip_id}. Skipping...");
                                continue; // 跳过到下一个
                            }
                        }

                        // 單據編號身成
                        rno = "U" + System.DateTime.Now.ToString("yyyyMMdd") + Getseq();
                        decimal amount = Convert.ToDecimal(item.transaction_amount_in_home_currency);

                        //放的预约日期 (先格式化日期和时间部分)
                        string formattedDate = DateTimeHelper.ConvertToDateFormat(item.request_date.ToString()); // 应该返回 yyyy-MM-dd
                        string formattedTime = DateTimeHelper.ConvertTo24HourFormat(item.request_time.ToString()); // 应该返回 HH:mm:ss

                        // 转换为 DateTime 类型
                        DateTime startdate = DateTimeHelper.ConvertToDateTime(formattedDate, formattedTime);

                        Console.WriteLine("Converted DateTime: " + startdate); // 输出: 2023-10-10 14:30:00
                        string startdatestr = formattedDate + " " + formattedTime;
                        List<string> insertSqls = new List<string>();
                        List<object> insertParams = new List<object>();
                        List<string> procedures = new List<string>();
                        List<object> proceduresCondition = new List<object>();

                        string program = item.program.ToString();
                        string company = GetCompanyByUserId(item.employee_id.ToString().Trim());

                        // CASH_FORM_UBER_HEAD (TABLE)
                        sql = "INSERT INTO CASH_FORM_UBER_HEAD(EMPLID,RNO,FORM_CODE,COMAPNY,NAME,PROJECTCODE,CUSER,CDATE,MUSER,MDATE,PROGRAM) " +
                          "VALUES(:emplid,:rno,:form_code,:company,:name,:projectcode,:cuser,:cdate,:muser,:mdate,:program)";
                        string projCode = string.Empty;
                        var condition_insert = new
                        {
                            emplid = item.employee_id,
                            rno = rno,
                            form_code = "CASH_UBER",
                            company = company,
                            name = employee.Rows[0]["CNAME"],
                            projectcode = projCode,
                            cuser = item.employee_id,
                            cdate = System.DateTime.Now,
                            muser = item.employee_id,
                            mdate = System.DateTime.Now,
                            program = program
                        };
                        insertSqls.Add(sql);
                        insertParams.Add(condition_insert);

                        // CASH.CASH_FORM_UBER_DETAIL (TABLE)
                        sql = @"INSERT INTO CASH.CASH_FORM_UBER_DETAIL
(FORM_CODE, RNO, ITEM, STARTDATE, DESTINATION, ORIGIN, STATUS, AMOUNT, CUSER, CDATE, MUSER, MDATE, REASON, EXPCODE, EMPLID, NAME, DEPTID)
VALUES(:form_code,:rno,:item,:startdate,:destination,:origin, :status,:amount,:cuser, :cdate,:muser, :mdate,:reason,'',:emplid,:name,:deptid)";
                        var condition = new
                        {
                            form_code = "CASH_UBER",
                            rno = rno,
                            item = item.trip_id.ToString(),
                            startdate = startdate,
                            destination = item.city.ToString() + item.drop_off_address,
                            origin = item.city.ToString() + item.pickup_address,
                            status = "P",
                            amount = amount,
                            cuser = item.employee_id,
                            cdate = System.DateTime.Now,
                            muser = item.employee_id,
                            mdate = System.DateTime.Now,
                            reason = item.expense_memo,
                            emplid = item.employee_id,
                            name = employee.Rows[0]["CNAME"],
                            deptid = item.expense_code
                        };
                        insertSqls.Add(sql);
                        insertParams.Add(condition);

                        // CASH.E_FORM_HEAD (TABLE)
                        sql = "INSERT INTO CASH.E_FORM_HEAD(FORM_CODE, RNO, CUSER, CNAME, CDATE, CEMPLID, STEP, APID, STATUS, NEMPLID, ADDUSER)" +
                           "VALUES(:form_code, :rno, :cuser, :cname,:cdate, :cemplid, :step, :apid, :status, :nemplid, :adduser)";
                        var condition_insert1 = new
                        {
                            form_code = "CASH_UBER",
                            rno = rno,
                            cuser = item.employee_id,
                            cname = "",
                            cdate = System.DateTime.Now,
                            cemplid = "",
                            step = 1,
                            apid = "RQ905",
                            status = 'P',
                            nemplid = "",
                            adduser = ""
                        };
                        insertSqls.Add(sql);
                        insertParams.Add(condition_insert1);
                        //签核
                        string signUserId = "";
                        string stepname = "";
                        int count = 1;
                        if (program == "交通車無法搭乘")//签总务 10704054 Ricky LS Chen
                        {
                            stepname = "總務";
                            signUserId = "10704054";
                            count = 10; //总务签核
                        }
                        else
                        {
                            stepname = "申請人";
                            signUserId = item.employee_id.ToString().Trim();
                        }
                        sql = "select * from EMPLOYEE WHERE EMPLID=:emplid";
                        var condition5 = new { emplid = signUserId };
                        DataTable employeeTable = erswih.GetDataTable(sql, condition5);
                        sql = "select * from  emp_org WHERE DEPTID=:deptid";
                        var conditiondept = new { deptid = employeeTable.Rows[0]["DEPTID"] };
                        DataTable deptTable = erswih.GetDataTable(sql, conditiondept);
                        sql = "INSERT INTO CASH.E_FORM_ALIST(FORM_CODE, RNO, STEP, CEMPLID, STATUS, DEPTID, DEPTN, STEPNAME, UUSER, UDATE, SEQ)" +
                               "VALUES(:form_code, :rno, :step, :cemplid, :status, :deptid, :deptn, :stepname, :uuser, :udate, :seq)";
                        var condition_insert2 = new
                        {
                            form_code = "CASH_UBER",
                            rno = rno,
                            step = count,
                            cemplid = signUserId,
                            status = "C",
                            deptid = employeeTable.Rows[0]["DEPTID"],
                            deptn = deptTable.Rows[0]["DESCR"],
                            stepname = stepname,
                            uuser = item.employee_id,
                            udate = System.DateTime.Now,
                            seq = count
                        };
                        insertSqls.Add(sql);
                        insertParams.Add(condition_insert2);

                        sql = "SELECT * FROM MAILTEMPLATE m where m.MAILTYPE=:Mailtype";
                        var conditionMail = new { Mailtype = "7" };
                        DataTable resMail = erswih.GetDataTable(sql, conditionMail);
                        string mailMsg = resMail.Rows[0]["MAILMSG"].ToString();
                        sql = "select * from EMPLOYEE where EMPLID=:emplid";
                        var conditionEmp = new { emplid = signUserId };
                        var resEmp = erswih.GetDataTable(sql, conditionEmp);
                        mailMsg = mailMsg.Replace("{0}", resEmp.Rows[0]["ENAME"].ToString());
                        mailMsg = mailMsg.Replace("{1}", rno);
                        mailMsg = mailMsg.Replace("{2}", employee.Rows[0]["CNAME"].ToString());
                        sql = "SELECT * FROM APPCONFIG a where a.KEY=:key";
                        var conditionApp = new { key = "Mail_WebURL" };
                        var resApp = erswih.GetDataTable(sql, conditionApp);
                        mailMsg = mailMsg.Replace("{3}", resApp.Rows[0]["VALUE"].ToString());
                        var conditionAppWisign = new { key = "WiSign_WebURL" };
                        var wisign = erswih.GetDataTable(sql, conditionAppWisign);
                        mailMsg = mailMsg.Replace("{4}", wisign.Rows[0]["VALUE"].ToString());
                        mailMsg = mailMsg.Replace("{5}", System.DateTime.Now.ToString("yyyy-MM-dd"));
                        string mailAddress = string.Empty;
                        sql = "SELECT VALUE FROM APPCONFIG a WHERE KEY='REPLACE_MAIL'";
                        var resMailAddres = erswih.GetDataTable(sql);
                        if (!string.IsNullOrEmpty(resMailAddres.Rows[0]["VALUE"].ToString()))
                            mailAddress = resMailAddres.Rows[0]["VALUE"].ToString();
                        else
                            mailAddress = resEmp.Rows[0]["MAIL"].ToString();
                        procedures.Add("P_SEND_EMAIL");
                        string subject = resMail.Rows[0]["SUBJECT"].ToString().Replace("{0}", rno);
                        var procedure_pram = new
                        {
                            MAIL_TO = mailAddress,
                            MAIL_CC = "",
                            MAIL_SUB = subject,
                            MAIL_TXT = mailMsg
                        };
                        proceduresCondition.Add(procedure_pram);

                        if (program != "交通車無法搭乘")
                        {
                            sql = "SELECT TREE_LEVEL_NUM FROM DOA d WHERE DTYPE ='A1' AND COMPANY=:company AND :maxAmount<=eamt AND :maxAmount>=samt and Effdate=" +
                         "( SELECT max(effdate) FROM DOA d WHERE DTYPE ='A1' AND COMPANY=:company AND :maxAmount<=eamt AND :maxAmount>=samt)";
                            var condition_doa = new { company = company, maxAmount = amount };
                            DataTable res = erswih.GetDataTable(sql, condition_doa);

                            if (res.Rows.Count > 0) 
                            {
                                sql = "SELECT o.DESCR_A ,x.DEPTID,x.DESCR,x.MANAGER_ID,o.TREE_LEVEL_NUM FROM EMP_ORG_LV o,  (SELECT * FROM EMP_ORG START WITH deptid=:dept CONNECT BY PRIOR  UPORG_CODE_A =deptid) x WHERE o.TREE_LEVEL_NUM = x.TREE_LEVEL_NUM";
                                var condition1 = new { dept = item.expense_code };
                                DataTable signTable = erswih.GetDataTable(sql, condition1);
                                foreach (DataRow n in signTable.Rows)
                                {
                                    count++;
                                    string status = "C";
                                    if (count > 1)
                                    {
                                        status = "U";
                                    }
                                    sql = "INSERT INTO CASH.E_FORM_ALIST(FORM_CODE, RNO, STEP, CEMPLID, STATUS, DEPTID, DEPTN, STEPNAME, UUSER, UDATE, SEQ)" +
                                        "VALUES(:form_code, :rno, :step, :cemplid, :status, :deptid, :deptn, :stepname, :uuser, :udate, :seq)";
                                    var condition_insert3 = new
                                    {
                                        form_code = "CASH_UBER",
                                        rno = rno,
                                        step = count,
                                        cemplid = n["MANAGER_ID"],
                                        status = status,
                                        deptid = n["DEPTID"],
                                        deptn = n["DESCR"],
                                        stepname = n["DESCR_A"],
                                        uuser = item.employee_id,
                                        udate = System.DateTime.Now,
                                        seq = count
                                    };
                                    insertSqls.Add(sql);
                                    insertParams.Add(condition_insert3);

                                    if (Convert.ToInt32(n["TREE_LEVEL_NUM"]) <= Convert.ToInt32(res.Rows[0]["TREE_LEVEL_NUM"]))
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        sql = "INSERT INTO CASH.E_FORM_AUSER(FORM_CODE,RNO,CEMPLID,SEQ,USED)VALUES(:form_code, :rno, :cemplid, :seq, :used)";
                        var condition_insert4 = new
                        {
                            form_code = "CASH_UBER",
                            rno = rno,
                            cemplid = signUserId,//不能赋值为"",数据库此字段非空
                            seq = 1,
                            used = 'N'
                        };
                        insertSqls.Add(sql);
                        insertParams.Add(condition_insert4);
                        //插入表单数据，签核数据，发送待签核邮件
                        erswih.InsertTable(insertSqls, insertParams, procedures, proceduresCondition);

                        //更新单号和状态到行程单
                        UpdateUberTransactionStatus(rno, "pending_approval", item.Id );
                    }
                }
                Console.WriteLine("Uber_TransactionToSign----------------end----------------" + System.DateTime.Now);
                await SyncSignStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Uber_TransactionToSign 异常: {ex}，单号: {rno}，Id: {tripId}" + System.DateTime.Now);
            }
        }

        /// <summary>
        /// 駁回單據
        /// </summary>
        public async Task TransactionToReject()
        {
            try
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [START] Uber_TransactionToSign");
                
                // ERS 1.0 DB 環境設定
                string erswihdb = _Configuration.GetSection("PS:ERSWIHDB").Value.Trim();
                OracleHelp erswih = new OracleHelp(erswihdb);

                string sql = "";

                // 計算當前月份的前一個月
                DateTime currentDate = DateTime.Now;
                DateTime previousMonth = new DateTime(currentDate.Year, currentDate.Month, 1).AddMonths(-1);

                // 查詢 CASH_Head 是否有過去一個月還未簽核單據
                sql =
                    @"SELECT * 
                        FROM CASH.CASH_FORM_UBER_HEAD 
                        WHERE FORM_CODE = 'CASH_UBER' 
                          AND CDATE IS NOT NULL
                          AND EXTRACT(YEAR FROM CDATE) = :PreviousYear 
                          AND EXTRACT(MONTH FROM CDATE) = :PreviousMonth";

                DataTable cashheadTable = erswih.GetDataTable(sql, new { PreviousYear = previousMonth.Year , PreviousMonth = previousMonth.Month });

                if (cashheadTable.Rows.Count > 0)
                {
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] CASH_HEAD 查詢 {cashheadTable.Rows.Count} 筆資料。 查詢 CASH_Detail 狀態");

                    // 從 cashheadTable 提取 RNO 列值
                    var rnoList = cashheadTable.AsEnumerable()
                                               .Select(row => row["RNO"].ToString())
                                               .ToList();
                    string rnoListWhere = string.Join(",", rnoList.Select(c => $"'{c}'"));

                    // 查詢 CASH_DETAIL 狀態是否吻合
                    sql = $"SELECT * FROM CASH.CASH_FORM_UBER_DETAIL WHERE RNO IN ({rnoListWhere}) AND STATUS IN ('P','T','F')";
                    DataTable cashDetailTable = erswih.GetDataTable(sql);

                    if (cashDetailTable.Rows.Count > 0)
                    {
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] CASH_DETAIL 查詢 {cashDetailTable.Rows.Count} 筆資料。");

                        try
                        {
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] CASH_DETAIL 開始將單據狀態更新成駁回(R) 。");
                            foreach (DataRow n in cashDetailTable.Rows)
                            {
                                List<string> insertSqls = new List<string>();
                                List<object> insertParams = new List<object>();
                                List<string> procedures = new List<string>();
                                List<object> proceduresCondition = new List<object>();

                                // CASH_FORM_UBER_DETAIL Table
                                sql = $"UPDATE CASH.CASH_FORM_UBER_DETAIL SET STATUS = :STATUS, MDATE = :MDATE, MUSER = :MUSER WHERE RNO =:RNO ";
                                var cashDetailUp = new { STATUS = "R", MDATE = DateTime.Now, MUSER = "system", RNO = n["RNO"] };
                                insertSqls.Add(sql);
                                insertParams.Add(cashDetailUp);

                                // E_FORM_HEAD Table
                                sql = $"UPDATE CASH.E_FORM_HEAD SET STATUS = :STATUS WHERE RNO =:RNO";
                                var cashFormHeadUp = new { STATUS = "R", RNO = n["RNO"] };
                                insertSqls.Add(sql);
                                insertParams.Add(cashFormHeadUp);

                                // E_FORM_ALIST Table
                                sql = "UPDATE CASH.E_FORM_ALIST SET STATUS = :STATUS, UDATE = :UDATE, UUSER = :UUSER WHERE RNO =:RNO ";
                                var cashFormAlistUp = new { STATUS = "R", UDATE = DateTime.Now, UUSER = "system", RNO = n["RNO"] };
                                insertSqls.Add(sql);
                                insertParams.Add(cashFormAlistUp);

                                // 信件模板 設定
                                ResponseObject response = await TransactionReject_Maile(n);
                                if (response.Error)
                                {
                                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] Maile 模板設定錯誤 {response.Message}。");
                                }

                                procedures.Add("P_SEND_EMAIL");
                                proceduresCondition.Add(response.Data);

                                // 更新
                                erswih.InsertTable(insertSqls, insertParams, procedures, proceduresCondition);
                                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] 資料更新成功 (RNO : {n["RNO"]})。");

                                UpdateUberTransactionStatus(n["RNO"].ToString(), "rejected", n["ITEM"], n["ITEM"].ToString());
                                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] uber_transactional_day RNO : {n["RNO"]} 狀態已更新。");
                            }
                      
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] 資料更新失敗: {ex}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] CASH_DETAIL 當前沒有吻合駁回條件的單據");
                    }
                }
                else
                {
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] CASH_HEAD 當前沒有吻合駁回條件的單據");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] 异常: {ex}");
            }
        }

        public async Task<ResponseObject> TransactionReject_Maile(DataRow row)
        {
            var result = new ResponseObject
            {
                Error = false,
                Message = "",
                Data = (object)null
            };

            try
            {
                // 如果沒有任何資料就直接 return
                if (row == null)
                {
                    return new ResponseObject
                    {
                        Error = true,
                        Message = "NO CASH_DETAIL DATA",
                        Data = (object)null
                    };
                }

                // DB 環境建置
                string erswihdb = _Configuration.GetSection("PS:ERSWIHDB").Value.Trim();
                OracleHelp erswih = new OracleHelp(erswihdb);
                string sql = "";

                // Maile 模板
                sql = "SELECT * FROM MAILTEMPLATE m where m.MAILTYPE=:Mailtype";
                DataTable resMail = erswih.GetDataTable(sql, new { Mailtype = "6" });
                string mailMsg = resMail.Rows[0]["MAILMSG"].ToString();

                // 申請人資訊
                sql = "select * from CASH.EMPLOYEE where EMPLID=:emplid";
                DataTable employee = erswih.GetDataTable(sql, new { emplid = row["CUSER"].ToString() });

                mailMsg = mailMsg.Replace("{0}", row["NAME"].ToString());
                mailMsg = mailMsg.Replace("{1}", "system");
                mailMsg = mailMsg.Replace("{2}", row["RNO"].ToString());
                mailMsg = mailMsg.Replace("{3}", "The system automatically rejects unsigned documents from the previous month on the 5th of each month.");

                // APPCONFIG 查詢設定
                sql = "SELECT * FROM APPCONFIG WHERE KEY IN (:MailWebURL, :WiSignWebURL, :REPLACE_MAIL)";
                var Appconfig = erswih.GetDataTable(sql, new { MailWebURL = "Mail_WebURL", WiSignWebURL = "WiSign_WebURL", REPLACE_MAIL = "REPLACE_MAIL" });
                var configValues = Appconfig.AsEnumerable().ToDictionary(
                    row => row["KEY"].ToString(),
                    row => row["VALUE"].ToString()
                );

                mailMsg = mailMsg.Replace("{4}", configValues.ContainsKey("Mail_WebURL") ? configValues["Mail_WebURL"] : string.Empty);
                mailMsg = mailMsg.Replace("{5}", configValues.ContainsKey("WiSign_WebURL") ? configValues["WiSign_WebURL"] : string.Empty);

                // MailAddress 設定
                string mailAddress = configValues.TryGetValue("REPLACE_MAIL", out var replaceMail)
                    ? replaceMail
                    : employee.Rows[0]["MAIL"].ToString();

                string subject = resMail.Rows[0]["SUBJECT"].ToString().Replace("{0}", row["RNO"].ToString());

                var procedure_pram = new
                {
                    MAIL_TO = mailAddress,
                    MAIL_CC = "",
                    MAIL_SUB = subject,
                    MAIL_TXT = mailMsg
                };

                return new ResponseObject
                {
                    Error = false,
                    Message = "sucess",
                    Data = procedure_pram
                };

            }
            catch (Exception ex)
            {
                return new ResponseObject
                {
                    Error = true,
                    Message = ex.Message,
                    Data = (object)null
                };
            }
        }

        /// <summary>
        /// 更新單據狀態 ERS2.0 
        /// </summary>
        private void UpdateUberTransactionStatus(string rno, string SignStatus, object Id, string tripid = null)
        {
            string erswwdb = _Configuration.GetSection("PS:PSDB").Value.Trim();
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);

            string sql = tripid == null
                ? "UPDATE uber_transactional_day SET  rno=:rno, sign_status=:SignStatus, mdate=:mdate  WHERE \"Id\"=:Id"
                : "UPDATE uber_transactional_day SET  rno=:rno, sign_status=:SignStatus, mdate=:mdate  WHERE \"trip_id\"=:tripid";

            if (tripid == null)
            {
                var condition = new { rno = rno, SignStatus = SignStatus, mdate = System.DateTime.Now, Id = Id };
                ersww.ExecuteNonQuery(sql, condition);
            }
            else
            {
                var condition = new { rno = rno, SignStatus = SignStatus, mdate = System.DateTime.Now, tripid = tripid };
                ersww.ExecuteNonQuery(sql, condition);
            }
        }

        /// <summary>
        /// 抓取國定假日Table表 (依據公司別)
        /// </summary>
        private List<uber_holiday> GetCompanyHoliday(DataTable dataTable)
        {
            // 獲取 Postgres 資料庫資訊
            string erswwdb = _Configuration.GetSection("PS:PSDB").Value.Trim();
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);

            // 從 DataTable 提取公司名稱
            List<string> companyList = new List<string>();
            foreach (DataRow row in dataTable.Rows)
            {
                string company = row["company"]?.ToString();
                if (!string.IsNullOrEmpty(company) && !companyList.Contains(company))
                {
                    companyList.Add(company);
                }
            }

            // 如果沒有公司資料，直接返回空清單
            if (companyList.Count == 0)
            {
                return new List<uber_holiday>();
            }

            // 動態生成 SQL 的 WHERE IN 子句
            string companiesInClause = string.Join(",", companyList.Select(c => $"'{c}'"));
            string sql = $"SELECT * FROM public.holiday WHERE holiday_schedule IN ({companiesInClause})";

            // 查詢資料庫，獲取 DataTable 結果
            DataTable holidayDataTable = ersww.GetDataTable(sql);

            // 將 DataTable 轉換為 List<holiday>
            List<uber_holiday> holidayList = new List<uber_holiday>();
            foreach (DataRow row in holidayDataTable.Rows)
            {
                holidayList.Add(DataRowToModel<uber_holiday>(row));
            }

            return holidayList;
        }

        /// <summary>
        /// 根据用户ID获取公司信息
        /// </summary>
        private string GetCompanyByUserId(string userId)
        {
            string company = string.Empty;
            string erswwdb = _Configuration.GetSection("PS:PSDB").Value.Trim();
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);
            string sql = "select *  from employeeinfo where emplid=:emplid";
            var condition = new { emplid = userId };
            DataTable dataTable = ersww.GetDataTable(sql, condition);
            if (dataTable.Rows.Count > 0)
            {
                if (dataTable.Rows[0]["company"].ToString() == "M00")
                {
                    if (dataTable.Rows[0]["site"].ToString() == "WNH" || dataTable.Rows[0]["site"].ToString() == "WHC")
                    {
                        company = "M00-HQ"; // M00 公司总部
                    }
                    else if (dataTable.Rows[0]["site"].ToString() == "WIH")
                    {
                        company = "WIH"; // M00 分公司
                    }
                }
                else if (dataTable.Rows[0]["company"].ToString() == "696" && dataTable.Rows[0]["site"].ToString() == "WMT")
                {
                    company = "WMT-HQ";
                }
            }
            return company;
        }
        private string Getseq()
        {
            string erswihdb = _Configuration.GetSection("PS:ERSWIHDB").Value.Trim();
            OracleHelp erswih = new OracleHelp(erswihdb);
            string datesNow = System.DateTime.Now.ToString("yyyyMMdd");
            string sql = "select NO from E_AUTONO t where t.DATES =:dates and t.FORM_CODE =:form_code ";
            var condition = new { dates = datesNow, form_code = "CASH_UBER" };
            DataTable dataTable = erswih.GetDataTable(sql, condition);

            if (dataTable.Rows.Count > 0)
            {
                sql = "UPDATE E_AUTONO SET NO=:no WHERE FORM_CODE=:form_code AND DATES=:dates";
                var condition_update = new { no = (Convert.ToInt32(dataTable.Rows[0]["NO"]) + 1).ToString().PadLeft(4, '0'), form_code = "CASH_UBER", dates = datesNow };
                erswih.ExecuteNonQuery(sql, condition_update);
            }
            else
            {
                sql = "INSERT INTO E_AUTONO(DATES,NO,UDATE,FORM_CODE)VALUES(:dates,:seq,sysdate, :form_code)";
                var condition_insert = new { dates = datesNow, seq = "0001", form_code = "CASH_UBER" };
                erswih.ExecuteNonQuery(sql, condition_insert);
            }
            sql = "select NO from E_AUTONO t where t.DATES =:dates and t.FORM_CODE =:form_code";
            condition = new { dates = datesNow, form_code = "CASH_UBER" };
            dataTable = erswih.GetDataTable(sql, condition);
            return dataTable.Rows[0]["NO"].ToString();
        }
        public void test()
        {
            string seq = Getseq();
            Console.WriteLine("seq数: " + seq);
        }
        
        /// <summary>
        /// 同步簽核 (ERS 2.0)
        /// </summary>
        public async Task SyncSignStatus()
        {
            Console.WriteLine("SyncSignStatus----------------start----------------" + System.DateTime.Now);
            DataTable dataTable = new DataTable();
            string sql = "";
            string erswwdb = _Configuration.GetSection("PS:PSDB").Value.Trim();
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);
            //获取签核中行程单
            sql = "SELECT * FROM uber_transactional_day WHERE rno is not NULL AND isdeleted = false and sign_status =:status";
            var condition = new { status = "pending_approval" };
            dataTable = ersww.GetDataTable(sql, condition);
            if (dataTable.Rows.Count > 0)
            {
                string erswihdb = _Configuration.GetSection("PS:ERSWIHDB").Value.Trim();
                OracleHelp erswih = new OracleHelp(erswihdb);
                foreach (DataRow item in dataTable.Rows)
                {
                    //获取行程单签核状态
                    sql = "SELECT * FROM CASH.E_FORM_HEAD WHERE FORM_CODE='CASH_UBER' AND RNO=:rno";
                    var conditionS = new { rno = item["rno"] };
                    DataTable res = erswih.GetDataTable(sql, conditionS);
                    if (res.Rows.Count > 0)
                    {
                        string signStatus = res.Rows[0]["STATUS"].ToString();
                        if (signStatus == "A")
                        {
                            UpdateUberTransactionStatus(item["rno"].ToString(), "approved", item["Id"]);
                        }
                        else if (signStatus == "R")
                        {
                            UpdateUberTransactionStatus(item["rno"].ToString(), "rejected", item["Id"]);
                        }
                    }
                }
            }
            Console.WriteLine("SyncSignStatus----------------end----------------" + System.DateTime.Now);
        }

        //取得所有員工資料
        public IList<Model.uber_employees> GetAllEmployees()
        {
            string erswwdb = _Configuration.GetSection("PS:ERSPGDB").Value.Trim();            
            string[] employeeSiteList = _Configuration.GetSection("hangfire:SFTP:employeeSiteList").Get<string[]>();
            string wheresql = "";
            if (employeeSiteList != null && employeeSiteList.Length > 0)
            {               
                wheresql = "AND sal_location = ANY(ARRAY[" + string.Join(",", employeeSiteList.Select(x => $"'{x}'")) + @"])";
            }

            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);
            string strSQL = string.Format($@"SELECT emplid
            , LEFT(name_a, length(name_a) - POSITION(' ' IN reverse(name_a))) AS first_name
            , RIGHT(name_a, POSITION(' ' IN reverse(name_a)) - 1) AS last_name
            , email_address_a
            , site
            , termination_dt
            FROM sub_employeeinfo
            WHERE email_address_a IS NOT NULL
            {wheresql}
            ORDER BY email_address_a ASC");
            DataTable dt = ersww.GetDataTable(strSQL, false);
            Console.WriteLine("GetAllEmployees DTCount: " + dt.Rows.Count.ToString());

            //轉換成 List<Model.uber_employees>
            IList<Model.uber_employees> employees = dt.AsEnumerable()
                .Select(row => new Model.uber_employees
                {
                    employee_id = row.Field<string>("emplid"),
                    first_name = row.Field<string>("first_name"),
                    last_name = row.Field<string>("last_name"),
                    email = row.Field<string>("email_address_a"),
                    group = row.Field<string>("site"),
                    termination_dt = row.Field<DateTime?>("termination_dt")
                })
                .ToList();
            
            string InsertSql = @"INSERT INTO uber_employees (
                log_datetime
                , first_name
                , last_name
                , email
                , employee_id
                , ""group""
            ) VALUES(
            current_timestamp
            , @first_name
            , @last_name
            , @email_address_a
            , @emplid
            , @site
            );";
            int ScuessCount = 0;
            try{
                ersww = new NpgsqlHelp(erswwdb);
                foreach (var emp in employees)
                {
                    var parameters = new List<Npgsql.NpgsqlParameter>
                    {
                        new Npgsql.NpgsqlParameter("@emplid", emp.employee_id ?? (object)DBNull.Value),
                        new Npgsql.NpgsqlParameter("@first_name", emp.first_name ?? (object)DBNull.Value),
                        new Npgsql.NpgsqlParameter("@last_name", emp.last_name ?? (object)DBNull.Value),
                        new Npgsql.NpgsqlParameter("@email_address_a", emp.email ?? (object)DBNull.Value),
                        new Npgsql.NpgsqlParameter("@site", emp.group ?? (object)DBNull.Value)
                    };
                    ersww.InsertUpdateSql(InsertSql, parameters, true);
                    ScuessCount += 1;
                }
                Console.WriteLine("Insert uber_employees Scuess Count: " + ScuessCount.ToString());
            }
            finally{
                ersww.connClose();
            }
            return employees;
        }

        //取得SFTP群組設定的資料
        public IList<uber_group> GetUberGroup()
        {
            string erswwdb = _Configuration.GetSection("PS:ERSPGDB").Value.Trim(); 
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);
            string strSQL = "select * from uber_group where enable is true;";
            DataTable dt = ersww.GetDataTable(strSQL, false);
            Console.WriteLine("Get Uber Group DTCount: " + dt.Rows.Count.ToString());
            ersww.connClose();

            IList<uber_group> uberGroup =  dt.AsEnumerable()
                .OrderBy(row => row.Field<string>("seq"))
                .Select(row => new uber_group
                {
                    seq = row.Field<string>("seq"),
                    group_name = row.Field<string>("group_name"),
                    sftp = row.Field<string>("sftp"),
                    company = row.Field<string>("company"),
                    site = row.Field<string>("site")
                })
                .ToList();

            return uberGroup;
        }

        //將在職或離職員工轉換成 CSV 格式
        public string GetEmployeesToCsv(IList<Model.uber_employees> uber_Employees, bool isReMove = false)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("First Name,Last Name,Email Address");//header
            List<Model.uber_employees> filters = isReMove
                ? uber_Employees.Where(x => x.termination_dt != null).ToList()      // 離職員工
                : uber_Employees.Where(x => x.termination_dt == null).ToList();     // 在職員工
            //判斷是否有資料
            if (filters.Count == 0) { return string.Empty; }
            else
            {
                foreach (Model.uber_employees item in filters)
                {
                    sb.AppendLine($"{item.first_name},{item.last_name},{item.email}");
                }
                return sb.ToString();
            }

        }
        //取得部門資料轉換成 CSV 格式
        public string GetDeptIdToCsv(string companySite)
        {
            var sb = new System.Text.StringBuilder();
            string erswwdb = _Configuration.GetSection("PS:ERSPGDB").Value.Trim();
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);
            string[] companyOrSite =companySite.Split(";");
            string whereSql = companyOrSite.Length > 1  ? $"where e.company = {companyOrSite[0]} and e.sal_location_a in ({companyOrSite[1]})" : $"where e.company = '{companySite}'";
            whereSql += " and e.tree_level<=9 and d.bkzkp <> 'X'";
            Console.WriteLine("Where condition: " + whereSql);
            string strSQL = "SELECT DISTINCT e.deptid , e.descr FROM emp_org e join df_costcenter d on e.deptid = substr(d.kostl, 3) " +whereSql+ " ORDER BY deptid ASC";
            DataTable dt = ersww.GetDataTable(strSQL);
            Console.WriteLine("GetDeptIdToCsv DTCount: " + dt.Rows.Count.ToString());

            if (dt.Rows.Count == 0) { return string.Empty; }
            else
            {
                int ScuessCount = 0;
                /*
                string InsertSql = @"INSERT INTO uber_expenseinfo (
                    log_datetime
                    , expense_code
                    , description
                    , employee_emails
                ) VALUES(
                current_timestamp
                , @expense_code
                , @description
                ,''
                );";*/
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string deptid = dt.Rows[i]["deptid"].ToString();
                    string descr = $"\"{dt.Rows[i]["descr"]}\"";

                    var parameters = new List<Npgsql.NpgsqlParameter> {
                    new Npgsql.NpgsqlParameter("@expense_code", deptid ?? (object)DBNull.Value),
                    new Npgsql.NpgsqlParameter("@description", descr ?? (object)DBNull.Value)};
                    sb.AppendLine($"{deptid},{descr}");
                    ScuessCount += 1;
                }

                ersww.connClose();
                return sb.ToString();
            }

        }

        public static string[] commaRemove(string[] lines){
          if (lines == null) return null;    
          string[] result = new string[lines.Length];
    
          for (int idx = 0; idx < lines.Length; idx++){
            string line = lines[idx] ?? string.Empty;
            var sb = new StringBuilder(line.Length);
            bool inQuotes = false;
    
            for (int i = 0; i < line.Length; i++){
              char c = line[i];
    
              if (c == '"'){
                // 如果遇到連續兩個雙引號（CSV 的跳脫表示），保留兩個引號並跳過下一個
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"'){
                  sb.Append("\"\""); // 保留原本的兩個引號表示（不展開成單一引號）
                  i++; // 跳過下一個已處理的引號
                }
                else{
                  // 切換 inQuotes 狀態，且保留這個引號字元
                  inQuotes = !inQuotes;
                  sb.Append('"');
                }
              }
              else if (c == ',' && inQuotes){
                  // 在引號內的逗號直接跳過（不加入 sb）
                  continue;
              }
              else{
                  sb.Append(c);
              }
            }
    
            result[idx] = sb.ToString();
          }
    
          return result;
        }
        static string[] ParseCsv(string text){//將CSV字串每行切開，排除雙引號中的換行符號不處理
            var lines = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;
        
            for (int i = 0; i < text.Length; i++){
                char c = text[i];
        
                if (c == '"'){
                    current.Append(c);
        
                    if (inQuotes && i + 1 < text.Length && text[i + 1] == '"'){
                        // CSV 中的 ""資料不要動
                        current.Append(text[++i]);
                    }
                    else{
                        inQuotes = !inQuotes;
                    }
                }
                else if ((c == '\r' || c == '\n') && !inQuotes){
                    if (current.Length > 0)
                    {
                        lines.Add(current.ToString());
                        current.Clear();
                    }
        
                    // CRLF是換行
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;
                }
                else{
                    // 引號內的換行照原樣保留在同一個字串裡
                    current.Append(c);
                }
            }
        
            if (current.Length > 0)
                lines.Add(current.ToString());
        
            return lines.ToArray();
        }        

        public void CsvInsDB(string csvFiledName, string csvContent, bool isDailly = true, string company = "", string minioPath = "")
        {
            //取得Job名稱 用來代替寫入者
            string jobName = isDailly ? "DaillyJob" : "MonthyJob";
            string tableName = isDailly ? "uber_day_raw" : "uber_month_raw";
            //每行資料(會排除空白行)
            Console.WriteLine($"csvContent Length: {csvContent?.Length ?? -1}");
            string[] lines = ParseCsv(csvContent);//csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            lines = commaRemove(lines); // 移除引號內的逗號

            string csvInsFiledNames = string.Empty;
            string csvInsFiledParams = string.Empty;

            Dictionary<string, Model.transactional_Field> headerNames = GetHeaderMapping();
            string[] headers = lines[4].Split(',');

            //CSV 的欄位 → enum的mapping
            var columnIndexToEnum = new Dictionary<int, Model.transactional_Field>();
            for (int i = 0; i < headers.Length; i++)
            {
                string header = headers[i].Trim();
                if (headerNames.TryGetValue(header, out var field))
                {
                    columnIndexToEnum[i] = field;
                }
                // 沒對到的欄位就直接忽略
            }

            // 動態產生要 INSERT 的欄位名稱與參數名稱
            string fieldsSql = string.Join(",", columnIndexToEnum.Values.Select(f => 
                f.ToString() == "group" || f.ToString() == "program" ? $"\"{f}\"" : f.ToString()));
            
            string paramsSql = string.Join(",", columnIndexToEnum.Values.Select(f => "@" + f.ToString()));
        
            string insertSql = $@"
                INSERT INTO {tableName} (
                    ""Id"", {fieldsSql}, mdate, cdate, cuser, muser, isdeleted, file_name, company
                ) VALUES (
                    gen_random_uuid(), {paramsSql}, 
                    CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 
                    '{jobName}', '', false, '{csvFiledName}', '{company}'
                );";
        
            Console.WriteLine("Insert table: " + tableName);

            // 開始處理資料列（從第 6 行開始，索引 5）
            int successCount = 0;
            string erswwdb = _Configuration.GetSection("PS:ERSPGDB").Value.Trim();
            Console.WriteLine("erswwdb: " + erswwdb);
            NpgsqlHelp ersww = new NpgsqlHelp(erswwdb);  
            try{
                for (int row = 5; row < lines.Length; row++)
                {
                    string[] values = lines[row].Split(',');
                    // 先抓 trip_id 的欄位值
                    string tripIdValue = null;
                    int tripIdColIndex = -1;

                    // 先找出 trip_id 對應的欄位索引
                    foreach (var kv in columnIndexToEnum){
                        if (kv.Value == Model.transactional_Field.trip_id){
                            tripIdColIndex = kv.Key;
                            break;
                        }
                    }

                    // 如果有找到 trip_id 欄位，就檢查是否包含 "Other", Other開頭的trip_id不是正常的乘車資訊
                    if (tripIdColIndex != -1 && tripIdColIndex < values.Length){
                        tripIdValue = values[tripIdColIndex]?.Trim();
                        if (!string.IsNullOrEmpty(tripIdValue) && tripIdValue.Contains("Other", StringComparison.OrdinalIgnoreCase)){
                            continue;
                        }
                    }
        
                    var parameters = new List<Npgsql.NpgsqlParameter>();
                    foreach (var kv in columnIndexToEnum)
                    {
                        int colIdx = kv.Key;
                        var field = kv.Value;
                        string rawValue = colIdx < values.Length ? values[colIdx] : null;
                        Npgsql.NpgsqlParameter param;
                        bool ok =false; //確認資料型態轉換是否成功用的
                        DateTime dt = default;
                        DateOnly dy = default;
                        switch (field)
                        {
                            case Model.transactional_Field.trip_id:
                                param = new Npgsql.NpgsqlParameter("@" + field, rawValue ?? (object)DBNull.Value);
                                break;
                        
                            case Model.transactional_Field.transaction_timestamp:
                            case Model.transactional_Field.drop_off_date_utc:
                                ok = DateTime.TryParse(rawValue, out dt);
                                param = ok 
                                        ? new Npgsql.NpgsqlParameter("@" + field, dt)
                                        : new Npgsql.NpgsqlParameter("@" + field, DBNull.Value);
                                break;
                        
                            case Model.transactional_Field.request_date_utc:
                            case Model.transactional_Field.request_date:
                            case Model.transactional_Field.drop_off_date:
                                ok = DateOnly.TryParse(rawValue, out dy);
                                param = ok
                                        ? new Npgsql.NpgsqlParameter("@" + field, dy)
                                        : new Npgsql.NpgsqlParameter("@" + field, DBNull.Value);
                                break;                        
                            // 數字類型（decimal / numeric）
                            case Model.transactional_Field.distance:
                            case Model.transactional_Field.duration:
                            case Model.transactional_Field.fare_in_local_currency:
                            case Model.transactional_Field.taxes_in_local_currency:
                            case Model.transactional_Field.tip_in_local_currency:
                            case Model.transactional_Field.transaction_amt_in_local_curr:
                            case Model.transactional_Field.fare_in_home_currency:
                            case Model.transactional_Field.taxes_in_home_currency:
                            case Model.transactional_Field.tip_in_home_currency:
                            case Model.transactional_Field.transaction_amt_in_home_curr:
                            case Model.transactional_Field.estimated_service_and_tech_fee:
                            case Model.transactional_Field.pay_by_emp_guest_in_local_curr:
                            case Model.transactional_Field.pay_by_emp_guest_in_org_curr:
                                ok = decimal.TryParse(rawValue, out var decimalValue);
                                param = ok 
                                    ? new Npgsql.NpgsqlParameter("@" + field, decimalValue)
                                    : new Npgsql.NpgsqlParameter("@" + field, DBNull.Value);
                                break;
                        
                            // 其餘全部當 string 處理（包含 null → DBNull）
                            default:
                                param = new Npgsql.NpgsqlParameter("@" + field, rawValue ?? (object)DBNull.Value);
                                break;
                        }
                        parameters.Add(param);
                    }
                    ersww.InsertUpdateSql(insertSql, parameters, true);
                    successCount++;
                }

                //將資料寫進Uber_Monthly_status
                if (!isDailly){
                  // 執行當下的月份 "202604"
                  string ym = DateTime.Now.ToString("yyyyMM");
                  // 月結紀錄 monthly 不可為當前執行月份，須往前推一個月
                  string ymm = DateTime.Now.AddMonths(-1).ToString("yyyyMM");
                  //計算UNO的流水號
                  string countSql = "SELECT COUNT(*) FROM uber_monthly_status WHERE monthly = @ymm";
                  var countHelper = new NpgsqlHelp(erswwdb);
                  DataTable  dtCount = countHelper.GetDataTable(countSql, new { ym });
                  countHelper.connClose();
                  int rawCount = 0;
                  if (dtCount != null && dtCount.Rows.Count > 0){
                    _ = int.TryParse(dtCount.Rows[0][0]?.ToString(), out rawCount);
                  }
                  int useCount = rawCount+1;
                  string Uno = $"UNO{ym}{useCount:D2}"; // 兩位數補零
                  Console.WriteLine("Uno:  " + Uno);

                  string insertUberMonthlyStatusSql = @"
                    INSERT INTO uber_monthly_status (
                        ""Id"", ""fileRno"", ""fileName"", monthly, ""path"", 
                        cdate, cuser, isdeleted, company
                    ) VALUES (
                        gen_random_uuid(), @fileRno, @fileName, @monthly, @path,
                        CURRENT_TIMESTAMP, 'MonthyJob', false, @company
                    );";
                  var insertParams = new List<Npgsql.NpgsqlParameter>{
                      new Npgsql.NpgsqlParameter("fileRno", Uno),
                      new Npgsql.NpgsqlParameter("fileName", csvFiledName ?? (object)DBNull.Value),
                      new Npgsql.NpgsqlParameter("monthly", ymm),
                      new Npgsql.NpgsqlParameter("path", minioPath ?? (object)DBNull.Value),
                      new Npgsql.NpgsqlParameter("company", company ?? (object)DBNull.Value)
                  };  
                  
                  var monthlyHelper = new NpgsqlHelp(erswwdb);
                  try{
                      monthlyHelper.InsertUpdateSql(insertUberMonthlyStatusSql, insertParams, true);
                  }
                  finally{
                      monthlyHelper.connClose();
                  }
                }
            }
            finally{
                ersww.connClose();
            }

        }

        public static T DataRowToModel<T>(DataRow row) where T : new()
        {
            T model = new T();
            foreach (var property in typeof(T).GetProperties())
            {
                if (row.Table.Columns.Contains(property.Name) && row[property.Name] != DBNull.Value)
                {
                    try
                    {
                        // 获取属性的实际类型（是否为 Nullable<T>）
                        Type propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                        // 特殊类型处理，例如 DateTimeOffset
                        if (propertyType == typeof(DateTimeOffset))
                        {
                            property.SetValue(model, DateTimeOffset.Parse(row[property.Name].ToString()));
                        }
                        else if (propertyType == typeof(DateTime))
                        {
                            property.SetValue(model, Convert.ToDateTime(row[property.Name]));
                        }
                        else
                        {
                            // 常见类型直接处理
                            object safeValue = Convert.ChangeType(row[property.Name], propertyType);
                            property.SetValue(model, safeValue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to map property {property.Name}: {ex.Message}");
                    }
                }
            }
            return model;
        }

        /// <summary>
        /// 回傳「CSV中文欄位名稱 → enum」的完整對應表
        /// </summary>
        private static readonly string[] SupportedCurrencies = 
        {
            "TWD", "USD", "MXN"  //先建立這些常用的
        };
        
        public static Dictionary<string, Model.transactional_Field> GetHeaderMapping()
        {
            var map = new Dictionary<string, Model.transactional_Field>(StringComparer.OrdinalIgnoreCase);
            map["行程/Uber Eats 優食交易 ID"] = Model.transactional_Field.trip_id;
            map["交易時間戳記 (UTC)"] = Model.transactional_Field.transaction_timestamp;
            map["預約日期 (UTC)"] = Model.transactional_Field.request_date_utc;
            map["預約時間 (UTC)"] = Model.transactional_Field.request_time_utc;
            map["預約日期 (本地)"] = Model.transactional_Field.request_date;
            map["預約時間 (本地)"] = Model.transactional_Field.request_time;
            map["下車日期 (UTC)"] = Model.transactional_Field.drop_off_date_utc;
            map["下車時間 (UTC)"] = Model.transactional_Field.drop_off_time_utc;
            map["下車日期 (當地時間)"] = Model.transactional_Field.drop_off_date;
            map["下車時間 (當地時間)"] = Model.transactional_Field.drop_off_time;
            map["預約時區與 UTC 間的時差"] = Model.transactional_Field.request_tzone_offset_from_utc;
            map["名字"] = Model.transactional_Field.first_name;
            map["姓氏"] = Model.transactional_Field.last_name;
            map["電子郵件"] = Model.transactional_Field.email;
            map["員工 ID"] = Model.transactional_Field.employee_id;
            map["群組"] = Model.transactional_Field.group;
            map["服務"] = Model.transactional_Field.service;
            map["方案"] = Model.transactional_Field.program;
            map["城市"] = Model.transactional_Field.city;
            map["國家/地區"] = Model.transactional_Field.country;
            map["距離 (英哩)"] = Model.transactional_Field.distance;
            map["總時間 (分)"] = Model.transactional_Field.duration;
            map["上車地址"] = Model.transactional_Field.pickup_address;
            map["下車地址"] = Model.transactional_Field.drop_off_address;
            map["費用代碼"] = Model.transactional_Field.expense_code;
            map["費用備註"] = Model.transactional_Field.expense_memo;
            map["付款方式"] = Model.transactional_Field.payment_method;
            map["交易類型"] = Model.transactional_Field.transaction_type;
            map["總行程費用（當地貨幣）"] = Model.transactional_Field.fare_in_local_currency;
            map["稅金總額（當地貨幣）"] = Model.transactional_Field.taxes_in_local_currency;
            map["交易金額（當地貨幣）"] = Model.transactional_Field.transaction_amt_in_local_curr;
            map["小費（當地貨幣）"] = Model.transactional_Field.tip_in_local_currency;
            map["當地貨幣代碼"] = Model.transactional_Field.local_currency_code; 
            map["員工/賓客付款（當地幣別）"] = Model.transactional_Field.pay_by_emp_guest_in_local_curr; 
            map["員工/賓客付款（TWD 幣別）"] = Model.transactional_Field.pay_by_emp_guest_in_org_curr;
            
            //有匯率的
            foreach (var c in SupportedCurrencies)
            {       // 員工/賓客付款（TWD 幣別）
                map[$"小費 ({c})"] = Model.transactional_Field.tip_in_home_currency;
                map[$"交易金額：{c}"] = Model.transactional_Field.transaction_amt_in_home_curr;
                map[$"總行程費用：{c}"] = Model.transactional_Field.fare_in_home_currency;
                map[$"總稅金：{c}"] = Model.transactional_Field.taxes_in_home_currency;
                map[$"預估的服務費和技術服務費 (如有稅金則含稅) ({c})"] = Model.transactional_Field.estimated_service_and_tech_fee;
            }

            return map;
        }

        public class ResponseObject
        {
            public bool Error { get; set; }
            public string Message { get; set; }
            public object Data { get; set; }
        }
    }    
}
