using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ComplianceTemplate;
using DTOs.ComplianceTemplate;

namespace Interfaces
    {
    public interface IComplianceTemplate
    {
        Task<Response>GetComplianceTemplate(Request request);
        Task<List<ComplianceTemplateModel>> GetAllComplianceTemplate();
        Task<ComplianceTemplateModel?> GetComplianceTemplateById(Int32 id);
        Task<Response> GetComplianceTemplate_ComplianceTemplateListProfile(Request request);
        Task<IEnumerable<ComplianceTemplateReferenceResponse>> GetComplianceTemplateReferencesAsync(Int32 compliancetemplateId);
        Task<CreationResponseModel<Int32>>CreateComplianceTemplate(ComplianceTemplateModel compliancetemplate);
        Task<CreationResponseModel<Int32>>UpdateComplianceTemplate(ComplianceTemplateModel compliancetemplate);
        Task<bool>DeleteComplianceTemplate(Int32 id);
        Task<CreationResponseModel<Int32>>CreateComplianceTemplateForm(ComplianceTemplateModel compliancetemplate);
        Task<CreationResponseModel<Int32>>UpdateComplianceTemplateForm(ComplianceTemplateModel compliancetemplate);
    }
}
