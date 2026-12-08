using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.OperationalSite;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.OperationalSite;
using Application.Modules.OperationalSite.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.OperationalSite.Handlers
{
    public class UpdateOperationalSiteFormCommandHandler : IRequestHandler<UpdateOperationalSiteFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IOperationalSite _context;
        private readonly OperationalSiteRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly OperationalSiteActions _operationalsiteActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateOperationalSiteFormCommandHandler(
            IOperationalSite context, OperationalSiteRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,OperationalSiteActions operationalsiteActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _operationalsiteActions = operationalsiteActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateOperationalSiteFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.operationalsite?? throw new ArgumentNullException(nameof(request.operationalsite));
            var operationalsite = _mapper.Map<OperationalSiteModel>(dto);
                if (operationalsite.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("OperationalSite", operationalsite.ID.ToString()!);

            await _operationalsiteActions.ExecuteAllActionsAsync(operationalsite, "OperationalSiteForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(operationalsite, "OperationalSiteForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(operationalsite.Sitecode) && operationalsite.Sitecode.Length > 20) throw new InvalidOperationException("Site / Rig Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Sitename) && operationalsite.Sitename.Length > 120) throw new InvalidOperationException("Site / Rig / Vessel Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Sitetype) && operationalsite.Sitetype.Length > 50) throw new InvalidOperationException("Site Type length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Geocoordinates) && operationalsite.Geocoordinates.Length > 80) throw new InvalidOperationException("Coordinates length exceeded. Maximum allowed is 80 characters.");

            var existingForPerms = await _context.GetOperationalSiteById(operationalsite.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(operationalsite, existingForPerms, "OperationalSite", 1004);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateOperationalSiteForm(operationalsite);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _operationalsiteActions.ExecuteAllActionsAsync(operationalsite, "OperationalSiteForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("OperationalSite", result.Id.ToString()!, existingForPerms, operationalsite, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
