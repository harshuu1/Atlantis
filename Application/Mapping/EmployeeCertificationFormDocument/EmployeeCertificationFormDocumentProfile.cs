using AutoMapper;
using Application.AuditResolver;
using DTOs.EmployeeCertificationFormDocument;
using Entities.Models.EmployeeCertification;

namespace Mappings.EmployeeCertificationFormDocument
{
    public class EmployeeCertificationFormDocumentProfile : Profile
    {
        public EmployeeCertificationFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<EmployeeCertificationFormDocumentDTO, EmployeeCertificationFormDocumentModel>()
                .AfterMap<AuditResolver<EmployeeCertificationFormDocumentDTO, EmployeeCertificationFormDocumentModel>>();

             #endregion
        }
    }
}
