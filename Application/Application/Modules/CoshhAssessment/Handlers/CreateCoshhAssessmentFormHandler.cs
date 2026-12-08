using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.CoshhAssessment;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.CoshhAssessment.Commands;
using AutoMapper;
using Entities.Models.CoshhAssessment;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class CreateCoshhAssessmentFormCommandHandler : IRequestHandler<CreateCoshhAssessmentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICoshhAssessment _context;
        private readonly CoshhAssessmentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CoshhAssessmentActions _coshhassessmentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateCoshhAssessmentFormCommandHandler(
            ICoshhAssessment context, CoshhAssessmentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CoshhAssessmentActions coshhassessmentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _coshhassessmentActions = coshhassessmentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateCoshhAssessmentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.coshhassessment?? throw new ArgumentNullException(nameof(request.coshhassessment));
            var coshhassessment = _mapper.Map<CoshhAssessmentModel>(dto);

            await _coshhassessmentActions.ExecuteAllActionsAsync(coshhassessment, "CoshhAssessmentForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(coshhassessment, "CoshhAssessmentForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (coshhassessment.Twa8hrlimit > 999999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for 8-Hr TWA Limit (ppm).");
            if (coshhassessment.Stel15minlimit > 999999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for 15-Min STEL Limit (ppm).");
            if (!string.IsNullOrWhiteSpace(coshhassessment.Coshhcode) && coshhassessment.Coshhcode.Length > 30)
                throw new InvalidOperationException("COSHH Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(coshhassessment.Substancename) && coshhassessment.Substancename.Length > 150)
                throw new InvalidOperationException("Hazardous Substance Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(coshhassessment.Coshhstatus) && coshhassessment.Coshhstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(coshhassessment, "CoshhAssessment", 1029);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateCoshhAssessmentForm(coshhassessment);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            coshhassessment.ID = result.Id;

            List<string> reportNames = await _coshhassessmentActions.ExecuteAllActionsAsync(coshhassessment, "CoshhAssessmentForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1029, "CoshhAssessment", result.Id.ToString()!, coshhassessment.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("CoshhAssessment", result.Id.ToString()!, coshhassessment, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
