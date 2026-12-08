using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.Employee;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.Employee;
using Application.Modules.Employee.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.Employee.Handlers
{
    public class UpdateEmployeeMasterFormCommandHandler : IRequestHandler<UpdateEmployeeMasterFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IEmployee _context;
        private readonly EmployeeRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly EmployeeActions _employeeActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateEmployeeMasterFormCommandHandler(
            IEmployee context, EmployeeRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,EmployeeActions employeeActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _employeeActions = employeeActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeeMasterFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.employee?? throw new ArgumentNullException(nameof(request.employee));
            var employee = _mapper.Map<EmployeeModel>(dto);
                if (employee.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("Employee", employee.ID.ToString()!);

            await _employeeActions.ExecuteAllActionsAsync(employee, "EmployeeMasterForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(employee, "EmployeeMasterForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(employee.Employeecode) && employee.Employeecode.Length > 20) throw new InvalidOperationException("Employee Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Firstname) && employee.Firstname.Length > 60) throw new InvalidOperationException("First Name length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Lastname) && employee.Lastname.Length > 60) throw new InvalidOperationException("Last Name length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Gender) && employee.Gender.Length > 20) throw new InvalidOperationException("Gender length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Employmenttype) && employee.Employmenttype.Length > 50) throw new InvalidOperationException("Employment Type length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Employmentstatus) && employee.Employmentstatus.Length > 30) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Workemail) && employee.Workemail.Length > 100) throw new InvalidOperationException("Work Email length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Phonenumber) && employee.Phonenumber.Length > 20) throw new InvalidOperationException("Phone Number length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(employee.City) && employee.City.Length > 50) throw new InvalidOperationException("City length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Bankaccountnumber) && employee.Bankaccountnumber.Length > 35) throw new InvalidOperationException("Bank Account Number length exceeded. Maximum allowed is 35 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Bankname) && employee.Bankname.Length > 80) throw new InvalidOperationException("Bank Name length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(employee.Taxid) && employee.Taxid.Length > 30) throw new InvalidOperationException("Tax / PAN Identification length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetEmployeeById(employee.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(employee, existingForPerms, "Employee", 3);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateEmployeeMasterForm(employee);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _employeeActions.ExecuteAllActionsAsync(employee, "EmployeeMasterForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("Employee", result.Id.ToString()!, existingForPerms, employee, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
