using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.BusinessUnit;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.BusinessUnit.Commands;
using AutoMapper;
using Entities.Models.BusinessUnit;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class CreateBusinessUnitFormCommandHandler : IRequestHandler<CreateBusinessUnitFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IBusinessUnit _context;
        private readonly BusinessUnitRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly BusinessUnitActions _businessunitActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateBusinessUnitFormCommandHandler(
            IBusinessUnit context, BusinessUnitRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,BusinessUnitActions businessunitActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _businessunitActions = businessunitActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateBusinessUnitFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.businessunit?? throw new ArgumentNullException(nameof(request.businessunit));
            var businessunit = _mapper.Map<BusinessUnitModel>(dto);

            await _businessunitActions.ExecuteAllActionsAsync(businessunit, "BusinessUnitForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(businessunit, "BusinessUnitForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(businessunit.Bucode) && businessunit.Bucode.Length > 20)
                throw new InvalidOperationException("Business Unit Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Buname) && businessunit.Buname.Length > 120)
                throw new InvalidOperationException("Business Unit Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Regionname) && businessunit.Regionname.Length > 80)
                throw new InvalidOperationException("Region length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Countryname) && businessunit.Countryname.Length > 80)
                throw new InvalidOperationException("Country length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Manageremail) && businessunit.Manageremail.Length > 120)
                throw new InvalidOperationException("BU Manager Email length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(businessunit, "BusinessUnit", 1003);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateBusinessUnitForm(businessunit);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            businessunit.ID = result.Id;

            List<string> reportNames = await _businessunitActions.ExecuteAllActionsAsync(businessunit, "BusinessUnitForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1003, "BusinessUnit", result.Id.ToString()!, businessunit.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("BusinessUnit", result.Id.ToString()!, businessunit, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
