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
using Entities.Models.HazardControlItem;
using BusinessRule.HazardControlItem;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HazardControlItem.Queries;
using Application.Modules.HazardControlItem.Commands;
using DTOs.HazardControlItem;
using DTOs.HazardControlItem.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HazardControlItem operations
    /// </summary>
    [Route("hazardcontrolitems")]
    [ApiController]
    public class HazardControlItemController(IHazardControlItem context, HazardControlItemRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHazardControlItem _context = context;
        private readonly HazardControlItemRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HazardControlItem records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHazardControlItemsQuery()));
        }

        /// <summary>
        /// Gets HazardControlItem by ID
        /// </summary>
        /// <param name="id">The ID of the HazardControlItem to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHazardControlItemById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHazardControlItemByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hazardcontrolitem by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHazardControlItemReferences(Int32 id)
        {
          var references = (await _context.GetHazardControlItemReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HazardControlItem data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHazardControlItem([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHazardControlItemQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HazardControlItemListProfile data
        /// </summary>
        [HttpPost("hazardcontrolitemlistprofile")]
        public async Task<IActionResult> GetHazardControlItemListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHazardControlItemListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HazardControlItem
        /// </summary>
        [HttpPost("/hazardcontrolitem")]
        public async Task<IActionResult> CreateHazardControlItem([FromBody] HazardControlItemModel hazardcontrolitem)
        {
            return Ok(await _mediator.Send(new CreateHazardControlItemCommand(hazardcontrolitem)));
        }

        /// <summary>
        /// Updates a HazardControlItem
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHazardControlItem([FromBody] HazardControlItemModel hazardcontrolitem)
        {
            return Ok(await _mediator.Send(new UpdateHazardControlItemCommand(hazardcontrolitem)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HazardControlItem by ID
        /// </summary>
        /// <param name="id">HazardControlItem ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHazardControlItemCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HazardControlItem for HazardControlItemForm form
        /// </summary>
        [HttpPost("/forms/hazardcontrolitemform")]
        public async Task<CreationResponseModel<Int32>> CreateHazardControlItemForm([FromBody] HazardControlItemCardViewProfileDTO hazardcontrolitem)
        {

            return await _mediator.Send(new CreateHazardControlItemFormCommand(hazardcontrolitem));
        }

        /// <summary>
        /// Updates HazardControlItem for HazardControlItemForm form
        /// </summary>
        [HttpPut("/forms/hazardcontrolitemform")]
        public async Task<CreationResponseModel<Int32>> UpdateHazardControlItemForm([FromBody] HazardControlItemCardViewProfileDTO hazardcontrolitem)
        {

            return await _mediator.Send(new UpdateHazardControlItemFormCommand(hazardcontrolitem));
        }

        #endregion


    }
}
