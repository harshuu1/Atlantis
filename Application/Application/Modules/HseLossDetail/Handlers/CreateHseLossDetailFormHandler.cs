using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HseLossDetail;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.HseLossDetail.Commands;
using AutoMapper;
using Entities.Models.HseLossDetail;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class CreateHseLossDetailFormCommandHandler : IRequestHandler<CreateHseLossDetailFormCommand, CreationResponseModel<Int32>>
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

        public CreateHseLossDetailFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseLossDetailFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hselossdetail?? throw new ArgumentNullException(nameof(request.hselossdetail));
            var hselossdetail = _mapper.Map<HseLossDetailModel>(dto);

            await _hselossdetailActions.ExecuteAllActionsAsync(hselossdetail, "HseLossDetailForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(hselossdetail, "HseLossDetailForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (hselossdetail.Quantitylost > 99999999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Units / Volume Lost.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Losscategory) && hselossdetail.Losscategory.Length > 40)
                throw new InvalidOperationException("Loss Type (Personal/Asset/Env/Auto) length exceeded. Maximum allowed is 40 characters.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Affecteditemorperson) && hselossdetail.Affecteditemorperson.Length > 150)
                throw new InvalidOperationException("Person / Asset / Material length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(hselossdetail.Injuryordamagetype) && hselossdetail.Injuryordamagetype.Length > 120)
                throw new InvalidOperationException("Injury / Damage Type length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(hselossdetail, "HseLossDetail", 1045);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hselossdetail, "TotalLossCost", "QuantityLost * UnitCost", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateHseLossDetailForm(hselossdetail);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            hselossdetail.ID = result.Id;

            List<string> reportNames = await _hselossdetailActions.ExecuteAllActionsAsync(hselossdetail, "HseLossDetailForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1045, "HseLossDetail", result.Id.ToString()!, hselossdetail.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("HseLossDetail", result.Id.ToString()!, hselossdetail, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
