using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RootCauseFactor;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.RootCauseFactor;
using Application.Modules.RootCauseFactor.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.RootCauseFactor.Handlers
{
    public class UpdateRootCauseFactorFormCommandHandler : IRequestHandler<UpdateRootCauseFactorFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IRootCauseFactor _context;
        private readonly RootCauseFactorRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RootCauseFactorActions _rootcausefactorActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateRootCauseFactorFormCommandHandler(
            IRootCauseFactor context, RootCauseFactorRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,RootCauseFactorActions rootcausefactorActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _rootcausefactorActions = rootcausefactorActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRootCauseFactorFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.rootcausefactor?? throw new ArgumentNullException(nameof(request.rootcausefactor));
            var rootcausefactor = _mapper.Map<RootCauseFactorModel>(dto);
                if (rootcausefactor.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("RootCauseFactor", rootcausefactor.ID.ToString()!);

            await _rootcausefactorActions.ExecuteAllActionsAsync(rootcausefactor, "RootCauseFactorForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(rootcausefactor, "RootCauseFactorForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(rootcausefactor.Factorcode) && rootcausefactor.Factorcode.Length > 20) throw new InvalidOperationException("Factor Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(rootcausefactor.Factorname) && rootcausefactor.Factorname.Length > 150) throw new InvalidOperationException("Root Cause Factor length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(rootcausefactor.Causehierarchy) && rootcausefactor.Causehierarchy.Length > 50) throw new InvalidOperationException("Cause Level length exceeded. Maximum allowed is 50 characters.");

            var existingForPerms = await _context.GetRootCauseFactorById(rootcausefactor.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(rootcausefactor, existingForPerms, "RootCauseFactor", 1009);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateRootCauseFactorForm(rootcausefactor);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _rootcausefactorActions.ExecuteAllActionsAsync(rootcausefactor, "RootCauseFactorForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("RootCauseFactor", result.Id.ToString()!, existingForPerms, rootcausefactor, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
