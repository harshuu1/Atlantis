using Entities.Models.FscMealTrace;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FscMealTrace.CardView;

namespace Application.Modules.FscMealTrace.Commands
{
     public sealed record CreateFscMealTraceCommand(FscMealTraceModel FscMealTrace) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFscMealTraceCommand(FscMealTraceModel FscMealTrace) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFscMealTraceCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFscMealTraceFormCommand(FscMealTraceCardViewProfileDTO fscmealtrace) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFscMealTraceFormCommand(FscMealTraceCardViewProfileDTO fscmealtrace) : IRequest<CreationResponseModel<Int32>>;
}
