using Entities.Models.IncidentCategory;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.IncidentCategory.CardView;

namespace Application.Modules.IncidentCategory.Commands
{
     public sealed record CreateIncidentCategoryCommand(IncidentCategoryModel IncidentCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIncidentCategoryCommand(IncidentCategoryModel IncidentCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteIncidentCategoryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateIncidentCategoryFormCommand(IncidentCategoryCardViewProfileDTO incidentcategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIncidentCategoryFormCommand(IncidentCategoryCardViewProfileDTO incidentcategory) : IRequest<CreationResponseModel<Int32>>;
}
