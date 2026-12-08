using Application.AuditResolver;
using AutoMapper;
using Entities.Models.BusinessUnit;

namespace Mappings.BusinessUnit
{
    public class BusinessUnitProfile : Profile
    {
        public BusinessUnitProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.BusinessUnit.CardView.BusinessUnitCardViewProfileDTO, BusinessUnitModel>()
                .AfterMap<AuditResolver<DTOs.BusinessUnit.CardView.BusinessUnitCardViewProfileDTO, BusinessUnitModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<BusinessUnitModel, DTOs.BusinessUnit.List.BusinessUnitListProfileDTO>();

            #endregion
        }
    }
}
