using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HseLossDetail;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.HseLossDetail;
using Application.Modules.HseLossDetail.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.HseLossDetail.Handlers
{
    public class UpdateHseLossDetailFormCommandHandler : IRequestHandler<UpdateHseLossDetailFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHseLossDetail _context;
        private readonly HseLossDetailRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HseLossDetailActions _hselossdetailActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateHseLossDetailFormCommandHandler(
            IHseLossDetail context, HseLossDetailRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HseLossDetailActions hselossdetailActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hselossdetailActions = hselossdetailActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseLossDetailFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hselossdetail?? throw new ArgumentNullException(nameof(request.hselossdetail));
            var hselossdetail = _mapper.Map<HseLossDetailModel>(dto);
                if (hselossdetail.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("HseLossDetail", hselossdetail.ID.ToString()!);

            await _hselossdetailActions.ExecuteAllActionsAsync(hselossdetail, "HseLossDetailForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(hselossdetail, "HseLossDetailForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (hselossdetail.Quantitylost > 99999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Units / Volume Lost.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Losscategory) && hselossdetail.Losscategory.Length > 40) throw new InvalidOperationException("Loss Type (Personal/Asset/Env/Auto) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Affecteditemorperson) && hselossdetail.Affecteditemorperson.Length > 150) throw new InvalidOperationException("Person / Asset / Material length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Injuryordamagetype) && hselossdetail.Injuryordamagetype.Length > 120) throw new InvalidOperationException("Injury / Damage Type length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetHseLossDetailById(hselossdetail.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(hselossdetail, existingForPerms, "HseLossDetail", 1045);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hselossdetail, "TotalLossCost", "QuantityLost * UnitCost", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateHseLossDetailForm(hselossdetail);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _hselossdetailActions.ExecuteAllActionsAsync(hselossdetail, "HseLossDetailForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("HseLossDetail", result.Id.ToString()!, existingForPerms, hselossdetail, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
