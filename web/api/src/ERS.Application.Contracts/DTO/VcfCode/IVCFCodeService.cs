using System.Threading.Tasks;

namespace ERS.DTO.VcfCode
{
    public interface IVCFCodeService
    {
        Task<bool> VcfCodeIsExit( string company, string payeeId);

    }
}
