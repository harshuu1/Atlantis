using MediatR;
using Interfaces;
using Entities.Models.FscMealTrace;
using Application.Modules.FscMealTrace.Queries;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class GetAllFscMealTracesHandler(IFscMealTrace context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFscMealTracesQuery, IEnumerable<FscMealTraceModel>>
    {
        private readonly IFscMealTrace _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FscMealTraceModel>> Handle(GetAllFscMealTracesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFscMealTrace()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FscMealTrace");
            return items;
        }
    }
}
