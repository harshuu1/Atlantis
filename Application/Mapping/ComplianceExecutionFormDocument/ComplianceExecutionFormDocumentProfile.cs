using AutoMapper;
using Application.AuditResolver;
using DTOs.ComplianceExecutionFormDocument;
using Entities.Models.ComplianceExecution;

namespace Mappings.ComplianceExecutionFormDocument
{
    public class ComplianceExecutionFormDocumentProfile : Profile
    {
        public ComplianceExecutionFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ComplianceExecutionFormDocumentDTO, ComplianceExecutionFormDocumentModel>()
                .AfterMap<AuditResolver<ComplianceExecutionFormDocumentDTO, ComplianceExecutionFormDocumentModel>>();

             #endregion
        }
    }
}
