using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.MeetingCategory;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.MeetingCategory.Commands;
using AutoMapper;
using Entities.Models.MeetingCategory;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class CreateMeetingCategoryFormCommandHandler : IRequestHandler<CreateMeetingCategoryFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IMeetingCategory _context;
        private readonly MeetingCategoryRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MeetingCategoryActions _meetingcategoryActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateMeetingCategoryFormCommandHandler(
            IMeetingCategory context, MeetingCategoryRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,MeetingCategoryActions meetingcategoryActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _meetingcategoryActions = meetingcategoryActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateMeetingCategoryFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.meetingcategory?? throw new ArgumentNullException(nameof(request.meetingcategory));
            var meetingcategory = _mapper.Map<MeetingCategoryModel>(dto);

            await _meetingcategoryActions.ExecuteAllActionsAsync(meetingcategory, "MeetingCategoryForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(meetingcategory, "MeetingCategoryForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(meetingcategory.Meetingtypecode) && meetingcategory.Meetingtypecode.Length > 20)
                throw new InvalidOperationException("Type Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(meetingcategory.Meetingtypename) && meetingcategory.Meetingtypename.Length > 100)
                throw new InvalidOperationException("Meeting Type length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(meetingcategory.Cadence) && meetingcategory.Cadence.Length > 40)
                throw new InvalidOperationException("Default Cadence length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(meetingcategory, "MeetingCategory", 1017);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateMeetingCategoryForm(meetingcategory);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            meetingcategory.ID = result.Id;

            List<string> reportNames = await _meetingcategoryActions.ExecuteAllActionsAsync(meetingcategory, "MeetingCategoryForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1017, "MeetingCategory", result.Id.ToString()!, meetingcategory.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("MeetingCategory", result.Id.ToString()!, meetingcategory, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
