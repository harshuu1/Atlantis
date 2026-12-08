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
using Entities.Models.TrainingParticipant;
using BusinessRule.TrainingParticipant;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TrainingParticipant.Queries;
using Application.Modules.TrainingParticipant.Commands;
using DTOs.TrainingParticipant;
using DTOs.TrainingParticipant.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TrainingParticipant operations
    /// </summary>
    [Route("trainingparticipants")]
    [ApiController]
    public class TrainingParticipantController(ITrainingParticipant context, TrainingParticipantRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITrainingParticipant _context = context;
        private readonly TrainingParticipantRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TrainingParticipant records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTrainingParticipantsQuery()));
        }

        /// <summary>
        /// Gets TrainingParticipant by ID
        /// </summary>
        /// <param name="id">The ID of the TrainingParticipant to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainingParticipantById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTrainingParticipantByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific trainingparticipant by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTrainingParticipantReferences(Int32 id)
        {
          var references = (await _context.GetTrainingParticipantReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TrainingParticipant data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTrainingParticipant([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingParticipantQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TrainingParticipantListProfile data
        /// </summary>
        [HttpPost("trainingparticipantlistprofile")]
        public async Task<IActionResult> GetTrainingParticipantListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingParticipantListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TrainingParticipant
        /// </summary>
        [HttpPost("/trainingparticipant")]
        public async Task<IActionResult> CreateTrainingParticipant([FromBody] TrainingParticipantModel trainingparticipant)
        {
            return Ok(await _mediator.Send(new CreateTrainingParticipantCommand(trainingparticipant)));
        }

        /// <summary>
        /// Updates a TrainingParticipant
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTrainingParticipant([FromBody] TrainingParticipantModel trainingparticipant)
        {
            return Ok(await _mediator.Send(new UpdateTrainingParticipantCommand(trainingparticipant)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TrainingParticipant by ID
        /// </summary>
        /// <param name="id">TrainingParticipant ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTrainingParticipantCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TrainingParticipant for TrainingParticipantForm form
        /// </summary>
        [HttpPost("/forms/trainingparticipantform")]
        public async Task<CreationResponseModel<Int32>> CreateTrainingParticipantForm([FromBody] TrainingParticipantCardViewProfileDTO trainingparticipant)
        {

            return await _mediator.Send(new CreateTrainingParticipantFormCommand(trainingparticipant));
        }

        /// <summary>
        /// Updates TrainingParticipant for TrainingParticipantForm form
        /// </summary>
        [HttpPut("/forms/trainingparticipantform")]
        public async Task<CreationResponseModel<Int32>> UpdateTrainingParticipantForm([FromBody] TrainingParticipantCardViewProfileDTO trainingparticipant)
        {

            return await _mediator.Send(new UpdateTrainingParticipantFormCommand(trainingparticipant));
        }

        #endregion


    }
}
