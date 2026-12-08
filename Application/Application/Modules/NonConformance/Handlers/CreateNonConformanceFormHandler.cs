using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.NonConformance;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.NonConformance.Commands;
using AutoMapper;
using Entities.Models.NonConformance;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.NonConformance.Handlers
{
    public class CreateNonConformanceFormCommandHandler : IRequestHandler<CreateNonConformanceFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly INonConformance _context;
        private readonly NonConformanceRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly NonConformanceActions _nonconformanceActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateNonConformanceFormCommandHandler(
            INonConformance context, NonConformanceRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,NonConformanceActions nonconformanceActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _nonconformanceActions = nonconformanceActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateNonConformanceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.nonconformance?? throw new ArgumentNullException(nameof(request.nonconformance));
            var nonconformance = _mapper.Map<NonConformanceModel>(dto);

            await _nonconformanceActions.ExecuteAllActionsAsync(nonconformance, "NonConformanceForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(nonconformance, "NonConformanceForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(nonconformance.Ncnumber) && nonconformance.Ncnumber.Length > 30)
                throw new InvalidOperationException("NC Number length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(nonconformance.Affectedsystem) && nonconformance.Affectedsystem.Length > 120)
                throw new InvalidOperationException("Affected System / Process length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(nonconformance.Ncstatus) && nonconformance.Ncstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(nonconformance, "NonConformance", 1037);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateNonConformanceForm(nonconformance);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            nonconformance.ID = result.Id;

            List<string> reportNames = await _nonconformanceActions.ExecuteAllActionsAsync(nonconformance, "NonConformanceForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1037, "NonConformance", result.Id.ToString()!, nonconformance.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("NonConformance", result.Id.ToString()!, nonconformance, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
