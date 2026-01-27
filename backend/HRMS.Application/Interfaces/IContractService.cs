using System.Threading.Tasks;
using HRMS.Application.DTOs.Contract;

namespace HRMS.Application.Interfaces
{
    public interface IContractService
    {
        Task<int> CreateContractAsync(ContractCreateDto dto);
        Task<(byte[] FileContent, string FileName)> ExportContractToWordAsync(int contractId, string templatePath);
    }
}
