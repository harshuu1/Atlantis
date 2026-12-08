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
using Entities.Models.JourneyPlan;
using BusinessRule.JourneyPlan;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.JourneyPlan.Queries;
using Application.Modules.JourneyPlan.Commands;
using DTOs.JourneyPlan;
using DTOs.JourneyPlan.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing JourneyPlan operations
    /// </summary>
    [Route("journeyplans")]
    [ApiController]
    public class JourneyPlanController(IJourneyPlan context, JourneyPlanRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IJourneyPlan _context = context;
        private readonly JourneyPlanRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all JourneyPlan records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllJourneyPlansQuery()));
        }

        /// <summary>
        /// Gets JourneyPlan by ID
        /// </summary>
        /// <param name="id">The ID of the JourneyPlan to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetJourneyPlanById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetJourneyPlanByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific journeyplan by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetJourneyPlanReferences(Int32 id)
        {
          var references = (await _context.GetJourneyPlanReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered JourneyPlan data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetJourneyPlan([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetJourneyPlanQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered JourneyPlanListProfile data
        /// </summary>
        [HttpPost("journeyplanlistprofile")]
        public async Task<IActionResult> GetJourneyPlanListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetJourneyPlanListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new JourneyPlan
        /// </summary>
        [HttpPost("/journeyplan")]
        public async Task<IActionResult> CreateJourneyPlan([FromBody] JourneyPlanModel journeyplan)
        {
            return Ok(await _mediator.Send(new CreateJourneyPlanCommand(journeyplan)));
        }

        /// <summary>
        /// Updates a JourneyPlan
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateJourneyPlan([FromBody] JourneyPlanModel journeyplan)
        {
            return Ok(await _mediator.Send(new UpdateJourneyPlanCommand(journeyplan)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a JourneyPlan by ID
        /// </summary>
        /// <param name="id">JourneyPlan ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteJourneyPlanCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates JourneyPlan for JourneyPlanForm form
        /// </summary>
        [HttpPost("/forms/journeyplanform")]
        public async Task<CreationResponseModel<Int32>> CreateJourneyPlanForm([FromBody] JourneyPlanCardViewProfileDTO journeyplan)
        {

            return await _mediator.Send(new CreateJourneyPlanFormCommand(journeyplan));
        }

        /// <summary>
        /// Updates JourneyPlan for JourneyPlanForm form
        /// </summary>
        [HttpPut("/forms/journeyplanform")]
        public async Task<CreationResponseModel<Int32>> UpdateJourneyPlanForm([FromBody] JourneyPlanCardViewProfileDTO journeyplan)
        {

            return await _mediator.Send(new UpdateJourneyPlanFormCommand(journeyplan));
        }

        #endregion


    }
}
