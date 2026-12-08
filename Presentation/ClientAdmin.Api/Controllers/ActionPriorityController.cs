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
using Entities.Models.ActionPriority;
using BusinessRule.ActionPriority;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ActionPriority.Queries;
using Application.Modules.ActionPriority.Commands;
using DTOs.ActionPriority;
using DTOs.ActionPriority.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ActionPriority operations
    /// </summary>
    [Route("actionprioritys")]
    [ApiController]
    public class ActionPriorityController(IActionPriority context, ActionPriorityRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IActionPriority _context = context;
        private readonly ActionPriorityRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ActionPriority records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllActionPrioritysQuery()));
        }

        /// <summary>
        /// Gets ActionPriority by ID
        /// </summary>
        /// <param name="id">The ID of the ActionPriority to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetActionPriorityById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetActionPriorityByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific actionpriority by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetActionPriorityReferences(Int32 id)
        {
          var references = (await _context.GetActionPriorityReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ActionPriority data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetActionPriority([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetActionPriorityQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ActionPriorityListProfile data
        /// </summary>
        [HttpPost("actionprioritylistprofile")]
        public async Task<IActionResult> GetActionPriorityListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetActionPriorityListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ActionPriority
        /// </summary>
        [HttpPost("/actionpriority")]
        public async Task<IActionResult> CreateActionPriority([FromBody] ActionPriorityModel actionpriority)
        {
            return Ok(await _mediator.Send(new CreateActionPriorityCommand(actionpriority)));
        }

        /// <summary>
        /// Updates a ActionPriority
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateActionPriority([FromBody] ActionPriorityModel actionpriority)
        {
            return Ok(await _mediator.Send(new UpdateActionPriorityCommand(actionpriority)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ActionPriority by ID
        /// </summary>
        /// <param name="id">ActionPriority ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteActionPriorityCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ActionPriority for ActionPriorityForm form
        /// </summary>
        [HttpPost("/forms/actionpriorityform")]
        public async Task<CreationResponseModel<Int32>> CreateActionPriorityForm([FromBody] ActionPriorityCardViewProfileDTO actionpriority)
        {

            return await _mediator.Send(new CreateActionPriorityFormCommand(actionpriority));
        }

        /// <summary>
        /// Updates ActionPriority for ActionPriorityForm form
        /// </summary>
        [HttpPut("/forms/actionpriorityform")]
        public async Task<CreationResponseModel<Int32>> UpdateActionPriorityForm([FromBody] ActionPriorityCardViewProfileDTO actionpriority)
        {

            return await _mediator.Send(new UpdateActionPriorityFormCommand(actionpriority));
        }

        #endregion


    }
}
