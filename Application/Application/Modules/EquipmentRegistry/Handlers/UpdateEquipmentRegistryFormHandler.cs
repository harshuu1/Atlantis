using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.EquipmentRegistry;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.EquipmentRegistry;
using Application.Modules.EquipmentRegistry.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class UpdateEquipmentRegistryFormCommandHandler : IRequestHandler<UpdateEquipmentRegistryFormCommand, CreationResponseModel<Int32>>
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

        public UpdateEquipmentRegistryFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEquipmentRegistryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.equipmentregistry?? throw new ArgumentNullException(nameof(request.equipmentregistry));
            var equipmentregistry = _mapper.Map<EquipmentRegistryModel>(dto);
                if (equipmentregistry.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("EquipmentRegistry", equipmentregistry.ID.ToString()!);

            await _equipmentregistryActions.ExecuteAllActionsAsync(equipmentregistry, "EquipmentRegistryForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(equipmentregistry, "EquipmentRegistryForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(equipmentregistry.Equipmentcode) && equipmentregistry.Equipmentcode.Length > 30) throw new InvalidOperationException("Equipment ID length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Equipmentname) && equipmentregistry.Equipmentname.Length > 150) throw new InvalidOperationException("Equipment Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Serialnumber) && equipmentregistry.Serialnumber.Length > 80) throw new InvalidOperationException("Serial Number length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentregistry.Compliancestatus) && equipmentregistry.Compliancestatus.Length > 40) throw new InvalidOperationException("Compliance Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetEquipmentRegistryById(equipmentregistry.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(equipmentregistry, existingForPerms, "EquipmentRegistry", 1035);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateEquipmentRegistryForm(equipmentregistry);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _equipmentregistryActions.ExecuteAllActionsAsync(equipmentregistry, "EquipmentRegistryForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("EquipmentRegistry", result.Id.ToString()!, existingForPerms, equipmentregistry, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
