using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PermitPrecaution;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.PermitPrecaution;
using Application.Modules.PermitPrecaution.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.PermitPrecaution.Handlers
{
    public class UpdatePermitPrecautionFormCommandHandler : IRequestHandler<UpdatePermitPrecautionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPermitPrecaution _context;
        private readonly PermitPrecautionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PermitPrecautionActions _permitprecautionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdatePermitPrecautionFormCommandHandler(
            IPermitPrecaution context, PermitPrecautionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PermitPrecautionActions permitprecautionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _permitprecautionActions = permitprecautionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitPrecautionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.permitprecaution?? throw new ArgumentNullException(nameof(request.permitprecaution));
            var permitprecaution = _mapper.Map<PermitPrecautionModel>(dto);
                if (permitprecaution.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("PermitPrecaution", permitprecaution.ID.ToString()!);

            await _permitprecautionActions.ExecuteAllActionsAsync(permitprecaution, "PermitPrecautionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(permitprecaution, "PermitPrecautionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(permitprecaution.Precautioncode) && permitprecaution.Precautioncode.Length > 20) throw new InvalidOperationException("Precaution Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(permitprecaution.Precautiontitle) && permitprecaution.Precautiontitle.Length > 180) throw new InvalidOperationException("Precaution Description length exceeded. Maximum allowed is 180 characters.");
            if (!string.IsNullOrWhiteSpace(permitprecaution.Precautiongroup) && permitprecaution.Precautiongroup.Length > 60) throw new InvalidOperationException("Precaution Type length exceeded. Maximum allowed is 60 characters.");

            var existingForPerms = await _context.GetPermitPrecautionById(permitprecaution.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(permitprecaution, existingForPerms, "PermitPrecaution", 1012);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdatePermitPrecautionForm(permitprecaution);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _permitprecautionActions.ExecuteAllActionsAsync(permitprecaution, "PermitPrecautionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("PermitPrecaution", result.Id.ToString()!, existingForPerms, permitprecaution, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
