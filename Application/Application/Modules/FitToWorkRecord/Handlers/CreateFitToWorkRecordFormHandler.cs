using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FitToWorkRecord;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.FitToWorkRecord.Commands;
using AutoMapper;
using Entities.Models.FitToWorkRecord;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class CreateFitToWorkRecordFormCommandHandler : IRequestHandler<CreateFitToWorkRecordFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFitToWorkRecord _context;
        private readonly FitToWorkRecordRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FitToWorkRecordActions _fittoworkrecordActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateFitToWorkRecordFormCommandHandler(
            IFitToWorkRecord context, FitToWorkRecordRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FitToWorkRecordActions fittoworkrecordActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _fittoworkrecordActions = fittoworkrecordActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateFitToWorkRecordFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.fittoworkrecord?? throw new ArgumentNullException(nameof(request.fittoworkrecord));
            var fittoworkrecord = _mapper.Map<FitToWorkRecordModel>(dto);

            await _fittoworkrecordActions.ExecuteAllActionsAsync(fittoworkrecord, "FitToWorkRecordForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(fittoworkrecord, "FitToWorkRecordForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (fittoworkrecord.Tempcheckcelsius > 999.9m)
                throw new InvalidOperationException("Please enter a valid allowed range for Body Temp (°C).");
            if (!string.IsNullOrWhiteSpace(fittoworkrecord.Ftwcode) && fittoworkrecord.Ftwcode.Length > 30)
                throw new InvalidOperationException("FTW Record No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(fittoworkrecord.Medicalclearance) && fittoworkrecord.Medicalclearance.Length > 50)
                throw new InvalidOperationException("Clearance Decision length exceeded. Maximum allowed is 50 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(fittoworkrecord, "FitToWorkRecord", 1038);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateFitToWorkRecordForm(fittoworkrecord);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            fittoworkrecord.ID = result.Id;

            List<string> reportNames = await _fittoworkrecordActions.ExecuteAllActionsAsync(fittoworkrecord, "FitToWorkRecordForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1038, "FitToWorkRecord", result.Id.ToString()!, fittoworkrecord.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("FitToWorkRecord", result.Id.ToString()!, fittoworkrecord, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
