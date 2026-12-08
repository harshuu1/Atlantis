using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.NonConformance;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.NonConformance;
using Application.Modules.NonConformance.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.NonConformance.Handlers
{
    public class UpdateNonConformanceFormCommandHandler : IRequestHandler<UpdateNonConformanceFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly INonConformance _context;
        private readonly NonConformanceRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly NonConformanceActions _nonconformanceActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateNonConformanceFormCommandHandler(
            INonConformance context, NonConformanceRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,NonConformanceActions nonconformanceActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _nonconformanceActions = nonconformanceActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateNonConformanceFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.nonconformance?? throw new ArgumentNullException(nameof(request.nonconformance));
            var nonconformance = _mapper.Map<NonConformanceModel>(dto);
                if (nonconformance.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("NonConformance", nonconformance.ID.ToString()!);

            await _nonconformanceActions.ExecuteAllActionsAsync(nonconformance, "NonConformanceForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(nonconformance, "NonConformanceForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(nonconformance.Ncnumber) && nonconformance.Ncnumber.Length > 30) throw new InvalidOperationException("NC Number length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(nonconformance.Affectedsystem) && nonconformance.Affectedsystem.Length > 120) throw new InvalidOperationException("Affected System / Process length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(nonconformance.Ncstatus) && nonconformance.Ncstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetNonConformanceById(nonconformance.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(nonconformance, existingForPerms, "NonConformance", 1037);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateNonConformanceForm(nonconformance);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _nonconformanceActions.ExecuteAllActionsAsync(nonconformance, "NonConformanceForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("NonConformance", result.Id.ToString()!, existingForPerms, nonconformance, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
