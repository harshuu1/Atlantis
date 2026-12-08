using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AuthorityDelegation;
using DTOs.AuthorityDelegation;

namespace Interfaces
    {
    public interface IAuthorityDelegation
    {
        Task<Response>GetAuthorityDelegation(Request request);
        Task<List<AuthorityDelegationModel>> GetAllAuthorityDelegation();
        Task<AuthorityDelegationModel?> GetAuthorityDelegationById(Int32 id);
        Task<Response> GetAuthorityDelegation_AuthorityDelegationListProfile(Request request);
        Task<IEnumerable<AuthorityDelegationReferenceResponse>> GetAuthorityDelegationReferencesAsync(Int32 authoritydelegationId);
        Task<CreationResponseModel<Int32>>CreateAuthorityDelegation(AuthorityDelegationModel authoritydelegation);
        Task<CreationResponseModel<Int32>>UpdateAuthorityDelegation(AuthorityDelegationModel authoritydelegation);
        Task<bool>DeleteAuthorityDelegation(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAuthorityDelegationForm(AuthorityDelegationModel authoritydelegation);
        Task<CreationResponseModel<Int32>>UpdateAuthorityDelegationForm(AuthorityDelegationModel authoritydelegation);
    }
}
