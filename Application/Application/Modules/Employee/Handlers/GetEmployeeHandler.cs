using MediatR;
using Interfaces;
using Application.Modules.Employee.Queries;
using Entities.Models.Response;

namespace Application.Modules.Employee.Handlers
{
    public class GetEmployeeHandler(IEmployee context) : IRequestHandler<GetEmployeeQuery, Response>
    {
        private readonly IEmployee _context = context;

        public async Task<Response> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEmployee(request.Request);
            return result;
        }
    }
}
