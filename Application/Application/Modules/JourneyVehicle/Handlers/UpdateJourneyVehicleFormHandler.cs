using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.JourneyVehicle;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.JourneyVehicle;
using Application.Modules.JourneyVehicle.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.JourneyVehicle.Handlers
{
    public class UpdateJourneyVehicleFormCommandHandler : IRequestHandler<UpdateJourneyVehicleFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IJourneyVehicle _context;
        private readonly JourneyVehicleRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JourneyVehicleActions _journeyvehicleActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateJourneyVehicleFormCommandHandler(
            IJourneyVehicle context, JourneyVehicleRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,JourneyVehicleActions journeyvehicleActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _journeyvehicleActions = journeyvehicleActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateJourneyVehicleFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.journeyvehicle?? throw new ArgumentNullException(nameof(request.journeyvehicle));
            var journeyvehicle = _mapper.Map<JourneyVehicleModel>(dto);
                if (journeyvehicle.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("JourneyVehicle", journeyvehicle.ID.ToString()!);

            await _journeyvehicleActions.ExecuteAllActionsAsync(journeyvehicle, "JourneyVehicleForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(journeyvehicle, "JourneyVehicleForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (journeyvehicle.Maxloadkg > 99999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Allowable Load (kg).");
            if (!string.IsNullOrWhiteSpace(journeyvehicle.Vehiclecode) && journeyvehicle.Vehiclecode.Length > 20) throw new InvalidOperationException("Fleet Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(journeyvehicle.Registrationno) && journeyvehicle.Registrationno.Length > 30) throw new InvalidOperationException("Registration No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(journeyvehicle.Vehicletype) && journeyvehicle.Vehicletype.Length > 60) throw new InvalidOperationException("Vehicle Type length exceeded. Maximum allowed is 60 characters.");

            var existingForPerms = await _context.GetJourneyVehicleById(journeyvehicle.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(journeyvehicle, existingForPerms, "JourneyVehicle", 1031);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateJourneyVehicleForm(journeyvehicle);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _journeyvehicleActions.ExecuteAllActionsAsync(journeyvehicle, "JourneyVehicleForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("JourneyVehicle", result.Id.ToString()!, existingForPerms, journeyvehicle, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
