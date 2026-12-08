using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RiskMatrixBand;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.RiskMatrixBand;
using Application.Modules.RiskMatrixBand.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class UpdateRiskMatrixBandFormCommandHandler : IRequestHandler<UpdateRiskMatrixBandFormCommand, CreationResponseModel<Int32>>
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

        public UpdateRiskMatrixBandFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRiskMatrixBandFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.riskmatrixband?? throw new ArgumentNullException(nameof(request.riskmatrixband));
            var riskmatrixband = _mapper.Map<RiskMatrixBandModel>(dto);
                if (riskmatrixband.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("RiskMatrixBand", riskmatrixband.ID.ToString()!);

            await _riskmatrixbandActions.ExecuteAllActionsAsync(riskmatrixband, "RiskMatrixBandForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(riskmatrixband, "RiskMatrixBandForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(riskmatrixband.Matrixcode) && riskmatrixband.Matrixcode.Length > 20) throw new InvalidOperationException("Matrix Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(riskmatrixband.Bandname) && riskmatrixband.Bandname.Length > 60) throw new InvalidOperationException("Risk Band length exceeded. Maximum allowed is 60 characters.");

            var existingForPerms = await _context.GetRiskMatrixBandById(riskmatrixband.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(riskmatrixband, existingForPerms, "RiskMatrixBand", 1010);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(riskmatrixband, "RiskScoreValue", "SeverityValue * LikelihoodValue", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateRiskMatrixBandForm(riskmatrixband);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _riskmatrixbandActions.ExecuteAllActionsAsync(riskmatrixband, "RiskMatrixBandForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("RiskMatrixBand", result.Id.ToString()!, existingForPerms, riskmatrixband, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
