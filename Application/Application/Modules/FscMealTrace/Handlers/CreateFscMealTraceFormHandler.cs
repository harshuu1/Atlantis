using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FscMealTrace;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.FscMealTrace.Commands;
using AutoMapper;
using Entities.Models.FscMealTrace;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class CreateFscMealTraceFormCommandHandler : IRequestHandler<CreateFscMealTraceFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFscMealTrace _context;
        private readonly FscMealTraceRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FscMealTraceActions _fscmealtraceActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateFscMealTraceFormCommandHandler(
            IFscMealTrace context, FscMealTraceRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FscMealTraceActions fscmealtraceActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _fscmealtraceActions = fscmealtraceActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateFscMealTraceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.fscmealtrace?? throw new ArgumentNullException(nameof(request.fscmealtrace));
            var fscmealtrace = _mapper.Map<FscMealTraceModel>(dto);

            await _fscmealtraceActions.ExecuteAllActionsAsync(fscmealtrace, "FscMealTraceForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(fscmealtrace, "FscMealTraceForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(fscmealtrace.Mealschedule) && fscmealtrace.Mealschedule.Length > 40)
                throw new InvalidOperationException("Meal (Breakfast/Lunch/Dinner) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(fscmealtrace.Outletname) && fscmealtrace.Outletname.Length > 100)
                throw new InvalidOperationException("Galley / Dining Outlet length exceeded. Maximum allowed is 100 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(fscmealtrace, "FscMealTrace", 1050);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateFscMealTraceForm(fscmealtrace);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            fscmealtrace.ID = result.Id;

            List<string> reportNames = await _fscmealtraceActions.ExecuteAllActionsAsync(fscmealtrace, "FscMealTraceForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1050, "FscMealTrace", result.Id.ToString()!, fscmealtrace.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("FscMealTrace", result.Id.ToString()!, fscmealtrace, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
