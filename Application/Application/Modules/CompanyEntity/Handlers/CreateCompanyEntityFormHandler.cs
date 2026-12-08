using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.CompanyEntity;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.CompanyEntity.Commands;
using AutoMapper;
using Entities.Models.CompanyEntity;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class CreateCompanyEntityFormCommandHandler : IRequestHandler<CreateCompanyEntityFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICompanyEntity _context;
        private readonly CompanyEntityRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CompanyEntityActions _companyentityActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateCompanyEntityFormCommandHandler(
            ICompanyEntity context, CompanyEntityRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CompanyEntityActions companyentityActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _companyentityActions = companyentityActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateCompanyEntityFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.companyentity?? throw new ArgumentNullException(nameof(request.companyentity));
            var companyentity = _mapper.Map<CompanyEntityModel>(dto);

            await _companyentityActions.ExecuteAllActionsAsync(companyentity, "CompanyEntityForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(companyentity, "CompanyEntityForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(companyentity.Companycode) && companyentity.Companycode.Length > 20)
                throw new InvalidOperationException("Company Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(companyentity.Companyname) && companyentity.Companyname.Length > 150)
                throw new InvalidOperationException("Company Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(companyentity.Industrysector) && companyentity.Industrysector.Length > 80)
                throw new InvalidOperationException("Industry Sector length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(companyentity.Tenantkey) && companyentity.Tenantkey.Length > 40)
                throw new InvalidOperationException("Tenant Key length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(companyentity, "CompanyEntity", 1002);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateCompanyEntityForm(companyentity);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            companyentity.ID = result.Id;

            List<string> reportNames = await _companyentityActions.ExecuteAllActionsAsync(companyentity, "CompanyEntityForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1002, "CompanyEntity", result.Id.ToString()!, companyentity.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("CompanyEntity", result.Id.ToString()!, companyentity, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
