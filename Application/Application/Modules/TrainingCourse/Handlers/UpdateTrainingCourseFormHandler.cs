using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TrainingCourse;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TrainingCourse;
using Application.Modules.TrainingCourse.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TrainingCourse.Handlers
{
    public class UpdateTrainingCourseFormCommandHandler : IRequestHandler<UpdateTrainingCourseFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingCourse _context;
        private readonly TrainingCourseRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TrainingCourseActions _trainingcourseActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateTrainingCourseFormCommandHandler(
            ITrainingCourse context, TrainingCourseRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TrainingCourseActions trainingcourseActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _trainingcourseActions = trainingcourseActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingCourseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.trainingcourse?? throw new ArgumentNullException(nameof(request.trainingcourse));
            var trainingcourse = _mapper.Map<TrainingCourseModel>(dto);
                if (trainingcourse.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TrainingCourse", trainingcourse.ID.ToString()!);

            await _trainingcourseActions.ExecuteAllActionsAsync(trainingcourse, "TrainingCourseForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(trainingcourse, "TrainingCourseForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursecode) && trainingcourse.Coursecode.Length > 20) throw new InvalidOperationException("Course Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursetitle) && trainingcourse.Coursetitle.Length > 150) throw new InvalidOperationException("Course Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursecategory) && trainingcourse.Coursecategory.Length > 80) throw new InvalidOperationException("Category length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Institutename) && trainingcourse.Institutename.Length > 120) throw new InvalidOperationException("Accredited Institute length exceeded. Maximum allowed is 120 characters.");

            var existingForPerms = await _context.GetTrainingCourseById(trainingcourse.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(trainingcourse, existingForPerms, "TrainingCourse", 1015);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTrainingCourseForm(trainingcourse);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _trainingcourseActions.ExecuteAllActionsAsync(trainingcourse, "TrainingCourseForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TrainingCourse", result.Id.ToString()!, existingForPerms, trainingcourse, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
