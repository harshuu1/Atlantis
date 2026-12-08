using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ContractorFirm;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ContractorFirm;
using Application.Modules.ContractorFirm.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ContractorFirm.Handlers
{
    public class UpdateContractorFirmFormCommandHandler : IRequestHandler<UpdateContractorFirmFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IContractorFirm _context;
        private readonly ContractorFirmRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ContractorFirmActions _contractorfirmActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateContractorFirmFormCommandHandler(
            IContractorFirm context, ContractorFirmRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ContractorFirmActions contractorfirmActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _contractorfirmActions = contractorfirmActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateContractorFirmFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.contractorfirm?? throw new ArgumentNullException(nameof(request.contractorfirm));
            var contractorfirm = _mapper.Map<ContractorFirmModel>(dto);
                if (contractorfirm.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ContractorFirm", contractorfirm.ID.ToString()!);

            await _contractorfirmActions.ExecuteAllActionsAsync(contractorfirm, "ContractorFirmForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(contractorfirm, "ContractorFirmForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(contractorfirm.Contractorcode) && contractorfirm.Contractorcode.Length > 20) throw new InvalidOperationException("Contractor Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(contractorfirm.Contractorname) && contractorfirm.Contractorname.Length > 150) throw new InvalidOperationException("Contractor / Client Name length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(contractorfirm.Servicescope) && contractorfirm.Servicescope.Length > 100) throw new InvalidOperationException("Service Scope length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(contractorfirm.Contactemail) && contractorfirm.Contactemail.Length > 120) throw new InvalidOperationException("Contact Email length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(contractorfirm.Phoneno) && contractorfirm.Phoneno.Length > 25) throw new InvalidOperationException("Contact Phone length exceeded. Maximum allowed is 25 characters.");

            var existingForPerms = await _context.GetContractorFirmById(contractorfirm.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(contractorfirm, existingForPerms, "ContractorFirm", 1007);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateContractorFirmForm(contractorfirm);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _contractorfirmActions.ExecuteAllActionsAsync(contractorfirm, "ContractorFirmForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ContractorFirm", result.Id.ToString()!, existingForPerms, contractorfirm, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
