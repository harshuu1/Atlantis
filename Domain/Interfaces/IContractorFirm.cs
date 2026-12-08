using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ContractorFirm;
using DTOs.ContractorFirm;

namespace Interfaces
    {
    public interface IContractorFirm
    {
        Task<Response>GetContractorFirm(Request request);
        Task<List<ContractorFirmModel>> GetAllContractorFirm();
        Task<ContractorFirmModel?> GetContractorFirmById(Int32 id);
        Task<Response> GetContractorFirm_ContractorFirmListProfile(Request request);
        Task<IEnumerable<ContractorFirmReferenceResponse>> GetContractorFirmReferencesAsync(Int32 contractorfirmId);
        Task<CreationResponseModel<Int32>>CreateContractorFirm(ContractorFirmModel contractorfirm);
        Task<CreationResponseModel<Int32>>UpdateContractorFirm(ContractorFirmModel contractorfirm);
        Task<bool>DeleteContractorFirm(Int32 id);
        Task<CreationResponseModel<Int32>>CreateContractorFirmForm(ContractorFirmModel contractorfirm);
        Task<CreationResponseModel<Int32>>UpdateContractorFirmForm(ContractorFirmModel contractorfirm);
    }
}
