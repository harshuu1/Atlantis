using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.CrewShift;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.CrewShift;
using Application.Modules.CrewShift.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.CrewShift.Handlers
{
    public class UpdateCrewShiftFormCommandHandler : IRequestHandler<UpdateCrewShiftFormCommand, CreationResponseModel<Int32>>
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

        public UpdateCrewShiftFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCrewShiftFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.crewshift?? throw new ArgumentNullException(nameof(request.crewshift));
            var crewshift = _mapper.Map<CrewShiftModel>(dto);
                if (crewshift.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("CrewShift", crewshift.ID.ToString()!);

            await _crewshiftActions.ExecuteAllActionsAsync(crewshift, "CrewShiftForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(crewshift, "CrewShiftForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(crewshift.Crewcode) && crewshift.Crewcode.Length > 20) throw new InvalidOperationException("Crew Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(crewshift.Crewname) && crewshift.Crewname.Length > 100) throw new InvalidOperationException("Crew / Shift Name length exceeded. Maximum allowed is 100 characters.");

            var existingForPerms = await _context.GetCrewShiftById(crewshift.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(crewshift, existingForPerms, "CrewShift", 1006);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateCrewShiftForm(crewshift);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _crewshiftActions.ExecuteAllActionsAsync(crewshift, "CrewShiftForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("CrewShift", result.Id.ToString()!, existingForPerms, crewshift, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
