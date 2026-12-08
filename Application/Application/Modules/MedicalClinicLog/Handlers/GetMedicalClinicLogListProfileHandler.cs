using MediatR;
using Interfaces;
using Application.Modules.MedicalClinicLog.Queries;
using Entities.Models.Response;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class GetMedicalClinicLogListProfileHandler(IMedicalClinicLog context) : IRequestHandler<GetMedicalClinicLogListProfileQuery, Response>
    {
        private readonly IMedicalClinicLog _context = context;

        public async Task<Response> Handle(GetMedicalClinicLogListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMedicalClinicLog_MedicalClinicLogListProfile(request.Request);
            return result;
        }
    }
}
