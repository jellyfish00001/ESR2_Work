using ERS.Application.Contracts.DTO.Emporg;
using ERS.DTO;
using ERS.Entities;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.Repositories;
using NUglify.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.ObjectMapping;
namespace ERS.Application.Services
{
    public class EmporgService : ApplicationService, IEmporgService
    {
        private ICompanyDomainService _companyDomainService;
        private IEmpOrgRepository _EmpOrgRepository;
        private IObjectMapper _ObjectMapper;
        private IDFcostcenterRepository _DFcostcenterRepository;
        private ICompanyRepository _CompanyRepository;
        private IBDCompanySiteRepository _bDCompanySiteRepository;
        private IBDAllowedDeptRepository _bDAllowedDeptRepository;
        private IAppConfigRepository _appConfigRepository;
        private IBDVirtualDeptRepository _bDVirtualDeptRepository;
        public EmporgService(
            IEmpOrgRepository EmpOrgRepository,
            ICompanyDomainService companyDomainService,
            IObjectMapper ObjectMapper,
            IDFcostcenterRepository dFcostcenterRepository,
            ICompanyRepository companyRepository,
            IBDCompanySiteRepository bDCompanySiteRepository,
            IBDAllowedDeptRepository bDAllowedDeptRepository,
            IAppConfigRepository appConfigRepository,
            IBDVirtualDeptRepository bDVirtualDeptRepository
            )
        {
            _companyDomainService = companyDomainService;
            _EmpOrgRepository = EmpOrgRepository;
            _ObjectMapper = ObjectMapper;
            _DFcostcenterRepository = dFcostcenterRepository;
            _CompanyRepository = companyRepository;
            _bDCompanySiteRepository= bDCompanySiteRepository;
            _bDAllowedDeptRepository= bDAllowedDeptRepository;
            _appConfigRepository = appConfigRepository;
            _bDVirtualDeptRepository = bDVirtualDeptRepository;
        }
        //递归获取TREE_LEVEL_NUM小于或等于7的部门
        public async Task<string> GetDeptid(string deptid, string company) => await _EmpOrgRepository.GetCostDeptid(deptid, company);
        /// <summary>
        /// 返回前100个部门
        /// </summary>
        public async Task<IList<EmporgDto>> GetPartDeptidList()
        {
            IList<EmpOrg> data = await _EmpOrgRepository.GetDeptidList(100);
            IList<EmporgDto> list = _ObjectMapper.Map<IList<EmpOrg>, IList<EmporgDto>>(data);
            return list;
        }
        public async Task<List<EmporgDto>> QueryVagues(string deptid, string company)
        {
            List<EmporgDto> emporgDtos = new List<EmporgDto>();
            //deptid超过6位截断
            if (!string.IsNullOrEmpty(deptid) && deptid.Length > 6)
            {
                deptid = deptid.Substring(0, 6);
            };
            IEnumerable<EmpOrg>  empOrgList = await _EmpOrgRepository.QueryVaguesByDept(deptid);
            IEnumerable<EmpOrg> empOrgs;
            // 公司別 WIHB... 需額外針對部分驗證部套用原本規則
            if ((await _bDAllowedDeptRepository.GetBDAllowedDeptByCompany(company)).Any())
            {
               List<BDAllowedDept> bDAllowedDepts= await _bDAllowedDeptRepository.GetBDAllowedDeptByCompanyAndDeptid(company, deptid);
                if (bDAllowedDepts.Any())
                {
                    bDAllowedDepts.ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.deptid, descr = b.deptname }));
                }
            }
            else
            {
                empOrgs = empOrgList.Where(e => e.company == company).ToList();
                //這裡只考慮了公司別和人事組織資料表一致的，要考慮不一致的情況，從company取 例如 WIA  M70
                List<BDCompanySite> companySites = await _bDCompanySiteRepository.GetBDCompanySiteByCompanyCategory(company);
                if (companySites.Count > 0)
                {
                    foreach (var companySite in companySites)
                    {
                        empOrgs = empOrgs.Union(await _EmpOrgRepository.QueryVagues(deptid, companySite.Company, companySite.Site));
                    }
                }
                string stwit = await _CompanyRepository.GetStarwith(company);
                IEnumerable<DFcostcenter> constcneter = await _DFcostcenterRepository.QueryVagues($"{stwit}{deptid}");
                empOrgs.ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.deptid, descr = b.descr }));
                List<BDVirtualDept> virtualDepts = await _bDVirtualDeptRepository.GetAllVirtualDepts(company, deptid);
                HashSet<string> validDeptIds = empOrgList
                    .Where(e => !string.IsNullOrWhiteSpace(e.deptid))
                    .Select(e => e.deptid.Trim().ToUpper())
                    .ToHashSet();
                virtualDepts
                    .Where(v => !string.IsNullOrWhiteSpace(v.deptid))
                    .Select(v => v.deptid.Trim().ToUpper())
                    .ForEach(v => validDeptIds.Add(v));

                bool IsInEmporgOrVirtual(DFcostcenter costcenter)
                {
                    string ccDeptId = (costcenter.kostl ?? string.Empty)
                        .Replace(stwit ?? string.Empty, string.Empty)
                        .Trim()
                        .ToUpper();

                    if (ccDeptId.EndsWith("L"))
                    {
                        ccDeptId = ccDeptId.Substring(0, ccDeptId.Length - 1);
                    }

                    return !string.IsNullOrWhiteSpace(ccDeptId) && validDeptIds.Contains(ccDeptId);
                }

                AppConfig appConfig = (await _appConfigRepository.WithDetailsAsync()).Where(x => x.key == "NeedDLDeptCompany").FirstOrDefault();
                if (appConfig != null)
                {
                    string[] values = appConfig.value.Split(",");
                    if (values.Contains(company))
                    {
                        constcneter
                            .Where(IsInEmporgOrVirtual)
                            .ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.kostl.Replace(stwit ?? string.Empty, string.Empty), descr = b.ktext_cc }));
                    }
                    else
                    {
                        constcneter
                            .Where(IsInEmporgOrVirtual)
                            .Where(b => !(b.kostl?.EndsWith("L") ?? false))
                            .ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.kostl.Replace(stwit ?? string.Empty, string.Empty), descr = b.ktext_cc }));
                    }
                }
                else
                {
                    constcneter
                        .Where(IsInEmporgOrVirtual)
                        .ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.kostl.Replace(stwit ?? string.Empty, string.Empty), descr = b.ktext_cc }));
                }
            }
            return emporgDtos
                .GroupBy(w => w.deptid ?? string.Empty)
                .Select(g => g.FirstOrDefault())
                .Where(e => e != null)
                .ToList();
        }

        public async Task<List<EmporgDto>> QueryVaguesByDeptid(string deptid)
        {
            List<EmporgDto> emporgDtos = new List<EmporgDto>();
            IEnumerable<EmpOrg> empOrgs;

            empOrgs = await _EmpOrgRepository.QueryVaguesByDept(deptid);

            empOrgs.ForEach(b => emporgDtos.Add(new EmporgDto { deptid = b.deptid, descr = b.descr }));

            return emporgDtos
                .GroupBy(w => w.deptid ?? string.Empty)
                .Select(g => g.FirstOrDefault())
                .Where(e => e != null)
                .ToList();
        }
        //递归获取TREE_LEVEL_NUM小于或等于7的部门for API
        public async Task<Result<string>> GetCodtDeptid(string deptid, string company)
        {
            Result<string> result = new Result<string>();
            result.data = await _EmpOrgRepository.GetCostDeptid(deptid, company);
            result.status = 1;
            return result;

        }
    }
}
