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
using Entities.Models.OperationalSite;
using BusinessRule.OperationalSite;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.OperationalSite.Queries;
using Application.Modules.OperationalSite.Commands;
using DTOs.OperationalSite;
using DTOs.OperationalSite.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing OperationalSite operations
    /// </summary>
    [Route("operationalsites")]
    [ApiController]
    public class OperationalSiteController(IOperationalSite context, OperationalSiteRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IOperationalSite _context = context;
        private readonly OperationalSiteRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all OperationalSite records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllOperationalSitesQuery()));
        }

        /// <summary>
        /// Gets OperationalSite by ID
        /// </summary>
        /// <param name="id">The ID of the OperationalSite to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOperationalSiteById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetOperationalSiteByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific operationalsite by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetOperationalSiteReferences(Int32 id)
        {
          var references = (await _context.GetOperationalSiteReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered OperationalSite data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetOperationalSite([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetOperationalSiteQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered OperationalSiteListProfile data
        /// </summary>
        [HttpPost("operationalsitelistprofile")]
        public async Task<IActionResult> GetOperationalSiteListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetOperationalSiteListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new OperationalSite
        /// </summary>
        [HttpPost("/operationalsite")]
        public async Task<IActionResult> CreateOperationalSite([FromBody] OperationalSiteModel operationalsite)
        {
            return Ok(await _mediator.Send(new CreateOperationalSiteCommand(operationalsite)));
        }

        /// <summary>
        /// Updates a OperationalSite
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateOperationalSite([FromBody] OperationalSiteModel operationalsite)
        {
            return Ok(await _mediator.Send(new UpdateOperationalSiteCommand(operationalsite)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a OperationalSite by ID
        /// </summary>
        /// <param name="id">OperationalSite ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteOperationalSiteCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates OperationalSite for OperationalSiteForm form
        /// </summary>
        [HttpPost("/forms/operationalsiteform")]
        public async Task<CreationResponseModel<Int32>> CreateOperationalSiteForm([FromBody] OperationalSiteCardViewProfileDTO operationalsite)
        {

            return await _mediator.Send(new CreateOperationalSiteFormCommand(operationalsite));
        }

        /// <summary>
        /// Updates OperationalSite for OperationalSiteForm form
        /// </summary>
        [HttpPut("/forms/operationalsiteform")]
        public async Task<CreationResponseModel<Int32>> UpdateOperationalSiteForm([FromBody] OperationalSiteCardViewProfileDTO operationalsite)
        {

            return await _mediator.Send(new UpdateOperationalSiteFormCommand(operationalsite));
        }

        #endregion


    }
}
