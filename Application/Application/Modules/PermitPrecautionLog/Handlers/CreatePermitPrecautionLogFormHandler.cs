using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PermitPrecautionLog;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.PermitPrecautionLog.Commands;
using AutoMapper;
using Entities.Models.PermitPrecautionLog;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class CreatePermitPrecautionLogFormCommandHandler : IRequestHandler<CreatePermitPrecautionLogFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPermitPrecautionLog _context;
        private readonly PermitPrecautionLogRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PermitPrecautionLogActions _permitprecautionlogActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreatePermitPrecautionLogFormCommandHandler(
            IPermitPrecautionLog context, PermitPrecautionLogRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PermitPrecautionLogActions permitprecautionlogActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _permitprecautionlogActions = permitprecautionlogActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitPrecautionLogFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.permitprecautionlog?? throw new ArgumentNullException(nameof(request.permitprecautionlog));
            var permitprecautionlog = _mapper.Map<PermitPrecautionLogModel>(dto);

            await _permitprecautionlogActions.ExecuteAllActionsAsync(permitprecautionlog, "PermitPrecautionLogForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(permitprecautionlog, "PermitPrecautionLogForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(permitprecautionlog.Verifiernotes) && permitprecautionlog.Verifiernotes.Length > 250)
                throw new InvalidOperationException("Verifier Remarks length exceeded. Maximum allowed is 250 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(permitprecautionlog, "PermitPrecautionLog", 1048);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreatePermitPrecautionLogForm(permitprecautionlog);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            permitprecautionlog.ID = result.Id;

            List<string> reportNames = await _permitprecautionlogActions.ExecuteAllActionsAsync(permitprecautionlog, "PermitPrecautionLogForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1048, "PermitPrecautionLog", result.Id.ToString()!, permitprecautionlog.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("PermitPrecautionLog", result.Id.ToString()!, permitprecautionlog, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
