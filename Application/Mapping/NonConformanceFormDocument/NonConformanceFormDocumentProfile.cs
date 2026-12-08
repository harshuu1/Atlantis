using AutoMapper;
using Application.AuditResolver;
using DTOs.NonConformanceFormDocument;
using Entities.Models.NonConformance;

namespace Mappings.NonConformanceFormDocument
{
    public class NonConformanceFormDocumentProfile : Profile
    {
        public NonConformanceFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<NonConformanceFormDocumentDTO, NonConformanceFormDocumentModel>()
                .AfterMap<AuditResolver<NonConformanceFormDocumentDTO, NonConformanceFormDocumentModel>>();

             #endregion
        }
    }
}
