using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ControlledLibraryDoc;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ControlledLibraryDoc.Commands;
using AutoMapper;
using Entities.Models.ControlledLibraryDoc;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class CreateControlledLibraryDocFormCommandHandler : IRequestHandler<CreateControlledLibraryDocFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IControlledLibraryDoc _context;
        private readonly ControlledLibraryDocRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ControlledLibraryDocActions _controlledlibrarydocActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateControlledLibraryDocFormCommandHandler(
            IControlledLibraryDoc context, ControlledLibraryDocRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ControlledLibraryDocActions controlledlibrarydocActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _controlledlibrarydocActions = controlledlibrarydocActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateControlledLibraryDocFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.controlledlibrarydoc?? throw new ArgumentNullException(nameof(request.controlledlibrarydoc));
            var controlledlibrarydoc = _mapper.Map<ControlledLibraryDocModel>(dto);

            await _controlledlibrarydocActions.ExecuteAllActionsAsync(controlledlibrarydoc, "ControlledLibraryDocForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(controlledlibrarydoc, "ControlledLibraryDocForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(controlledlibrarydoc.Docnumber) && controlledlibrarydoc.Docnumber.Length > 35)
                throw new InvalidOperationException("Document No length exceeded. Maximum allowed is 35 characters.");
            if (!string.IsNullOrWhiteSpace(controlledlibrarydoc.Doctitle) && controlledlibrarydoc.Doctitle.Length > 200)
                throw new InvalidOperationException("Controlled Document Title length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(controlledlibrarydoc.Doccategory) && controlledlibrarydoc.Doccategory.Length > 60)
                throw new InvalidOperationException("Document Type length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(controlledlibrarydoc.Versionno) && controlledlibrarydoc.Versionno.Length > 20)
                throw new InvalidOperationException("Revision length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(controlledlibrarydoc.Docstatus) && controlledlibrarydoc.Docstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(controlledlibrarydoc, "ControlledLibraryDoc", 1041);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateControlledLibraryDocForm(controlledlibrarydoc);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            controlledlibrarydoc.ID = result.Id;

            List<string> reportNames = await _controlledlibrarydocActions.ExecuteAllActionsAsync(controlledlibrarydoc, "ControlledLibraryDocForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1041, "ControlledLibraryDoc", result.Id.ToString()!, controlledlibrarydoc.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ControlledLibraryDoc", result.Id.ToString()!, controlledlibrarydoc, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
