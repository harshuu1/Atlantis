using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ComplianceExecution;

namespace Mappings.ComplianceExecution
{
    public class ComplianceExecutionProfile : Profile
    {
        public ComplianceExecutionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ComplianceExecution.CardView.ComplianceExecutionCardViewProfileDTO, ComplianceExecutionModel>()
                .AfterMap<AuditResolver<DTOs.ComplianceExecution.CardView.ComplianceExecutionCardViewProfileDTO, ComplianceExecutionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ComplianceExecutionModel, DTOs.ComplianceExecution.List.ComplianceExecutionListProfileDTO>();

            #endregion
        }
    }
}
