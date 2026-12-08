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
using Entities.Models.MeetingMinuteItem;
using BusinessRule.MeetingMinuteItem;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.MeetingMinuteItem.Queries;
using Application.Modules.MeetingMinuteItem.Commands;
using DTOs.MeetingMinuteItem;
using DTOs.MeetingMinuteItem.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing MeetingMinuteItem operations
    /// </summary>
    [Route("meetingminuteitems")]
    [ApiController]
    public class MeetingMinuteItemController(IMeetingMinuteItem context, MeetingMinuteItemRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IMeetingMinuteItem _context = context;
        private readonly MeetingMinuteItemRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all MeetingMinuteItem records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllMeetingMinuteItemsQuery()));
        }

        /// <summary>
        /// Gets MeetingMinuteItem by ID
        /// </summary>
        /// <param name="id">The ID of the MeetingMinuteItem to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMeetingMinuteItemById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetMeetingMinuteItemByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific meetingminuteitem by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetMeetingMinuteItemReferences(Int32 id)
        {
          var references = (await _context.GetMeetingMinuteItemReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered MeetingMinuteItem data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetMeetingMinuteItem([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMeetingMinuteItemQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered MeetingMinuteItemListProfile data
        /// </summary>
        [HttpPost("meetingminuteitemlistprofile")]
        public async Task<IActionResult> GetMeetingMinuteItemListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMeetingMinuteItemListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new MeetingMinuteItem
        /// </summary>
        [HttpPost("/meetingminuteitem")]
        public async Task<IActionResult> CreateMeetingMinuteItem([FromBody] MeetingMinuteItemModel meetingminuteitem)
        {
            return Ok(await _mediator.Send(new CreateMeetingMinuteItemCommand(meetingminuteitem)));
        }

        /// <summary>
        /// Updates a MeetingMinuteItem
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateMeetingMinuteItem([FromBody] MeetingMinuteItemModel meetingminuteitem)
        {
            return Ok(await _mediator.Send(new UpdateMeetingMinuteItemCommand(meetingminuteitem)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a MeetingMinuteItem by ID
        /// </summary>
        /// <param name="id">MeetingMinuteItem ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteMeetingMinuteItemCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates MeetingMinuteItem for MeetingMinuteItemForm form
        /// </summary>
        [HttpPost("/forms/meetingminuteitemform")]
        public async Task<CreationResponseModel<Int32>> CreateMeetingMinuteItemForm([FromBody] MeetingMinuteItemCardViewProfileDTO meetingminuteitem)
        {

            return await _mediator.Send(new CreateMeetingMinuteItemFormCommand(meetingminuteitem));
        }

        /// <summary>
        /// Updates MeetingMinuteItem for MeetingMinuteItemForm form
        /// </summary>
        [HttpPut("/forms/meetingminuteitemform")]
        public async Task<CreationResponseModel<Int32>> UpdateMeetingMinuteItemForm([FromBody] MeetingMinuteItemCardViewProfileDTO meetingminuteitem)
        {

            return await _mediator.Send(new UpdateMeetingMinuteItemFormCommand(meetingminuteitem));
        }

        #endregion


    }
}
