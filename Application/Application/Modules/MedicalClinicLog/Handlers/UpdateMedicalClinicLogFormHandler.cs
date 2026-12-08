using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.MedicalClinicLog;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.MedicalClinicLog;
using Application.Modules.MedicalClinicLog.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class UpdateMedicalClinicLogFormCommandHandler : IRequestHandler<UpdateMedicalClinicLogFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IMedicalClinicLog _context;
        private readonly MedicalClinicLogRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MedicalClinicLogActions _medicalcliniclogActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateMedicalClinicLogFormCommandHandler(
            IMedicalClinicLog context, MedicalClinicLogRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,MedicalClinicLogActions medicalcliniclogActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _medicalcliniclogActions = medicalcliniclogActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateMedicalClinicLogFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.medicalcliniclog?? throw new ArgumentNullException(nameof(request.medicalcliniclog));
            var medicalcliniclog = _mapper.Map<MedicalClinicLogModel>(dto);
                if (medicalcliniclog.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("MedicalClinicLog", medicalcliniclog.ID.ToString()!);

            await _medicalcliniclogActions.ExecuteAllActionsAsync(medicalcliniclog, "MedicalClinicLogForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(medicalcliniclog, "MedicalClinicLogForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(medicalcliniclog.Lognumber) && medicalcliniclog.Lognumber.Length > 30) throw new InvalidOperationException("Clinic Log No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(medicalcliniclog.Visitcategory) && medicalcliniclog.Visitcategory.Length > 50) throw new InvalidOperationException("Visit Type length exceeded. Maximum allowed is 50 characters.");

            var existingForPerms = await _context.GetMedicalClinicLogById(medicalcliniclog.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(medicalcliniclog, existingForPerms, "MedicalClinicLog", 1020);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateMedicalClinicLogForm(medicalcliniclog);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _medicalcliniclogActions.ExecuteAllActionsAsync(medicalcliniclog, "MedicalClinicLogForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("MedicalClinicLog", result.Id.ToString()!, existingForPerms, medicalcliniclog, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
