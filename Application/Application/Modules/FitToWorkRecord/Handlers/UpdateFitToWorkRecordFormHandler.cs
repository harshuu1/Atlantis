using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FitToWorkRecord;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.FitToWorkRecord;
using Application.Modules.FitToWorkRecord.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class UpdateFitToWorkRecordFormCommandHandler : IRequestHandler<UpdateFitToWorkRecordFormCommand, CreationResponseModel<Int32>>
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

        public UpdateFitToWorkRecordFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFitToWorkRecordFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.fittoworkrecord?? throw new ArgumentNullException(nameof(request.fittoworkrecord));
            var fittoworkrecord = _mapper.Map<FitToWorkRecordModel>(dto);
                if (fittoworkrecord.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("FitToWorkRecord", fittoworkrecord.ID.ToString()!);

            await _fittoworkrecordActions.ExecuteAllActionsAsync(fittoworkrecord, "FitToWorkRecordForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(fittoworkrecord, "FitToWorkRecordForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (fittoworkrecord.Tempcheckcelsius > 999.9m) throw new InvalidOperationException("Please enter a valid allowed range for Body Temp (°C).");
            if (!string.IsNullOrWhiteSpace(fittoworkrecord.Ftwcode) && fittoworkrecord.Ftwcode.Length > 30) throw new InvalidOperationException("FTW Record No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(fittoworkrecord.Medicalclearance) && fittoworkrecord.Medicalclearance.Length > 50) throw new InvalidOperationException("Clearance Decision length exceeded. Maximum allowed is 50 characters.");

            var existingForPerms = await _context.GetFitToWorkRecordById(fittoworkrecord.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(fittoworkrecord, existingForPerms, "FitToWorkRecord", 1038);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateFitToWorkRecordForm(fittoworkrecord);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _fittoworkrecordActions.ExecuteAllActionsAsync(fittoworkrecord, "FitToWorkRecordForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("FitToWorkRecord", result.Id.ToString()!, existingForPerms, fittoworkrecord, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
