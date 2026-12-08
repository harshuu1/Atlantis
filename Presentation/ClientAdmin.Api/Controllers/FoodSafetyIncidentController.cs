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
using Entities.Models.FoodSafetyIncident;
using BusinessRule.FoodSafetyIncident;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FoodSafetyIncident.Queries;
using Application.Modules.FoodSafetyIncident.Commands;
using DTOs.FoodSafetyIncident;
using DTOs.FoodSafetyIncident.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FoodSafetyIncident operations
    /// </summary>
    [Route("foodsafetyincidents")]
    [ApiController]
    public class FoodSafetyIncidentController(IFoodSafetyIncident context, FoodSafetyIncidentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFoodSafetyIncident _context = context;
        private readonly FoodSafetyIncidentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FoodSafetyIncident records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFoodSafetyIncidentsQuery()));
        }

        /// <summary>
        /// Gets FoodSafetyIncident by ID
        /// </summary>
        /// <param name="id">The ID of the FoodSafetyIncident to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFoodSafetyIncidentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFoodSafetyIncidentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific foodsafetyincident by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFoodSafetyIncidentReferences(Int32 id)
        {
          var references = (await _context.GetFoodSafetyIncidentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FoodSafetyIncident data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFoodSafetyIncident([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFoodSafetyIncidentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FoodSafetyIncidentListProfile data
        /// </summary>
        [HttpPost("foodsafetyincidentlistprofile")]
        public async Task<IActionResult> GetFoodSafetyIncidentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFoodSafetyIncidentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FoodSafetyIncident
        /// </summary>
        [HttpPost("/foodsafetyincident")]
        public async Task<IActionResult> CreateFoodSafetyIncident([FromBody] FoodSafetyIncidentModel foodsafetyincident)
        {
            return Ok(await _mediator.Send(new CreateFoodSafetyIncidentCommand(foodsafetyincident)));
        }

        /// <summary>
        /// Updates a FoodSafetyIncident
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFoodSafetyIncident([FromBody] FoodSafetyIncidentModel foodsafetyincident)
        {
            return Ok(await _mediator.Send(new UpdateFoodSafetyIncidentCommand(foodsafetyincident)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FoodSafetyIncident by ID
        /// </summary>
        /// <param name="id">FoodSafetyIncident ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFoodSafetyIncidentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FoodSafetyIncident for FoodSafetyIncidentForm form
        /// </summary>
        [HttpPost("/forms/foodsafetyincidentform")]
        public async Task<CreationResponseModel<Int32>> CreateFoodSafetyIncidentForm([FromBody] FoodSafetyIncidentCardViewProfileDTO foodsafetyincident)
        {

            return await _mediator.Send(new CreateFoodSafetyIncidentFormCommand(foodsafetyincident));
        }

        /// <summary>
        /// Updates FoodSafetyIncident for FoodSafetyIncidentForm form
        /// </summary>
        [HttpPut("/forms/foodsafetyincidentform")]
        public async Task<CreationResponseModel<Int32>> UpdateFoodSafetyIncidentForm([FromBody] FoodSafetyIncidentCardViewProfileDTO foodsafetyincident)
        {

            return await _mediator.Send(new UpdateFoodSafetyIncidentFormCommand(foodsafetyincident));
        }

        #endregion


    }
}
