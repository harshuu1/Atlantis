using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.OperationalMetricsSheet;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.OperationalMetricsSheet;
using Application.Modules.OperationalMetricsSheet.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class UpdateOperationalMetricsSheetFormCommandHandler : IRequestHandler<UpdateOperationalMetricsSheetFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IOperationalMetricsSheet _context;
        private readonly OperationalMetricsSheetRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly OperationalMetricsSheetActions _operationalmetricssheetActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateOperationalMetricsSheetFormCommandHandler(
            IOperationalMetricsSheet context, OperationalMetricsSheetRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,OperationalMetricsSheetActions operationalmetricssheetActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _operationalmetricssheetActions = operationalmetricssheetActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateOperationalMetricsSheetFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.operationalmetricssheet?? throw new ArgumentNullException(nameof(request.operationalmetricssheet));
            var operationalmetricssheet = _mapper.Map<OperationalMetricsSheetModel>(dto);
                if (operationalmetricssheet.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("OperationalMetricsSheet", operationalmetricssheet.ID.ToString()!);

            await _operationalmetricssheetActions.ExecuteAllActionsAsync(operationalmetricssheet, "OperationalMetricsSheetForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(operationalmetricssheet, "OperationalMetricsSheetForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (operationalmetricssheet.Manhoursworked > 999999999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Man-Hours Worked.");
            if (operationalmetricssheet.Kilometersdriven > 9999999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Kilometers Driven.");
            if (operationalmetricssheet.Calculatedltifr > 999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for LTIFR (per 1M hrs).");
            if (operationalmetricssheet.Calculatedtrcf > 999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for TRCF (per 1M hrs).");
            if (!string.IsNullOrWhiteSpace(operationalmetricssheet.Sheetcode) && operationalmetricssheet.Sheetcode.Length > 30) throw new InvalidOperationException("Sheet Reference length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(operationalmetricssheet.Sheetgranularity) && operationalmetricssheet.Sheetgranularity.Length > 30) throw new InvalidOperationException("Sheet Type (Daily / Monthly) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetOperationalMetricsSheetById(operationalmetricssheet.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(operationalmetricssheet, existingForPerms, "OperationalMetricsSheet", 1040);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(operationalmetricssheet, "CalculatedLtifr", "ROUND((LostTimeCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(operationalmetricssheet, "CalculatedTrcf", "ROUND((RecordableCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateOperationalMetricsSheetForm(operationalmetricssheet);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _operationalmetricssheetActions.ExecuteAllActionsAsync(operationalmetricssheet, "OperationalMetricsSheetForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("OperationalMetricsSheet", result.Id.ToString()!, existingForPerms, operationalmetricssheet, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
