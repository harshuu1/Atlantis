using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PermitPrecautionLog;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.PermitPrecautionLog;
using Application.Modules.PermitPrecautionLog.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class UpdatePermitPrecautionLogFormCommandHandler : IRequestHandler<UpdatePermitPrecautionLogFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPermitPrecautionLog _context;
        private readonly PermitPrecautionLogRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PermitPrecautionLogActions _permitprecautionlogActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdatePermitPrecautionLogFormCommandHandler(
            IPermitPrecautionLog context, PermitPrecautionLogRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PermitPrecautionLogActions permitprecautionlogActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _permitprecautionlogActions = permitprecautionlogActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitPrecautionLogFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.permitprecautionlog?? throw new ArgumentNullException(nameof(request.permitprecautionlog));
            var permitprecautionlog = _mapper.Map<PermitPrecautionLogModel>(dto);
                if (permitprecautionlog.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("PermitPrecautionLog", permitprecautionlog.ID.ToString()!);

            await _permitprecautionlogActions.ExecuteAllActionsAsync(permitprecautionlog, "PermitPrecautionLogForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(permitprecautionlog, "PermitPrecautionLogForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(permitprecautionlog.Verifiernotes) && permitprecautionlog.Verifiernotes.Length > 250) throw new InvalidOperationException("Verifier Remarks length exceeded. Maximum allowed is 250 characters.");

            var existingForPerms = await _context.GetPermitPrecautionLogById(permitprecautionlog.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(permitprecautionlog, existingForPerms, "PermitPrecautionLog", 1048);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdatePermitPrecautionLogForm(permitprecautionlog);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _permitprecautionlogActions.ExecuteAllActionsAsync(permitprecautionlog, "PermitPrecautionLogForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("PermitPrecautionLog", result.Id.ToString()!, existingForPerms, permitprecautionlog, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
