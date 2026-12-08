using MediatR;
using Interfaces;
using Application.Modules.MedicalClinicLog.Queries;
using Entities.Models.Response;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class GetMedicalClinicLogHandler(IMedicalClinicLog context) : IRequestHandler<GetMedicalClinicLogQuery, Response>
    {
        private readonly IMedicalClinicLog _context = context;

        public async Task<Response> Handle(GetMedicalClinicLogQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMedicalClinicLog(request.Request);
            return result;
        }
    }
}
