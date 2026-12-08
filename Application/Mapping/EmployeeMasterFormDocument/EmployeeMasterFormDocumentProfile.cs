using AutoMapper;
using Application.AuditResolver;
using DTOs.EmployeeMasterFormDocument;
using Entities.Models.Employee;

namespace Mappings.EmployeeMasterFormDocument
{
    public class EmployeeMasterFormDocumentProfile : Profile
    {
        public EmployeeMasterFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<EmployeeMasterFormDocumentDTO, EmployeeMasterFormDocumentModel>()
                .AfterMap<AuditResolver<EmployeeMasterFormDocumentDTO, EmployeeMasterFormDocumentModel>>();

             #endregion
        }
    }
}
