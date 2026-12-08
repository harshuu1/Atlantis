using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.AuthorityDelegation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.AuthorityDelegation.Commands;
using AutoMapper;
using Entities.Models.AuthorityDelegation;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class CreateAuthorityDelegationFormCommandHandler : IRequestHandler<CreateAuthorityDelegationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IAuthorityDelegation _context;
        private readonly AuthorityDelegationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthorityDelegationActions _authoritydelegationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateAuthorityDelegationFormCommandHandler(
            IAuthorityDelegation context, AuthorityDelegationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,AuthorityDelegationActions authoritydelegationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _authoritydelegationActions = authoritydelegationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateAuthorityDelegationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.authoritydelegation?? throw new ArgumentNullException(nameof(request.authoritydelegation));
            var authoritydelegation = _mapper.Map<AuthorityDelegationModel>(dto);

            await _authoritydelegationActions.ExecuteAllActionsAsync(authoritydelegation, "AuthorityDelegationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(authoritydelegation, "AuthorityDelegationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(authoritydelegation.Delegationcode) && authoritydelegation.Delegationcode.Length > 30)
                throw new InvalidOperationException("Delegation Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(authoritydelegation.Modulescope) && authoritydelegation.Modulescope.Length > 80)
                throw new InvalidOperationException("Delegated Module Scope length exceeded. Maximum allowed is 80 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(authoritydelegation, "AuthorityDelegation", 1043);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateAuthorityDelegationForm(authoritydelegation);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            authoritydelegation.ID = result.Id;

            List<string> reportNames = await _authoritydelegationActions.ExecuteAllActionsAsync(authoritydelegation, "AuthorityDelegationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1043, "AuthorityDelegation", result.Id.ToString()!, authoritydelegation.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("AuthorityDelegation", result.Id.ToString()!, authoritydelegation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
