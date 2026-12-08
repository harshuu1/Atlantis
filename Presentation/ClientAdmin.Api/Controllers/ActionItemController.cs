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
using Entities.Models.ActionItem;
using BusinessRule.ActionItem;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ActionItem.Queries;
using Application.Modules.ActionItem.Commands;
using DTOs.ActionItem;
using DTOs.ActionItem.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ActionItem operations
    /// </summary>
    [Route("actionitems")]
    [ApiController]
    public class ActionItemController(IActionItem context, ActionItemRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IActionItem _context = context;
        private readonly ActionItemRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ActionItem records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllActionItemsQuery()));
        }

        /// <summary>
        /// Gets ActionItem by ID
        /// </summary>
        /// <param name="id">The ID of the ActionItem to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetActionItemById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetActionItemByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific actionitem by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetActionItemReferences(Int32 id)
        {
          var references = (await _context.GetActionItemReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ActionItem data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetActionItem([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetActionItemQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ActionItemListProfile data
        /// </summary>
        [HttpPost("actionitemlistprofile")]
        public async Task<IActionResult> GetActionItemListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetActionItemListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ActionItem
        /// </summary>
        [HttpPost("/actionitem")]
        public async Task<IActionResult> CreateActionItem([FromBody] ActionItemModel actionitem)
        {
            return Ok(await _mediator.Send(new CreateActionItemCommand(actionitem)));
        }

        /// <summary>
        /// Updates a ActionItem
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateActionItem([FromBody] ActionItemModel actionitem)
        {
            return Ok(await _mediator.Send(new UpdateActionItemCommand(actionitem)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ActionItem by ID
        /// </summary>
        /// <param name="id">ActionItem ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteActionItemCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ActionItem for ActionItemForm form
        /// </summary>
        [HttpPost("/forms/actionitemform")]
        public async Task<CreationResponseModel<Int32>> CreateActionItemForm([FromBody] ActionItemCardViewProfileDTO actionitem)
        {

            return await _mediator.Send(new CreateActionItemFormCommand(actionitem));
        }

        /// <summary>
        /// Updates ActionItem for ActionItemForm form
        /// </summary>
        [HttpPut("/forms/actionitemform")]
        public async Task<CreationResponseModel<Int32>> UpdateActionItemForm([FromBody] ActionItemCardViewProfileDTO actionitem)
        {

            return await _mediator.Send(new UpdateActionItemFormCommand(actionitem));
        }

        #endregion


    }
}
