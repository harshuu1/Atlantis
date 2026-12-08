using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.FoodSafetyIncident;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.FoodSafetyIncident.Commands;
using AutoMapper;
using Entities.Models.FoodSafetyIncident;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class CreateFoodSafetyIncidentFormCommandHandler : IRequestHandler<CreateFoodSafetyIncidentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IFoodSafetyIncident _context;
        private readonly FoodSafetyIncidentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly FoodSafetyIncidentActions _foodsafetyincidentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateFoodSafetyIncidentFormCommandHandler(
            IFoodSafetyIncident context, FoodSafetyIncidentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,FoodSafetyIncidentActions foodsafetyincidentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _foodsafetyincidentActions = foodsafetyincidentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateFoodSafetyIncidentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.foodsafetyincident?? throw new ArgumentNullException(nameof(request.foodsafetyincident));
            var foodsafetyincident = _mapper.Map<FoodSafetyIncidentModel>(dto);

            await _foodsafetyincidentActions.ExecuteAllActionsAsync(foodsafetyincident, "FoodSafetyIncidentForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(foodsafetyincident, "FoodSafetyIncidentForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Fscnumber) && foodsafetyincident.Fscnumber.Length > 30)
                throw new InvalidOperationException("FSC Report No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Patientname) && foodsafetyincident.Patientname.Length > 120)
                throw new InvalidOperationException("Patient / Guest Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Patientcategory) && foodsafetyincident.Patientcategory.Length > 50)
                throw new InvalidOperationException("Patient Category length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Roomnumber) && foodsafetyincident.Roomnumber.Length > 30)
                throw new InvalidOperationException("Cabin / Room No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Allergiesnotes) && foodsafetyincident.Allergiesnotes.Length > 250)
                throw new InvalidOperationException("Known Allergies length exceeded. Maximum allowed is 250 characters.");
            if (!string.IsNullOrWhiteSpace(foodsafetyincident.Fscstatus) && foodsafetyincident.Fscstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(foodsafetyincident, "FoodSafetyIncident", 1030);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateFoodSafetyIncidentForm(foodsafetyincident);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            foodsafetyincident.ID = result.Id;

            List<string> reportNames = await _foodsafetyincidentActions.ExecuteAllActionsAsync(foodsafetyincident, "FoodSafetyIncidentForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1030, "FoodSafetyIncident", result.Id.ToString()!, foodsafetyincident.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("FoodSafetyIncident", result.Id.ToString()!, foodsafetyincident, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
