using DTOs.FscMealTrace;
using Entities.Models.FscMealTrace;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FscMealTrace.Queries
{
     public sealed record GetAllFscMealTracesQuery() : IRequest<IEnumerable<FscMealTraceModel>>;
     public sealed record GetFscMealTraceByIdQuery(Int32 Id) : IRequest<FscMealTraceModel?>;
     public sealed record GetFscMealTraceQuery(Request Request) : IRequest<Response>;
     public sealed record GetFscMealTraceListProfileQuery(Request Request) : IRequest<Response>;
}
