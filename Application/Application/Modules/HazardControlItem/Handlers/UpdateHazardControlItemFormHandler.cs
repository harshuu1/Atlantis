using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HazardControlItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.HazardControlItem;
using Application.Modules.HazardControlItem.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.HazardControlItem.Handlers
{
    public class UpdateHazardControlItemFormCommandHandler : IRequestHandler<UpdateHazardControlItemFormCommand, CreationResponseModel<Int32>>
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

        public UpdateHazardControlItemFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHazardControlItemFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hazardcontrolitem?? throw new ArgumentNullException(nameof(request.hazardcontrolitem));
            var hazardcontrolitem = _mapper.Map<HazardControlItemModel>(dto);
                if (hazardcontrolitem.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("HazardControlItem", hazardcontrolitem.ID.ToString()!);

            await _hazardcontrolitemActions.ExecuteAllActionsAsync(hazardcontrolitem, "HazardControlItemForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(hazardcontrolitem, "HazardControlItemForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hazardcontrolitem.Activitystep) && hazardcontrolitem.Activitystep.Length > 150) throw new InvalidOperationException("Activity / Task Step length exceeded. Maximum allowed is 150 characters.");

            var existingForPerms = await _context.GetHazardControlItemById(hazardcontrolitem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(hazardcontrolitem, existingForPerms, "HazardControlItem", 1049);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hazardcontrolitem, "InitialRiskRating", "InitialLikelihood * InitialSeverity", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hazardcontrolitem, "ResidualRiskRating", "ResidualLikelihood * ResidualSeverity", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateHazardControlItemForm(hazardcontrolitem);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _hazardcontrolitemActions.ExecuteAllActionsAsync(hazardcontrolitem, "HazardControlItemForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("HazardControlItem", result.Id.ToString()!, existingForPerms, hazardcontrolitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
