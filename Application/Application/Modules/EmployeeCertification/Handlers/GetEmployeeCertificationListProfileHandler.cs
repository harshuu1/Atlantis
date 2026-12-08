using MediatR;
using Interfaces;
using Application.Modules.EmployeeCertification.Queries;
using Entities.Models.Response;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class GetEmployeeCertificationListProfileHandler(IEmployeeCertification context) : IRequestHandler<GetEmployeeCertificationListProfileQuery, Response>
    {
        private readonly IEmployeeCertification _context = context;

        public async Task<Response> Handle(GetEmployeeCertificationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployeeCertification_EmployeeCertificationListProfile(request.Request);
            return result;
        }
    }
}
