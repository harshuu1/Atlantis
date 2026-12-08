using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PermitTypeMaster;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.PermitTypeMaster.Commands;
using AutoMapper;
using Entities.Models.PermitTypeMaster;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class CreatePermitTypeMasterFormCommandHandler : IRequestHandler<CreatePermitTypeMasterFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPermitTypeMaster _context;
        private readonly PermitTypeMasterRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PermitTypeMasterActions _permittypemasterActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreatePermitTypeMasterFormCommandHandler(
            IPermitTypeMaster context, PermitTypeMasterRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PermitTypeMasterActions permittypemasterActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _permittypemasterActions = permittypemasterActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitTypeMasterFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.permittypemaster?? throw new ArgumentNullException(nameof(request.permittypemaster));
            var permittypemaster = _mapper.Map<PermitTypeMasterModel>(dto);

            await _permittypemasterActions.ExecuteAllActionsAsync(permittypemaster, "PermitTypeMasterForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(permittypemaster, "PermitTypeMasterForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(permittypemaster.Permitcode) && permittypemaster.Permitcode.Length > 20)
                throw new InvalidOperationException("Permit Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(permittypemaster.Permittypename) && permittypemaster.Permittypename.Length > 100)
                throw new InvalidOperationException("Permit Type length exceeded. Maximum allowed is 100 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(permittypemaster, "PermitTypeMaster", 1011);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreatePermitTypeMasterForm(permittypemaster);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            permittypemaster.ID = result.Id;

            List<string> reportNames = await _permittypemasterActions.ExecuteAllActionsAsync(permittypemaster, "PermitTypeMasterForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1011, "PermitTypeMaster", result.Id.ToString()!, permittypemaster.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("PermitTypeMaster", result.Id.ToString()!, permittypemaster, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
