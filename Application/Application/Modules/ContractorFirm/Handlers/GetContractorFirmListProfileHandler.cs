using MediatR;
using Interfaces;
using Application.Modules.ContractorFirm.Queries;
using Entities.Models.Response;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class GetContractorFirmListProfileHandler(IContractorFirm context) : IRequestHandler<GetContractorFirmListProfileQuery, Response>
    {
        private readonly IContractorFirm _context = context;

        public async Task<Response> Handle(GetContractorFirmListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetContractorFirm_ContractorFirmListProfile(request.Request);
            return result;
        }
    }
}
