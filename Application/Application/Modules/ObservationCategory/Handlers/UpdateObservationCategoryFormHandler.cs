using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ObservationCategory;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ObservationCategory;
using Application.Modules.ObservationCategory.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ObservationCategory.Handlers
{
    public class UpdateObservationCategoryFormCommandHandler : IRequestHandler<UpdateObservationCategoryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IObservationCategory _context;
        private readonly ObservationCategoryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ObservationCategoryActions _observationcategoryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateObservationCategoryFormCommandHandler(
            IObservationCategory context, ObservationCategoryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ObservationCategoryActions observationcategoryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
        {
            _context = context;
            _rule = rule;
            _mapper = mapper;
            _mailService = mailService;
             _mailMethodService = mailMethodService;
            _env = env;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _reportsService = reportsService;
            _observationcategoryActions = observationcategoryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateObservationCategoryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.observationcategory?? throw new ArgumentNullException(nameof(request.observationcategory));
            var observationcategory = _mapper.Map<ObservationCategoryModel>(dto);
                if (observationcategory.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ObservationCategory", observationcategory.ID.ToString()!);

            await _observationcategoryActions.ExecuteAllActionsAsync(observationcategory, "ObservationCategoryForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(observationcategory, "ObservationCategoryForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(observationcategory.Obscode) && observationcategory.Obscode.Length > 20) throw new InvalidOperationException("Observation Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(observationcategory.Obscategoryname) && observationcategory.Obscategoryname.Length > 120) throw new InvalidOperationException("Observation Category length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(observationcategory.Obsclassification) && observationcategory.Obsclassification.Length > 50) throw new InvalidOperationException("Classification length exceeded. Maximum allowed is 50 characters.");

            var existingForPerms = await _context.GetObservationCategoryById(observationcategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(observationcategory, existingForPerms, "ObservationCategory", 1013);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateObservationCategoryForm(observationcategory);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _observationcategoryActions.ExecuteAllActionsAsync(observationcategory, "ObservationCategoryForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ObservationCategory", result.Id.ToString()!, existingForPerms, observationcategory, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
