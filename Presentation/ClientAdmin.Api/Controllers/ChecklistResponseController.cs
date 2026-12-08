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
using Entities.Models.ChecklistResponse;
using BusinessRule.ChecklistResponse;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ChecklistResponse.Queries;
using Application.Modules.ChecklistResponse.Commands;
using DTOs.ChecklistResponse;
using DTOs.ChecklistResponse.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ChecklistResponse operations
    /// </summary>
    [Route("checklistresponses")]
    [ApiController]
    public class ChecklistResponseController(IChecklistResponse context, ChecklistResponseRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IChecklistResponse _context = context;
        private readonly ChecklistResponseRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ChecklistResponse records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllChecklistResponsesQuery()));
        }

        /// <summary>
        /// Gets ChecklistResponse by ID
        /// </summary>
        /// <param name="id">The ID of the ChecklistResponse to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChecklistResponseById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetChecklistResponseByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific checklistresponse by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetChecklistResponseReferences(Int32 id)
        {
          var references = (await _context.GetChecklistResponseReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ChecklistResponse data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetChecklistResponse([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChecklistResponseQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ChecklistResponseListProfile data
        /// </summary>
        [HttpPost("checklistresponselistprofile")]
        public async Task<IActionResult> GetChecklistResponseListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChecklistResponseListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ChecklistResponse
        /// </summary>
        [HttpPost("/checklistresponse")]
        public async Task<IActionResult> CreateChecklistResponse([FromBody] ChecklistResponseModel checklistresponse)
        {
            return Ok(await _mediator.Send(new CreateChecklistResponseCommand(checklistresponse)));
        }

        /// <summary>
        /// Updates a ChecklistResponse
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateChecklistResponse([FromBody] ChecklistResponseModel checklistresponse)
        {
            return Ok(await _mediator.Send(new UpdateChecklistResponseCommand(checklistresponse)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ChecklistResponse by ID
        /// </summary>
        /// <param name="id">ChecklistResponse ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteChecklistResponseCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ChecklistResponse for ChecklistResponseForm form
        /// </summary>
        [HttpPost("/forms/checklistresponseform")]
        public async Task<CreationResponseModel<Int32>> CreateChecklistResponseForm([FromBody] ChecklistResponseCardViewProfileDTO checklistresponse)
        {

            return await _mediator.Send(new CreateChecklistResponseFormCommand(checklistresponse));
        }

        /// <summary>
        /// Updates ChecklistResponse for ChecklistResponseForm form
        /// </summary>
        [HttpPut("/forms/checklistresponseform")]
        public async Task<CreationResponseModel<Int32>> UpdateChecklistResponseForm([FromBody] ChecklistResponseCardViewProfileDTO checklistresponse)
        {

            return await _mediator.Send(new UpdateChecklistResponseFormCommand(checklistresponse));
        }

        #endregion


    }
}
