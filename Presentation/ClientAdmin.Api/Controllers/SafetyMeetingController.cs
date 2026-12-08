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
using Entities.Models.SafetyMeeting;
using BusinessRule.SafetyMeeting;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.SafetyMeeting.Queries;
using Application.Modules.SafetyMeeting.Commands;
using DTOs.SafetyMeeting;
using DTOs.SafetyMeeting.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing SafetyMeeting operations
    /// </summary>
    [Route("safetymeetings")]
    [ApiController]
    public class SafetyMeetingController(ISafetyMeeting context, SafetyMeetingRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISafetyMeeting _context = context;
        private readonly SafetyMeetingRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all SafetyMeeting records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllSafetyMeetingsQuery()));
        }

        /// <summary>
        /// Gets SafetyMeeting by ID
        /// </summary>
        /// <param name="id">The ID of the SafetyMeeting to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSafetyMeetingById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetSafetyMeetingByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific safetymeeting by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetSafetyMeetingReferences(Int32 id)
        {
          var references = (await _context.GetSafetyMeetingReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered SafetyMeeting data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetSafetyMeeting([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSafetyMeetingQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered SafetyMeetingListProfile data
        /// </summary>
        [HttpPost("safetymeetinglistprofile")]
        public async Task<IActionResult> GetSafetyMeetingListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSafetyMeetingListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new SafetyMeeting
        /// </summary>
        [HttpPost("/safetymeeting")]
        public async Task<IActionResult> CreateSafetyMeeting([FromBody] SafetyMeetingModel safetymeeting)
        {
            return Ok(await _mediator.Send(new CreateSafetyMeetingCommand(safetymeeting)));
        }

        /// <summary>
        /// Updates a SafetyMeeting
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateSafetyMeeting([FromBody] SafetyMeetingModel safetymeeting)
        {
            return Ok(await _mediator.Send(new UpdateSafetyMeetingCommand(safetymeeting)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a SafetyMeeting by ID
        /// </summary>
        /// <param name="id">SafetyMeeting ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteSafetyMeetingCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates SafetyMeeting for SafetyMeetingForm form
        /// </summary>
        [HttpPost("/forms/safetymeetingform")]
        public async Task<CreationResponseModel<Int32>> CreateSafetyMeetingForm([FromBody] SafetyMeetingCardViewProfileDTO safetymeeting)
        {

            return await _mediator.Send(new CreateSafetyMeetingFormCommand(safetymeeting));
        }

        /// <summary>
        /// Updates SafetyMeeting for SafetyMeetingForm form
        /// </summary>
        [HttpPut("/forms/safetymeetingform")]
        public async Task<CreationResponseModel<Int32>> UpdateSafetyMeetingForm([FromBody] SafetyMeetingCardViewProfileDTO safetymeeting)
        {

            return await _mediator.Send(new UpdateSafetyMeetingFormCommand(safetymeeting));
        }

        #endregion


    }
}
