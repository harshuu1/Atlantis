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
using Entities.Models.HseSafetyAlert;
using BusinessRule.HseSafetyAlert;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HseSafetyAlert.Queries;
using Application.Modules.HseSafetyAlert.Commands;
using DTOs.HseSafetyAlert;
using DTOs.HseSafetyAlert.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HseSafetyAlert operations
    /// </summary>
    [Route("hsesafetyalerts")]
    [ApiController]
    public class HseSafetyAlertController(IHseSafetyAlert context, HseSafetyAlertRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHseSafetyAlert _context = context;
        private readonly HseSafetyAlertRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HseSafetyAlert records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHseSafetyAlertsQuery()));
        }

        /// <summary>
        /// Gets HseSafetyAlert by ID
        /// </summary>
        /// <param name="id">The ID of the HseSafetyAlert to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHseSafetyAlertById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHseSafetyAlertByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hsesafetyalert by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHseSafetyAlertReferences(Int32 id)
        {
          var references = (await _context.GetHseSafetyAlertReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HseSafetyAlert data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHseSafetyAlert([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseSafetyAlertQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HseSafetyAlertListProfile data
        /// </summary>
        [HttpPost("hsesafetyalertlistprofile")]
        public async Task<IActionResult> GetHseSafetyAlertListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseSafetyAlertListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HseSafetyAlert
        /// </summary>
        [HttpPost("/hsesafetyalert")]
        public async Task<IActionResult> CreateHseSafetyAlert([FromBody] HseSafetyAlertModel hsesafetyalert)
        {
            return Ok(await _mediator.Send(new CreateHseSafetyAlertCommand(hsesafetyalert)));
        }

        /// <summary>
        /// Updates a HseSafetyAlert
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHseSafetyAlert([FromBody] HseSafetyAlertModel hsesafetyalert)
        {
            return Ok(await _mediator.Send(new UpdateHseSafetyAlertCommand(hsesafetyalert)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HseSafetyAlert by ID
        /// </summary>
        /// <param name="id">HseSafetyAlert ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHseSafetyAlertCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HseSafetyAlert for HseSafetyAlertForm form
        /// </summary>
        [HttpPost("/forms/hsesafetyalertform")]
        public async Task<CreationResponseModel<Int32>> CreateHseSafetyAlertForm([FromBody] HseSafetyAlertCardViewProfileDTO hsesafetyalert)
        {

            return await _mediator.Send(new CreateHseSafetyAlertFormCommand(hsesafetyalert));
        }

        /// <summary>
        /// Updates HseSafetyAlert for HseSafetyAlertForm form
        /// </summary>
        [HttpPut("/forms/hsesafetyalertform")]
        public async Task<CreationResponseModel<Int32>> UpdateHseSafetyAlertForm([FromBody] HseSafetyAlertCardViewProfileDTO hsesafetyalert)
        {

            return await _mediator.Send(new UpdateHseSafetyAlertFormCommand(hsesafetyalert));
        }

        #endregion


    }
}
