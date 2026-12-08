using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ControlledLibraryDoc;
using DTOs.ControlledLibraryDoc;

namespace Interfaces
    {
    public interface IControlledLibraryDoc
    {
        Task<Response>GetControlledLibraryDoc(Request request);
        Task<List<ControlledLibraryDocModel>> GetAllControlledLibraryDoc();
        Task<ControlledLibraryDocModel?> GetControlledLibraryDocById(Int32 id);
        Task<Response> GetControlledLibraryDoc_ControlledLibraryDocListProfile(Request request);
        Task<IEnumerable<ControlledLibraryDocReferenceResponse>> GetControlledLibraryDocReferencesAsync(Int32 controlledlibrarydocId);
        Task<CreationResponseModel<Int32>>CreateControlledLibraryDoc(ControlledLibraryDocModel controlledlibrarydoc);
        Task<CreationResponseModel<Int32>>UpdateControlledLibraryDoc(ControlledLibraryDocModel controlledlibrarydoc);
        Task<bool>DeleteControlledLibraryDoc(Int32 id);
        Task<CreationResponseModel<Int32>>CreateControlledLibraryDocForm(ControlledLibraryDocModel controlledlibrarydoc);
        Task<CreationResponseModel<Int32>>UpdateControlledLibraryDocForm(ControlledLibraryDocModel controlledlibrarydoc);
    }
}
