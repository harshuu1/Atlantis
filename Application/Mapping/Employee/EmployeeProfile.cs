using Application.AuditResolver;
using AutoMapper;
using Entities.Models.Employee;

namespace Mappings.Employee
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.Employee.CardView.EmployeeCardViewProfileDTO, EmployeeModel>()
                .AfterMap<AuditResolver<DTOs.Employee.CardView.EmployeeCardViewProfileDTO, EmployeeModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<EmployeeModel, DTOs.Employee.List.EmployeeListProfileDTO>();

            #endregion
        }
    }
}
