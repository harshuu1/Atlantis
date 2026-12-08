using MediatR;
using Interfaces;
using DTOs.FscMealTrace;
using Application.Modules.FscMealTrace.Queries;
using Entities.Models.FscMealTrace;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class GetFscMealTraceByIdHandler(IFscMealTrace context, IFieldPermission fieldPermission) : IRequestHandler<GetFscMealTraceByIdQuery, FscMealTraceModel?>
    {
        private readonly IFscMealTrace _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FscMealTraceModel?> Handle(GetFscMealTraceByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFscMealTraceById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FscMealTrace");
            return item;
        }
    }
}
