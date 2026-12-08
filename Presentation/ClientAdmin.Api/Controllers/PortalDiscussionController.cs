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
using Entities.Models.PortalDiscussion;
using BusinessRule.PortalDiscussion;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PortalDiscussion.Queries;
using Application.Modules.PortalDiscussion.Commands;
using DTOs.PortalDiscussion;
using DTOs.PortalDiscussion.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PortalDiscussion operations
    /// </summary>
    [Route("portaldiscussions")]
    [ApiController]
    public class PortalDiscussionController(IPortalDiscussion context, PortalDiscussionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPortalDiscussion _context = context;
        private readonly PortalDiscussionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PortalDiscussion records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPortalDiscussionsQuery()));
        }

        /// <summary>
        /// Gets PortalDiscussion by ID
        /// </summary>
        /// <param name="id">The ID of the PortalDiscussion to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPortalDiscussionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPortalDiscussionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific portaldiscussion by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPortalDiscussionReferences(Int32 id)
        {
          var references = (await _context.GetPortalDiscussionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PortalDiscussion data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPortalDiscussion([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPortalDiscussionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PortalDiscussionListProfile data
        /// </summary>
        [HttpPost("portaldiscussionlistprofile")]
        public async Task<IActionResult> GetPortalDiscussionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPortalDiscussionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PortalDiscussion
        /// </summary>
        [HttpPost("/portaldiscussion")]
        public async Task<IActionResult> CreatePortalDiscussion([FromBody] PortalDiscussionModel portaldiscussion)
        {
            return Ok(await _mediator.Send(new CreatePortalDiscussionCommand(portaldiscussion)));
        }

        /// <summary>
        /// Updates a PortalDiscussion
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePortalDiscussion([FromBody] PortalDiscussionModel portaldiscussion)
        {
            return Ok(await _mediator.Send(new UpdatePortalDiscussionCommand(portaldiscussion)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PortalDiscussion by ID
        /// </summary>
        /// <param name="id">PortalDiscussion ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePortalDiscussionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PortalDiscussion for PortalDiscussionForm form
        /// </summary>
        [HttpPost("/forms/portaldiscussionform")]
        public async Task<CreationResponseModel<Int32>> CreatePortalDiscussionForm([FromBody] PortalDiscussionCardViewProfileDTO portaldiscussion)
        {

            return await _mediator.Send(new CreatePortalDiscussionFormCommand(portaldiscussion));
        }

        /// <summary>
        /// Updates PortalDiscussion for PortalDiscussionForm form
        /// </summary>
        [HttpPut("/forms/portaldiscussionform")]
        public async Task<CreationResponseModel<Int32>> UpdatePortalDiscussionForm([FromBody] PortalDiscussionCardViewProfileDTO portaldiscussion)
        {

            return await _mediator.Send(new UpdatePortalDiscussionFormCommand(portaldiscussion));
        }

        #endregion


    }
}
