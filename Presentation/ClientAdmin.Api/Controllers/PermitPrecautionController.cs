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
using Entities.Models.PermitPrecaution;
using BusinessRule.PermitPrecaution;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PermitPrecaution.Queries;
using Application.Modules.PermitPrecaution.Commands;
using DTOs.PermitPrecaution;
using DTOs.PermitPrecaution.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PermitPrecaution operations
    /// </summary>
    [Route("permitprecautions")]
    [ApiController]
    public class PermitPrecautionController(IPermitPrecaution context, PermitPrecautionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPermitPrecaution _context = context;
        private readonly PermitPrecautionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PermitPrecaution records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPermitPrecautionsQuery()));
        }

        /// <summary>
        /// Gets PermitPrecaution by ID
        /// </summary>
        /// <param name="id">The ID of the PermitPrecaution to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermitPrecautionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific permitprecaution by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPermitPrecautionReferences(Int32 id)
        {
          var references = (await _context.GetPermitPrecautionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PermitPrecaution data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPermitPrecaution([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PermitPrecautionListProfile data
        /// </summary>
        [HttpPost("permitprecautionlistprofile")]
        public async Task<IActionResult> GetPermitPrecautionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PermitPrecaution
        /// </summary>
        [HttpPost("/permitprecaution")]
        public async Task<IActionResult> CreatePermitPrecaution([FromBody] PermitPrecautionModel permitprecaution)
        {
            return Ok(await _mediator.Send(new CreatePermitPrecautionCommand(permitprecaution)));
        }

        /// <summary>
        /// Updates a PermitPrecaution
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePermitPrecaution([FromBody] PermitPrecautionModel permitprecaution)
        {
            return Ok(await _mediator.Send(new UpdatePermitPrecautionCommand(permitprecaution)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PermitPrecaution by ID
        /// </summary>
        /// <param name="id">PermitPrecaution ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePermitPrecautionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PermitPrecaution for PermitPrecautionForm form
        /// </summary>
        [HttpPost("/forms/permitprecautionform")]
        public async Task<CreationResponseModel<Int32>> CreatePermitPrecautionForm([FromBody] PermitPrecautionCardViewProfileDTO permitprecaution)
        {

            return await _mediator.Send(new CreatePermitPrecautionFormCommand(permitprecaution));
        }

        /// <summary>
        /// Updates PermitPrecaution for PermitPrecautionForm form
        /// </summary>
        [HttpPut("/forms/permitprecautionform")]
        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecautionForm([FromBody] PermitPrecautionCardViewProfileDTO permitprecaution)
        {

            return await _mediator.Send(new UpdatePermitPrecautionFormCommand(permitprecaution));
        }

        #endregion


    }
}
