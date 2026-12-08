using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.ChecklistQuestion;
using BusinessRule.ChecklistQuestion;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ChecklistQuestion.Queries;
using Application.Modules.ChecklistQuestion.Commands;
using DTOs.ChecklistQuestion;
using DTOs.ChecklistQuestion.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ChecklistQuestion operations
    /// </summary>
    [Route("checklistquestions")]
    [ApiController]
    public class ChecklistQuestionController(IChecklistQuestion context, ChecklistQuestionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IChecklistQuestion _context = context;
        private readonly ChecklistQuestionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ChecklistQuestion records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllChecklistQuestionsQuery()));
        }

        /// <summary>
        /// Gets ChecklistQuestion by ID
        /// </summary>
        /// <param name="id">The ID of the ChecklistQuestion to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChecklistQuestionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetChecklistQuestionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific checklistquestion by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetChecklistQuestionReferences(Int32 id)
        {
          var references = (await _context.GetChecklistQuestionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ChecklistQuestion data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetChecklistQuestion([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChecklistQuestionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ChecklistQuestionListProfile data
        /// </summary>
        [HttpPost("checklistquestionlistprofile")]
        public async Task<IActionResult> GetChecklistQuestionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChecklistQuestionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ChecklistQuestion
        /// </summary>
        [HttpPost("/checklistquestion")]
        public async Task<IActionResult> CreateChecklistQuestion([FromBody] ChecklistQuestionModel checklistquestion)
        {
            return Ok(await _mediator.Send(new CreateChecklistQuestionCommand(checklistquestion)));
        }

        /// <summary>
        /// Updates a ChecklistQuestion
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateChecklistQuestion([FromBody] ChecklistQuestionModel checklistquestion)
        {
            return Ok(await _mediator.Send(new UpdateChecklistQuestionCommand(checklistquestion)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ChecklistQuestion by ID
        /// </summary>
        /// <param name="id">ChecklistQuestion ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteChecklistQuestionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ChecklistQuestion for ChecklistQuestionForm form
        /// </summary>
        [HttpPost("/forms/checklistquestionform")]
        public async Task<CreationResponseModel<Int32>> CreateChecklistQuestionForm([FromBody] ChecklistQuestionCardViewProfileDTO checklistquestion)
        {

            return await _mediator.Send(new CreateChecklistQuestionFormCommand(checklistquestion));
        }

        /// <summary>
        /// Updates ChecklistQuestion for ChecklistQuestionForm form
        /// </summary>
        [HttpPut("/forms/checklistquestionform")]
        public async Task<CreationResponseModel<Int32>> UpdateChecklistQuestionForm([FromBody] ChecklistQuestionCardViewProfileDTO checklistquestion)
        {

            return await _mediator.Send(new UpdateChecklistQuestionFormCommand(checklistquestion));
        }

        #endregion


    }
}
