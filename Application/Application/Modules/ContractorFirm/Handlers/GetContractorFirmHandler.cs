using MediatR;
using Interfaces;
using Application.Modules.ContractorFirm.Queries;
using Entities.Models.Response;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class GetContractorFirmHandler(IContractorFirm context) : IRequestHandler<GetContractorFirmQuery, Response>
    {
        private readonly IContractorFirm _context = context;

        public async Task<Response> Handle(GetContractorFirmQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetContractorFirm(request.Request);
            return result;
        }
    }
}
