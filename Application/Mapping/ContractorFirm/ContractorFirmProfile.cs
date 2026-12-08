using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ContractorFirm;

namespace Mappings.ContractorFirm
{
    public class ContractorFirmProfile : Profile
    {
        public ContractorFirmProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ContractorFirm.CardView.ContractorFirmCardViewProfileDTO, ContractorFirmModel>()
                .AfterMap<AuditResolver<DTOs.ContractorFirm.CardView.ContractorFirmCardViewProfileDTO, ContractorFirmModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ContractorFirmModel, DTOs.ContractorFirm.List.ContractorFirmListProfileDTO>();

            #endregion
        }
    }
}
