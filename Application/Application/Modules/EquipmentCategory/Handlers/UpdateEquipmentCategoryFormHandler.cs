using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.EquipmentCategory;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.EquipmentCategory;
using Application.Modules.EquipmentCategory.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.EquipmentCategory.Handlers
{
    public class UpdateEquipmentCategoryFormCommandHandler : IRequestHandler<UpdateEquipmentCategoryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IEquipmentCategory _context;
        private readonly EquipmentCategoryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EquipmentCategoryActions _equipmentcategoryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateEquipmentCategoryFormCommandHandler(
            IEquipmentCategory context, EquipmentCategoryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,EquipmentCategoryActions equipmentcategoryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _equipmentcategoryActions = equipmentcategoryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEquipmentCategoryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.equipmentcategory?? throw new ArgumentNullException(nameof(request.equipmentcategory));
            var equipmentcategory = _mapper.Map<EquipmentCategoryModel>(dto);
                if (equipmentcategory.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("EquipmentCategory", equipmentcategory.ID.ToString()!);

            await _equipmentcategoryActions.ExecuteAllActionsAsync(equipmentcategory, "EquipmentCategoryForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(equipmentcategory, "EquipmentCategoryForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(equipmentcategory.Equipcatcode) && equipmentcategory.Equipcatcode.Length > 20) throw new InvalidOperationException("Category Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(equipmentcategory.Categoryname) && equipmentcategory.Categoryname.Length > 120) throw new InvalidOperationException("Equipment Category length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetEquipmentCategoryById(equipmentcategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(equipmentcategory, existingForPerms, "EquipmentCategory", 1016);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateEquipmentCategoryForm(equipmentcategory);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _equipmentcategoryActions.ExecuteAllActionsAsync(equipmentcategory, "EquipmentCategoryForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("EquipmentCategory", result.Id.ToString()!, existingForPerms, equipmentcategory, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
