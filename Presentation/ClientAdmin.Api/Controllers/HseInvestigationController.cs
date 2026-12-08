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
using Entities.Models.HseInvestigation;
using BusinessRule.HseInvestigation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HseInvestigation.Queries;
using Application.Modules.HseInvestigation.Commands;
using DTOs.HseInvestigation;
using DTOs.HseInvestigation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HseInvestigation operations
    /// </summary>
    [Route("hseinvestigations")]
    [ApiController]
    public class HseInvestigationController(IHseInvestigation context, HseInvestigationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHseInvestigation _context = context;
        private readonly HseInvestigationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HseInvestigation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHseInvestigationsQuery()));
        }

        /// <summary>
        /// Gets HseInvestigation by ID
        /// </summary>
        /// <param name="id">The ID of the HseInvestigation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHseInvestigationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHseInvestigationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hseinvestigation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHseInvestigationReferences(Int32 id)
        {
          var references = (await _context.GetHseInvestigationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HseInvestigation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHseInvestigation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseInvestigationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HseInvestigationListProfile data
        /// </summary>
        [HttpPost("hseinvestigationlistprofile")]
        public async Task<IActionResult> GetHseInvestigationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseInvestigationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HseInvestigation
        /// </summary>
        [HttpPost("/hseinvestigation")]
        public async Task<IActionResult> CreateHseInvestigation([FromBody] HseInvestigationModel hseinvestigation)
        {
            return Ok(await _mediator.Send(new CreateHseInvestigationCommand(hseinvestigation)));
        }

        /// <summary>
        /// Updates a HseInvestigation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHseInvestigation([FromBody] HseInvestigationModel hseinvestigation)
        {
            return Ok(await _mediator.Send(new UpdateHseInvestigationCommand(hseinvestigation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HseInvestigation by ID
        /// </summary>
        /// <param name="id">HseInvestigation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHseInvestigationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HseInvestigation for HseInvestigationForm form
        /// </summary>
        [HttpPost("/forms/hseinvestigationform")]
        public async Task<CreationResponseModel<Int32>> CreateHseInvestigationForm([FromBody] HseInvestigationCardViewProfileDTO hseinvestigation)
        {

            return await _mediator.Send(new CreateHseInvestigationFormCommand(hseinvestigation));
        }

        /// <summary>
        /// Updates HseInvestigation for HseInvestigationForm form
        /// </summary>
        [HttpPut("/forms/hseinvestigationform")]
        public async Task<CreationResponseModel<Int32>> UpdateHseInvestigationForm([FromBody] HseInvestigationCardViewProfileDTO hseinvestigation)
        {

            return await _mediator.Send(new UpdateHseInvestigationFormCommand(hseinvestigation));
        }

        #endregion


    }
}
