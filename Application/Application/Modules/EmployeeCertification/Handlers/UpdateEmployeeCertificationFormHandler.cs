using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.EmployeeCertification;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.EmployeeCertification;
using Application.Modules.EmployeeCertification.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.EmployeeCertification.Handlers
{
    public class UpdateEmployeeCertificationFormCommandHandler : IRequestHandler<UpdateEmployeeCertificationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IEmployeeCertification _context;
        private readonly EmployeeCertificationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmployeeCertificationActions _employeecertificationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateEmployeeCertificationFormCommandHandler(
            IEmployeeCertification context, EmployeeCertificationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,EmployeeCertificationActions employeecertificationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _employeecertificationActions = employeecertificationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeeCertificationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.employeecertification?? throw new ArgumentNullException(nameof(request.employeecertification));
            var employeecertification = _mapper.Map<EmployeeCertificationModel>(dto);
                if (employeecertification.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("EmployeeCertification", employeecertification.ID.ToString()!);

            await _employeecertificationActions.ExecuteAllActionsAsync(employeecertification, "EmployeeCertificationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(employeecertification, "EmployeeCertificationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(employeecertification.Certnumber) && employeecertification.Certnumber.Length > 35) throw new InvalidOperationException("Certificate Number length exceeded. Maximum allowed is 35 characters.");
            if (!string.IsNullOrWhiteSpace(employeecertification.Issuingbody) && employeecertification.Issuingbody.Length > 120) throw new InvalidOperationException("Issuing Body length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(employeecertification.Certstatus) && employeecertification.Certstatus.Length > 40) throw new InvalidOperationException("Compliance Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetEmployeeCertificationById(employeecertification.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(employeecertification, existingForPerms, "EmployeeCertification", 1034);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateEmployeeCertificationForm(employeecertification);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _employeecertificationActions.ExecuteAllActionsAsync(employeecertification, "EmployeeCertificationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("EmployeeCertification", result.Id.ToString()!, existingForPerms, employeecertification, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
