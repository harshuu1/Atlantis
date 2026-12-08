using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Designation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.Designation;
using Application.Modules.Designation.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.Designation.Handlers
{
    public class UpdateDesignationMasterFormCommandHandler : IRequestHandler<UpdateDesignationMasterFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IDesignation _context;
        private readonly DesignationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DesignationActions _designationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateDesignationMasterFormCommandHandler(
            IDesignation context, DesignationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,DesignationActions designationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _designationActions = designationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateDesignationMasterFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.designation?? throw new ArgumentNullException(nameof(request.designation));
            var designation = _mapper.Map<DesignationModel>(dto);
                if (designation.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("Designation", designation.ID.ToString()!);

            await _designationActions.ExecuteAllActionsAsync(designation, "DesignationMasterForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(designation, "DesignationMasterForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(designation.Designationcode) && designation.Designationcode.Length > 20) throw new InvalidOperationException("Designation Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(designation.Designationtitle) && designation.Designationtitle.Length > 100) throw new InvalidOperationException("Designation Title length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(designation.Description) && designation.Description.Length > 250) throw new InvalidOperationException("Description length exceeded. Maximum allowed is 250 characters.");

            var existingForPerms = await _context.GetDesignationById(designation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(designation, existingForPerms, "Designation", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateDesignationMasterForm(designation);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _designationActions.ExecuteAllActionsAsync(designation, "DesignationMasterForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("Designation", result.Id.ToString()!, existingForPerms, designation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
