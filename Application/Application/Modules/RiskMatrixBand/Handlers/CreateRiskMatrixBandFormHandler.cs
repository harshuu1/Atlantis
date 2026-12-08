using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RiskMatrixBand;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.RiskMatrixBand.Commands;
using AutoMapper;
using Entities.Models.RiskMatrixBand;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class CreateRiskMatrixBandFormCommandHandler : IRequestHandler<CreateRiskMatrixBandFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IRiskMatrixBand _context;
        private readonly RiskMatrixBandRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RiskMatrixBandActions _riskmatrixbandActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateRiskMatrixBandFormCommandHandler(
            IRiskMatrixBand context, RiskMatrixBandRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,RiskMatrixBandActions riskmatrixbandActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _riskmatrixbandActions = riskmatrixbandActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateRiskMatrixBandFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.riskmatrixband?? throw new ArgumentNullException(nameof(request.riskmatrixband));
            var riskmatrixband = _mapper.Map<RiskMatrixBandModel>(dto);

            await _riskmatrixbandActions.ExecuteAllActionsAsync(riskmatrixband, "RiskMatrixBandForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(riskmatrixband, "RiskMatrixBandForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(riskmatrixband.Matrixcode) && riskmatrixband.Matrixcode.Length > 20)
                throw new InvalidOperationException("Matrix Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(riskmatrixband.Bandname) && riskmatrixband.Bandname.Length > 60)
                throw new InvalidOperationException("Risk Band length exceeded. Maximum allowed is 60 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(riskmatrixband, "RiskMatrixBand", 1010);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(riskmatrixband, "RiskScoreValue", "SeverityValue * LikelihoodValue", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateRiskMatrixBandForm(riskmatrixband);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            riskmatrixband.ID = result.Id;

            List<string> reportNames = await _riskmatrixbandActions.ExecuteAllActionsAsync(riskmatrixband, "RiskMatrixBandForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1010, "RiskMatrixBand", result.Id.ToString()!, riskmatrixband.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("RiskMatrixBand", result.Id.ToString()!, riskmatrixband, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
