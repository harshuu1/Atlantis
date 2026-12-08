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
using Entities.Models.TrainingSession;
using BusinessRule.TrainingSession;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TrainingSession.Queries;
using Application.Modules.TrainingSession.Commands;
using DTOs.TrainingSession;
using DTOs.TrainingSession.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TrainingSession operations
    /// </summary>
    [Route("trainingsessions")]
    [ApiController]
    public class TrainingSessionController(ITrainingSession context, TrainingSessionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITrainingSession _context = context;
        private readonly TrainingSessionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TrainingSession records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTrainingSessionsQuery()));
        }

        /// <summary>
        /// Gets TrainingSession by ID
        /// </summary>
        /// <param name="id">The ID of the TrainingSession to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainingSessionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTrainingSessionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific trainingsession by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTrainingSessionReferences(Int32 id)
        {
          var references = (await _context.GetTrainingSessionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TrainingSession data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTrainingSession([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingSessionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TrainingSessionListProfile data
        /// </summary>
        [HttpPost("trainingsessionlistprofile")]
        public async Task<IActionResult> GetTrainingSessionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingSessionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TrainingSession
        /// </summary>
        [HttpPost("/trainingsession")]
        public async Task<IActionResult> CreateTrainingSession([FromBody] TrainingSessionModel trainingsession)
        {
            return Ok(await _mediator.Send(new CreateTrainingSessionCommand(trainingsession)));
        }

        /// <summary>
        /// Updates a TrainingSession
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTrainingSession([FromBody] TrainingSessionModel trainingsession)
        {
            return Ok(await _mediator.Send(new UpdateTrainingSessionCommand(trainingsession)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TrainingSession by ID
        /// </summary>
        /// <param name="id">TrainingSession ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTrainingSessionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TrainingSession for TrainingSessionForm form
        /// </summary>
        [HttpPost("/forms/trainingsessionform")]
        public async Task<CreationResponseModel<Int32>> CreateTrainingSessionForm([FromBody] TrainingSessionCardViewProfileDTO trainingsession)
        {

            return await _mediator.Send(new CreateTrainingSessionFormCommand(trainingsession));
        }

        /// <summary>
        /// Updates TrainingSession for TrainingSessionForm form
        /// </summary>
        [HttpPut("/forms/trainingsessionform")]
        public async Task<CreationResponseModel<Int32>> UpdateTrainingSessionForm([FromBody] TrainingSessionCardViewProfileDTO trainingsession)
        {

            return await _mediator.Send(new UpdateTrainingSessionFormCommand(trainingsession));
        }

        #endregion


    }
}
