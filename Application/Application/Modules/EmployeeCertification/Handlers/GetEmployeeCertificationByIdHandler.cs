using MediatR;
using Interfaces;
using DTOs.EmployeeCertification;
using Application.Modules.EmployeeCertification.Queries;
using Entities.Models.EmployeeCertification;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class GetEmployeeCertificationByIdHandler(IEmployeeCertification context, IFieldPermission fieldPermission) : IRequestHandler<GetEmployeeCertificationByIdQuery, EmployeeCertificationModel?>
    {
        private readonly IEmployeeCertification _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<EmployeeCertificationModel?> Handle(GetEmployeeCertificationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetEmployeeCertificationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "EmployeeCertification");
            return item;
        }
    }
}
