using DTOs.ChangeManagement;
using Entities.Models.ChangeManagement;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ChangeManagement.Queries
{
     public sealed record GetAllChangeManagementsQuery() : IRequest<IEnumerable<ChangeManagementModel>>;
     public sealed record GetChangeManagementByIdQuery(Int32 Id) : IRequest<ChangeManagementModel?>;
     public sealed record GetChangeManagementQuery(Request Request) : IRequest<Response>;
     public sealed record GetChangeManagementListProfileQuery(Request Request) : IRequest<Response>;
}
