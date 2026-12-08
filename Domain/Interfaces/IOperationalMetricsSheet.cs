using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.OperationalMetricsSheet;
using DTOs.OperationalMetricsSheet;

namespace Interfaces
    {
    public interface IOperationalMetricsSheet
    {
        Task<Response>GetOperationalMetricsSheet(Request request);
        Task<List<OperationalMetricsSheetModel>> GetAllOperationalMetricsSheet();
        Task<OperationalMetricsSheetModel?> GetOperationalMetricsSheetById(Int32 id);
        Task<Response> GetOperationalMetricsSheet_OperationalMetricsSheetListProfile(Request request);
        Task<IEnumerable<OperationalMetricsSheetReferenceResponse>> GetOperationalMetricsSheetReferencesAsync(Int32 operationalmetricssheetId);
        Task<CreationResponseModel<Int32>>CreateOperationalMetricsSheet(OperationalMetricsSheetModel operationalmetricssheet);
        Task<CreationResponseModel<Int32>>UpdateOperationalMetricsSheet(OperationalMetricsSheetModel operationalmetricssheet);
        Task<bool>DeleteOperationalMetricsSheet(Int32 id);
        Task<CreationResponseModel<Int32>>CreateOperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet);
        Task<CreationResponseModel<Int32>>UpdateOperationalMetricsSheetForm(OperationalMetricsSheetModel operationalmetricssheet);
    }
}
