using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.WorkLocation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.WorkLocation.Commands;
using AutoMapper;
using Entities.Models.WorkLocation;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.WorkLocation.Handlers
{
    public class CreateWorkLocationFormCommandHandler : IRequestHandler<CreateWorkLocationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IWorkLocation _context;
        private readonly WorkLocationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly WorkLocationActions _worklocationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateWorkLocationFormCommandHandler(
            IWorkLocation context, WorkLocationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,WorkLocationActions worklocationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _worklocationActions = worklocationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateWorkLocationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.worklocation?? throw new ArgumentNullException(nameof(request.worklocation));
            var worklocation = _mapper.Map<WorkLocationModel>(dto);

            await _worklocationActions.ExecuteAllActionsAsync(worklocation, "WorkLocationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(worklocation, "WorkLocationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(worklocation.Locationcode) && worklocation.Locationcode.Length > 20)
                throw new InvalidOperationException("Location Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(worklocation.Locationname) && worklocation.Locationname.Length > 120)
                throw new InvalidOperationException("Work Area / Location length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(worklocation.Zonehazardclass) && worklocation.Zonehazardclass.Length > 40)
                throw new InvalidOperationException("Zone Class length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(worklocation, "WorkLocation", 1005);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateWorkLocationForm(worklocation);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            worklocation.ID = result.Id;

            List<string> reportNames = await _worklocationActions.ExecuteAllActionsAsync(worklocation, "WorkLocationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1005, "WorkLocation", result.Id.ToString()!, worklocation.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("WorkLocation", result.Id.ToString()!, worklocation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
