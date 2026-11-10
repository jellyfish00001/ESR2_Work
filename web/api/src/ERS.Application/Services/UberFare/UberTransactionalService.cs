using ERS.Application.Contracts.DTO.PapreSign;
using ERS.DTO;
using ERS.DTO.Application;
using ERS.DTO.PapreSign;
using ERS.DTO.UberFare;
using ERS.Entities;
using ERS.Entities.Approval;
using ERS.Entities.Uber;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.ObjectMapping;

namespace ERS.Services.UberFare
{
    public class UberTransactionalService : ApplicationService, IUberTransactionalService
    {
        private IUberTransactionalDayRepository _uberTransactionalDayRepository;
        private IUberDomainService _uberDomainService;
        private ICashHeadRepository _cashHeadRepository;
        private ICashDetailRepository _cashDetailRepository;
        private IObjectMapper _objectMapper;

        public UberTransactionalService(
            IUberTransactionalDayRepository uberTransactionalDayRepository,
            IUberDomainService uberDomainService,
            ICashHeadRepository cashHeadRepository,
            ICashDetailRepository cashDetailRepository,
            IObjectMapper objectMapper
        )
        {
            _uberTransactionalDayRepository = uberTransactionalDayRepository;
            LocalizationResource = typeof(ERSResource);
            _uberDomainService = uberDomainService;
            _cashHeadRepository = cashHeadRepository;
            _cashDetailRepository = cashDetailRepository;
            _objectMapper = objectMapper;
        }

        public async Task<XSSFWorkbook> DownloadUberTransactional(Request<QueryUberTransactionalDto> request)
        {
            return await _uberDomainService.DownloadUberTransactional(request);
        }
        public async Task<Result<List<UberTransactionalDayDto>>> GetUberTransactional(Request<QueryUberTransactionalDto> request)
        {
            return await _uberDomainService.GetUberTransactional(request,false);
        }

        public async Task<Result<UberTransactionalDayDto>> GetUberdayQueryByRno(string rno)
        {
            return await _uberDomainService.GetUberdayQueryByRno(rno);
        }

        public async Task<Result<string>> Submit(CashUberHeadDto cashUberHeadDto, string userid)
        {
            return await _uberDomainService.Submit(cashUberHeadDto, userid,false);
        }

        public async Task<Result<List<PaperDto>>> GetUnsignUber(Request<PaperQueryDto> request)
        {
            return await _uberDomainService.GetUnsignUber(request);
        }

        public async Task<Result<List<ApplicationDto>>> GetUberMonthAgo(Request<CashHeadDto> data, bool checkoneMonthAgo)
        {
            return await _uberDomainService.GetUberMonthAgo(data, checkoneMonthAgo);
        }

        public async Task<Result<string>> ExcelTransformation(IFormFile excelFile, string userid, string selectedMonth, string selectedCompany)
        {
            return await _uberDomainService.ExcelTransformation(excelFile, userid, selectedMonth, selectedCompany);
        }

        public async Task<Result<string>> CheckTravelDay(string rno)
        {
            return await _uberDomainService.CheckTravelDay(rno);
        }

        public async Task<Result<List<UberMonthlyStatusDto>>> GetUberMonthQuery(Request<UberMonthlyDto> request, string userid)
        {
            return await _uberDomainService.GetUberMonthQuery(request,userid);
        }

        public async Task<Result<List<UberMonthlyStatusDetailDto>>> GetUberMonthQueryDetil(Request<UberMonthlyDto> request, string userid)
        {
            return await _uberDomainService.GetUberMonthQueryDetil(request, userid, false);
        }

        public async Task<FileResult> UberMonthTransformation(string fileRno, string userid, string selectedUberId)
        {
            return await _uberDomainService.UberMonthTransformation(fileRno, userid, selectedUberId);
        }

        public async Task<Result<string>> DeleteUberMonth(string fileRno, string userid)
        {
            return await _uberDomainService.DeleteUberMonth(fileRno, userid);
        }

        public async Task<Result<string>> ReloadUberMonth(string fileRno, string userid)
        {
            return await _uberDomainService.ReloadUberMonth(fileRno, userid);
        }

        public async Task<FileResult> UberDetailDownload(Request<UberMonthlyDto> data, string userid)
        {
            return await _uberDomainService.UberDetailDownload(data, userid);
        }

        public async Task<Result<List<string>>> GetGroupCompany(string userid)
        {
            return await _uberDomainService.GetGroupCompany(userid);
        }

        public async Task<Result<string>> RenewStatus(string fileRno, string userid)
        {
            return await _uberDomainService.RenewStatus(fileRno, userid);
        }
        public async Task<Result<List<string>>> GetApplicationCompany(string userid)
        {
            return await _uberDomainService.GetApplicationCompany(userid);
        }

        public async Task<Result<string>> newApprovalFlow(string rno)
        {
            return await _uberDomainService.newApprovalFlow(rno);
        }

        public async Task<Result<List<string>>> GetProgramList()
        {
            return await _uberDomainService.GetProgramList();
        }

        public async Task<Result<string>> UberUpdateProgram(UberWitravelDto requestData)
        {
            return await _uberDomainService.UberUpdateProgram(requestData);
        }
    }
}

