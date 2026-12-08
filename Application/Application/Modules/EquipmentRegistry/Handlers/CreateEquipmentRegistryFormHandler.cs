using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.EquipmentRegistry;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.EquipmentRegistry.Commands;
using AutoMapper;
using Entities.Models.EquipmentRegistry;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class CreateEquipmentRegistryFormCommandHandler : IRequestHandler<CreateEquipmentRegistryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IEquipmentRegistry _context;
        private readonly EquipmentRegistryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EquipmentRegistryActions _equipmentregistryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateEquipmentRegistryFormCommandHandler(
            IEquipmentRegistry context, EquipmentRegistryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,EquipmentRegistryActions equipmentregistryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _equipmentregistryActions = equipmentregistryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateEquipmentRegistryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.equipmentregistry?? throw new ArgumentNullException(nameof(request.equipmentregistry));
            var equipmentregistry = _mapper.Map<EquipmentRegistryModel>(dto);

            await _equipmentregistryActions.ExecuteAllActionsAsync(equipmentregistry, "EquipmentRegistryForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(equipmentregistry, "EquipmentRegistryForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(equipmentregistry.Equipmentcode) && equipmentregistry.Equipmentcode.Length > 30)
                throw new InvalidOperationException("Equipment ID length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Equipmentname) && equipmentregistry.Equipmentname.Length > 150)
                throw new InvalidOperationException("Equipment Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Serialnumber) && equipmentregistry.Serialnumber.Length > 80)
                throw new InvalidOperationException("Serial Number length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Compliancestatus) && equipmentregistry.Compliancestatus.Length > 40)
                throw new InvalidOperationException("Compliance Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(equipmentregistry, "EquipmentRegistry", 1035);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateEquipmentRegistryForm(equipmentregistry);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            equipmentregistry.ID = result.Id;

            List<string> reportNames = await _equipmentregistryActions.ExecuteAllActionsAsync(equipmentregistry, "EquipmentRegistryForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1035, "EquipmentRegistry", result.Id.ToString()!, equipmentregistry.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("EquipmentRegistry", result.Id.ToString()!, equipmentregistry, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
