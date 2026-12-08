using MediatR;
using Interfaces;
using Entities.Models.EmployeeCertification;
using Application.Modules.EmployeeCertification.Queries;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class GetAllEmployeeCertificationsHandler(IEmployeeCertification context, IFieldPermission fieldPermission) : IRequestHandler<GetAllEmployeeCertificationsQuery, IEnumerable<EmployeeCertificationModel>>
    {
        private readonly IEmployeeCertification _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<EmployeeCertificationModel>> Handle(GetAllEmployeeCertificationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllEmployeeCertification()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "EmployeeCertification");
            return items;
        }
    }
}
