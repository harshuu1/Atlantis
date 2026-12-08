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
using Entities.Models.SafeTrackObservation;
using BusinessRule.SafeTrackObservation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.SafeTrackObservation.Queries;
using Application.Modules.SafeTrackObservation.Commands;
using DTOs.SafeTrackObservation;
using DTOs.SafeTrackObservation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing SafeTrackObservation operations
    /// </summary>
    [Route("safetrackobservations")]
    [ApiController]
    public class SafeTrackObservationController(ISafeTrackObservation context, SafeTrackObservationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ISafeTrackObservation _context = context;
        private readonly SafeTrackObservationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all SafeTrackObservation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllSafeTrackObservationsQuery()));
        }

        /// <summary>
        /// Gets SafeTrackObservation by ID
        /// </summary>
        /// <param name="id">The ID of the SafeTrackObservation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSafeTrackObservationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetSafeTrackObservationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific safetrackobservation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetSafeTrackObservationReferences(Int32 id)
        {
          var references = (await _context.GetSafeTrackObservationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered SafeTrackObservation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetSafeTrackObservation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSafeTrackObservationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered SafeTrackObservationListProfile data
        /// </summary>
        [HttpPost("safetrackobservationlistprofile")]
        public async Task<IActionResult> GetSafeTrackObservationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetSafeTrackObservationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new SafeTrackObservation
        /// </summary>
        [HttpPost("/safetrackobservation")]
        public async Task<IActionResult> CreateSafeTrackObservation([FromBody] SafeTrackObservationModel safetrackobservation)
        {
            return Ok(await _mediator.Send(new CreateSafeTrackObservationCommand(safetrackobservation)));
        }

        /// <summary>
        /// Updates a SafeTrackObservation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateSafeTrackObservation([FromBody] SafeTrackObservationModel safetrackobservation)
        {
            return Ok(await _mediator.Send(new UpdateSafeTrackObservationCommand(safetrackobservation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a SafeTrackObservation by ID
        /// </summary>
        /// <param name="id">SafeTrackObservation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteSafeTrackObservationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates SafeTrackObservation for SafeTrackObservationForm form
        /// </summary>
        [HttpPost("/forms/safetrackobservationform")]
        public async Task<CreationResponseModel<Int32>> CreateSafeTrackObservationForm([FromBody] SafeTrackObservationCardViewProfileDTO safetrackobservation)
        {

            return await _mediator.Send(new CreateSafeTrackObservationFormCommand(safetrackobservation));
        }

        /// <summary>
        /// Updates SafeTrackObservation for SafeTrackObservationForm form
        /// </summary>
        [HttpPut("/forms/safetrackobservationform")]
        public async Task<CreationResponseModel<Int32>> UpdateSafeTrackObservationForm([FromBody] SafeTrackObservationCardViewProfileDTO safetrackobservation)
        {

            return await _mediator.Send(new UpdateSafeTrackObservationFormCommand(safetrackobservation));
        }

        #endregion


    }
}
