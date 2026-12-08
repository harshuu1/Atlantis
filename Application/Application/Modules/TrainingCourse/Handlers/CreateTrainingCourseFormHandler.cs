using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TrainingCourse;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.TrainingCourse.Commands;
using AutoMapper;
using Entities.Models.TrainingCourse;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class CreateTrainingCourseFormCommandHandler : IRequestHandler<CreateTrainingCourseFormCommand, CreationResponseModel<Int32>>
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

        public CreateTrainingCourseFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateTrainingCourseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.trainingcourse?? throw new ArgumentNullException(nameof(request.trainingcourse));
            var trainingcourse = _mapper.Map<TrainingCourseModel>(dto);

            await _trainingcourseActions.ExecuteAllActionsAsync(trainingcourse, "TrainingCourseForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(trainingcourse, "TrainingCourseForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursecode) && trainingcourse.Coursecode.Length > 20)
                throw new InvalidOperationException("Course Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursetitle) && trainingcourse.Coursetitle.Length > 150)
                throw new InvalidOperationException("Course Title length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Coursecategory) && trainingcourse.Coursecategory.Length > 80)
                throw new InvalidOperationException("Category length exceeded. Maximum allowed is 80 characters.");
            if (!string.IsNullOrWhiteSpace(trainingcourse.Institutename) && trainingcourse.Institutename.Length > 120)
                throw new InvalidOperationException("Accredited Institute length exceeded. Maximum allowed is 120 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(trainingcourse, "TrainingCourse", 1015);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateTrainingCourseForm(trainingcourse);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            trainingcourse.ID = result.Id;

            List<string> reportNames = await _trainingcourseActions.ExecuteAllActionsAsync(trainingcourse, "TrainingCourseForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1015, "TrainingCourse", result.Id.ToString()!, trainingcourse.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("TrainingCourse", result.Id.ToString()!, trainingcourse, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
