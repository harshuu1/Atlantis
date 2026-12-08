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
using Entities.Models.JourneyVehicle;
using BusinessRule.JourneyVehicle;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.JourneyVehicle.Queries;
using Application.Modules.JourneyVehicle.Commands;
using DTOs.JourneyVehicle;
using DTOs.JourneyVehicle.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing JourneyVehicle operations
    /// </summary>
    [Route("journeyvehicles")]
    [ApiController]
    public class JourneyVehicleController(IJourneyVehicle context, JourneyVehicleRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IJourneyVehicle _context = context;
        private readonly JourneyVehicleRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all JourneyVehicle records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllJourneyVehiclesQuery()));
        }

        /// <summary>
        /// Gets JourneyVehicle by ID
        /// </summary>
        /// <param name="id">The ID of the JourneyVehicle to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetJourneyVehicleById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetJourneyVehicleByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific journeyvehicle by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetJourneyVehicleReferences(Int32 id)
        {
          var references = (await _context.GetJourneyVehicleReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered JourneyVehicle data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetJourneyVehicle([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetJourneyVehicleQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered JourneyVehicleListProfile data
        /// </summary>
        [HttpPost("journeyvehiclelistprofile")]
        public async Task<IActionResult> GetJourneyVehicleListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetJourneyVehicleListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new JourneyVehicle
        /// </summary>
        [HttpPost("/journeyvehicle")]
        public async Task<IActionResult> CreateJourneyVehicle([FromBody] JourneyVehicleModel journeyvehicle)
        {
            return Ok(await _mediator.Send(new CreateJourneyVehicleCommand(journeyvehicle)));
        }

        /// <summary>
        /// Updates a JourneyVehicle
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateJourneyVehicle([FromBody] JourneyVehicleModel journeyvehicle)
        {
            return Ok(await _mediator.Send(new UpdateJourneyVehicleCommand(journeyvehicle)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a JourneyVehicle by ID
        /// </summary>
        /// <param name="id">JourneyVehicle ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteJourneyVehicleCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates JourneyVehicle for JourneyVehicleForm form
        /// </summary>
        [HttpPost("/forms/journeyvehicleform")]
        public async Task<CreationResponseModel<Int32>> CreateJourneyVehicleForm([FromBody] JourneyVehicleCardViewProfileDTO journeyvehicle)
        {

            return await _mediator.Send(new CreateJourneyVehicleFormCommand(journeyvehicle));
        }

        /// <summary>
        /// Updates JourneyVehicle for JourneyVehicleForm form
        /// </summary>
        [HttpPut("/forms/journeyvehicleform")]
        public async Task<CreationResponseModel<Int32>> UpdateJourneyVehicleForm([FromBody] JourneyVehicleCardViewProfileDTO journeyvehicle)
        {

            return await _mediator.Send(new UpdateJourneyVehicleFormCommand(journeyvehicle));
        }

        #endregion


    }
}
