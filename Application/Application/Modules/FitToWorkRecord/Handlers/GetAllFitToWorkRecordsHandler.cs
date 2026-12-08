using MediatR;
using Interfaces;
using Entities.Models.FitToWorkRecord;
using Application.Modules.FitToWorkRecord.Queries;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class GetAllFitToWorkRecordsHandler(IFitToWorkRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFitToWorkRecordsQuery, IEnumerable<FitToWorkRecordModel>>
    {
        private readonly IFitToWorkRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FitToWorkRecordModel>> Handle(GetAllFitToWorkRecordsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFitToWorkRecord()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FitToWorkRecord");
            return items;
        }
    }
}
