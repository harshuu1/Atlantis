using DTOs.ChecklistResponse;
using Entities.Models.ChecklistResponse;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ChecklistResponse.Queries
{
     public sealed record GetAllChecklistResponsesQuery() : IRequest<IEnumerable<ChecklistResponseModel>>;
     public sealed record GetChecklistResponseByIdQuery(Int32 Id) : IRequest<ChecklistResponseModel?>;
     public sealed record GetChecklistResponseQuery(Request Request) : IRequest<Response>;
     public sealed record GetChecklistResponseListProfileQuery(Request Request) : IRequest<Response>;
}
