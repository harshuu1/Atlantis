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
using Entities.Models.ChangeManagement;
using BusinessRule.ChangeManagement;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ChangeManagement.Queries;
using Application.Modules.ChangeManagement.Commands;
using DTOs.ChangeManagement;
using DTOs.ChangeManagement.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ChangeManagement operations
    /// </summary>
    [Route("changemanagements")]
    [ApiController]
    public class ChangeManagementController(IChangeManagement context, ChangeManagementRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IChangeManagement _context = context;
        private readonly ChangeManagementRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ChangeManagement records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllChangeManagementsQuery()));
        }

        /// <summary>
        /// Gets ChangeManagement by ID
        /// </summary>
        /// <param name="id">The ID of the ChangeManagement to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetChangeManagementById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetChangeManagementByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific changemanagement by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetChangeManagementReferences(Int32 id)
        {
          var references = (await _context.GetChangeManagementReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ChangeManagement data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetChangeManagement([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChangeManagementQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ChangeManagementListProfile data
        /// </summary>
        [HttpPost("changemanagementlistprofile")]
        public async Task<IActionResult> GetChangeManagementListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetChangeManagementListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ChangeManagement
        /// </summary>
        [HttpPost("/changemanagement")]
        public async Task<IActionResult> CreateChangeManagement([FromBody] ChangeManagementModel changemanagement)
        {
            return Ok(await _mediator.Send(new CreateChangeManagementCommand(changemanagement)));
        }

        /// <summary>
        /// Updates a ChangeManagement
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateChangeManagement([FromBody] ChangeManagementModel changemanagement)
        {
            return Ok(await _mediator.Send(new UpdateChangeManagementCommand(changemanagement)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ChangeManagement by ID
        /// </summary>
        /// <param name="id">ChangeManagement ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteChangeManagementCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ChangeManagement for ChangeManagementForm form
        /// </summary>
        [HttpPost("/forms/changemanagementform")]
        public async Task<CreationResponseModel<Int32>> CreateChangeManagementForm([FromBody] ChangeManagementCardViewProfileDTO changemanagement)
        {

            return await _mediator.Send(new CreateChangeManagementFormCommand(changemanagement));
        }

        /// <summary>
        /// Updates ChangeManagement for ChangeManagementForm form
        /// </summary>
        [HttpPut("/forms/changemanagementform")]
        public async Task<CreationResponseModel<Int32>> UpdateChangeManagementForm([FromBody] ChangeManagementCardViewProfileDTO changemanagement)
        {

            return await _mediator.Send(new UpdateChangeManagementFormCommand(changemanagement));
        }

        #endregion


    }
}
