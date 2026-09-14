using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO;
using ERS.DTO.BDInvoiceRail;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using Volo.Abp.ObjectMapping;
using Microsoft.AspNetCore.Http;
using System.Data;

namespace ERS.DomainServices
{
    public class BDInvoiceRailDomainService : CommonDomainService, IBDInvoiceRailDomainService
    {
        private IBDInvoiceRailRepository _BDInvoiceRailRepository;
        private IBDInvoiceTypeRepository _BDInvoiceTypeRepository;
        private IEmployeeInfoRepository _EmployeeInfoRepository;
        private IObjectMapper _ObjectMapper;
        public BDInvoiceRailDomainService(
            IBDInvoiceRailRepository BDInvoiceRailRepository,
            IBDInvoiceTypeRepository BDInvoiceTypeRepository,
            IEmployeeInfoRepository employeeInfoRepository,
            IObjectMapper ObjectMapper
        )
        {
            _BDInvoiceRailRepository = BDInvoiceRailRepository;
            _BDInvoiceTypeRepository = BDInvoiceTypeRepository;
            _EmployeeInfoRepository = employeeInfoRepository;
            _ObjectMapper = ObjectMapper;
        }

        public async Task<Result<List<BDInvoiceRailDto>>> GetPageBDInvoiceRails(Request<QueryBDInvoiceRailDto> request)
        {
            Result<List<BDInvoiceRailDto>> result = new Result<List<BDInvoiceRailDto>>()
            {
                data = new List<BDInvoiceRailDto>()
            };
            List<BDInvoiceRail> BDInvoiceRailList = await _BDInvoiceRailRepository.GetBDInvoiceRailList();
            List<BDInvoiceRailDto> BDInvoiceRailDtos = _ObjectMapper.Map<List<BDInvoiceRail>, List<BDInvoiceRailDto>>(BDInvoiceRailList);
            BDInvoiceRailDtos = BDInvoiceRailDtos
            .WhereIf(!String.IsNullOrEmpty(request.data.invoicerail), w => w.invoicerail == request.data.invoicerail)
            .WhereIf(!String.IsNullOrEmpty(request.data.invoicetype), w => w.invoicetype == request.data.invoicetype)
            .WhereIf((request.data.year != 0 && !String.IsNullOrEmpty(request.data.year.ToString())), w => w.year == request.data.year)
            .WhereIf((request.data.month != 0 && !String.IsNullOrEmpty(request.data.month.ToString())), w => w.month == request.data.month)
            .ToList();
            int pageIndex = request.pageIndex;
            int pageSize = request.pageSize;
            if (pageIndex < 1 || pageSize < 0)
            {
                pageIndex = 1;
                pageSize = 10;
            }
            result.data = BDInvoiceRailDtos.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            result.total = BDInvoiceRailDtos.Count;
            return result;
        }

        public async Task<Result<string>> DeleteBDInvoiceRails(List<Guid> Ids)
        {
            Result<string> result = new Result<string>();
            List<BDInvoiceRail> BDInvoiceRails = await _BDInvoiceRailRepository.GetBDInvoiceRailListByIds(Ids);
            if (BDInvoiceRails.Count == 0)
            {
                result.status = 2;
                result.message = L["DeleteFail"] + "�G" + L["BDInvoiceRail-NotFound"];
                return result;
            }
            result.message = L["DeleteSuccess"];
            return result;
        }

        public async Task<Result<List<AddBDInvoiceRailDto>>> BatchUploadBDInvoiceRail(IFormFile excelFile, string userId)
        {
            Result<List<AddBDInvoiceRailDto>> result = new Result<List<AddBDInvoiceRailDto>>()
            {
                data = new List<AddBDInvoiceRailDto>()
            };
            if (excelFile.ContentType == "application/vnd.ms-excel" || excelFile.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                DataTable dt = NPOIHelper.GetDataTableFromExcel(excelFile);
                var list = dt.Rows.Cast<DataRow>().Select((s, i) => new
                {
                    qi = s[0].ToString().Trim(),
                    invoicerail = s[1].ToString().Trim(),
                    year = s[2].ToString().Trim(),
                    month = s[3].ToString().Trim(),
                    formatcode = s[4].ToString().Trim(),
                    invoicetype = s[5].ToString().Trim()
                }).ToList();
                if (list.Count > 0)
                {
                    List<AddBDInvoiceRailDto> addList = new List<AddBDInvoiceRailDto>();
                    for (int i = 0; i < list.Count; i++)
                    {
                        var item = list[i];
                        if (!decimal.TryParse(item.year, out var year))
                        {
                            result.status = 2;
                            result.message = String.Format(L["FormatError"], i + 1, item.year);
                            return result;
                        }
                        if (!decimal.TryParse(item.month, out var month))
                        {
                            result.status = 2;
                            result.message = String.Format(L["FormatError"], i + 1, item.month);
                            return result;
                        }
                        if (!decimal.TryParse(item.formatcode, out var formatcode))
                        {
                            result.status = 2;
                            result.message = String.Format(L["FormatError"], i + 1, item.formatcode);
                            return result;
                        }
                        // 发票类型要存在
                        BDInvoiceType bdInvoiceType = (await _BDInvoiceTypeRepository.WithDetailsAsync())
                            .FirstOrDefault(w => w.InvType == item.invoicetype && w.Area == ERSConsts.InvoiceArea.TW.ToString());
                        if (bdInvoiceType == null)
                        {
                            result.status = 2;
                            result.message = String.Format(L["UploadExcelFormatError"], i + 1, item.invoicetype, L["BDInvoiceType-NotExist"]);
                            return result;
                        }

                        AddBDInvoiceRailDto addBDInvoiceRailDto = new AddBDInvoiceRailDto();
                        addBDInvoiceRailDto.qi = item.qi;
                        addBDInvoiceRailDto.invoicerail = item.invoicerail;
                        addBDInvoiceRailDto.year = Convert.ToInt32(item.year);
                        addBDInvoiceRailDto.month = Convert.ToInt32(item.month);
                        addBDInvoiceRailDto.formatcode = Convert.ToInt32(item.formatcode);
                        addBDInvoiceRailDto.invoicetype = item.invoicetype;
                        addList.Add(addBDInvoiceRailDto);
                    }

                    List<decimal> yearList = addList.Select(w => w.year).Distinct().ToList();
                    List<BDInvoiceRail> BDInvoiceRailList = (await _BDInvoiceRailRepository.WithDetailsAsync())
                     .Where(w => yearList.Contains(w.year))
                     .ToList();
                    if (BDInvoiceRailList.Count > 0)
                    {
                        foreach (var item in BDInvoiceRailList)
                        {
                            item.isdeleted = true;
                            item.muser = userId;
                            item.mdate = System.DateTime.Now;
                        }
                        await _BDInvoiceRailRepository.UpdateManyAsync(BDInvoiceRailList);
                    }

                    List<BDInvoiceRail> iBDInvoiceRails = _ObjectMapper.Map<List<AddBDInvoiceRailDto>, List<BDInvoiceRail>>(addList);
                    iBDInvoiceRails.ForEach(w =>
                    {
                        w.cuser = userId;
                        w.cdate = System.DateTime.Now;
                    });
                    await _BDInvoiceRailRepository.InsertManyAsync(iBDInvoiceRails);
                    result.data = addList;
                }
            }
            else
            {
                result.message = L["BDInvoiceRail-UploadErrorFile"];
                result.status = 2;
            }
            return result;
        }

        /// <summary>
        /// 发票字轨检查
        /// </summary>
        public async Task<Result<BDInvoiceRailDto>> checkInvoiceRail(string invTypeCode, string invoiceRail, decimal year, decimal month)
        {
            var result = new Result<BDInvoiceRailDto>();
            BDInvoiceType bdInvoiceType = (await _BDInvoiceTypeRepository.WithDetailsAsync())
                                  .Where(x => x.InvTypeCode == invTypeCode).FirstOrDefault();

            //NeedCheckRail設定為True，則檢查發票字軌
            //根據發票字軌具體發票類型檢查是否符合: 電子發票證明聯，二聯式統一發票（收銀機）​，三聯式統一發票（收銀機），三聯式統一發票（手開）才需要檢查發票字軌
            if (bdInvoiceType != null && bdInvoiceType.Area == "TW" && bdInvoiceType.NeedCheckRail == true)
            {
                var bdInvoiceRail = (await _BDInvoiceRailRepository.WithDetailsAsync())
                    .FirstOrDefault(x => x.invoicerail == invoiceRail && x.year == year && x.month == month);

                if (bdInvoiceRail != null)
                {
                    //發票字軌存在，返回發票字軌信息
                    result.data = _ObjectMapper.Map<BDInvoiceRail, BDInvoiceRailDto>(bdInvoiceRail);
                    result.status = 1;
                }
                else
                {
                    //發票字軌不存在，返回錯誤信息
                    result.status = 2;
                    result.data = null;
                }
            }
            else
            {
                //不需要檢查發票字軌的發票類型直接返回成功
                result.status = 1;
                result.data = null;
            }
            return result;
        }

    }
}
