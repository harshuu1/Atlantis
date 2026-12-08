using MediatR;
using Interfaces;
using Application.Modules.Employee.Queries;
using Entities.Models.Response;

namespace Application.Modules.Employee.Handlers
{
    public class GetEmployeeListProfileHandler(IEmployee context) : IRequestHandler<GetEmployeeListProfileQuery, Response>
    {
        private readonly IEmployee _context = context;

        public async Task<Response> Handle(GetEmployeeListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployee_EmployeeListProfile(request.Request);
            return result;
        }
    }
}
