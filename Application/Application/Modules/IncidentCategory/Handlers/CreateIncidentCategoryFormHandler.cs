using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.IncidentCategory;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.IncidentCategory.Commands;
using AutoMapper;
using Entities.Models.IncidentCategory;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class CreateIncidentCategoryFormCommandHandler : IRequestHandler<CreateIncidentCategoryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IIncidentCategory _context;
        private readonly IncidentCategoryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IncidentCategoryActions _incidentcategoryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateIncidentCategoryFormCommandHandler(
            IIncidentCategory context, IncidentCategoryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,IncidentCategoryActions incidentcategoryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _incidentcategoryActions = incidentcategoryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateIncidentCategoryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.incidentcategory?? throw new ArgumentNullException(nameof(request.incidentcategory));
            var incidentcategory = _mapper.Map<IncidentCategoryModel>(dto);

            await _incidentcategoryActions.ExecuteAllActionsAsync(incidentcategory, "IncidentCategoryForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(incidentcategory, "IncidentCategoryForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(incidentcategory.Categorycode) && incidentcategory.Categorycode.Length > 20)
                throw new InvalidOperationException("Category Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(incidentcategory.Categoryname) && incidentcategory.Categoryname.Length > 120)
                throw new InvalidOperationException("Category Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(incidentcategory.Moduledomain) && incidentcategory.Moduledomain.Length > 30)
                throw new InvalidOperationException("Module Scope length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(incidentcategory, "IncidentCategory", 1008);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateIncidentCategoryForm(incidentcategory);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            incidentcategory.ID = result.Id;

            List<string> reportNames = await _incidentcategoryActions.ExecuteAllActionsAsync(incidentcategory, "IncidentCategoryForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1008, "IncidentCategory", result.Id.ToString()!, incidentcategory.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("IncidentCategory", result.Id.ToString()!, incidentcategory, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
