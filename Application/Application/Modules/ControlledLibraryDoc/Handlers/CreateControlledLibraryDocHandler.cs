using MediatR;
using Interfaces;
using Application.Modules.ControlledLibraryDoc.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class CreateControlledLibraryDocHandler(IControlledLibraryDoc context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateControlledLibraryDocCommand, CreationResponseModel<Int32>>
    {
        private readonly IControlledLibraryDoc _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateControlledLibraryDocCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ControlledLibraryDoc, "ControlledLibraryDoc");
            var result = await _context.CreateControlledLibraryDoc(request.ControlledLibraryDoc);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ControlledLibraryDoc", result.Id.ToString()!, request.ControlledLibraryDoc.CREATEDBY);
                await _auditLog.LogCreateAsync("ControlledLibraryDoc", result.Id.ToString()!, request.ControlledLibraryDoc);
            }
            return result!;
        }
    }
}
