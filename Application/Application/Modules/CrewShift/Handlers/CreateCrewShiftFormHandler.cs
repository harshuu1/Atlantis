using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.CrewShift;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.CrewShift.Commands;
using AutoMapper;
using Entities.Models.CrewShift;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.CrewShift.Handlers
{
    public class CreateCrewShiftFormCommandHandler : IRequestHandler<CreateCrewShiftFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ICrewShift _context;
        private readonly CrewShiftRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CrewShiftActions _crewshiftActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateCrewShiftFormCommandHandler(
            ICrewShift context, CrewShiftRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,CrewShiftActions crewshiftActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _crewshiftActions = crewshiftActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateCrewShiftFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.crewshift?? throw new ArgumentNullException(nameof(request.crewshift));
            var crewshift = _mapper.Map<CrewShiftModel>(dto);

            await _crewshiftActions.ExecuteAllActionsAsync(crewshift, "CrewShiftForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(crewshift, "CrewShiftForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(crewshift.Crewcode) && crewshift.Crewcode.Length > 20)
                throw new InvalidOperationException("Crew Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(crewshift.Crewname) && crewshift.Crewname.Length > 100)
                throw new InvalidOperationException("Crew / Shift Name length exceeded. Maximum allowed is 100 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(crewshift, "CrewShift", 1006);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateCrewShiftForm(crewshift);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            crewshift.ID = result.Id;

            List<string> reportNames = await _crewshiftActions.ExecuteAllActionsAsync(crewshift, "CrewShiftForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1006, "CrewShift", result.Id.ToString()!, crewshift.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("CrewShift", result.Id.ToString()!, crewshift, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
