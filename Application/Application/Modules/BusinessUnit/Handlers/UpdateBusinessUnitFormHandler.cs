using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.BusinessUnit;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.BusinessUnit;
using Application.Modules.BusinessUnit.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.BusinessUnit.Handlers
{
    public class UpdateBusinessUnitFormCommandHandler : IRequestHandler<UpdateBusinessUnitFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IBusinessUnit _context;
        private readonly BusinessUnitRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly BusinessUnitActions _businessunitActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateBusinessUnitFormCommandHandler(
            IBusinessUnit context, BusinessUnitRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,BusinessUnitActions businessunitActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _businessunitActions = businessunitActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateBusinessUnitFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.businessunit?? throw new ArgumentNullException(nameof(request.businessunit));
            var businessunit = _mapper.Map<BusinessUnitModel>(dto);
                if (businessunit.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("BusinessUnit", businessunit.ID.ToString()!);

            await _businessunitActions.ExecuteAllActionsAsync(businessunit, "BusinessUnitForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(businessunit, "BusinessUnitForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(businessunit.Bucode) && businessunit.Bucode.Length > 20) throw new InvalidOperationException("Business Unit Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Buname) && businessunit.Buname.Length > 120) throw new InvalidOperationException("Business Unit Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Regionname) && businessunit.Regionname.Length > 80) throw new InvalidOperationException("Region length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Countryname) && businessunit.Countryname.Length > 80) throw new InvalidOperationException("Country length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(businessunit.Manageremail) && businessunit.Manageremail.Length > 120) throw new InvalidOperationException("BU Manager Email length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetBusinessUnitById(businessunit.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(businessunit, existingForPerms, "BusinessUnit", 1003);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateBusinessUnitForm(businessunit);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _businessunitActions.ExecuteAllActionsAsync(businessunit, "BusinessUnitForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("BusinessUnit", result.Id.ToString()!, existingForPerms, businessunit, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
