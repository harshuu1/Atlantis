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
using Entities.Models.HseIncident;
using BusinessRule.HseIncident;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HseIncident.Queries;
using Application.Modules.HseIncident.Commands;
using DTOs.HseIncident;
using DTOs.HseIncident.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HseIncident operations
    /// </summary>
    [Route("hseincidents")]
    [ApiController]
    public class HseIncidentController(IHseIncident context, HseIncidentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHseIncident _context = context;
        private readonly HseIncidentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HseIncident records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHseIncidentsQuery()));
        }

        /// <summary>
        /// Gets HseIncident by ID
        /// </summary>
        /// <param name="id">The ID of the HseIncident to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHseIncidentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHseIncidentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hseincident by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHseIncidentReferences(Int32 id)
        {
          var references = (await _context.GetHseIncidentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HseIncident data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHseIncident([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseIncidentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HseIncidentListProfile data
        /// </summary>
        [HttpPost("hseincidentlistprofile")]
        public async Task<IActionResult> GetHseIncidentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseIncidentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HseIncident
        /// </summary>
        [HttpPost("/hseincident")]
        public async Task<IActionResult> CreateHseIncident([FromBody] HseIncidentModel hseincident)
        {
            return Ok(await _mediator.Send(new CreateHseIncidentCommand(hseincident)));
        }

        /// <summary>
        /// Updates a HseIncident
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHseIncident([FromBody] HseIncidentModel hseincident)
        {
            return Ok(await _mediator.Send(new UpdateHseIncidentCommand(hseincident)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HseIncident by ID
        /// </summary>
        /// <param name="id">HseIncident ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHseIncidentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HseIncident for HseIncidentForm form
        /// </summary>
        [HttpPost("/forms/hseincidentform")]
        public async Task<CreationResponseModel<Int32>> CreateHseIncidentForm([FromBody] HseIncidentCardViewProfileDTO hseincident)
        {

            return await _mediator.Send(new CreateHseIncidentFormCommand(hseincident));
        }

        /// <summary>
        /// Updates HseIncident for HseIncidentForm form
        /// </summary>
        [HttpPut("/forms/hseincidentform")]
        public async Task<CreationResponseModel<Int32>> UpdateHseIncidentForm([FromBody] HseIncidentCardViewProfileDTO hseincident)
        {

            return await _mediator.Send(new UpdateHseIncidentFormCommand(hseincident));
        }

        #endregion


    }
}
