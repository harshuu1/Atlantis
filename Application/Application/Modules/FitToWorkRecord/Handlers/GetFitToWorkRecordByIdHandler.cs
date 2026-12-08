using MediatR;
using Interfaces;
using DTOs.FitToWorkRecord;
using Application.Modules.FitToWorkRecord.Queries;
using Entities.Models.FitToWorkRecord;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class GetFitToWorkRecordByIdHandler(IFitToWorkRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetFitToWorkRecordByIdQuery, FitToWorkRecordModel?>
    {
        private readonly IFitToWorkRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FitToWorkRecordModel?> Handle(GetFitToWorkRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFitToWorkRecordById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FitToWorkRecord");
            return item;
        }
    }
}
