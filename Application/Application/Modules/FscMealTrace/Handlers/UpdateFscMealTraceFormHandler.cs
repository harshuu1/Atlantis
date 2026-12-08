using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FscMealTrace;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FscMealTrace;
using Application.Modules.FscMealTrace.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FscMealTrace.Handlers
{
    public class UpdateFscMealTraceFormCommandHandler : IRequestHandler<UpdateFscMealTraceFormCommand, CreationResponseModel<Int32>>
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

        public UpdateFscMealTraceFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFscMealTraceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.fscmealtrace?? throw new ArgumentNullException(nameof(request.fscmealtrace));
            var fscmealtrace = _mapper.Map<FscMealTraceModel>(dto);
                if (fscmealtrace.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FscMealTrace", fscmealtrace.ID.ToString()!);

            await _fscmealtraceActions.ExecuteAllActionsAsync(fscmealtrace, "FscMealTraceForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(fscmealtrace, "FscMealTraceForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(fscmealtrace.Mealschedule) && fscmealtrace.Mealschedule.Length > 40) throw new InvalidOperationException("Meal (Breakfast/Lunch/Dinner) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(fscmealtrace.Outletname) && fscmealtrace.Outletname.Length > 100) throw new InvalidOperationException("Galley / Dining Outlet length exceeded. Maximum allowed is 100 characters.");

            var existingForPerms = await _context.GetFscMealTraceById(fscmealtrace.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(fscmealtrace, existingForPerms, "FscMealTrace", 1050);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFscMealTraceForm(fscmealtrace);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _fscmealtraceActions.ExecuteAllActionsAsync(fscmealtrace, "FscMealTraceForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FscMealTrace", result.Id.ToString()!, existingForPerms, fscmealtrace, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
