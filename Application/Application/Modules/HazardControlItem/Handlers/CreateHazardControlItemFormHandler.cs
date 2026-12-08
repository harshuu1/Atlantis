using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HazardControlItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.HazardControlItem.Commands;
using AutoMapper;
using Entities.Models.HazardControlItem;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class CreateHazardControlItemFormCommandHandler : IRequestHandler<CreateHazardControlItemFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHazardControlItem _context;
        private readonly HazardControlItemRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HazardControlItemActions _hazardcontrolitemActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateHazardControlItemFormCommandHandler(
            IHazardControlItem context, HazardControlItemRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HazardControlItemActions hazardcontrolitemActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hazardcontrolitemActions = hazardcontrolitemActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateHazardControlItemFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hazardcontrolitem?? throw new ArgumentNullException(nameof(request.hazardcontrolitem));
            var hazardcontrolitem = _mapper.Map<HazardControlItemModel>(dto);

            await _hazardcontrolitemActions.ExecuteAllActionsAsync(hazardcontrolitem, "HazardControlItemForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(hazardcontrolitem, "HazardControlItemForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hazardcontrolitem.Activitystep) && hazardcontrolitem.Activitystep.Length > 150)
                throw new InvalidOperationException("Activity / Task Step length exceeded. Maximum allowed is 150 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(hazardcontrolitem, "HazardControlItem", 1049);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hazardcontrolitem, "InitialRiskRating", "InitialLikelihood * InitialSeverity", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hazardcontrolitem, "ResidualRiskRating", "ResidualLikelihood * ResidualSeverity", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateHazardControlItemForm(hazardcontrolitem);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            hazardcontrolitem.ID = result.Id;

            List<string> reportNames = await _hazardcontrolitemActions.ExecuteAllActionsAsync(hazardcontrolitem, "HazardControlItemForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1049, "HazardControlItem", result.Id.ToString()!, hazardcontrolitem.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("HazardControlItem", result.Id.ToString()!, hazardcontrolitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
