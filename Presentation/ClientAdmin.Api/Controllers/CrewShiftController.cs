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
using Entities.Models.CrewShift;
using BusinessRule.CrewShift;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.CrewShift.Queries;
using Application.Modules.CrewShift.Commands;
using DTOs.CrewShift;
using DTOs.CrewShift.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing CrewShift operations
    /// </summary>
    [Route("crewshifts")]
    [ApiController]
    public class CrewShiftController(ICrewShift context, CrewShiftRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICrewShift _context = context;
        private readonly CrewShiftRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all CrewShift records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCrewShiftsQuery()));
        }

        /// <summary>
        /// Gets CrewShift by ID
        /// </summary>
        /// <param name="id">The ID of the CrewShift to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCrewShiftById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCrewShiftByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific crewshift by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCrewShiftReferences(Int32 id)
        {
          var references = (await _context.GetCrewShiftReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered CrewShift data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCrewShift([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCrewShiftQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CrewShiftListProfile data
        /// </summary>
        [HttpPost("crewshiftlistprofile")]
        public async Task<IActionResult> GetCrewShiftListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCrewShiftListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new CrewShift
        /// </summary>
        [HttpPost("/crewshift")]
        public async Task<IActionResult> CreateCrewShift([FromBody] CrewShiftModel crewshift)
        {
            return Ok(await _mediator.Send(new CreateCrewShiftCommand(crewshift)));
        }

        /// <summary>
        /// Updates a CrewShift
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCrewShift([FromBody] CrewShiftModel crewshift)
        {
            return Ok(await _mediator.Send(new UpdateCrewShiftCommand(crewshift)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a CrewShift by ID
        /// </summary>
        /// <param name="id">CrewShift ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCrewShiftCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates CrewShift for CrewShiftForm form
        /// </summary>
        [HttpPost("/forms/crewshiftform")]
        public async Task<CreationResponseModel<Int32>> CreateCrewShiftForm([FromBody] CrewShiftCardViewProfileDTO crewshift)
        {

            return await _mediator.Send(new CreateCrewShiftFormCommand(crewshift));
        }

        /// <summary>
        /// Updates CrewShift for CrewShiftForm form
        /// </summary>
        [HttpPut("/forms/crewshiftform")]
        public async Task<CreationResponseModel<Int32>> UpdateCrewShiftForm([FromBody] CrewShiftCardViewProfileDTO crewshift)
        {

            return await _mediator.Send(new UpdateCrewShiftFormCommand(crewshift));
        }

        #endregion


    }
}
