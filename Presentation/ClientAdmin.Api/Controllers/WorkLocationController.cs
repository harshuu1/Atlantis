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
using Entities.Models.WorkLocation;
using BusinessRule.WorkLocation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.WorkLocation.Queries;
using Application.Modules.WorkLocation.Commands;
using DTOs.WorkLocation;
using DTOs.WorkLocation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing WorkLocation operations
    /// </summary>
    [Route("worklocations")]
    [ApiController]
    public class WorkLocationController(IWorkLocation context, WorkLocationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IWorkLocation _context = context;
        private readonly WorkLocationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all WorkLocation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllWorkLocationsQuery()));
        }

        /// <summary>
        /// Gets WorkLocation by ID
        /// </summary>
        /// <param name="id">The ID of the WorkLocation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkLocationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetWorkLocationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific worklocation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetWorkLocationReferences(Int32 id)
        {
          var references = (await _context.GetWorkLocationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered WorkLocation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetWorkLocation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetWorkLocationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered WorkLocationListProfile data
        /// </summary>
        [HttpPost("worklocationlistprofile")]
        public async Task<IActionResult> GetWorkLocationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetWorkLocationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new WorkLocation
        /// </summary>
        [HttpPost("/worklocation")]
        public async Task<IActionResult> CreateWorkLocation([FromBody] WorkLocationModel worklocation)
        {
            return Ok(await _mediator.Send(new CreateWorkLocationCommand(worklocation)));
        }

        /// <summary>
        /// Updates a WorkLocation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateWorkLocation([FromBody] WorkLocationModel worklocation)
        {
            return Ok(await _mediator.Send(new UpdateWorkLocationCommand(worklocation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a WorkLocation by ID
        /// </summary>
        /// <param name="id">WorkLocation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteWorkLocationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates WorkLocation for WorkLocationForm form
        /// </summary>
        [HttpPost("/forms/worklocationform")]
        public async Task<CreationResponseModel<Int32>> CreateWorkLocationForm([FromBody] WorkLocationCardViewProfileDTO worklocation)
        {

            return await _mediator.Send(new CreateWorkLocationFormCommand(worklocation));
        }

        /// <summary>
        /// Updates WorkLocation for WorkLocationForm form
        /// </summary>
        [HttpPut("/forms/worklocationform")]
        public async Task<CreationResponseModel<Int32>> UpdateWorkLocationForm([FromBody] WorkLocationCardViewProfileDTO worklocation)
        {

            return await _mediator.Send(new UpdateWorkLocationFormCommand(worklocation));
        }

        #endregion


    }
}
