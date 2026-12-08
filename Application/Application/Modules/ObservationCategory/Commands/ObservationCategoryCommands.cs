using Entities.Models.ObservationCategory;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ObservationCategory.CardView;

namespace Application.Modules.ObservationCategory.Commands
{
     public sealed record CreateObservationCategoryCommand(ObservationCategoryModel ObservationCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateObservationCategoryCommand(ObservationCategoryModel ObservationCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteObservationCategoryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateObservationCategoryFormCommand(ObservationCategoryCardViewProfileDTO observationcategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateObservationCategoryFormCommand(ObservationCategoryCardViewProfileDTO observationcategory) : IRequest<CreationResponseModel<Int32>>;
}
