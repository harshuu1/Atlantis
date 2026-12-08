using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PermitToWork;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.PermitToWork;
using Application.Modules.PermitToWork.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.PermitToWork.Handlers
{
    public class UpdatePermitToWorkFormCommandHandler : IRequestHandler<UpdatePermitToWorkFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPermitToWork _context;
        private readonly PermitToWorkRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PermitToWorkActions _permittoworkActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdatePermitToWorkFormCommandHandler(
            IPermitToWork context, PermitToWorkRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PermitToWorkActions permittoworkActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _permittoworkActions = permittoworkActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitToWorkFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.permittowork?? throw new ArgumentNullException(nameof(request.permittowork));
            var permittowork = _mapper.Map<PermitToWorkModel>(dto);

            if (!string.IsNullOrEmpty(permittowork.IssuerSignatureBase64))
            {
                try
                {
                    var base64 = permittowork.IssuerSignatureBase64.Contains(",") ? permittowork.IssuerSignatureBase64.Split(',')[1] : permittowork.IssuerSignatureBase64;
                    permittowork.IssuerSignature = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }
                if (permittowork.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("PermitToWork", permittowork.ID.ToString()!);

            await _permittoworkActions.ExecuteAllActionsAsync(permittowork, "PermitToWorkForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(permittowork, "PermitToWorkForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(permittowork.Ptwnumber) && permittowork.Ptwnumber.Length > 30) throw new InvalidOperationException("PTW Number length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(permittowork.Ptwstatus) && permittowork.Ptwstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetPermitToWorkById(permittowork.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(permittowork, existingForPerms, "PermitToWork", 1026);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdatePermitToWorkForm(permittowork);
            // Update PermitToWork_PrecautionsSelected mapping table
            if (permittowork.Precautionsselected_PermitPrecautionIds != null)
            {
                await _context.DeletePermitToWork_PrecautionsSelectedMappingsByPermitToWorkId(permittowork.ID);
                if (!string.IsNullOrWhiteSpace(permittowork.Precautionsselected_PermitPrecautionIds))
                {
                    var precautionsselectedMappings = permittowork.Precautionsselected_PermitPrecautionIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(id => new PermitToWork_PrecautionsSelectedModel
                        {
                            PermitToWorkID = permittowork.ID,
                            PermitPrecautionID = Int32.Parse(id)
                        }).ToList();
                    if (precautionsselectedMappings.Any())
                        await _context.SavePermitToWork_PrecautionsSelectedMappings(precautionsselectedMappings);
                }
            }

                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _permittoworkActions.ExecuteAllActionsAsync(permittowork, "PermitToWorkForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("PermitToWork", result.Id.ToString()!, existingForPerms, permittowork, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
