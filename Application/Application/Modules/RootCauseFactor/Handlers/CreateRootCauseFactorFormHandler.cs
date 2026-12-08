using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RootCauseFactor;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.RootCauseFactor.Commands;
using AutoMapper;
using Entities.Models.RootCauseFactor;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class CreateRootCauseFactorFormCommandHandler : IRequestHandler<CreateRootCauseFactorFormCommand, CreationResponseModel<Int32>>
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

        public CreateRootCauseFactorFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateRootCauseFactorFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.rootcausefactor?? throw new ArgumentNullException(nameof(request.rootcausefactor));
            var rootcausefactor = _mapper.Map<RootCauseFactorModel>(dto);

            await _rootcausefactorActions.ExecuteAllActionsAsync(rootcausefactor, "RootCauseFactorForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(rootcausefactor, "RootCauseFactorForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(rootcausefactor.Factorcode) && rootcausefactor.Factorcode.Length > 20)
                throw new InvalidOperationException("Factor Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(rootcausefactor.Factorname) && rootcausefactor.Factorname.Length > 150)
                throw new InvalidOperationException("Root Cause Factor length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(rootcausefactor.Causehierarchy) && rootcausefactor.Causehierarchy.Length > 50)
                throw new InvalidOperationException("Cause Level length exceeded. Maximum allowed is 50 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(rootcausefactor, "RootCauseFactor", 1009);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateRootCauseFactorForm(rootcausefactor);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            rootcausefactor.ID = result.Id;

            List<string> reportNames = await _rootcausefactorActions.ExecuteAllActionsAsync(rootcausefactor, "RootCauseFactorForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1009, "RootCauseFactor", result.Id.ToString()!, rootcausefactor.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("RootCauseFactor", result.Id.ToString()!, rootcausefactor, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
