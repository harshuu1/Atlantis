using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ServiceQualityEvent;
using DTOs.ServiceQualityEvent;

namespace Interfaces
    {
    public interface IServiceQualityEvent
    {
        Task<Response>GetServiceQualityEvent(Request request);
        Task<List<ServiceQualityEventModel>> GetAllServiceQualityEvent();
        Task<ServiceQualityEventModel?> GetServiceQualityEventById(Int32 id);
        Task<Response> GetServiceQualityEvent_ServiceQualityEventListProfile(Request request);
        Task<IEnumerable<ServiceQualityEventReferenceResponse>> GetServiceQualityEventReferencesAsync(Int32 servicequalityeventId);
        Task<CreationResponseModel<Int32>>CreateServiceQualityEvent(ServiceQualityEventModel servicequalityevent);
        Task<CreationResponseModel<Int32>>UpdateServiceQualityEvent(ServiceQualityEventModel servicequalityevent);
        Task<bool>DeleteServiceQualityEvent(Int32 id);
        Task<CreationResponseModel<Int32>>CreateServiceQualityEventForm(ServiceQualityEventModel servicequalityevent);
        Task<CreationResponseModel<Int32>>UpdateServiceQualityEventForm(ServiceQualityEventModel servicequalityevent);
    }
}
