using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HseIncident;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.HseIncident.Commands;
using AutoMapper;
using Entities.Models.HseIncident;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.HseIncident.Handlers
{
    public class CreateHseIncidentFormCommandHandler : IRequestHandler<CreateHseIncidentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHseIncident _context;
        private readonly HseIncidentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HseIncidentActions _hseincidentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateHseIncidentFormCommandHandler(
            IHseIncident context, HseIncidentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HseIncidentActions hseincidentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hseincidentActions = hseincidentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseIncidentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hseincident?? throw new ArgumentNullException(nameof(request.hseincident));
            var hseincident = _mapper.Map<HseIncidentModel>(dto);

            if (!string.IsNullOrEmpty(hseincident.ReporterSignatureBase64))
            {
                try
                {
                    var base64 = hseincident.ReporterSignatureBase64.Contains(",") ? hseincident.ReporterSignatureBase64.Split(',')[1] : hseincident.ReporterSignatureBase64;
                    hseincident.ReporterSignature = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }

            await _hseincidentActions.ExecuteAllActionsAsync(hseincident, "HseIncidentForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(hseincident, "HseIncidentForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hseincident.Eventnumber) && hseincident.Eventnumber.Length > 30)
                throw new InvalidOperationException("Event Number length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(hseincident.Summarytitle) && hseincident.Summarytitle.Length > 200)
                throw new InvalidOperationException("Incident Summary length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(hseincident.Incidentstatus) && hseincident.Incidentstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(hseincident, "HseIncident", 1018);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hseincident, "CalculatedRiskScore", "SeverityLevel * LikelihoodLevel", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateHseIncidentForm(hseincident);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            hseincident.ID = result.Id;

            List<string> reportNames = await _hseincidentActions.ExecuteAllActionsAsync(hseincident, "HseIncidentForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1018, "HseIncident", result.Id.ToString()!, hseincident.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("HseIncident", result.Id.ToString()!, hseincident, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
