using MediatR;
using Interfaces;
using Application.Modules.EmployeeCertification.Queries;
using Entities.Models.Response;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class GetEmployeeCertificationHandler(IEmployeeCertification context) : IRequestHandler<GetEmployeeCertificationQuery, Response>
    {
        private readonly IEmployeeCertification _context = context;

        public async Task<Response> Handle(GetEmployeeCertificationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployeeCertification(request.Request);
            return result;
        }
    }
}
